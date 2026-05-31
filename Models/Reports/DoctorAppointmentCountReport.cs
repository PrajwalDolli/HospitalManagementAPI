namespace HospitalManagementAPI.Models.Reports
{
    public class DoctorAppointmentCountReport
    {
        public int DoctorId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public int TotalAppointments { get; set; }
    }
}