namespace TestApi3K.Model
{
    public class Attendance
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int ScheduleItemId { get; set; }
        public DateTime AttendedAt { get; set; } = DateTime.UtcNow;

        // Навигационные свойства
        public User User { get; set; } = null!;
        public ScheduleItem ScheduleItem { get; set; } = null!;
    }
}
