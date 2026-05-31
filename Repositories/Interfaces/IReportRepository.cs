using HospitalManagementAPI.Models.Reports;

namespace HospitalManagementAPI.Repositories.Interfaces
{
    public interface IReportRepository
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