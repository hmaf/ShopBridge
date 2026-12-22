using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ShopBridge.Application.Abstractions.Logging;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException
            && httpContext.RequestAborted.IsCancellationRequested)
        {
            return false;
        }

        var (statusCode, message, resultCode) = Map(exception);

        try
        {
            var logService = httpContext.RequestServices
                .GetRequiredService<ILogService>();

            var request = new
            {
                TraceIdentifier = httpContext.TraceIdentifier,
                Method = httpContext.Request.Method,
                Path = httpContext.Request.Path.Value
            };

            await LogAsync(
                logService,
                exception,
                request,
                cancellationToken);
        }
        catch (Exception loggingException)
        {
            logger.LogError(
                loggingException,
                "Failed to persist exception log.");
        }

        if (httpContext.Response.HasStarted)
            return false;

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            ApiResponse<object>.FailureResponse(
                message,
                resultCode),
            cancellationToken);

        return true;
    }

    private static (
        int StatusCode,
        string Message,
        int ResultCode) Map(Exception exception)
    {
        if (TryGetUniqueViolation(exception, out _))
        {
            return (
                StatusCodes.Status409Conflict,
                "A record with the same unique value already exists.",
                StatusCodes.Status409Conflict);
        }

        return exception switch
        {
            BusinessException businessException => (
                businessException.ErrorType switch
                {
                    BusinessErrorType.NotFound =>
                        StatusCodes.Status404NotFound,

                    BusinessErrorType.Conflict =>
                        StatusCodes.Status409Conflict,

                    BusinessErrorType.Validation =>
                        StatusCodes.Status400BadRequest,

                    BusinessErrorType.Unauthorized =>
                        StatusCodes.Status401Unauthorized,

                    _ => StatusCodes.Status400BadRequest
                },
                businessException.Message,
                businessException.ErrorCode),

            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                string.Join(
                    " ",
                    validationException.Errors
                        .Select(x => x.ErrorMessage)
                        .Distinct()),
                StatusCodes.Status400BadRequest),

            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                exception.Message,
                StatusCodes.Status404NotFound),

            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.",
                StatusCodes.Status500InternalServerError)
        };
    }

    private async Task LogAsync(
        ILogService logService,
        Exception exception,
        object request,
        CancellationToken cancellationToken)
    {
        if (TryGetUniqueViolation(exception, out var postgresException))
        {
            logger.LogWarning(
                exception,
                "Database unique constraint violated. Constraint: {ConstraintName}",
                postgresException.ConstraintName);

            await logService.LogBusinessErrorAsync(
                request,
                StatusCodes.Status409Conflict,
                "A record with the same unique value already exists.",
                cancellationToken);

            return;
        }

        switch (exception)
        {
            case BusinessException businessException:
                logger.LogWarning(
                    exception,
                    "A business error occurred. ErrorCode: {ErrorCode}",
                    businessException.ErrorCode);

                await logService.LogBusinessErrorAsync(
                    request,
                    businessException.ErrorCode,
                    businessException.Message,
                    cancellationToken);
                break;

            case ValidationException validationException:
                logger.LogWarning(
                    exception,
                    "Request validation failed.");

                await logService.LogBusinessErrorAsync(
                    request,
                    StatusCodes.Status400BadRequest,
                    string.Join(
                        " ",
                        validationException.Errors
                            .Select(x => x.ErrorMessage)
                            .Distinct()),
                    cancellationToken);
                break;

            case KeyNotFoundException:
                logger.LogWarning(
                    exception,
                    "Requested resource was not found.");

                await logService.LogBusinessErrorAsync(
                    request,
                    StatusCodes.Status404NotFound,
                    exception.Message,
                    cancellationToken);
                break;

            default:
                logger.LogError(
                    exception,
                    "An unhandled system exception occurred.");

                await logService.LogSystemErrorAsync(
                    request,
                    exception.Message,
                    exception.StackTrace ?? string.Empty,
                    cancellationToken);
                break;
        }
    }

    private static bool TryGetUniqueViolation(
        Exception exception,
        out PostgresException postgresException)
    {
        postgresException = exception.GetBaseException()
            as PostgresException ?? null!;

        return exception is DbUpdateException
            && postgresException?.SqlState
                == PostgresErrorCodes.UniqueViolation;
    }
}
