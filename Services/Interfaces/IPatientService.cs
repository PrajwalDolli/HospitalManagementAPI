using HospitalManagementAPI.DTOs;
using HospitalManagementAPI.Models;
namespace HospitalManagementAPI.Services.Interfaces
{
    public interface IPatientService
    {
        Task AddPatientAsync(CreatePatientDto dto);

        Task UpdatePatientAsync(int patientId, UpdatePatientDto dto);

        Task DeactivatePatientAsync(int patientId);

        Task<List<Patient>> GetActivePatientsAsync();
    }
}
