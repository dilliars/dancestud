using Microsoft.AspNetCore.Identity;

namespace TestApi3K.Model
{
    public class User
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string FullName { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? Phone { get; set; }
        public UserRole Role { get; set; } 

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }

    public enum UserRole
    {
        Student,
        Admin
    }
}
