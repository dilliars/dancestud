using Microsoft.EntityFrameworkCore;
using TestApi3K.Model;

namespace TestApi3K.DataBaseContext
{
    public class ContextDb : DbContext
    {
        public ContextDb(DbContextOptions<ContextDb> options) : base(options)
        {
        }

        // Таблицы из папки Model
        public DbSet<User> Users { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<DanceStyle> DanceStyles { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ScheduleItem> ScheduleItems { get; set; }
        public DbSet<StudioInfo> StudioInfo { get; set; }
        public DbSet<Tariff> Tariffs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка таблицы StudioInfo как синглтона (обычно одна запись)
            modelBuilder.Entity<StudioInfo>().ToTable("StudioInfo");
            modelBuilder.Entity<StudioInfo>().HasKey(s => s.Id);

            // Связи между моделями
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.ScheduleItem)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.ScheduleItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.User)
                .WithMany(u => u.Attendances)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.ScheduleItem)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.ScheduleItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.User)
                .WithMany(u => u.Payments)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Tariff)
                .WithMany(t => t.Payments)
                .HasForeignKey(p => p.TariffId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ScheduleItem>()
                .HasOne(s => s.DanceStyle)
                .WithMany(d => d.ScheduleItems)
                .HasForeignKey(s => s.DanceStyleId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
