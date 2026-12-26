using HostelAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HostelAPI.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Room> Rooms { get; set; } = null!;

        public DbSet<Student> Students { get; set; } = null!;

        public DbSet<User> Users { get; set; } = null!;

        public DbSet<Allocation> Allocations { get; set; } = null!;

        public DbSet<Payment> Payments { get; set; } = null!;

        public DbSet<Complaint> Complaints { get; set; } = null!;

        public DbSet<Notice> Notices { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Room>().HasIndex(r => r.RoomNo).IsUnique();
            modelBuilder.Entity<Student>().HasIndex(s => s.Email).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

            modelBuilder.Entity<Payment>().HasIndex(p => new { p.StudentId, p.Month }).IsUnique();
        }
    }
}
