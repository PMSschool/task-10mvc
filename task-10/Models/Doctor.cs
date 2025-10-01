namespace system_management_doctor.Models
{
    public class Doctor
    {
        public int DoctorID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string mainImg { get; set; } = string.Empty;
        public int SpecialtyID { get; set; }
        public Specialty specialty { get; set; } = null!;
        public List<Appointment> appointments { get; set; } = null!;
    }
}
