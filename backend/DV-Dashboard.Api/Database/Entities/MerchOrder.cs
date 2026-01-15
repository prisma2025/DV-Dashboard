
namespace DvDashboard.Api.Database.Entities;

public class MerchOrder
{
    public Guid Id { get; set; }
    public string Code { get; set; } //positions.order
    public string Status { get; set; }
    public DateTime OrderDate { get; set; }
    public int Item { get; set; }
    public int? Variation { get; set; }
    public string Email { get; set; }
    public string ArticleName { get; set; }
    public string? VariationName { get; set; }
    public bool IsPackage { get; set; }
    public bool BelongsToPackage { get; set; }
    public List<MerchOrder>? PackageArticles { get; set; }
}
