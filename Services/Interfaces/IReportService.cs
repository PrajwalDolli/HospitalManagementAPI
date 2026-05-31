using HospitalManagementAPI.Models.Reports;

namespace HospitalManagementAPI.Services.Interfaces
{
    public interface IReportService
    {
        Task<List<AppointmentReport>> GetAppointmentReportAsync();

        Task<List<DoctorAppointmentCountReport>>
            GetDoctorAppointmentCountsAsync();

        Task<List<RevenueBySpecializationReport>>
            GetRevenueBySpecializationAsync();

        Task<List<DuplicateBookingReport>>
            GetDuplicateBookingsAsync();
    }
}