namespace AppointmentAPI.DTOs
{
    public class TimeSlotDTO
    {
        public Guid Id { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
}
