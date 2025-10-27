using System.Collections.Generic;
using System.Threading.Tasks;
using TestApi3K.Model;
using TestApi3K.Requests;

namespace TestApi3K.Interfaces
{
    public interface IPublicInfoService
    {
        Task<StudioInfo> GetStudioInfoAsync();
        Task<List<DanceStyle>> GetDanceStylesAsync();
        Task<List<Promotion>> GetActivePromotionsAsync();
        Task<List<Review>> GetReviewsAsync();
        Task<bool> CreateTrialBookingAsync(CreateTrialBookingRequest request);
    }
}