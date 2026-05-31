using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs
{
    public class CreateDoctorDto
    {
        [Required]
        public string DoctorCode { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Specialization { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public decimal ConsultationFee { get; set; }

        public bool IsAvailable { get; set; }
    }
}
