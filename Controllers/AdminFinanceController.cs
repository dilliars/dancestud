using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestApi3K.Interfaces;
using TestApi3K.Requests;

namespace DanceStudio.Controllers
{
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminFinanceController : ControllerBase
    {
        private readonly IAdminFinanceService _adminFinanceService;

        public AdminFinanceController(IAdminFinanceService adminFinanceService)
        {
            _adminFinanceService = adminFinanceService;
        }

        [HttpGet("tariffs")]
        public async Task<IActionResult> GetAllTariffs() => await _adminFinanceService.GetAllTariffsAsync();

        [HttpPost("tariffs")]
        public async Task<IActionResult> CreateTariff([FromBody] CreateTariffRequest request)
            => await _adminFinanceService.CreateTariffAsync(request);

        [HttpPut("tariffs")]
        public async Task<IActionResult> UpdateTariff([FromBody] UpdateTariffRequest request)
            => await _adminFinanceService.UpdateTariffAsync(request);

        [HttpDelete("tariffs/{tariffId}")]
        public async Task<IActionResult> DeleteTariff(int tariffId)
            => await _adminFinanceService.DeleteTariffAsync(tariffId);

        [HttpGet("report")]
        public async Task<IActionResult> GenerateFinancialReport(
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null)
            => await _adminFinanceService.GenerateFinancialReportAsync(dateFrom, dateTo);
    }
}