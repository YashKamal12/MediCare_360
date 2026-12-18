
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class CustomerMedicalRecordsController : ControllerBase
    {
        private readonly string connectionString =
            "Data Source=DESKTOP-JE09TUR;Initial Catalog=\"Clinic Project\";Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        [HttpGet("my")]
        public IActionResult GetMyMedicalRecords()
        {
            try
            {
                // PatientId JWT Token se fetch karna
                string patientClaim =
                    User.FindFirst("PatientId")?.Value ?? "";

                if (!int.TryParse(patientClaim, out int patientId))
                {
                    return Unauthorized(new
                    {
                        success = false,
                        message = "PatientId not found in JWT token."
                    });
                }

                using SqlConnection con =
                    new SqlConnection(connectionString);

                // Fetch ALL medical records of logged-in patient.
                // No appointment status restriction.
                string query = @"
                    SELECT
                        M.RecordId,
                        M.PatientId,
                        M.DoctorId,
                        M.AppointmentId,
                        M.Diagnosis,
                        M.Prescription,
                        M.Notes,
                        M.RecordDate,
                        A.Status AS AppointmentStatus
                    FROM MedicalRecordsTbl M

                    LEFT JOIN AppointmentTbl A
                        ON M.AppointmentId = A.AppointmentId

                    WHERE M.PatientId = @PatientId

                    ORDER BY M.RecordDate DESC;
                ";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.Add("@PatientId", SqlDbType.Int)
                    .Value = patientId;

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                List<Dictionary<string, object>> records =
                    new List<Dictionary<string, object>>();

                foreach (DataRow row in dt.Rows)
                {
                    Dictionary<string, object> record =
                        new Dictionary<string, object>();

                    foreach (DataColumn column in dt.Columns)
                    {
                        record[column.ColumnName] =
                            row[column] == DBNull.Value
                                ? null
                                : row[column];
                    }

                    records.Add(record);
                }

                return Ok(records);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Medical Records Error: " + ex.Message
                );

                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch medical records."
                });
            }
        }
    }
}
