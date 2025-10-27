namespace TestApi3K.Requests
{
    public class CreateTrialBookingRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int DanceStyleId { get; set; }
        public DateTime PreferredDateTime { get; set; }
        public int ScheduleItemId { get; set; }
    }
}
