using AppointmentAPI.Entities;

namespace AppointmentAPI.DTOs
{
    public class CalenderDayDTO
    {
        public DateTime Date { get; set; }
        public List<TimeSlotDTO> Slots { get; set; }
    }
}
