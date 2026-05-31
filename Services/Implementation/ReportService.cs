using HospitalManagementAPI.Models.Reports;
using HospitalManagementAPI.Repositories.Interfaces;
using HospitalManagementAPI.Services.Interfaces;

namespace HospitalManagementAPI.Services.Implementation
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _reportRepository;

        public ReportService(
            IReportRepository reportRepository)
        {
            _reportRepository = reportRepository;
        }

        public async Task<List<AppointmentReport>>
            GetAppointmentReportAsync()
        {
            return await _reportRepository
                .GetAppointmentReportAsync();
        }

        public async Task<List<DoctorAppointmentCountReport>>
            GetDoctorAppointmentCountsAsync()
        {
            return await _reportRepository
                .GetDoctorAppointmentCountsAsync();
        }

        public async Task<List<RevenueBySpecializationReport>>
            GetRevenueBySpecializationAsync()
        {
            return await _reportRepository
                .GetRevenueBySpecializationAsync();
        }

        public async Task<List<DuplicateBookingReport>>
            GetDuplicateBookingsAsync()
        {
            return await _reportRepository
                .GetDuplicateBookingsAsync();
        }
    }
}
