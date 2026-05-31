using HospitalManagementAPI.Models;
namespace HospitalManagementAPI.Repositories.Interfaces
{
    public interface IPatientRepository
    {
        Task AddPatientAsync(Patient patient);

        Task UpdatePatientAsync(Patient patient);

        Task DeactivatePatientAsync(int patientId);

        Task<List<Patient>> GetActivePatientsAsync();
    }
}
