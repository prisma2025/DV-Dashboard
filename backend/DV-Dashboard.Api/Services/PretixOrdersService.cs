using DvDashboard.Api.DTOs.Pretix;
using DvDashboard.Api.Services.Interfaces;
using System.Text.Json;

namespace DvDashboard.Api.Services;

public class PretixOrdersService : IPretixOrdersService
{
    private readonly HttpClient httpClient;
    private readonly string _eventSlug;
    private readonly string _merchEventSlug;
    private readonly string _organizerSlug;
    private readonly string _programmEventSlug;

    public PretixOrdersService(IHttpClientFactory clientFactory, IConfiguration config)
    {
        httpClient = clientFactory.CreateClient("pretix");
        _organizerSlug = config["Pretix:OrganizerSlug"];
        _eventSlug = config["Pretix:EventSlug"];
        _merchEventSlug = config["Pretix:MerchEventSlug"];
        _programmEventSlug = config["Pretix:ProgrammEventSlug"];
    }

    public async Task<List<PretixOrder>> GetAllOrdersAsync()
    {
        int pageNumber = 1;
        List<PretixOrder> result = new List<PretixOrder>();

        while (true)
        {
            var response = await httpClient.GetAsync($"organizers/{_organizerSlug}/events/{_eventSlug}/orders/?page={pageNumber}");

            if (response.IsSuccessStatusCode)
            {
                var orderJson = await response.Content.ReadAsStringAsync();
                PretixApiResponse<PretixOrder> apiResponse = JsonSerializer.Deserialize<PretixApiResponse<PretixOrder>>(orderJson);

                if (apiResponse != null)
                {
                    Console.Write("Loaded orders page " + pageNumber);
                    result.AddRange(apiResponse.Results);

                    if (apiResponse.Next == null)
                    {
                        break;
                    }

                    pageNumber++;

                    await Task.Delay(500);
                }
            }
            else
            {
                throw new HttpRequestException($"Failed to retrieve orders. Status Code: {response.StatusCode}");
            }
        }

        return result;
    }
    public async Task<List<PretixOrder>> GetAllMerchOrdersAsync()
    {
        int pageNumber = 1;
        List<PretixOrder> result = new List<PretixOrder>();

        while (true)
        {
            var response = await httpClient.GetAsync($"organizers/{_organizerSlug}/events/{_merchEventSlug}/orders/?page={pageNumber}");

            if (response.IsSuccessStatusCode)
            {
                var orderJson = await response.Content.ReadAsStringAsync();
                PretixApiResponse<PretixOrder> apiResponse = JsonSerializer.Deserialize<PretixApiResponse<PretixOrder>>(orderJson);

                if (apiResponse != null)
                {
                    Console.Write("Loaded merch page " + pageNumber);
                    result.AddRange(apiResponse.Results);

                    if (apiResponse.Next == null)
                    {
                        break;
                    }

                    pageNumber++;

                    await Task.Delay(500);
                }
            }
            else
            {
                throw new HttpRequestException($"Failed to retrieve merch orders. Status Code: {response.StatusCode}");
            }
        }

        return result;
    }

    public async Task<PretixOrder> GetOrderByOrderCodeAsync(string orderCode)
    {
        var response = await httpClient.GetAsync($"organizers/{_organizerSlug}/events/{_eventSlug}/orders/{orderCode}/");

        if (response.IsSuccessStatusCode)
        {
            var orderJson = await response.Content.ReadAsStringAsync();
            PretixOrder? apiResponse = JsonSerializer.Deserialize<PretixOrder>(orderJson);

            if (apiResponse != null)
            {
                return apiResponse;
            }
            else
            {
                throw new NullReferenceException("ApiResponse is null");
            }
        }
        else
        {
            throw new HttpRequestException($"Failed to retrieve orders. Status Code: {response.StatusCode}");
        }
    }

    public async Task<List<PretixWaitinglistEntry>> GetAllMerchWaitinglistEntries()
    {
        int pageNumber = 1;
        List<PretixWaitinglistEntry> result = new List<PretixWaitinglistEntry>();

        while (true)
        {
            var response = await httpClient.GetAsync($"organizers/{_organizerSlug}/events/{_merchEventSlug}/waitinglistentries/?page={pageNumber}");

            if (response.IsSuccessStatusCode)
            {
                var orderJson = await response.Content.ReadAsStringAsync();
                PretixApiResponse<PretixWaitinglistEntry> apiResponse = JsonSerializer.Deserialize<PretixApiResponse<PretixWaitinglistEntry>>(orderJson);

                if (apiResponse != null)
                {
                    Console.Write("Loaded merch page " + pageNumber);
                    result.AddRange(apiResponse.Results);

                    if (apiResponse.Next == null)
                    {
                        break;
                    }

                    pageNumber++;

                    await Task.Delay(500);
                }
            }
            else
            {
                throw new HttpRequestException($"Failed to retrieve merch waitinglist entries. Status Code: {response.StatusCode}");
            }
        }

        return result;
    }

    public async Task<List<PretixQuota>> GetAllQuotasAsync()
    {
        int pageNumber = 1;
        List<PretixQuota> result = new List<PretixQuota>();

        while (true)
        {
            var response = await httpClient.GetAsync($"organizers/{_organizerSlug}/events/{_programmEventSlug}/quotas/?page={pageNumber}&with_availability=true");

            if (response.IsSuccessStatusCode)
            {
                var orderJson = await response.Content.ReadAsStringAsync();
                PretixApiResponse<PretixQuota> apiResponse = JsonSerializer.Deserialize<PretixApiResponse<PretixQuota>>(orderJson);

                if (apiResponse != null)
                {
                    Console.Write("Loaded programm page " + pageNumber);
                    result.AddRange(apiResponse.Results);

                    if (apiResponse.Next == null)
                    {
                        break;
                    }

                    pageNumber++;

                    await Task.Delay(500);
                }
            }
            else
            {
                throw new HttpRequestException($"Failed to retrieve merch waitinglist entries. Status Code: {response.StatusCode}");
            }
        }

        return result;
    }
}
