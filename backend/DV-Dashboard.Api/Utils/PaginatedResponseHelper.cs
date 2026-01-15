using DvDashboard.Api.DTOs.Pagination;
using DvDashboard.Api.Services.Interfaces;

namespace DvDashboard.Api.Utils;

public class PaginatedResponseHelper
{
    public static PaginationResponse<T> CreatePagedResponse<T>(IEnumerable<T> pagedData, PaginationFilter pageFilter, int totalRecords, IUriService uriService, string route)
    {
        var response = new PaginationResponse<T>(pagedData, pageFilter.Skip, pageFilter.Top, totalRecords);

        var nextPageSkip = pageFilter.Skip + response.PageSize;
        var prevPageSkip = pageFilter.Skip - response.PageSize;

        response.NextPage =
            response.PageNumber >= 1 && response.PageNumber < response.TotalPages
            ? uriService.GetPageUri(new PaginationFilter(nextPageSkip, nextPageSkip + response.PageSize), route)
            : null;
        response.FirstPage = uriService.GetPageUri(new PaginationFilter(), route);
        response.LastPage = uriService.GetPageUri(new PaginationFilter((response.TotalPages - 1) * response.PageSize, response.TotalPages * response.PageSize), route);

        return response;
    }
}
