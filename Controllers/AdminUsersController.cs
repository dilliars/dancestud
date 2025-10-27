using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestApi3K.Interfaces;
using TestApi3K.Requests;

namespace DanceStudio.Controllers
{
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : ControllerBase
    {
        private readonly IAdminUserService _adminUserService;

        public AdminUsersController(IAdminUserService adminUserService)
        {
            _adminUserService = adminUserService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers() => await _adminUserService.GetAllUsersAsync();

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserById(string userId) => await _adminUserService.GetUserByIdAsync(userId);

        [HttpPut("role")]
        public async Task<IActionResult> UpdateUserRole([FromBody] UpdateUserRoleRequest request)
            => await _adminUserService.UpdateUserRoleAsync(request);

        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteUser(string userId) => await _adminUserService.DeleteUserAsync(userId);
    }
}
