using HospitalManagementAPI.Models;
using HospitalManagementAPI.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HospitalManagementAPI.Repositories.Implementation
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly string _connectionString;

        public DoctorRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection");
        }

        //calls sp_AddDoctor
        public async Task AddDoctorAsync(Doctor doctor)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("sp_AddDoctor", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@DoctorCode", doctor.DoctorCode);
            cmd.Parameters.AddWithValue("@FullName", doctor.FullName);
            cmd.Parameters.AddWithValue("@Specialization", doctor.Specialization);
            cmd.Parameters.AddWithValue("@Phone", doctor.Phone);
            cmd.Parameters.AddWithValue("@ConsultationFee", doctor.ConsultationFee);
            cmd.Parameters.AddWithValue("@IsAvailable", doctor.IsAvailable);

            await con.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }

        //sp_SearchDoctors

        public async Task<List<Doctor>> SearchDoctorsAsync(string specialization)
        {
            List<Doctor> doctors = new();

            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("sp_SearchDoctors", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@Specialization",
                specialization);

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                doctors.Add(new Doctor
                {
                    DoctorId = Convert.ToInt32(reader["DoctorId"]),
                    DoctorCode = reader["DoctorCode"].ToString()!,
                    FullName = reader["FullName"].ToString()!,
                    Specialization = reader["Specialization"].ToString()!,
                    Phone = reader["Phone"].ToString()!,
                    ConsultationFee =
                        Convert.ToDecimal(reader["ConsultationFee"]),
                    IsAvailable =
                        Convert.ToBoolean(reader["IsAvailable"])
                });
            }

            return doctors;
        }

    }
}
