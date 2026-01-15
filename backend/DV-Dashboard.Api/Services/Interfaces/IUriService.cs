using DvDashboard.Api.DTOs.Pagination;

namespace DvDashboard.Api.Services.Interfaces;

public interface IUriService
{
    public Uri GetPageUri(PaginationFilter filter, string route);
}
