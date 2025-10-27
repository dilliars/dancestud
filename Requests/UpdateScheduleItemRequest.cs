namespace TestApi3K.Requests
{
    public class UpdateScheduleItemRequest
    {
        public int Id { get; set; }
        public int DanceStyleId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsRecurring { get; set; }
        public bool IsActive { get; set; }
    }
}
