using Microsoft.AspNetCore.Mvc;
using TestApi3K.Requests;

namespace TestApi3K.Interfaces
{
    public interface IAdminUserService
    {
        Task<IActionResult> GetAllUsersAsync();
        Task<IActionResult> GetUserByIdAsync(string userId);
        Task<IActionResult> UpdateUserRoleAsync(UpdateUserRoleRequest request);
        Task<IActionResult> DeleteUserAsync(string userId);
    }
}
