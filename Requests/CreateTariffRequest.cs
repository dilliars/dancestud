namespace TestApi3K.Requests
{
    public class CreateTariffRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int MaxClasses { get; set; } // 0 = безлимит
        public int ValidityDays { get; set; }
    }
}
