using HospitalManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(
            IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("appointments")]
        public async Task<IActionResult>
            GetAppointmentReport()
        {
            var result =
                await _reportService
                    .GetAppointmentReportAsync();

            return Ok(result);
        }

        [HttpGet("doctor-count")]
        public async Task<IActionResult>
            GetDoctorAppointmentCounts()
        {
            var result =
                await _reportService
                    .GetDoctorAppointmentCountsAsync();

            return Ok(result);
        }

        [HttpGet("revenue")]
        public async Task<IActionResult>
            GetRevenueBySpecialization()
        {
            var result =
                await _reportService
                    .GetRevenueBySpecializationAsync();

            return Ok(result);
        }

        [HttpGet("duplicate-bookings")]
        public async Task<IActionResult>
            GetDuplicateBookings()
        {
            var result =
                await _reportService
                    .GetDuplicateBookingsAsync();

            return Ok(result);
        }
    }
}