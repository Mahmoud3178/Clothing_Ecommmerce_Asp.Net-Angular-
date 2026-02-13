using ClothingStore.DataAccess.DTOs;

public class DashboardService
{
  public DashboardStatsDTO GetSummary()
  {
    return Dashboard_Data.GetStats();
  }

  public void AddToRevenue(decimal amount)
  {
    Dashboard_Data.IncrementRevenue(amount);
  }

}
