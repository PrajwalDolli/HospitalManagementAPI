using HospitalManagementAPI.DTOs;
using HospitalManagementAPI.Models;

namespace HospitalManagementAPI.Services.Interfaces
{
    public interface IDoctorService
    {
        Task AddDoctorAsync(CreateDoctorDto dto);

        Task<List<Doctor>> SearchDoctorsAsync(string specialization);
    }
}
