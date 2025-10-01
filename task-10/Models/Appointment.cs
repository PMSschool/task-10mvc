namespace system_management_doctor.Models
{
    public class Appointment
    {
        public int AppointmentID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
        public string? message { get; set; }

        public int DoctorID { get; set; }
        public Doctor doctor { get; set; } = null!;

        public DateTime DateTime { get; set; }
    }
}
