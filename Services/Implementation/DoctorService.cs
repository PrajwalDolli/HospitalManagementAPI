using HospitalManagementAPI.DTOs;
using HospitalManagementAPI.Exceptions;
using HospitalManagementAPI.Models;
using HospitalManagementAPI.Repositories.Interfaces;
using HospitalManagementAPI.Services.Interfaces;

namespace HospitalManagementAPI.Services.Implementation
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;

        public DoctorService(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public async Task AddDoctorAsync(CreateDoctorDto dto)
        {
            if (dto.ConsultationFee < 0)
            {
                throw new DomainValidationException("Consultation fee cannot be negative.");
            }

            Doctor doctor = new Doctor
            {
                DoctorCode = dto.DoctorCode,
                FullName = dto.FullName,
                Specialization = dto.Specialization,
                Phone = dto.Phone,
                ConsultationFee = dto.ConsultationFee,
                IsAvailable = dto.IsAvailable
            };

            await _doctorRepository.AddDoctorAsync(doctor);
        }

        public async Task<List<Doctor>> SearchDoctorsAsync(
            string specialization)
        {
            return await _doctorRepository
                .SearchDoctorsAsync(specialization);
        }
    }
}
