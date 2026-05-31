namespace HospitalManagementAPI.Models.Reports
{
    public class RevenueBySpecializationReport
    {
        public string Specialization { get; set; } = string.Empty;

        public decimal TotalRevenue { get; set; }
    }
}