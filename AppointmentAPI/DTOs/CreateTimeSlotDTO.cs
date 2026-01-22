using System.ComponentModel.DataAnnotations;

namespace AppointmentAPI.DTOs
{
    public class CreateTimeSlotDTO
    {

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

    }
}
