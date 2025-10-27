using Microsoft.AspNetCore.Mvc;
using TestApi3K.Requests;

namespace TestApi3K.Interfaces
{
    public interface IStudentService
    {
        Task<IActionResult> GetScheduleAsync();
        Task<IActionResult> BookClassAsync(BookClassRequest request);
        Task<IActionResult> CancelBookingAsync(int bookingId);
        Task<IActionResult> GetAttendanceHistoryAsync();
        Task<IActionResult> GetPaymentHistoryAsync();
    }
}
