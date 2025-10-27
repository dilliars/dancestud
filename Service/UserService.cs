using TestApi3K.DataBaseContext;
using TestApi3K.Model;
using Microsoft.EntityFrameworkCore;

namespace TestApi3K.Service
{
    public interface IUserService
    {
        Task<User> GetUserByIdAsync(string userId);
        Task<List<User>> GetAllStudentsAsync();
    }

    public class UserService : IUserService
    {
        private readonly ContextDb _context;

        public UserService(ContextDb context)
        {
            _context = context;
        }

        public async Task<User> GetUserByIdAsync(string userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<List<User>> GetAllStudentsAsync()
        {
            // Предполагается, что роли настроены через Identity
            // Здесь можно фильтровать по роли "Student", если нужно
            return await _context.Users.ToListAsync();
        }
    }
}
