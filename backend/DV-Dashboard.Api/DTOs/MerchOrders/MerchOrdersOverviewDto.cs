namespace DvDashboard.Api.DTOs.MerchOrders;

public class MerchOrdersOverviewDto
{
    public string ArticleName { get; set; }
    public string? VariationName { get; set; }
    public bool BelongsToPackage { get; set; }
    public int OrderCount { get; set; }
}
