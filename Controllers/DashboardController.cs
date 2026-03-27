using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobPortalMicroservices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ILogger<DashboardController> _logger;
        private readonly DashboardServices _services;
        public DashboardController(ILogger<DashboardController> logger, DashboardServices services)
        {
            _logger = logger;
            _services = services;
        }
        [HttpGet]
        public IActionResult Get()
        {
            _logger.LogInformation("Dashboard endpoint called at {Time}",DateTime.UtcNow);
            var dashboard = new
            {
                TotalJobs = 50,
                TotalApplications = 120,
                ActiveUsers = 25
            };
            _logger.LogInformation("Dashboard data returned successfully");

            return Ok(dashboard);
        }
    }
}
