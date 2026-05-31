using HospitalManagementAPI.Models.Reports;
using HospitalManagementAPI.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HospitalManagementAPI.Repositories.Implementation
{
    public class ReportRepository : IReportRepository
    {
        private readonly string _connectionString;

        public ReportRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection");
        }

        //sp_GetAppointmentReport
        public async Task<List<AppointmentReport>>
    GetAppointmentReportAsync()
        {
            List<AppointmentReport> reports = new();

            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand("sp_GetAppointmentReport", con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                reports.Add(new AppointmentReport
                {
                    PatientName =
                        reader["PatientName"].ToString()!,

                    DoctorName =
                        reader["DoctorName"].ToString()!,

                    Specialization =
                        reader["Specialization"].ToString()!,

                    AppointmentDate =
                        Convert.ToDateTime(
                            reader["AppointmentDate"]),

                    Status =
                        reader["Status"].ToString()!,

                    ConsultationFee =
                        Convert.ToDecimal(
                            reader["ConsultationFee"])
                });
            }

            return reports;
        }

        //GetDoctorAppointmentCountsAsync()

        public async Task<List<DoctorAppointmentCountReport>>
    GetDoctorAppointmentCountsAsync()
        {
            List<DoctorAppointmentCountReport> reports = new();

            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand(
                    "sp_GetDoctorAppointmentCounts",
                    con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                reports.Add(
                    new DoctorAppointmentCountReport
                    {
                        DoctorId =
                            Convert.ToInt32(
                                reader["DoctorId"]),

                        FullName =
                            reader["FullName"].ToString()!,

                        TotalAppointments =
                            Convert.ToInt32(
                                reader["TotalAppointments"])
                    });
            }

            return reports;
        }

        //GetRevenueBySpecializationAsync()

        public async Task<List<RevenueBySpecializationReport>>
    GetRevenueBySpecializationAsync()
        {
            List<RevenueBySpecializationReport>
                reports = new();

            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand(
                    "sp_GetRevenueBySpecialization",
                    con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                reports.Add(
                    new RevenueBySpecializationReport
                    {
                        Specialization =
                            reader["Specialization"]
                            .ToString()!,

                        TotalRevenue =
                            Convert.ToDecimal(
                                reader["TotalRevenue"])
                    });
            }

            return reports;
        }

        //GetDuplicateBookingsAsync()

        public async Task<List<DuplicateBookingReport>>
    GetDuplicateBookingsAsync()
        {
            List<DuplicateBookingReport> reports = new();

            using SqlConnection con =
                new SqlConnection(_connectionString);

            using SqlCommand cmd =
                new SqlCommand(
                    "sp_GetDuplicateDoctorBookings",
                    con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                reports.Add(
                    new DuplicateBookingReport
                    {
                        DoctorName =
                            reader["DoctorName"].ToString()!,

                        AppointmentDay =
                            Convert.ToDateTime(
                                reader["AppointmentDay"]),

                        TotalBookings =
                            Convert.ToInt32(
                                reader["TotalBookings"])
                    });
            }

            return reports;
        }
    }
}
