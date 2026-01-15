using Microsoft.AspNetCore.WebUtilities;
using DvDashboard.Api.DTOs.Pagination;
using DvDashboard.Api.Services.Interfaces;

namespace DvDashboard.Api.Services;

public class UriService : IUriService
{
    private readonly string baseUri;

    public UriService(string baseUri)
    {
        this.baseUri = baseUri;
    }
    public Uri GetPageUri(PaginationFilter filter, string route)
    {
        var _endpointUri = new Uri(string.Concat(baseUri, route));
        var modifiedUri = QueryHelpers.AddQueryString(_endpointUri.ToString(), "skip", filter.Skip.ToString());
        modifiedUri = QueryHelpers.AddQueryString(_endpointUri.ToString(), "top", filter.Top.ToString());
        return new Uri(modifiedUri);
    }
}
