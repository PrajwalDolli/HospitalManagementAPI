using HospitalManagementAPI.Models;

namespace HospitalManagementAPI.Repositories.Interfaces
{
    public interface IDoctorRepository
    {
        Task AddDoctorAsync(Doctor doctor);

        Task<List<Doctor>> SearchDoctorsAsync(string specialization);
    }
}
