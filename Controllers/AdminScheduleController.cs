using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestApi3K.Interfaces;
using TestApi3K.Requests;

namespace DanceStudio.Controllers
{
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminScheduleController : ControllerBase
    {
        private readonly IAdminScheduleService _adminScheduleService;

        public AdminScheduleController(IAdminScheduleService adminScheduleService)
        {
            _adminScheduleService = adminScheduleService;
        }

        // Dance Styles
        [HttpGet("styles")]
        public async Task<IActionResult> GetAllDanceStyles() => await _adminScheduleService.GetAllDanceStylesAsync();

        [HttpPost("styles")]
        public async Task<IActionResult> CreateDanceStyle([FromBody] CreateDanceStyleRequest request)
            => await _adminScheduleService.CreateDanceStyleAsync(request);

        [HttpPut("styles")]
        public async Task<IActionResult> UpdateDanceStyle([FromBody] UpdateDanceStyleRequest request)
            => await _adminScheduleService.UpdateDanceStyleAsync(request);

        [HttpDelete("styles/{styleId}")]
        public async Task<IActionResult> DeleteDanceStyle(int styleId)
            => await _adminScheduleService.DeleteDanceStyleAsync(styleId);

        // Schedule Items
        [HttpGet("schedule")]
        public async Task<IActionResult> GetAllScheduleItems() => await _adminScheduleService.GetAllScheduleItemsAsync();

        [HttpPost("schedule")]
        public async Task<IActionResult> CreateScheduleItem([FromBody] CreateScheduleItemRequest request)
            => await _adminScheduleService.CreateScheduleItemAsync(request);

        [HttpPut("schedule")]
        public async Task<IActionResult> UpdateScheduleItem([FromBody] UpdateScheduleItemRequest request)
            => await _adminScheduleService.UpdateScheduleItemAsync(request);

        [HttpDelete("schedule/{scheduleItemId}")]
        public async Task<IActionResult> DeleteScheduleItem(int scheduleItemId)
            => await _adminScheduleService.DeleteScheduleItemAsync(scheduleItemId);

        // Attendance
        [HttpGet("attendance")]
        public async Task<IActionResult> GetAttendances(
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null)
            => await _adminScheduleService.GetAttendancesAsync(dateFrom, dateTo);

        [HttpGet("attendance/export")]
        public async Task<IActionResult> ExportAttendanceReport(
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null)
            => await _adminScheduleService.ExportAttendanceReportAsync(dateFrom, dateTo);
    }
}