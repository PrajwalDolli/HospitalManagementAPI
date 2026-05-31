using HospitalManagementAPI.DTOs;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpPost]
        public async Task<IActionResult> AddDoctor(
            CreateDoctorDto dto)
        {
            await _doctorService.AddDoctorAsync(dto);

            return StatusCode(201, new
            {
                message = "Doctor created successfully"
            });
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchDoctors(
            [FromQuery] string specialization)
        {
            var doctors =
                await _doctorService.SearchDoctorsAsync(
                    specialization);

            return Ok(doctors);
        }
    }
}