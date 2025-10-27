using TestApi3K.DataBaseContext;
using TestApi3K.Model;
using Microsoft.EntityFrameworkCore;

namespace TestApi3K.Service
{
    public interface IPaymentService
    {
        Task<List<Tariff>> GetActiveTariffsAsync();
        Task<Payment> ProcessPaymentAsync(string userId, int tariffId, string paymentMethod);
        Task<List<Payment>> GetUserPaymentsAsync(string userId);
    }

    public class PaymentService : IPaymentService
    {
        private readonly ContextDb _context;

        public PaymentService(ContextDb context)
        {
            _context = context;
        }

        public async Task<List<Tariff>> GetActiveTariffsAsync()
            => await _context.Tariffs.Where(t => t.IsActive).ToListAsync();

        public async Task<Payment> ProcessPaymentAsync(string userId, int tariffId, string paymentMethod)
        {
            var tariff = await _context.Tariffs.FindAsync(tariffId);
            if (tariff == null || !tariff.IsActive)
                throw new ArgumentException("Invalid or inactive tariff.");

            var payment = new Payment
            {
                UserId = userId,
                TariffId = tariffId,
                Amount = tariff.Price,
                PaymentMethod = paymentMethod,
                PaymentDate = DateTime.UtcNow,
                IsSuccessful = true
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<List<Payment>> GetUserPaymentsAsync(string userId)
            => await _context.Payments
                .Where(p => p.UserId == userId)
                .Include(p => p.Tariff)
                .ToListAsync();
    }
}
