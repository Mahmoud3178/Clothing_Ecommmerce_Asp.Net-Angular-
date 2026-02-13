using ClothingStore.DataAccess;
using ClothingStore.DataAccess.DTOs;
using System.Data.SqlClient;

public static class Dashboard_Data
{
  public static DashboardStatsDTO GetStats()
  {
    DashboardStatsDTO stats = new DashboardStatsDTO();

    using (SqlConnection conn = new SqlConnection(DataAccessLayer_Settings.connectionString))
    {
      conn.Open();
      using (SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    (SELECT COUNT(*) FROM Customer) AS TotalCustomers,
                    (SELECT COUNT(*) FROM Product) AS TotalProducts,
                    (SELECT COUNT(*) FROM [Order]) AS TotalOrders,
                    (SELECT ISNULL(SUM(TotalAmount), 0) FROM [Order]) AS TotalRevenue
            ", conn))
      {
        using (var reader = cmd.ExecuteReader())
        {
          if (reader.Read())
          {
            stats.TotalCustomers = (int)reader["TotalCustomers"];
            stats.TotalProducts = (int)reader["TotalProducts"];
            stats.TotalOrders = (int)reader["TotalOrders"];
            stats.TotalRevenue = (decimal)reader["TotalRevenue"];
          }
        }
      }
    }

    return stats;
  }
  public static void IncrementRevenue(decimal amount)
  {
    using (SqlConnection conn = new SqlConnection(DataAccessLayer_Settings.connectionString))
    {
      conn.Open();

      // استخدم CTE لتحديث آخر Order
      string query = @"
            WITH TopOrder AS (
                SELECT TOP 1 * FROM [Order] ORDER BY Id DESC
            )
            UPDATE TopOrder
            SET TotalAmount = ISNULL(TotalAmount, 0) + @Amount;
        ";

      using (SqlCommand cmd = new SqlCommand(query, conn))
      {
        cmd.Parameters.AddWithValue("@Amount", amount);
        cmd.ExecuteNonQuery();
      }
    }
  }



}
