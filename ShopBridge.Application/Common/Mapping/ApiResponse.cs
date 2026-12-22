
namespace ShopBridge.Application.Common.Mapping;

public class ApiResponse<T>
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }
    public int ResultCode { get; init; }

    public static ApiResponse<T> SuccessResponse(
        T? data, string message = "Operation completed successfully.")
        => new()
        {
            Success = true,
            Message = message,
            Data = data,
            ResultCode = 200
        };

    public static ApiResponse<T> FailureResponse(
        string message,
        int resultCode)
        => new()
        {
            Success = false,
            Message = message,
            ResultCode = resultCode
        };
}
