namespace ClinicSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime AppointmentDate  { get; set; }
        public AppointmentStatus Status { get; set; }=AppointmentStatus.Pending;
        public string Notes { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }


    }
}
