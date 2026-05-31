namespace HospitalManagementAPI.Models
{
    public class Patient : BasePerson
    {
        public int PatientId { get; set; }

        public string PatientCode { get; set; } = string.Empty;

        public DateTime DOB { get; set; }

        public string Gender { get; set; } = string.Empty;

        public string? Email { get; set; }

        public bool IsActive { get; set; }

        // Domain Logic
        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - DOB.Year;

                if (DOB.Date > DateTime.Today.AddYears(-age))
                    age--;

                return age;
            }
        }
    }
}
