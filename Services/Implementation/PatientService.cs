using HospitalManagementAPI.DTOs;
using HospitalManagementAPI.Exceptions;
using HospitalManagementAPI.Models;
using HospitalManagementAPI.Repositories.Interfaces;
using HospitalManagementAPI.Services.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace HospitalManagementAPI.Services.Implementation
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        //AddPatientAsync(
        //    DOB cannot be future date
        public async Task AddPatientAsync(CreatePatientDto dto)
        {
            if (dto.DOB > DateTime.Today)
            {
                throw new DomainValidationException("Date of birth cannot be in the future.");
            }

            Patient patient = new Patient
            {
                PatientCode = dto.PatientCode,
                FullName = dto.FullName,
                DOB = dto.DOB,
                Gender = dto.Gender,
                Phone = dto.Phone,
                Email = dto.Email
            };

            await _patientRepository.AddPatientAsync(patient);
        }


        //UpdatePatientAsync()

        public async Task UpdatePatientAsync(int patientId,UpdatePatientDto dto)
        {
            if (dto.DOB > DateTime.Today)
            {
                throw new Exception("Date of birth cannot be in the future.");
            }

            Patient patient = new Patient
            {
                PatientId = patientId,
                FullName = dto.FullName,
                DOB = dto.DOB,
                Gender = dto.Gender,
                Phone = dto.Phone,
                Email = dto.Email
            };

            await _patientRepository.UpdatePatientAsync(patient);
        }

        //DeactivatePatientAsync()

        public async Task DeactivatePatientAsync(int patientId)
        {
            await _patientRepository
                .DeactivatePatientAsync(patientId);
        }

        //GetActivePatientsAsync()

        public async Task<List<Patient>> GetActivePatientsAsync()
        {
            return await _patientRepository
                .GetActivePatientsAsync();
        }
    }


}
