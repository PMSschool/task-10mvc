namespace system_management_doctor.Models
{
    public class Specialty
    {
        public int SpecialtyID { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Doctor> doctors { get; set; } = null!;
    }
}
