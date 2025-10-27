using TestApi3K.DataBaseContext;
using TestApi3K.Model;
using Microsoft.EntityFrameworkCore;

namespace TestApi3K.Service
{
    public interface IDanceStyleService
    {
        Task<List<DanceStyle>> GetActiveStylesAsync();
        Task<DanceStyle?> GetStyleByIdAsync(int id);
        Task<DanceStyle> CreateStyleAsync(DanceStyle style);
        Task<bool> UpdateStyleAsync(DanceStyle style);
        Task<bool> DeleteStyleAsync(int id);
    }

    public class DanceStyleService : IDanceStyleService
    {
        private readonly ContextDb _context;

        public DanceStyleService(ContextDb context)
        {
            _context = context;
        }

        public async Task<List<DanceStyle>> GetActiveStylesAsync()
            => await _context.DanceStyles.Where(s => s.IsActive).ToListAsync();

        public async Task<DanceStyle?> GetStyleByIdAsync(int id)
            => await _context.DanceStyles.FindAsync(id);

        public async Task<DanceStyle> CreateStyleAsync(DanceStyle style)
        {
            _context.DanceStyles.Add(style);
            await _context.SaveChangesAsync();
            return style;
        }

        public async Task<bool> UpdateStyleAsync(DanceStyle style)
        {
            _context.DanceStyles.Update(style);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteStyleAsync(int id)
        {
            var style = await _context.DanceStyles.FindAsync(id);
            if (style == null) return false;
            style.IsActive = false; // мягкое удаление
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
