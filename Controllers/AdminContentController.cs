using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestApi3K.Interfaces;
using TestApi3K.Requests;

namespace DanceStudio.Controllers
{
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminContentController : ControllerBase
    {
        private readonly IAdminPublicContentService _adminContentService;

        public AdminContentController(IAdminPublicContentService adminContentService)
        {
            _adminContentService = adminContentService;
        }

        [HttpPut("studio-info")]
        public async Task<IActionResult> UpdateStudioInfo([FromBody] UpdateStudioInfoRequest request)
            => await _adminContentService.UpdateStudioInfoAsync(request);

        [HttpGet("reviews")]
        public async Task<IActionResult> GetAllReviews() => await _adminContentService.GetAllReviewsAsync();

        [HttpPut("reviews/{reviewId}/approve")]
        public async Task<IActionResult> ApproveReview(int reviewId)
            => await _adminContentService.ApproveReviewAsync(reviewId);

        [HttpDelete("reviews/{reviewId}")]
        public async Task<IActionResult> DeleteReview(int reviewId)
            => await _adminContentService.DeleteReviewAsync(reviewId);

        [HttpPost("promotions")]
        public async Task<IActionResult> CreatePromotion([FromBody] CreatePromotionRequest request)
            => await _adminContentService.CreatePromotionAsync(request);

        [HttpPut("promotions")]
        public async Task<IActionResult> UpdatePromotion([FromBody] UpdatePromotionRequest request)
            => await _adminContentService.UpdatePromotionAsync(request);

        [HttpDelete("promotions/{promotionId}")]
        public async Task<IActionResult> DeletePromotion(int promotionId)
            => await _adminContentService.DeletePromotionAsync(promotionId);
    }
}