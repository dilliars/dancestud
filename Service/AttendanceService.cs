using TestApi3K.DataBaseContext;
using TestApi3K.Model;
using Microsoft.EntityFrameworkCore;

namespace TestApi3K.Service
{
    public interface IAttendanceService
    {
        Task MarkAttendanceAsync(string userId, int scheduleItemId);
        Task<List<Attendance>> GetAttendancesByUserAsync(string userId);
        Task<List<Attendance>> GetAttendancesByScheduleItemAsync(int scheduleItemId);
    }

    public class AttendanceService : IAttendanceService
    {
        private readonly ContextDb _context;

        public AttendanceService(ContextDb context)
        {
            _context = context;
        }

        public async Task MarkAttendanceAsync(string userId, int scheduleItemId)
        {
            // Проверка, что запись существует и не отменена
            var exists = await _context.Bookings
                .AnyAsync(b => b.UserId == userId && b.ScheduleItemId == scheduleItemId && !b.IsCancelled);
            if (!exists) throw new InvalidOperationException("No valid booking found.");

            // Проверка, что посещение ещё не отмечено
            var alreadyMarked = await _context.Attendances
                .AnyAsync(a => a.UserId == userId && a.ScheduleItemId == scheduleItemId);
            if (alreadyMarked) return;

            var attendance = new Attendance
            {
                UserId = userId,
                ScheduleItemId = scheduleItemId,
                AttendedAt = DateTime.UtcNow
            };
            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Attendance>> GetAttendancesByUserAsync(string userId)
            => await _context.Attendances
                .Where(a => a.UserId == userId)
                .Include(a => a.ScheduleItem)
                    .ThenInclude(s => s.DanceStyle)
                .ToListAsync();

        public async Task<List<Attendance>> GetAttendancesByScheduleItemAsync(int scheduleItemId)
            => await _context.Attendances
                .Where(a => a.ScheduleItemId == scheduleItemId)
                .Include(a => a.User)
                .ToListAsync();
    }
}
