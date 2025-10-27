using TestApi3K.DataBaseContext;
using TestApi3K.Model;
using Microsoft.EntityFrameworkCore;
using TestApi3K.Interfaces;
using TestApi3K.Requests;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TestApi3K.Service
{
    public class PublicInfoService : IPublicInfoService
    {
        private readonly ContextDb _context;

        public PublicInfoService(ContextDb context)
        {
            _context = context;
        }

        public async Task<StudioInfo> GetStudioInfoAsync()
        {
            var info = await _context.StudioInfo.FirstOrDefaultAsync();
            if (info == null)
                throw new InvalidOperationException("Studio info not configured.");
            return info;
        }

        public async Task<List<DanceStyle>> GetDanceStylesAsync()
        {
            return await _context.DanceStyles
                .Where(ds => ds.IsActive)
                .ToListAsync();
        }

        public async Task<List<Promotion>> GetActivePromotionsAsync()
        {
            var now = DateTime.UtcNow.Date;
            return await _context.Promotions
                .Where(p => p.IsActive && p.StartDate <= now && p.EndDate >= now)
                .ToListAsync(); // Возвращаем список, как требует интерфейс
        }

        public async Task<List<Review>> GetReviewsAsync()
        {
            return await _context.Reviews
                .Where(r => r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync(); // То же, что раньше было GetApprovedReviewsAsync
        }

        public async Task<bool> CreateTrialBookingAsync(CreateTrialBookingRequest request)
        {
            // Проверка существования расписания
            var scheduleItem = await _context.ScheduleItems
                .FirstOrDefaultAsync(s => s.Id == request.ScheduleItemId && s.IsActive);
            if (scheduleItem == null)
                return false;

            // Создание временного пользователя (для пробного занятия)
            var user = new User
            {
                FullName = request.FullName,
                //Email = request.Email,
                Phone = request.Phone,
                Role = UserRole.Student
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Создание записи
            var booking = new Booking
            {
                UserId = user.Id,
                ScheduleItemId = request.ScheduleItemId,
                BookingDate = DateTime.UtcNow,
                // Если у Booking есть флаг IsTrial — установите его
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}