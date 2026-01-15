namespace DvDashboard.Api.DTOs.Orders;

public class BarStaffOrderCsvDto: OrderCsvDto
{
    public string BarName { get; set; }
    public string FirstMealOnSite { get; set; }
    public string LastMealOnSite { get; set; }
}
