namespace TestApi3K.Model
{
    public class Tariff
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int MaxClasses { get; set; } // 0 = безлимит
        public int ValidityDays { get; set; } // Срок действия в днях
        public bool IsActive { get; set; } = true;

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
