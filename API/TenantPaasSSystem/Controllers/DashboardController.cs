using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaasSSystem.Api.Controllers
{
    [ApiController]
    [Route("api/v1/dashboard")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService
     _dashboardService;

        public DashboardController(
            IDashboardService dashboardService)
        {
            _dashboardService =
                dashboardService;
        }

        [HttpGet("stats")]
        public async Task<IActionResult>
            GetStats()
        {
            return Ok(
                await _dashboardService
                    .GetStatsAsync());
        }

        [HttpGet("channel-breakdown")]
        public async Task<IActionResult>
            GetChannelBreakdown()
        {
            return Ok(
                await _dashboardService
                    .GetChannelBreakdownAsync());
        }

        [HttpGet("messages-over-time")]
        public async Task<IActionResult>
            GetMessagesOverTime()
        {
            return Ok(
                await _dashboardService
                    .GetMessagesOverTimeAsync());
        }
    }
}
