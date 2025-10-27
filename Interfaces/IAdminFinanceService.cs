using Microsoft.AspNetCore.Mvc;
using TestApi3K.Requests;

namespace TestApi3K.Interfaces
{
    public interface IAdminFinanceService
    {
        Task<IActionResult> GetAllTariffsAsync();
        Task<IActionResult> CreateTariffAsync(CreateTariffRequest request);
        Task<IActionResult> UpdateTariffAsync(UpdateTariffRequest request);
        Task<IActionResult> DeleteTariffAsync(int tariffId);

        Task<IActionResult> GenerateFinancialReportAsync(DateTime? dateFrom = null, DateTime? dateTo = null);
    }
}
