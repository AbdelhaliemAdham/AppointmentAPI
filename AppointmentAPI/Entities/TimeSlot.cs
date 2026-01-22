using System.ComponentModel.DataAnnotations;

namespace AppointmentAPI.Entities
{
    public class TimeSlot
    {
        public Guid Id { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public bool IsAvailable { get; set; } = true;
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    }
}
