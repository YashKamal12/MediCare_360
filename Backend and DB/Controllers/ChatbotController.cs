
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Data;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer,Patient,Doctor")]
    public class ChatbotController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ChatbotController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // POST: api/Chatbot/ask
        [HttpPost("ask")]
        public async Task<IActionResult> Ask(
            [FromBody] ChatbotRequest request)
        {
            try
            {
                if (request == null ||
                    string.IsNullOrWhiteSpace(request.Question))
                {
                    return BadRequest(new
                    {
                        message = "Please enter your question."
                    });
                }

                if (request.Question.Length > 500)
                {
                    return BadRequest(new
                    {
                        message = "Question is too long."
                    });
                }

                bool isDoctor = User.IsInRole("Doctor");
                bool isCustomer =
                    User.IsInRole("Customer") ||
                    User.IsInRole("Patient");

                if (!isDoctor && !isCustomer)
                {
                    return Forbid();
                }

                string question = request.Question.Trim().ToLowerInvariant();

                string connectionString =
                    _configuration.GetConnectionString("DefaultConnection");

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    return StatusCode(500, new
                    {
                        message = "Database connection is not configured."
                    });
                }

                await using var connection =
                    new SqlConnection(connectionString);

                await connection.OpenAsync();

                string answer;

                if (isCustomer)
                {
                    int? patientId = GetClaimId(
                        "PatientId",
                        "patientId",
                        "patientid"
                    );

                    if (patientId == null)
                    {
                        return Unauthorized(new
                        {
                            message = "Patient ID is missing from your login token. Please check your login token claims."
                        });
                    }

                    answer = await HandlePatientQuestion(
                        connection,
                        patientId.Value,
                        question
                    );
                }
                else
                {
                    int? doctorId = GetClaimId(
                        "DoctorId",
                        "doctorId",
                        "doctorid"
                    );

                    if (doctorId == null)
                    {
                        return Unauthorized(new
                        {
                            message = "Doctor ID is missing from your login token. Please check your login token claims."
                        });
                    }

                    answer = await HandleDoctorQuestion(
                        connection,
                        doctorId.Value,
                        question
                    );
                }

                return Ok(new
                {
                    answer = answer
                });
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Chatbot SQL Error: " + ex.Message);

                return StatusCode(500, new
                {
                    message = "Unable to retrieve information from database."
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Chatbot Error: " + ex.Message);

                return StatusCode(500, new
                {
                    message = "Something went wrong in chatbot."
                });
            }
        }

        // ------------------------------------------------
        // GET ID FROM JWT TOKEN
        // ------------------------------------------------

        private int? GetClaimId(params string[] claimNames)
        {
            foreach (var claimName in claimNames)
            {
                var claim = User.Claims.FirstOrDefault(
                    c => string.Equals(
                        c.Type,
                        claimName,
                        StringComparison.OrdinalIgnoreCase
                    )
                );

                if (claim != null &&
                    int.TryParse(claim.Value, out int id))
                {
                    return id;
                }
            }

            return null;
        }

        // ------------------------------------------------
        // CUSTOMER CHATBOT
        // ------------------------------------------------

        private async Task<string> HandlePatientQuestion(
            SqlConnection connection,
            int patientId,
            string question)
        {
            if (ContainsAny(question,
                "appointment",
                "booking",
                "booked",
                "schedule",
                "status"))
            {
                return await GetPatientAppointments(
                    connection,
                    patientId
                );
            }

            if (ContainsAny(question,
                "medical",
                "record",
                "diagnosis",
                "prescription",
                "remark",
                "history",
                "report",
                "medicine"))
            {
                return await GetPatientMedicalRecords(
                    connection,
                    patientId
                );
            }

            if (ContainsAny(question,
                "profile",
                "my details",
                "my information",
                "my name"))
            {
                return await GetPatientProfile(
                    connection,
                    patientId
                );
            }

            return "I can help you with your appointments, medical records, prescriptions and profile. Please ask a question related to these details.";
        }

        // ------------------------------------------------
        // PATIENT APPOINTMENTS
        // ------------------------------------------------

        private async Task<string> GetPatientAppointments(
            SqlConnection connection,
            int patientId)
        {
            const string sql = @"
                SELECT TOP 20
                    AppointmentId,
                    DoctorId,
                    AppointmentDate,
                    AppointmentTime,
                    Status,
                    Reason
                FROM AppointmentTbl
                WHERE PatientId = @PatientId
                ORDER BY AppointmentDate DESC;
            ";

            await using var command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@PatientId",
                SqlDbType.Int
            ).Value = patientId;

            await using var reader =
                await command.ExecuteReaderAsync();

            StringBuilder result = new StringBuilder();

            result.AppendLine("Your appointment details:");

            int count = 0;

            while (await reader.ReadAsync())
            {
                count++;

                result.AppendLine(
                    $"\nAppointment ID: {reader["AppointmentId"]}"
                );

                result.AppendLine(
                    $"Doctor ID: {reader["DoctorId"]}"
                );

                result.AppendLine(
                    $"Date: {Convert.ToDateTime(reader["AppointmentDate"]):dd-MM-yyyy}"
                );

                result.AppendLine(
                    $"Time: {reader["AppointmentTime"]}"
                );

                result.AppendLine(
                    $"Status: {reader["Status"]}"
                );

                result.AppendLine(
                    $"Reason: {(reader["Reason"] == DBNull.Value ? "-" : reader["Reason"])}"
                );
            }

            if (count == 0)
                return "You do not have any appointments.";

            return result.ToString();
        }

        // ------------------------------------------------
        // PATIENT MEDICAL RECORDS
        // ------------------------------------------------

        private async Task<string> GetPatientMedicalRecords(
            SqlConnection connection,
            int patientId)
        {
            const string sql = @"
                SELECT TOP 20
                    RecordId,
                    AppointmentId,
                    DoctorId,
                    Diagnosis,
                    Prescription,
                    Notes,
                    RecordDate
                FROM MedicalRecordsTbl
                WHERE PatientId = @PatientId
                ORDER BY RecordDate DESC;
            ";

            await using var command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@PatientId",
                SqlDbType.Int
            ).Value = patientId;

            await using var reader =
                await command.ExecuteReaderAsync();

            StringBuilder result = new StringBuilder();

            result.AppendLine("Your medical records:");

            int count = 0;

            while (await reader.ReadAsync())
            {
                count++;

                result.AppendLine(
                    $"\nRecord ID: {reader["RecordId"]}"
                );

                result.AppendLine(
                    $"Appointment ID: {reader["AppointmentId"]}"
                );

                result.AppendLine(
                    $"Doctor ID: {reader["DoctorId"]}"
                );

                result.AppendLine(
                    $"Diagnosis: {reader["Diagnosis"]}"
                );

                result.AppendLine(
                    $"Prescription: {reader["Prescription"]}"
                );

                result.AppendLine(
                    $"Notes: {reader["Notes"]}"
                );

                result.AppendLine(
                    $"Record Date: {reader["RecordDate"]}"
                );
            }

            if (count == 0)
                return "No medical records are available in your account.";

            return result.ToString();
        }

        // ------------------------------------------------
        // PATIENT PROFILE
        // ------------------------------------------------

        private async Task<string> GetPatientProfile(
            SqlConnection connection,
            int patientId)
        {
            const string sql = @"
                SELECT
                    PatientId,
                    FullName,
                    Phone,
                    Email,
                    Gender,
                    Age
                FROM PatientTbl
                WHERE PatientId = @PatientId;
            ";

            await using var command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@PatientId",
                SqlDbType.Int
            ).Value = patientId;

            await using var reader =
                await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return "Your patient profile was not found.";

            return
                "Your Profile:\n" +
                $"Patient ID: {reader["PatientId"]}\n" +
                $"Name: {reader["FullName"]}\n" +
                $"Phone: {reader["Phone"]}\n" +
                $"Email: {reader["Email"]}\n" +
                $"Gender: {reader["Gender"]}\n" +
                $"Age: {reader["Age"]}";
        }

        // ------------------------------------------------
        // DOCTOR CHATBOT
        // ------------------------------------------------

        private async Task<string> HandleDoctorQuestion(
            SqlConnection connection,
            int doctorId,
            string question)
        {
            if (ContainsAny(question,
                "appointment",
                "today",
                "schedule",
                "booking",
                "pending",
                "confirmed",
                "completed"))
            {
                return await GetDoctorAppointments(
                    connection,
                    doctorId,
                    question
                );
            }

            if (ContainsAny(question,
                "patient",
                "medical",
                "record",
                "history",
                "diagnosis",
                "prescription",
                "report"))
            {
                int? patientId = GetPatientIdFromQuestion(question);

                if (patientId != null)
                {
                    return await GetDoctorPatientHistory(
                        connection,
                        doctorId,
                        patientId.Value
                    );
                }

                return await GetDoctorPatients(
                    connection,
                    doctorId
                );
            }

            return "I can help you with your appointments, patient list and patient medical history. Please ask a question related to these details.";
        }

        // ------------------------------------------------
        // DOCTOR APPOINTMENTS
        // ------------------------------------------------

        private async Task<string> GetDoctorAppointments(
            SqlConnection connection,
            int doctorId,
            string question)
        {
            string dateFilter = "";

            if (question.Contains("today"))
            {
                dateFilter = " AND CAST(AppointmentDate AS DATE) = CAST(GETDATE() AS DATE) ";
            }

            string statusFilter = "";

            if (question.Contains("pending"))
                statusFilter = " AND Status = 'Pending' ";

            else if (question.Contains("confirmed"))
                statusFilter = " AND Status = 'Confirmed' ";

            else if (question.Contains("completed"))
                statusFilter = " AND Status = 'Completed' ";

            string sql = @"
                SELECT TOP 50
                    AppointmentId,
                    PatientId,
                    AppointmentDate,
                    AppointmentTime,
                    Status,
                    Reason
                FROM AppointmentTbl
                WHERE DoctorId = @DoctorId
            " + dateFilter + statusFilter + @"
                ORDER BY AppointmentDate DESC;
            ";

            await using var command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@DoctorId",
                SqlDbType.Int
            ).Value = doctorId;

            await using var reader =
                await command.ExecuteReaderAsync();

            StringBuilder result = new StringBuilder();

            result.AppendLine("Your appointment details:");

            int count = 0;

            while (await reader.ReadAsync())
            {
                count++;

                result.AppendLine(
                    $"\nAppointment ID: {reader["AppointmentId"]}"
                );

                result.AppendLine(
                    $"Patient ID: {reader["PatientId"]}"
                );

                result.AppendLine(
                    $"Date: {Convert.ToDateTime(reader["AppointmentDate"]):dd-MM-yyyy}"
                );

                result.AppendLine(
                    $"Time: {reader["AppointmentTime"]}"
                );

                result.AppendLine(
                    $"Status: {reader["Status"]}"
                );

                result.AppendLine(
                    $"Reason: {(reader["Reason"] == DBNull.Value ? "-" : reader["Reason"])}"
                );
            }

            if (count == 0)
                return "No matching appointments found.";

            result.AppendLine($"\nTotal appointments found: {count}");

            return result.ToString();
        }

        // ------------------------------------------------
        // DOCTOR PATIENT LIST
        // ------------------------------------------------

        private async Task<string> GetDoctorPatients(
            SqlConnection connection,
            int doctorId)
        {
            const string sql = @"
                SELECT DISTINCT
                    p.PatientId,
                    p.FullName,
                    p.Phone,
                    p.Email
                FROM PatientTbl p
                INNER JOIN AppointmentTbl a
                    ON p.PatientId = a.PatientId
                WHERE a.DoctorId = @DoctorId
                ORDER BY p.PatientId DESC;
            ";

            await using var command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@DoctorId",
                SqlDbType.Int
            ).Value = doctorId;

            await using var reader =
                await command.ExecuteReaderAsync();

            StringBuilder result = new StringBuilder();

            result.AppendLine("Your associated patients:");

            int count = 0;

            while (await reader.ReadAsync())
            {
                count++;

                result.AppendLine(
                    $"\nPatient ID: {reader["PatientId"]}"
                );

                result.AppendLine(
                    $"Name: {reader["FullName"]}"
                );

                result.AppendLine(
                    $"Phone: {reader["Phone"]}"
                );
            }

            if (count == 0)
                return "No patients are associated with your appointments.";

            result.AppendLine($"\nTotal patients: {count}");

            return result.ToString();
        }

        // ------------------------------------------------
        // DOCTOR PATIENT MEDICAL HISTORY
        // ------------------------------------------------

        private async Task<string> GetDoctorPatientHistory(
            SqlConnection connection,
            int doctorId,
            int patientId)
        {
            const string sql = @"
                SELECT
                    m.RecordId,
                    m.AppointmentId,
                    m.Diagnosis,
                    m.Prescription,
                    m.Notes,
                    m.RecordDate
                FROM MedicalRecordsTbl m
                WHERE m.PatientId = @PatientId
                  AND m.DoctorId = @DoctorId
                  AND EXISTS
                  (
                      SELECT 1
                      FROM AppointmentTbl a
                      WHERE a.PatientId = m.PatientId
                        AND a.DoctorId = @DoctorId
                  )
                ORDER BY m.RecordDate DESC;
            ";

            await using var command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@PatientId",
                SqlDbType.Int
            ).Value = patientId;

            command.Parameters.Add(
                "@DoctorId",
                SqlDbType.Int
            ).Value = doctorId;

            await using var reader =
                await command.ExecuteReaderAsync();

            StringBuilder result = new StringBuilder();

            result.AppendLine(
                $"Medical history for Patient ID: {patientId}"
            );

            int count = 0;

            while (await reader.ReadAsync())
            {
                count++;

                result.AppendLine(
                    $"\nRecord ID: {reader["RecordId"]}"
                );

                result.AppendLine(
                    $"Appointment ID: {reader["AppointmentId"]}"
                );

                result.AppendLine(
                    $"Diagnosis: {reader["Diagnosis"]}"
                );

                result.AppendLine(
                    $"Prescription: {reader["Prescription"]}"
                );

                result.AppendLine(
                    $"Notes: {reader["Notes"]}"
                );

                result.AppendLine(
                    $"Date: {reader["RecordDate"]}"
                );
            }

            if (count == 0)
            {
                return "No medical records found for this patient in your authorized records.";
            }

            return result.ToString();
        }

        // ------------------------------------------------
        // HELPER METHODS
        // ------------------------------------------------

        private bool ContainsAny(
            string question,
            params string[] keywords)
        {
            return keywords.Any(keyword =>
                question.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase
                )
            );
        }

        private int? GetPatientIdFromQuestion(string question)
        {
            var match = Regex.Match(
                question,
                @"\b(?:patient\s*(?:id)?\s*#?\s*|patient\s*#\s*)(\d+)\b",
                RegexOptions.IgnoreCase
            );

            if (match.Success &&
                int.TryParse(match.Groups[1].Value, out int id))
            {
                return id;
            }

            return null;
        }
    }

    // ------------------------------------------------
    // CHATBOT REQUEST DTO
    // ------------------------------------------------

    public class ChatbotRequest
    {
        public string Question { get; set; } = string.Empty;
    }
}
