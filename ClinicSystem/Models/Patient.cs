namespace ClinicSystem.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public String FullName { get; set; } = string.Empty;
        public string Phone { get; set; }= string.Empty;
        ICollection<Appointment> Appointments { get; set; }= new List<Appointment>();
    }
}
