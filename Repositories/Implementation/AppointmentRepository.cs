using HospitalManagementAPI.Models;
using HospitalManagementAPI.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.InteropServices;

namespace HospitalManagementAPI.Repositories.Implementation
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly string _connectionString;

        public AppointmentRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection");
        }

        // calling sp_BookAppointment

        public async Task BookAppointmentAsync(Appointment appointment)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("sp_BookAppointment", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PatientId",
                appointment.PatientId);

            cmd.Parameters.AddWithValue("@DoctorId",
                appointment.DoctorId);

            cmd.Parameters.AddWithValue("@AppointmentDate",
                appointment.AppointmentDate);

            await con.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }

        //calling sp_CancelAppointment

        public async Task CancelAppointmentAsync(
    int appointmentId)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("sp_CancelAppointment", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@AppointmentId",
                appointmentId);

            await con.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }

        //calling sp_GetUpcomingAppointments

        public async Task<List<Appointment>>
    GetUpcomingAppointmentsAsync()
        {
            List<Appointment> appointments = new();

            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand(
                    "sp_GetUpcomingAppointments",
                    con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                appointments.Add(new Appointment
                {
                    AppointmentId =
                        Convert.ToInt32(
                            reader["AppointmentId"]),

                    PatientId =
                        Convert.ToInt32(
                            reader["PatientId"]),

                    DoctorId =
                        Convert.ToInt32(
                            reader["DoctorId"]),

                    AppointmentDate =
                        Convert.ToDateTime(
                            reader["AppointmentDate"]),

                    Status =
                        reader["Status"].ToString()!
                });
            }

            return appointments;
        }

        //Calling sp_GetAppointmentsByDoctor

        public async Task<List<Appointment>>
    GetAppointmentsByDoctorAsync(
        int doctorId)
        {
            List<Appointment> appointments = new();

            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand(
                    "sp_GetAppointmentsByDoctor",
                    con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@DoctorId",
                doctorId);

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                appointments.Add(new Appointment
                {
                    AppointmentId =
                        Convert.ToInt32(reader["AppointmentId"]),

                    PatientId =
                        Convert.ToInt32(reader["PatientId"]),

                    DoctorId =
                        Convert.ToInt32(reader["DoctorId"]),

                    AppointmentDate =
                        Convert.ToDateTime(reader["AppointmentDate"]),

                    Status =
                        reader["Status"].ToString()!
                });
            }

            return appointments;
        }

    
    }
}
