namespace TestApi3K.Model
{
    public class ScheduleItem
    {
        public int Id { get; set; }
        public int DanceStyleId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DayOfWeek DayOfWeek { get; set; } // Для повторяющихся занятий
        public bool IsRecurring { get; set; } = true; // Повторяющееся или разовое
        public bool IsActive { get; set; } = true;

        // Навигационные свойства
        public DanceStyle DanceStyle { get; set; } = null!;
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
