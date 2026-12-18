
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ReportController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string ConnectionString =>
            _configuration.GetConnectionString("DefaultConnection")!;

        // GET: api/Report/dashboard
        [HttpGet("dashboard")]
        public IActionResult GetDashboard()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                {
                    string query = @"
                        SELECT
                            (SELECT COUNT(*)
                             FROM dbo.PatientTbl)
                                AS TotalPatients,

                            (SELECT COUNT(*)
                             FROM dbo.AppointmentTbl)
                                AS TotalAppointments,

                            (SELECT COUNT(*)
                             FROM dbo.doctorTbl)
                                AS TotalDoctors,

                            (SELECT COUNT(*)
                             FROM dbo.AppointmentTbl
                             WHERE Status = 'Confirmed')
                                AS ConfirmedAppointments,

                            (SELECT COUNT(*)
                             FROM dbo.AppointmentTbl
                             WHERE Status = 'Pending')
                                AS PendingAppointments,

                            (SELECT COUNT(*)
                             FROM dbo.AppointmentTbl
                             WHERE Status = 'Cancelled')
                                AS CancelledAppointments";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        con.Open();

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return Ok(new
                                {
                                    totalPatients =
                                        Convert.ToInt32(
                                            reader["TotalPatients"]),

                                    totalAppointments =
                                        Convert.ToInt32(
                                            reader["TotalAppointments"]),

                                    totalDoctors =
                                        Convert.ToInt32(
                                            reader["TotalDoctors"]),

                                    confirmedAppointments =
                                        Convert.ToInt32(
                                            reader["ConfirmedAppointments"]),

                                    pendingAppointments =
                                        Convert.ToInt32(
                                            reader["PendingAppointments"]),

                                    cancelledAppointments =
                                        Convert.ToInt32(
                                            reader["CancelledAppointments"])
                                });
                            }
                        }
                    }
                }

                return Ok(new
                {
                    totalPatients = 0,
                    totalAppointments = 0,
                    totalDoctors = 0,
                    confirmedAppointments = 0,
                    pendingAppointments = 0,
                    cancelledAppointments = 0
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Dashboard data error",
                    error = ex.Message
                });
            }
        }

        // GET: api/Report/getdata
        [HttpGet("getdata")]
        public IActionResult GetReports()
        {
            List<object> reports = new List<object>();

            try
            {
                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                {
                    string query = @"
                        SELECT
                            Status,
                            COUNT(*) AS Total
                        FROM dbo.AppointmentTbl
                        GROUP BY Status
                        ORDER BY Status";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        con.Open();

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reports.Add(new
                                {
                                    status = reader["Status"].ToString(),

                                    total = Convert.ToInt32(
                                        reader["Total"])
                                });
                            }
                        }
                    }
                }

                return Ok(reports);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Report fetching failed",
                    error = ex.Message
                });
            }
        }
    }
}
