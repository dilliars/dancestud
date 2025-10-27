using Microsoft.AspNetCore.Mvc;
using TestApi3K.Requests;

namespace TestApi3K.Interfaces
{
    public interface IAdminScheduleService
    {
        Task<IActionResult> GetAllDanceStylesAsync();
        Task<IActionResult> CreateDanceStyleAsync(CreateDanceStyleRequest request);
        Task<IActionResult> UpdateDanceStyleAsync(UpdateDanceStyleRequest request);
        Task<IActionResult> DeleteDanceStyleAsync(int styleId);

        Task<IActionResult> GetAllScheduleItemsAsync();
        Task<IActionResult> CreateScheduleItemAsync(CreateScheduleItemRequest request);
        Task<IActionResult> UpdateScheduleItemAsync(UpdateScheduleItemRequest request);
        Task<IActionResult> DeleteScheduleItemAsync(int scheduleItemId);

        Task<IActionResult> GetAttendancesAsync(DateTime? dateFrom = null, DateTime? dateTo = null);
        Task<IActionResult> ExportAttendanceReportAsync(DateTime? dateFrom = null, DateTime? dateTo = null);
    }
}
