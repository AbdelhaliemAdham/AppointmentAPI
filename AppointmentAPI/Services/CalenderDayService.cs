using AppointmentAPI.Data;
using AppointmentAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AppointmentAPI.Services
{
    public class CalenderDayService
    {
        private readonly AppDbContext appDbContext;

        public CalenderDayService(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }


        public async Task<List<CalenderDayDTO>> GetAvailableCalenderDayAsync()
        {
            var slots = await appDbContext.TimeSlots.Where(t => t.IsAvailable && t.StartTime > DateTime.UtcNow)
                .OrderBy(t => t.StartTime).ToListAsync();

            return slots.GroupBy(t => t.StartTime.Date).Select(t => new CalenderDayDTO()
            {
                Date = t.Key,
                Slots = t.Select(tm => new TimeSlotDTO
                {
                    Id = tm.Id,
                    StartTime = tm.StartTime,
                    EndTime = tm.EndTime,

                }).ToList()
            }).ToList();
        }

    }
}
