using AppointmentAPI.DTOs;
using AppointmentAPI.Entities;
using AppointmentAPI.Repository;

namespace AppointmentAPI.Services
{
    public class TimeSlotService(TimeSlotRepository timeSlotRepository)
    {
        public async Task<bool> CreateTimeSlotAsync(CreateTimeSlotDTO createTimeSlot)
        {
            if(createTimeSlot == null)
            {
                throw new Exception("Time Slot fields can't be null");
            }
            if(createTimeSlot.StartTime < DateTime.Now && createTimeSlot.EndTime < DateTime.Now)
            {
                throw new Exception("Start,end time must be in the future");
            }
           int result =  await timeSlotRepository.CreateTimeSlot(new TimeSlot
            {
                StartTime = createTimeSlot.StartTime,
                EndTime = createTimeSlot.EndTime,
                IsAvailable = true,
            });
            if(result <= 0)
            {
                throw new Exception("Failed to create time slot");
            }
            return true;
        }

        public async Task<List<TimeSlot>> GetAvailableTimeSlotsAsync()
        {
            return await timeSlotRepository.GetAvailableAsync();
        }
        public async Task<bool> BookTimeSlotAsync(Guid id)
        {
            var slot = await timeSlotRepository.GetByIdAsync(id);
            if(slot == null || !slot.IsAvailable)
            {
                return false;
            }
            slot.IsAvailable = false;
            await timeSlotRepository.UpdateAsync(slot);
            return true;
        }


        public async Task<bool> CancelTimeSlotAsync(Guid id)
        {
            var slot = await timeSlotRepository.GetByIdAsync(id);
            if (slot == null)
            {
                return false;
            }
            slot.IsAvailable = true;
            await timeSlotRepository.UpdateAsync(slot);
            return true;
        }

       
    }
}
