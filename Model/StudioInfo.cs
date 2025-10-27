namespace TestApi3K.Model
{
    public class StudioInfo
    {
        public int Id { get; set; } // Обычно будет одна запись
        public string Mission { get; set; } = string.Empty;
        public string Values { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string WorkingHours { get; set; } = string.Empty;
    }
}
