namespace TestApi3K.Model
{
    public class Payment
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int TariffId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        public string? PaymentMethod { get; set; } // Например: "Карта", "Наличные"
        public bool IsSuccessful { get; set; } = true;

        // Навигационные свойства
        public User User { get; set; } = null!;
        public Tariff Tariff { get; set; } = null!;
    }
}
