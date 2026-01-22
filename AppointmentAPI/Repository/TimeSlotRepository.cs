using AppointmentAPI.Data;
using AppointmentAPI.DTOs;
using AppointmentAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppointmentAPI.Repository
{
    public class TimeSlotRepository
    {
        private readonly AppDbContext appDbContext;

        public TimeSlotRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        public async Task<int> CreateTimeSlot(TimeSlot timeSlot)
        {
            var returnslot = await appDbContext.TimeSlots.AddAsync(timeSlot);
            return await appDbContext.SaveChangesAsync();
        }
        public async Task<List<TimeSlot>> GetAvailableAsync()
        {
            return await appDbContext.TimeSlots
                .Where(t => t.IsAvailable && t.StartTime > DateTime.UtcNow).
                 OrderBy(t => t.StartTime)
                .ToListAsync();
        }
        public async Task<TimeSlot?> GetByIdAsync(Guid id)
        {
            return await appDbContext.TimeSlots.FirstOrDefaultAsync(t => t.Id == id && t.IsAvailable );
        }

        public async Task<int> UpdateAsync(TimeSlot slot)
        {
            appDbContext.TimeSlots.Update(slot);
           return await appDbContext.SaveChangesAsync();
        }
    }
}
