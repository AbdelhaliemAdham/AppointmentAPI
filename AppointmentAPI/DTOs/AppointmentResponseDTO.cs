namespace AppointmentAPI.DTOs
{
    public class AppointmentResponseDTO
    {
        public Guid Id { get; set; }
        public string Status { get; set; }
        public string Date { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
    }

}
