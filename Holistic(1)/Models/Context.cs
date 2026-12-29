using Microsoft.EntityFrameworkCore;

namespace Holistic_1_.Models
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> opt):base(opt) { }

        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Guest_Staff> Guest_Staffs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Staff>()
            .HasOne(s => s.Department)
            .WithMany(d => d.Staffs)
            .HasForeignKey(s => s.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Guest>()
                .HasOne(g => g.Room)
                .WithOne(r => r.Guest)
                .HasForeignKey<Guest>(g => g.RoomId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Room>()
                .HasIndex(r => r.RoomNumber)
                .IsUnique();


            modelBuilder.Entity<Guest_Staff>()
                .HasOne(g => g.Staff)
                .WithMany(s => s.Guest_Staffs).
                HasForeignKey(l => l.StaffId);

            modelBuilder.Entity<Guest_Staff>()
              .HasOne(g => g.Guest)
              .WithMany(s => s.Guest_Staffs).
              HasForeignKey(l => l.GuestId);

            modelBuilder.Entity<Guest_Staff>().HasIndex(o => new {o.GuestId , o.StaffId }).IsUnique();
        }
    }
}
