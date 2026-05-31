namespace HospitalManagementAPI.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime? CancellationTime { get; set; }

        // Requirement:
        // Schedule formatting handled in domain model

        public string FormattedSchedule =>
            AppointmentDate.ToString("dd-MMM-yyyy hh:mm tt");
    }
}