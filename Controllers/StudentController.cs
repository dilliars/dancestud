using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestApi3K.Interfaces;
using TestApi3K.Requests;

namespace DanceStudio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Student")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("schedule")]
        public async Task<IActionResult> GetSchedule() => await _studentService.GetScheduleAsync();

        [HttpPost("book")]
        public async Task<IActionResult> BookClass([FromBody] BookClassRequest request)
            => await _studentService.BookClassAsync(request);

        [HttpDelete("booking/{bookingId}")]
        public async Task<IActionResult> CancelBooking(int bookingId)
            => await _studentService.CancelBookingAsync(bookingId);

        [HttpGet("attendance-history")]
        public async Task<IActionResult> GetAttendanceHistory() => await _studentService.GetAttendanceHistoryAsync();

        [HttpGet("payment-history")]
        public async Task<IActionResult> GetPaymentHistory() => await _studentService.GetPaymentHistoryAsync();
    }
}