using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartMall.API.DTOs.Dashboard;
using SmartMall.API.Services;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AdminDashboardController : ControllerBase
    {
        private readonly DashboardService _dashboardService;

        public AdminDashboardController(
            DashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("manager")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<ManagerDashboardDTO>>
            GetManagerDashboard()
        {
            var dashboard =
                await _dashboardService.GetManagerDashboardAsync();

            return Ok(dashboard);
        }
    }
}