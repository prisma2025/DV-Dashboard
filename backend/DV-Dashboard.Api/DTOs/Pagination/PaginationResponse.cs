namespace DvDashboard.Api.DTOs.Pagination;

public class PaginationResponse<T>
{
    public IEnumerable<T> Data { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public Uri? FirstPage { get; set; }
    public Uri? LastPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalRecords { get; set; }
    public Uri? NextPage { get; set; }
    public Uri? PreviousPage { get; set; }

    public PaginationResponse(IEnumerable<T> data, int skipRecords, int topRecords, int totalRecords)
    {
        Data = data;
        TotalRecords = totalRecords;
        var delta = Math.Abs(topRecords - skipRecords);
        PageSize = delta;
        TotalPages = totalRecords <= 0 ? 1 : (totalRecords / PageSize + ((totalRecords % PageSize > 0) ? 1 : 0));
        PageNumber = topRecords / PageSize;
    }
}
