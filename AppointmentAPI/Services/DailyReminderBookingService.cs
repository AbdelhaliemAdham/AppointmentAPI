
using AppointmentAPI.Data;
using AppointmentAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppointmentAPI.Services
{
    public class DailyReminderBookingService
    {
        private readonly IServiceProvider serviceProvider;

        public DailyReminderBookingService(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }
        public async Task SendReminderEmail()
        {
            {
                using var scope = serviceProvider.CreateScope();
                var appDbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();
                var now = DateTime.UtcNow;
                var reminderAppointments = await appDbContext.Appointments.Include(a => a.TimeSlot)
                    .Include(a => a.User)
                    .Where(a => a.Status == AppointmentStatus.Approved && a.TimeSlot.StartTime == now.AddMinutes(15)
                    ).ToListAsync();
                foreach (var appointment in reminderAppointments)
                {
                    await SendReminderEmail(appointment);
                }
                await Task.CompletedTask;
            }

        }
        private async Task SendReminderEmail(Appointment appointment)
        {
            using var scope = serviceProvider.CreateScope();
            var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();
            var subject = "Appointment Reminder";
            var body = $"Dear {appointment.User.Name},\n\nThis is a reminder for your upcoming appointment scheduled at {appointment.TimeSlot.StartTime}.\n\nBest regards,\nAppointment Team";
            await emailService.SendEmailAsync(appointment.User.Email!, subject, body);
        }
    }
}
