using Microsoft.AspNetCore.Mvc;
using TestApi3K.Interfaces;
using TestApi3K.Requests;

namespace DanceStudio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicController : ControllerBase
    {
        private readonly IPublicInfoService _publicInfoService;

        public PublicController(IPublicInfoService publicInfoService)
        {
            _publicInfoService = publicInfoService;
        }

        [HttpGet("studio-info")]
        public async Task<IActionResult> GetStudioInfo()
    => Ok(await _publicInfoService.GetStudioInfoAsync());

        [HttpGet("dance-styles")]
        public async Task<IActionResult> GetDanceStyles()
            => Ok(await _publicInfoService.GetDanceStylesAsync());

        [HttpGet("promotions")]
        public async Task<IActionResult> GetActivePromotions()
            => Ok(await _publicInfoService.GetActivePromotionsAsync());

        [HttpGet("reviews")]
        public async Task<IActionResult> GetReviews()
            => Ok(await _publicInfoService.GetReviewsAsync());

        [HttpPost("trial-booking")]
        public async Task<IActionResult> CreateTrialBooking([FromBody] CreateTrialBookingRequest request)
        {
            var success = await _publicInfoService.CreateTrialBookingAsync(request);
            return success ? Ok(new { message = "Запись создана" }) : BadRequest("Не удалось создать запись");
        }
    }
}

