using AppointmentAPI.Repository;
using AppointmentAPI.Services;

namespace AppointmentAPI.DependencyInjection.cs
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAppointmentServices(this IServiceCollection services)
        {
            services.AddScoped<UserRepository>();
            services.AddScoped<AuthService>();
            services.AddScoped<TimeSlotRepository>();
            services.AddScoped<TimeSlotService>();
            services.AddScoped<CalenderDayService>();
            services.AddScoped<EmailService>();
            services.AddScoped<DailyReminderBookingService>();
            return services;
        }
    }
}
