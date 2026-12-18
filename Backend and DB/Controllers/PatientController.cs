using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly string connectionString;

        public PatientController(IConfiguration configuration)
        {
            connectionString =
                configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        // ==========================================
        // 1. GET ALL PATIENTS
        // ADMIN DASHBOARD
        // GET: api/Patient/getdata
        // ==========================================

        [HttpGet("getdata")]
        public IActionResult GetData()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "DefaultConnection is missing."
                    });
                }

                List<object> patients = new List<object>();

                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query = @"
                    SELECT
                        PatientId,
                        FullName,
                        Phone,
                        Email,
                        Gender,
                        Age,
                        Address,
                        CreatedAt
                    FROM PatientTbl
                    ORDER BY PatientId DESC";

                using SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    patients.Add(new
                    {
                        PatientId = Convert.ToInt32(reader["PatientId"]),

                        FullName = reader["FullName"]?.ToString(),

                        Phone = reader["Phone"] == DBNull.Value
                            ? null : reader["Phone"].ToString(),

                        Email = reader["Email"] == DBNull.Value
                            ? null : reader["Email"].ToString(),

                        Gender = reader["Gender"] == DBNull.Value
                            ? null : reader["Gender"].ToString(),

                        Age = reader["Age"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(reader["Age"]),

                        Address = reader["Address"] == DBNull.Value
                            ? null : reader["Address"].ToString(),

                        CreatedAt = reader["CreatedAt"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(reader["CreatedAt"])
                    });
                }

                return Ok(patients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch patient records.",
                    error = ex.Message
                });
            }
        }

        // ==========================================
        // 2. GET PATIENT BY ID
        // GET: api/Patient/1
        // ==========================================

        [HttpGet("{id:int}")]
        public IActionResult GetPatientById(int id)
        {
            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query = @"
                    SELECT
                        PatientId,
                        FullName,
                        Phone,
                        Email,
                        Gender,
                        Age,
                        Address,
                        CreatedAt
                    FROM PatientTbl
                    WHERE PatientId = @PatientId";

                using SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@PatientId", SqlDbType.Int).Value = id;

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Patient not found."
                    });
                }

                var patient = new
                {
                    patientId = Convert.ToInt32(reader["PatientId"]),
                    fullName = reader["FullName"]?.ToString(),

                    phone = reader["Phone"] == DBNull.Value
                        ? null : reader["Phone"].ToString(),

                    email = reader["Email"] == DBNull.Value
                        ? null : reader["Email"].ToString(),

                    gender = reader["Gender"] == DBNull.Value
                        ? null : reader["Gender"].ToString(),

                    age = reader["Age"] == DBNull.Value
                        ? (int?)null
                        : Convert.ToInt32(reader["Age"]),

                    address = reader["Address"] == DBNull.Value
                        ? null : reader["Address"].ToString(),

                    createdAt = reader["CreatedAt"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(reader["CreatedAt"])
                };

                return Ok(patient);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch patient.",
                    error = ex.Message
                });
            }
        }

        // ==========================================
        // 3. GET DOCTOR'S OWN PATIENTS
        // GET: api/Patient/doctor-patients
        // ==========================================

        [Authorize(Roles = "Doctor")]
        [HttpGet("doctor-patients")]
        public IActionResult GetDoctorPatients()
        {
            try
            {
                string? doctorId =
                    User.FindFirst("DoctorId")?.Value;

                if (string.IsNullOrEmpty(doctorId))
                {
                    return Unauthorized(new
                    {
                        success = false,
                        message = "Doctor ID not found in token."
                    });
                }

                List<object> patients = new List<object>();

                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query = @"
                    SELECT DISTINCT
                        P.PatientId,
                        P.FullName,
                        P.Phone,
                        P.Email,
                        P.Gender,
                        P.Age,
                        P.Address,
                        P.CreatedAt
                    FROM PatientTbl P
                    INNER JOIN AppointmentTbl A
                        ON P.PatientId = A.PatientId
                    WHERE A.DoctorId = @DoctorId
                    ORDER BY P.PatientId DESC";

                using SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add(
                    "@DoctorId",
                    SqlDbType.VarChar,
                    50
                ).Value = doctorId;

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    patients.Add(new
                    {
                        patientId = Convert.ToInt32(reader["PatientId"]),

                        fullName = reader["FullName"]?.ToString(),

                        phone = reader["Phone"] == DBNull.Value
                            ? null : reader["Phone"].ToString(),

                        email = reader["Email"] == DBNull.Value
                            ? null : reader["Email"].ToString(),

                        gender = reader["Gender"] == DBNull.Value
                            ? null : reader["Gender"].ToString(),

                        age = reader["Age"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(reader["Age"]),

                        address = reader["Address"] == DBNull.Value
                            ? null : reader["Address"].ToString(),

                        createdAt = reader["CreatedAt"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(reader["CreatedAt"])
                    });
                }

                return Ok(new
                {
                    success = true,
                    doctorId = doctorId,
                    totalPatients = patients.Count,
                    patients = patients
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch doctor patients.",
                    error = ex.Message
                });
            }
        }
    }
}
