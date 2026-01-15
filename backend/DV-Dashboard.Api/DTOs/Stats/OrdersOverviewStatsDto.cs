namespace DvDashboard.Api.DTOs.Stats;

public class OrdersOverviewStatsDto
{
    public int DvId { get; set; }
    public string DvName { get; set; }
    public int NumOrders { get; set; }
    public int NumOrdersPaid { get; set; }
    public int NumOrdersCanceled { get; set; }
    public int NumOrdersValid { get; set; }
    public int NumOrdersPending { get; set; }
    public int NumValidParticipants { get; set; }
    public int NumValidDioeHelper { get; set; }
    public int NumValidProjectHelper { get; set; }
}
