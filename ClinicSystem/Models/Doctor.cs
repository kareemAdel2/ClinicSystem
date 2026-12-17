namespace ClinicSystem.Models
{
    public class Doctor
    {
        public int  Id { get; set; }
        public string  FulName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public decimal  CheckUpPrice { get; set; }
        ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();



    }
}
