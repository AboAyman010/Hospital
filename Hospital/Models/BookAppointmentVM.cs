namespace Hospital.Models
{
    public class BookAppointmentVM
    {
        public List<Doctor> Doctors { get; set; }
        public List<Patient> Patients { get; set; }

        public Appointment Appointment { get; set; } = new Appointment();
    }
}
