using DataEntity.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ProjectBase.Services.IServices; 
using System.Threading.Tasks;
namespace ProjectBase.Controllers
{
    [Route("api/reports")]
    [ApiController]
    [Authorize(Roles = "Admin")] 
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("sales")] 
        public async Task<IActionResult> GetSalesReport([FromQuery] SalesFilterParameters filters)
        {
            var report = await _reportService.GetSalesReportAsync(filters);

            return Ok(report);
        }
    }
}