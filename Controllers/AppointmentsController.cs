using HospitalManagementAPI.DTOs;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(
            IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        // POST: api/appointments
        [HttpPost]
        public async Task<IActionResult> BookAppointment(
            [FromBody] BookAppointmentDto dto)
        {
            await _appointmentService.BookAppointmentAsync(dto);

            return StatusCode(201, new
            {
                message = "Appointment booked successfully"
            });
        }

        // PUT: api/appointments/cancel/1
        [HttpPut("cancel/{id}")]
        public async Task<IActionResult> CancelAppointment(
            int id)
        {
            await _appointmentService
                .CancelAppointmentAsync(id);

            return Ok(new
            {
                message = "Appointment cancelled successfully"
            });
        }

        // GET: api/appointments/upcoming
        [HttpGet("upcoming")]
        public async Task<IActionResult> GetUpcomingAppointments()
        {
            var appointments =
                await _appointmentService
                    .GetUpcomingAppointmentsAsync();

            return Ok(appointments);
        }

        // GET: api/appointments/doctor/1
        [HttpGet("doctor/{doctorId}")]
        public async Task<IActionResult>
            GetAppointmentsByDoctor(int doctorId)
        {
            var appointments =
                await _appointmentService
                    .GetAppointmentsByDoctorAsync(doctorId);

            return Ok(appointments);
        }
    }
}