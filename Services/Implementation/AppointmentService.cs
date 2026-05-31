using HospitalManagementAPI.DTOs;
using HospitalManagementAPI.Exceptions;
using HospitalManagementAPI.Models;
using HospitalManagementAPI.Models.Enums;
using HospitalManagementAPI.Repositories.Interfaces;
using HospitalManagementAPI.Services.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HospitalManagementAPI.Services.Implementation
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;

        public AppointmentService(
            IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        //        BookAppointmentAsync

        //Requirement:

        //Past appointment date should not be allowed

        public async Task BookAppointmentAsync(
    BookAppointmentDto dto)
        {
            if (dto.AppointmentDate <= DateTime.Now)
            {
                throw new DomainValidationException("Appointment date must be in the future.");
            }

            Appointment appointment = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                AppointmentDate = dto.AppointmentDate,
                Status = AppointmentStatus.Scheduled.ToString()
            };

            await _appointmentRepository
                .BookAppointmentAsync(appointment);
        }

        //CancelAppointmentAsync

        public async Task CancelAppointmentAsync(
    int appointmentId)
        {
            await _appointmentRepository
                .CancelAppointmentAsync(appointmentId);
        }

        //GetUpcomingAppointmentsAsync

        public async Task<List<Appointment>>
    GetUpcomingAppointmentsAsync()
        {
            return await _appointmentRepository
                .GetUpcomingAppointmentsAsync();
        }

        //GetAppointmentsByDoctorAsync
        public async Task<List<Appointment>>
    GetAppointmentsByDoctorAsync(int doctorId)
        {
            return await _appointmentRepository
                .GetAppointmentsByDoctorAsync(doctorId);
        }
    }
}
