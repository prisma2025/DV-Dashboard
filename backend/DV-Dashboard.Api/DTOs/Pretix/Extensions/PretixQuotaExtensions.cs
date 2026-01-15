using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.DTOs.Pretix.Extensions;

public static class PretixQuotaExtensions
{
    public static Workshop ToWorkshop(this PretixQuota quota)
    {
        if (quota == null)
            throw new ArgumentNullException(nameof(quota));

        Workshop result = new()
        {
            Id = quota.Id,
            Name = quota.Name,
            PlacesAvailable = quota.AvailableNumber ?? 0,
            TotalPlaces = quota.Size ?? 0
        };

        return result;
    }

    public static IEnumerable<Workshop> ToWorkshopList(this IEnumerable<PretixQuota> entries)
    {
        return entries.Select(e => e.ToWorkshop());
    }
}
