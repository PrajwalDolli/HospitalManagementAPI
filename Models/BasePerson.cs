namespace HospitalManagementAPI.Models
{
    public abstract class BasePerson
    {
        public string FullName { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;
    }
}
