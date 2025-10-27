using TestApi3K.DataBaseContext;
using TestApi3K.Model;
using Microsoft.EntityFrameworkCore;

namespace TestApi3K.Service
{
    public interface IBookingService
    {
        Task<Booking> BookClassAsync(string userId, int scheduleItemId);
        Task<bool> CancelBookingAsync(int bookingId, string userId);
        Task<List<Booking>> GetUserBookingsAsync(string userId);
    }

    public class BookingService : IBookingService
    {
        private readonly ContextDb _context;

        public BookingService(ContextDb context)
        {
            _context = context;
        }

        public async Task<Booking> BookClassAsync(string userId, int scheduleItemId)
        {
            var booking = new Booking
            {
                UserId = userId,
                ScheduleItemId = scheduleItemId,
                BookingDate = DateTime.UtcNow
            };
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<bool> CancelBookingAsync(int bookingId, string userId)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);
            if (booking == null) return false;
            booking.IsCancelled = true;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<Booking>> GetUserBookingsAsync(string userId)
            => await _context.Bookings
                .Where(b => b.UserId == userId && !b.IsCancelled)
                .Include(b => b.ScheduleItem)
                    .ThenInclude(s => s.DanceStyle)
                .ToListAsync();
    }
}
