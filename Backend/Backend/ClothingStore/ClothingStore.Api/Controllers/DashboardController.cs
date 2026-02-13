// DashboardController.cs
using ClothingStore.DataAccess.DTOs;
using Microsoft.AspNetCore.Mvc;

[Route("api/dashboard")]
[ApiController]
public class DashboardController : ControllerBase
{
  private readonly DashboardService _service;

  public DashboardController()
  {
    _service = new DashboardService();
  }

  [HttpGet("summary")]
  public ActionResult<DashboardStatsDTO> GetSummary()
  {
    var stats = _service.GetSummary();
    return Ok(stats);
  }
  [HttpPost("revenue/increment")]
  public IActionResult IncrementRevenue([FromQuery] decimal amount)
  {
    try
    {
      _service.AddToRevenue(amount);
      return Ok(new
      {
        success = true,
        message = $"Revenue incremented by {amount}."
      });
    }
    catch (Exception ex)
    {
      return StatusCode(500, new
      {
        success = false,
        message = "Failed to increment revenue.",
        error = ex.Message
      });
    }
  }



}
