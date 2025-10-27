namespace TestApi3K.Requests
{
    public class UpdateTariffRequest
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int MaxClasses { get; set; }
        public int ValidityDays { get; set; }
        public bool IsActive { get; set; }
    }
}
