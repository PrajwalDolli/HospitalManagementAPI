using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs
{
    public class UpdatePatientDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public DateTime DOB { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }
    }
}