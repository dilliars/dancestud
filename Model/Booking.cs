namespace TestApi3K.Model
{
    public class Booking
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int ScheduleItemId { get; set; }
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;
        public bool IsCancelled { get; set; } = false;

        // Навигационные свойства
        public User User { get; set; } = null!;
        public ScheduleItem ScheduleItem { get; set; } = null!;
    }

}
