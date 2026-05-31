using System.Data;
using Microsoft.Data.SqlClient;
using HospitalManagementAPI.Models;
using HospitalManagementAPI.Repositories.Interfaces;
namespace HospitalManagementAPI.Repositories.Implementation
{
    public class PatientRepository : IPatientRepository
    {
        private readonly string _connectionString;

        public PatientRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection");
        }

        //sp_AddPatient
        public async Task AddPatientAsync(Patient patient)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("sp_AddPatient", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PatientCode", patient.PatientCode);
            cmd.Parameters.AddWithValue("@FullName", patient.FullName);
            cmd.Parameters.AddWithValue("@DOB", patient.DOB);
            cmd.Parameters.AddWithValue("@Gender", patient.Gender);
            cmd.Parameters.AddWithValue("@Phone", patient.Phone);
            cmd.Parameters.AddWithValue("@Email",
                (object?)patient.Email ?? DBNull.Value);

            await con.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }

        //sp_UpdatePatient

        public async Task UpdatePatientAsync(Patient patient)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("sp_UpdatePatient", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PatientId", patient.PatientId);
            cmd.Parameters.AddWithValue("@FullName", patient.FullName);
            cmd.Parameters.AddWithValue("@DOB", patient.DOB);
            cmd.Parameters.AddWithValue("@Gender", patient.Gender);
            cmd.Parameters.AddWithValue("@Phone", patient.Phone);
            cmd.Parameters.AddWithValue("@Email",
                (object?)patient.Email ?? DBNull.Value);

            await con.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }

        //sp_DeactivatePatient
        public async Task DeactivatePatientAsync(int patientId)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("sp_DeactivatePatient", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PatientId", patientId);

            await con.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }


        //sp_GetActivePatients

        public async Task<List<Patient>> GetActivePatientsAsync()
        {
            List<Patient> patients = new();

            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("sp_GetActivePatients", con);

            cmd.CommandType = CommandType.StoredProcedure;

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                patients.Add(new Patient
                {
                    PatientId = Convert.ToInt32(reader["PatientId"]),
                    PatientCode = reader["PatientCode"].ToString()!,
                    FullName = reader["FullName"].ToString()!,
                    DOB = Convert.ToDateTime(reader["DOB"]),
                    Gender = reader["Gender"].ToString()!,
                    Phone = reader["Phone"].ToString()!,
                    Email = reader["Email"] == DBNull.Value
                        ? null
                        : reader["Email"].ToString(),
                    IsActive = true
                });
            }

            return patients;
        }
    }
}
