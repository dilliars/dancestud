using TestApi3K.DataBaseContext;
using TestApi3K.Model;
using Microsoft.EntityFrameworkCore;

namespace TestApi3K.Service
{
    public interface IScheduleService
    {
        Task<List<ScheduleItem>> GetScheduleForWeekAsync();
        Task<List<ScheduleItem>> GetScheduleByStyleAsync(int styleId);
        Task<ScheduleItem> CreateScheduleItemAsync(ScheduleItem item);
        Task<bool> UpdateScheduleItemAsync(ScheduleItem item);
        Task<bool> DeleteScheduleItemAsync(int id);
    }

    public class ScheduleService : IScheduleService
    {
        private readonly ContextDb _context;

        public ScheduleService(ContextDb context)
        {
            _context = context;
        }

        public async Task<List<ScheduleItem>> GetScheduleForWeekAsync()
        {
            var startOfWeek = DateTime.UtcNow.Date;
            var endOfWeek = startOfWeek.AddDays(7);
            return await _context.ScheduleItems
                .Where(s => s.IsActive)
                .ToListAsync();
        }

        public async Task<List<ScheduleItem>> GetScheduleByStyleAsync(int styleId)
            => await _context.ScheduleItems
                .Where(s => s.DanceStyleId == styleId && s.IsActive)
                .ToListAsync();

        public async Task<ScheduleItem> CreateScheduleItemAsync(ScheduleItem item)
        {
            _context.ScheduleItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> UpdateScheduleItemAsync(ScheduleItem item)
        {
            _context.ScheduleItems.Update(item);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteScheduleItemAsync(int id)
        {
            var item = await _context.ScheduleItems.FindAsync(id);
            if (item == null) return false;
            item.IsActive = false;
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
