namespace TestApi3K.Requests
{
    public class CreateScheduleItemRequest
    {
        public int DanceStyleId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; } // например, 18:00
        public TimeSpan EndTime { get; set; }   // например, 19:30
        public bool IsRecurring { get; set; } = true;
    }
}
