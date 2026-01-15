using DvDashboard.Api.Utils;

namespace DvDashboard.Api.DTOs.Pagination;
public class PaginationFilter
{
    public int Skip { get; set; }
    public int Top { get; set; }
    public PaginationFilter()
    {
        Skip = AppConstants.DEFAULT_SKIP;
        Top = AppConstants.DEFAULT_TOP;
    }
    public PaginationFilter(int skip, int top)
    {
        Skip = skip < 0 ? AppConstants.DEFAULT_SKIP : skip;
        Top = top < skip ? skip : top;
    }
}