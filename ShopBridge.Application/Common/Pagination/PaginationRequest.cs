
namespace ShopBridge.Application.Common.Pagination;

public class PaginationRequest
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }

    public PaginationRequest(int pageSize, int pageNumber)
    {
        PageNumber = pageNumber != 0 ? pageNumber : 1;
        PageSize = pageSize != 0 ? pageSize : 10;
    }
};
