
using AppointmentAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppointmentAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) {
        
            
        
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(new User
            {
                 Id = Guid.NewGuid(),
                 Email = "admin@test.com",
                 Name = "Admin User",
                 Password = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                 Role = "Admin"
            });
        }

        public DbSet<User> Users { get; set; }
        public DbSet<TimeSlot> TimeSlots { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
    }
}
    

 
        
    
