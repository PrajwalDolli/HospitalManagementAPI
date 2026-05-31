using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs
{
    public class BookAppointmentDto
    {
        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }
    }
}