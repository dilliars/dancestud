using Microsoft.AspNetCore.Mvc;
using TestApi3K.Requests;

namespace TestApi3K.Interfaces
{
    public interface IAdminPublicContentService
    {
        Task<IActionResult> UpdateStudioInfoAsync(UpdateStudioInfoRequest request);
        Task<IActionResult> GetAllReviewsAsync();
        Task<IActionResult> ApproveReviewAsync(int reviewId);
        Task<IActionResult> DeleteReviewAsync(int reviewId);
        Task<IActionResult> CreatePromotionAsync(CreatePromotionRequest request);
        Task<IActionResult> UpdatePromotionAsync(UpdatePromotionRequest request);
        Task<IActionResult> DeletePromotionAsync(int promotionId);
    }
}
