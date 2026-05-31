namespace HospitalManagementAPI.Models.Reports
{
    public class DuplicateBookingReport
    {
        public string DoctorName { get; set; } = string.Empty;

        public DateTime AppointmentDay { get; set; }

        public int TotalBookings { get; set; }
    }
}