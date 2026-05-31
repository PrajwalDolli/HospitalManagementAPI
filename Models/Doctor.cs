namespace HospitalManagementAPI.Models
{
    public class Doctor : BasePerson
    {
        public int DoctorId { get; set; }

        public string DoctorCode { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

        public decimal ConsultationFee { get; set; }

        public bool IsAvailable { get; set; }
    }
}
