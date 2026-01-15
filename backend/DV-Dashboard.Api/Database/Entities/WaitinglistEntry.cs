namespace DvDashboard.Api.Database.Entities;

public class WaitinglistEntry
{
    public Guid Id { get; set; }
    public DateTime CreatedDate { get; set; }
    public int Item { get; set; }
    public int? Variation { get; set; }
    public string Email { get; set; }
    public string ArticleName { get; set; }
    public string? VariationName { get; set; }
    public bool IsPackage { get; set; }
}
