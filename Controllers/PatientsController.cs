using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HospitalManagementAPI.DTOs;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // POST: api/patients
        [HttpPost]
        public async Task<IActionResult> AddPatient(CreatePatientDto dto)
        {
            await _patientService.AddPatientAsync(dto);

            return StatusCode(201, new
            {
                message = "Patient created successfully"
            });
        }

        // PUT: api/patients/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(
            int id,
            UpdatePatientDto dto)
        {
            await _patientService.UpdatePatientAsync(id, dto);

            return Ok(new
            {
                message = "Patient updated successfully"
            });
        }

        // DELETE: api/patients/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeactivatePatient(int id)
        {
            await _patientService.DeactivatePatientAsync(id);

            return NoContent();
        }

        // GET: api/patients
        [HttpGet]
        public async Task<IActionResult> GetActivePatients()
        {
            var patients =
                await _patientService.GetActivePatientsAsync();

            return Ok(patients);
        }
    }
}
