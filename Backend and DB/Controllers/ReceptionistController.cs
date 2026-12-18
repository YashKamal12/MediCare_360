
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Receptionist")]
    public class ReceptionistController : ControllerBase
    {
        private readonly string _connectionString;
        private readonly IWebHostEnvironment _environment;

        public ReceptionistController(
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection") ?? "";

            _environment = environment;
        }

        private string Username =>
            User.FindFirstValue(ClaimTypes.Name) ?? "receptionist";

        private bool DatabaseConfigured =>
            !string.IsNullOrWhiteSpace(_connectionString);

        private IActionResult DatabaseError()
        {
            return StatusCode(500, new
            {
                success = false,
                message = "DefaultConnection is missing in appsettings.json."
            });
        }

        private static object DbValue(SqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value ? null! : reader[column];
        }

        private async Task LogActivity(
            SqlConnection connection,
            SqlTransaction? transaction,
            string activityType,
            string description,
            int? patientId = null,
            int? appointmentId = null)
        {
            const string sql = @"
                INSERT INTO dbo.ReceptionistActivityTbl
                (ReceptionistUsername, ActivityType, Description,
                 PatientId, AppointmentId)
                VALUES
                (@Username, @ActivityType, @Description,
                 @PatientId, @AppointmentId);";

            await using var cmd = new SqlCommand(sql, connection, transaction);
            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = Username;
            cmd.Parameters.Add("@ActivityType", SqlDbType.NVarChar, 100).Value = activityType;
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = description;
            cmd.Parameters.Add("@PatientId", SqlDbType.Int).Value =
                (object?)patientId ?? DBNull.Value;
            cmd.Parameters.Add("@AppointmentId", SqlDbType.Int).Value =
                (object?)appointmentId ?? DBNull.Value;

            await cmd.ExecuteNonQueryAsync();
        }

        // =====================================================
        // 1. RECEPTIONIST DASHBOARD
        // GET: api/Receptionist/dashboard
        // =====================================================

        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            if (!DatabaseConfigured) return DatabaseError();

            const string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.PatientTbl) AS TotalPatients,
                    (SELECT COUNT(*) FROM dbo.doctorTbl) AS TotalDoctors,
                    (SELECT COUNT(*) FROM dbo.AppointmentTbl
                     WHERE AppointmentDate = CAST(GETDATE() AS DATE))
                        AS TodayAppointments,
                    (SELECT COUNT(*) FROM dbo.PaymentTbl
                     WHERE PaymentStatus = 'Pending') AS PendingPayments,
                    (SELECT ISNULL(SUM(Amount), 0)
                     FROM dbo.PaymentTbl
                     WHERE PaymentStatus = 'Paid'
                       AND PaymentDate >= CAST(GETDATE() AS DATE)
                       AND PaymentDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE)))
                        AS TodayCollection,
                    (SELECT COUNT(*) FROM dbo.AppointmentTbl
                     WHERE Status = 'Completed') AS CompletedAppointments;";

            try
            {
                await using var con = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(sql, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                    return Ok(new { success = true });

                return Ok(new
                {
                    success = true,
                    totalPatients = Convert.ToInt32(reader["TotalPatients"]),
                    totalDoctors = Convert.ToInt32(reader["TotalDoctors"]),
                    todayAppointments = Convert.ToInt32(reader["TodayAppointments"]),
                    pendingPayments = Convert.ToInt32(reader["PendingPayments"]),
                    todayCollection = Convert.ToDecimal(reader["TodayCollection"]),
                    completedAppointments = Convert.ToInt32(reader["CompletedAppointments"])
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to load receptionist dashboard.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // 2. GET PATIENTS
        // GET: api/Receptionist/patients?search=
        // =====================================================

        [HttpGet("patients")]
        public async Task<IActionResult> GetPatients([FromQuery] string? search)
        {
            if (!DatabaseConfigured) return DatabaseError();

            const string sql = @"
                SELECT PatientId, FullName, Phone, Email, Gender,
                       Age, Address, CreatedAt
                FROM dbo.PatientTbl
                WHERE
                    (@Search IS NULL
                     OR FullName LIKE '%' + @Search + '%'
                     OR Phone LIKE '%' + @Search + '%'
                     OR CAST(PatientId AS VARCHAR(20)) = @Search)
                ORDER BY PatientId DESC;";

            try
            {
                var patients = new List<object>();

                await using var con = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value =
                    string.IsNullOrWhiteSpace(search) ? DBNull.Value : search.Trim();

                await con.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    patients.Add(new
                    {
                        patientId = Convert.ToInt32(reader["PatientId"]),
                        fullName = reader["FullName"].ToString(),
                        phone = DbValue(reader, "Phone"),
                        email = DbValue(reader, "Email"),
                        gender = DbValue(reader, "Gender"),
                        age = DbValue(reader, "Age"),
                        address = DbValue(reader, "Address"),
                        createdAt = DbValue(reader, "CreatedAt")
                    });
                }

                return Ok(new { success = true, patients });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch patients.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // 3. SEARCH PATIENT BY ID
        // GET: api/Receptionist/patients/5
        // =====================================================

        [HttpGet("patients/{id:int}")]
        public async Task<IActionResult> GetPatient(int id)
        {
            if (!DatabaseConfigured) return DatabaseError();

            const string sql = @"
                SELECT PatientId, FullName, Phone, Email, Gender,
                       Age, Address, CreatedAt
                FROM dbo.PatientTbl
                WHERE PatientId = @PatientId;";

            try
            {
                await using var con = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@PatientId", SqlDbType.Int).Value = id;

                await con.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                    return NotFound(new { success = false, message = "Patient not found." });

                return Ok(new
                {
                    success = true,
                    patient = new
                    {
                        patientId = Convert.ToInt32(reader["PatientId"]),
                        fullName = reader["FullName"].ToString(),
                        phone = DbValue(reader, "Phone"),
                        email = DbValue(reader, "Email"),
                        gender = DbValue(reader, "Gender"),
                        age = DbValue(reader, "Age"),
                        address = DbValue(reader, "Address"),
                        createdAt = DbValue(reader, "CreatedAt")
                    }
                });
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

        // =====================================================
        // 4. REGISTER PATIENT
        // POST: api/Receptionist/patients
        // =====================================================

        [HttpPost("patients")]
        public async Task<IActionResult> RegisterPatient(
            [FromBody] ReceptionistPatientRequest request)
        {
            if (!DatabaseConfigured) return DatabaseError();

            if (request == null || string.IsNullOrWhiteSpace(request.FullName))
                return BadRequest(new { message = "Patient name is required." });

            if (request.FullName.Trim().Length > 200)
                return BadRequest(new { message = "Patient name is too long." });

            if (request.Age < 0 || request.Age > 120)
                return BadRequest(new { message = "Please enter a valid age." });

            const string sql = @"
                INSERT INTO dbo.PatientTbl
                (FullName, Phone, Email, Gender, Age, Address)
                VALUES
                (@FullName, @Phone, @Email, @Gender, @Age, @Address);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            try
            {
                await using var con = new SqlConnection(_connectionString);
                await con.OpenAsync();
                await using var transaction = (SqlTransaction)await con.BeginTransactionAsync();

                await using var cmd = new SqlCommand(sql, con, transaction);
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 200).Value = request.FullName.Trim();
                cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 40).Value =
                    (object?)request.Phone ?? DBNull.Value;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 200).Value =
                    (object?)request.Email ?? DBNull.Value;
                cmd.Parameters.Add("@Gender", SqlDbType.NVarChar, 40).Value =
                    (object?)request.Gender ?? DBNull.Value;
                cmd.Parameters.Add("@Age", SqlDbType.Int).Value =
                    (object?)request.Age ?? DBNull.Value;
                cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 500).Value =
                    (object?)request.Address ?? DBNull.Value;

                int patientId = Convert.ToInt32(await cmd.ExecuteScalarAsync());

                await LogActivity(con, transaction, "Patient Registered",
                    $"Registered patient {request.FullName.Trim()}.", patientId);

                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    patientId,
                    message = "Patient registered successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to register patient.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // 5. GET DOCTORS WITH FEES
        // GET: api/Receptionist/doctors
        // =====================================================

        [HttpGet("doctors")]
        public async Task<IActionResult> GetDoctors()
        {
            if (!DatabaseConfigured) return DatabaseError();

            const string sql = @"
                SELECT doctorid, doctorname, doctordepartment,
                       ISNULL(ConsultationFee, 0) AS ConsultationFee
                FROM dbo.doctorTbl
                ORDER BY doctorname;";

            try
            {
                var doctors = new List<object>();

                await using var con = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(sql, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    doctors.Add(new
                    {
                        doctorId = reader["doctorid"].ToString(),
                        doctorName = DbValue(reader, "doctorname"),
                        department = DbValue(reader, "doctordepartment"),
                        consultationFee = Convert.ToDecimal(reader["ConsultationFee"])
                    });
                }

                return Ok(new { success = true, doctors });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch doctors.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // 6. DOCTOR AVAILABILITY
        // GET: api/Receptionist/availability?doctorId=...&date=yyyy-MM-dd
        // =====================================================

        [HttpGet("availability")]
        public async Task<IActionResult> Availability(
            [FromQuery] string doctorId,
            [FromQuery] DateTime date)
        {
            if (!DatabaseConfigured) return DatabaseError();

            if (string.IsNullOrWhiteSpace(doctorId) || date.Date < DateTime.Today)
                return BadRequest(new { message = "Select a valid doctor and date." });

            const string sql = @"
                SELECT
                    CASE WHEN EXISTS
                    (
                        SELECT 1
                        FROM dbo.DoctorLeaveTbl
                        WHERE DoctorId = @DoctorId
                          AND Status = 'Approved'
                          AND @Date BETWEEN FromDate AND ToDate
                    )
                    THEN 1 ELSE 0 END AS IsOnLeave;

                SELECT AppointmentTime
                FROM dbo.AppointmentTbl
                WHERE DoctorId = @DoctorId
                  AND AppointmentDate = @Date
                  AND Status <> 'Cancelled'
                ORDER BY AppointmentTime;";

            try
            {
                var bookedTimes = new List<string>();

                await using var con = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@DoctorId", SqlDbType.VarChar, 50).Value = doctorId;
                cmd.Parameters.Add("@Date", SqlDbType.Date).Value = date.Date;

                await con.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();

                await reader.ReadAsync();
                bool isOnLeave = Convert.ToInt32(reader["IsOnLeave"]) == 1;

                await reader.NextResultAsync();
                while (await reader.ReadAsync())
                    bookedTimes.Add(reader["AppointmentTime"].ToString() ?? "");

                return Ok(new
                {
                    success = true,
                    doctorId,
                    date = date.ToString("yyyy-MM-dd"),
                    isOnLeave,
                    bookedTimes,
                    available = !isOnLeave
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to check doctor availability.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // 7. GET APPOINTMENTS
        // GET: api/Receptionist/appointments?date=yyyy-MM-dd
        // =====================================================

        [HttpGet("appointments")]
        public async Task<IActionResult> GetAppointments([FromQuery] DateTime? date)
        {
            if (!DatabaseConfigured) return DatabaseError();

            const string sql = @"
                SELECT
                    A.AppointmentId, A.PatientId, P.FullName AS PatientName,
                    P.Phone, A.DoctorId, D.doctorname AS DoctorName,
                    D.doctordepartment AS Department,
                    A.AppointmentDate, A.AppointmentTime,
                    A.Status, A.Reason,
                    PY.PaymentId,
                    ISNULL(PY.Amount, 0) AS Amount,
                    ISNULL(PY.PaymentStatus, 'Not Created') AS PaymentStatus
                FROM dbo.AppointmentTbl A
                INNER JOIN dbo.PatientTbl P ON P.PatientId = A.PatientId
                LEFT JOIN dbo.doctorTbl D ON D.doctorid = A.DoctorId
                OUTER APPLY
                (
                    SELECT TOP 1 PaymentId, Amount, PaymentStatus
                    FROM dbo.PaymentTbl
                    WHERE AppointmentId = A.AppointmentId
                    ORDER BY PaymentId DESC
                ) PY
                WHERE (@Date IS NULL OR A.AppointmentDate = @Date)
                ORDER BY A.AppointmentDate DESC, A.AppointmentTime;";

            try
            {
                var appointments = new List<object>();

                await using var con = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@Date", SqlDbType.Date).Value =
                    (object?)date?.Date ?? DBNull.Value;

                await con.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    appointments.Add(new
                    {
                        appointmentId = Convert.ToInt32(reader["AppointmentId"]),
                        paymentId = reader["PaymentId"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(reader["PaymentId"]),
                        patientId = Convert.ToInt32(reader["PatientId"]),
                        patientName = reader["PatientName"].ToString(),
                        phone = DbValue(reader, "Phone"),
                        doctorId = reader["DoctorId"].ToString(),
                        doctorName = DbValue(reader, "DoctorName"),
                        department = DbValue(reader, "Department"),
                        appointmentDate = Convert.ToDateTime(reader["AppointmentDate"]).ToString("yyyy-MM-dd"),
                        appointmentTime = reader["AppointmentTime"].ToString(),
                        status = reader["Status"].ToString(),
                        reason = DbValue(reader, "Reason"),
                        amount = Convert.ToDecimal(reader["Amount"]),
                        paymentStatus = reader["PaymentStatus"].ToString()
                    });
                }

                return Ok(new { success = true, appointments });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch appointments.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // 8. RECEPTIONIST BOOK APPOINTMENT
        // POST: api/Receptionist/appointments
        // Creates appointment + pending payment in one transaction.
        // =====================================================

        [HttpPost("appointments")]
        public async Task<IActionResult> BookAppointment(
            [FromBody] ReceptionistAppointmentRequest request)
        {
            if (!DatabaseConfigured) return DatabaseError();

            if (request == null ||
                request.PatientId <= 0 ||
                string.IsNullOrWhiteSpace(request.DoctorId) ||
                string.IsNullOrWhiteSpace(request.Reason))
                return BadRequest(new { message = "Patient, doctor and reason are required." });

            if (request.AppointmentDate.Date < DateTime.Today)
                return BadRequest(new { message = "Appointment date cannot be in the past." });

            try
            {
                await using var con = new SqlConnection(_connectionString);
                await con.OpenAsync();
                await using var transaction = (SqlTransaction)await con.BeginTransactionAsync();

                // Confirm patient exists.
                await using (var patientCmd = new SqlCommand(
                    "SELECT COUNT(1) FROM dbo.PatientTbl WHERE PatientId=@PatientId",
                    con, transaction))
                {
                    patientCmd.Parameters.Add("@PatientId", SqlDbType.Int).Value = request.PatientId;
                    if (Convert.ToInt32(await patientCmd.ExecuteScalarAsync()) == 0)
                    {
                        await transaction.RollbackAsync();
                        return NotFound(new { message = "Patient not found." });
                    }
                }

                // Get doctor fee.
                decimal fee;
                await using (var doctorCmd = new SqlCommand(
                    @"SELECT ConsultationFee FROM dbo.doctorTbl WHERE doctorid=@DoctorId",
                    con, transaction))
                {
                    doctorCmd.Parameters.Add("@DoctorId", SqlDbType.VarChar, 50).Value = request.DoctorId;
                    object? result = await doctorCmd.ExecuteScalarAsync();

                    if (result == null || result == DBNull.Value)
                    {
                        await transaction.RollbackAsync();
                        return NotFound(new { message = "Doctor not found or consultation fee is not configured." });
                    }

                    fee = Convert.ToDecimal(result);
                }

                // Prevent booking during approved leave.
                await using (var leaveCmd = new SqlCommand(@"
                    SELECT COUNT(1)
                    FROM dbo.DoctorLeaveTbl
                    WHERE DoctorId=@DoctorId
                      AND Status='Approved'
                      AND @Date BETWEEN FromDate AND ToDate;",
                    con, transaction))
                {
                    leaveCmd.Parameters.Add("@DoctorId", SqlDbType.VarChar, 50).Value = request.DoctorId;
                    leaveCmd.Parameters.Add("@Date", SqlDbType.Date).Value = request.AppointmentDate.Date;

                    if (Convert.ToInt32(await leaveCmd.ExecuteScalarAsync()) > 0)
                    {
                        await transaction.RollbackAsync();
                        return Conflict(new { message = "Doctor is on approved leave on this date." });
                    }
                }

                // Prevent duplicate time slot.
                await using (var slotCmd = new SqlCommand(@"
                    SELECT COUNT(1)
                    FROM dbo.AppointmentTbl
                    WHERE DoctorId=@DoctorId
                      AND AppointmentDate=@Date
                      AND AppointmentTime=@Time
                      AND Status <> 'Cancelled';",
                    con, transaction))
                {
                    slotCmd.Parameters.Add("@DoctorId", SqlDbType.VarChar, 50).Value = request.DoctorId;
                    slotCmd.Parameters.Add("@Date", SqlDbType.Date).Value = request.AppointmentDate.Date;
                    slotCmd.Parameters.Add("@Time", SqlDbType.Time).Value = request.AppointmentTime;

                    if (Convert.ToInt32(await slotCmd.ExecuteScalarAsync()) > 0)
                    {
                        await transaction.RollbackAsync();
                        return Conflict(new { message = "This doctor time slot is already booked." });
                    }
                }

                int appointmentId;
                const string appointmentSql = @"
                    INSERT INTO dbo.AppointmentTbl
                    (PatientId, DoctorId, AppointmentDate, AppointmentTime, Status, Reason)
                    VALUES
                    (@PatientId, @DoctorId, @Date, @Time, 'Pending', @Reason);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                await using (var appointmentCmd = new SqlCommand(appointmentSql, con, transaction))
                {
                    appointmentCmd.Parameters.Add("@PatientId", SqlDbType.Int).Value = request.PatientId;
                    appointmentCmd.Parameters.Add("@DoctorId", SqlDbType.VarChar, 50).Value = request.DoctorId;
                    appointmentCmd.Parameters.Add("@Date", SqlDbType.Date).Value = request.AppointmentDate.Date;
                    appointmentCmd.Parameters.Add("@Time", SqlDbType.Time).Value = request.AppointmentTime;
                    appointmentCmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 500).Value = request.Reason.Trim();

                    appointmentId = Convert.ToInt32(await appointmentCmd.ExecuteScalarAsync());
                }

                const string paymentSql = @"
                    INSERT INTO dbo.PaymentTbl
                    (AppointmentId, PatientId, Amount, PaymentMethod, PaymentStatus)
                    VALUES
                    (@AppointmentId, @PatientId, @Amount, NULL, 'Pending');

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int paymentId;
                await using (var paymentCmd = new SqlCommand(paymentSql, con, transaction))
                {
                    paymentCmd.Parameters.Add("@AppointmentId", SqlDbType.Int).Value = appointmentId;
                    paymentCmd.Parameters.Add("@PatientId", SqlDbType.Int).Value = request.PatientId;
                    paymentCmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = fee;
                    paymentId = Convert.ToInt32(await paymentCmd.ExecuteScalarAsync());
                }

                await LogActivity(con, transaction, "Appointment Booked",
                    $"Appointment {appointmentId} booked. Payment is pending.",
                    request.PatientId, appointmentId);

                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    appointmentId,
                    paymentId,
                    patientId = request.PatientId,
                    doctorId = request.DoctorId,
                    amount = fee,
                    appointmentStatus = "Pending",
                    paymentStatus = "Pending",
                    message = "Appointment booked. Collect payment to confirm it."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to book appointment.",
                    error = ex.Message
                });
            }
        }


        // =====================================================
        // 9. GET ALL PAYMENTS
        // GET: api/Receptionist/payments
        // Shared list: every Receptionist reads the same PaymentTbl.
        // =====================================================

        [HttpGet("payments")]
        public async Task<IActionResult> GetAllPayments()
        {
            if (!DatabaseConfigured) return DatabaseError();

            const string sql = @"
                SELECT
                    PY.PaymentId,
                    PY.AppointmentId,
                    PY.PatientId,
                    P.FullName AS PatientName,
                    P.Phone,
                    PY.Amount,
                    PY.PaymentMethod,
                    PY.PaymentStatus,
                    PY.PaymentDate,
                    PY.ReceiptNumber,
                    A.AppointmentDate,
                    A.AppointmentTime,
                    D.doctorname AS DoctorName
                FROM dbo.PaymentTbl PY
                INNER JOIN dbo.PatientTbl P
                    ON P.PatientId = PY.PatientId
                LEFT JOIN dbo.AppointmentTbl A
                    ON A.AppointmentId = PY.AppointmentId
                LEFT JOIN dbo.doctorTbl D
                    ON D.doctorid = A.DoctorId
                ORDER BY PY.PaymentId DESC;";

            try
            {
                var payments = new List<object>();

                await using var con = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(sql, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    payments.Add(new
                    {
                        paymentId = Convert.ToInt32(reader["PaymentId"]),
                        appointmentId = Convert.ToInt32(reader["AppointmentId"]),
                        patientId = Convert.ToInt32(reader["PatientId"]),
                        patientName = reader["PatientName"].ToString(),
                        phone = DbValue(reader, "Phone"),
                        amount = Convert.ToDecimal(reader["Amount"]),
                        paymentMethod = DbValue(reader, "PaymentMethod"),
                        paymentStatus = reader["PaymentStatus"].ToString(),
                        paymentDate = DbValue(reader, "PaymentDate"),
                        receiptNumber = DbValue(reader, "ReceiptNumber"),
                        appointmentDate = DbValue(reader, "AppointmentDate"),
                        appointmentTime = DbValue(reader, "AppointmentTime"),
                        doctorName = DbValue(reader, "DoctorName")
                    });
                }

                return Ok(new { success = true, payments });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch payment records.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // 10. PENDING PAYMENTS
        // GET: api/Receptionist/payments/pending?search=
        // =====================================================

        [HttpGet("payments/pending")]
        public async Task<IActionResult> PendingPayments([FromQuery] string? search)
        {
            if (!DatabaseConfigured) return DatabaseError();

            const string sql = @"
                SELECT PY.PaymentId, PY.AppointmentId, PY.PatientId,
                       P.FullName, P.Phone, PY.Amount, PY.PaymentStatus,
                       A.AppointmentDate, A.AppointmentTime,
                       D.doctorname AS DoctorName
                FROM dbo.PaymentTbl PY
                INNER JOIN dbo.PatientTbl P ON P.PatientId = PY.PatientId
                INNER JOIN dbo.AppointmentTbl A ON A.AppointmentId = PY.AppointmentId
                LEFT JOIN dbo.doctorTbl D ON D.doctorid = A.DoctorId
                WHERE PY.PaymentStatus = 'Pending'
                  AND (@Search IS NULL
                       OR P.FullName LIKE '%' + @Search + '%'
                       OR P.Phone LIKE '%' + @Search + '%'
                       OR CAST(P.PatientId AS VARCHAR(20)) = @Search)
                ORDER BY A.AppointmentDate DESC, PY.PaymentId DESC;";

            try
            {
                var payments = new List<object>();

                await using var con = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value =
                    string.IsNullOrWhiteSpace(search) ? DBNull.Value : search.Trim();

                await con.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    payments.Add(new
                    {
                        paymentId = Convert.ToInt32(reader["PaymentId"]),
                        appointmentId = Convert.ToInt32(reader["AppointmentId"]),
                        patientId = Convert.ToInt32(reader["PatientId"]),
                        patientName = reader["FullName"].ToString(),
                        phone = DbValue(reader, "Phone"),
                        amount = Convert.ToDecimal(reader["Amount"]),
                        paymentStatus = reader["PaymentStatus"].ToString(),
                        appointmentDate = Convert.ToDateTime(reader["AppointmentDate"]).ToString("yyyy-MM-dd"),
                        appointmentTime = reader["AppointmentTime"].ToString(),
                        doctorName = DbValue(reader, "DoctorName")
                    });
                }

                return Ok(new { success = true, payments });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch pending payments.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // 11. COLLECT CASH PAYMENT
        // POST: api/Receptionist/payments/collect
        // This endpoint deliberately accepts Cash only.
        // =====================================================

        [HttpPost("payments/collect")]
        public async Task<IActionResult> CollectCashPayment(
            [FromBody] CollectPaymentRequest request)
        {
            if (!DatabaseConfigured) return DatabaseError();

            if (request == null || request.PaymentId <= 0)
                return BadRequest(new { message = "Valid payment ID is required." });

            try
            {
                await using var con = new SqlConnection(_connectionString);
                await con.OpenAsync();
                await using var transaction = (SqlTransaction)await con.BeginTransactionAsync();

                int appointmentId;
                int patientId;

                // Lock payment row to prevent double collection.
                await using (var checkCmd = new SqlCommand(@"
                    SELECT AppointmentId, PatientId, PaymentStatus
                    FROM dbo.PaymentTbl WITH (UPDLOCK, ROWLOCK)
                    WHERE PaymentId=@PaymentId;",
                    con, transaction))
                {
                    checkCmd.Parameters.Add("@PaymentId", SqlDbType.Int).Value = request.PaymentId;

                    await using var reader = await checkCmd.ExecuteReaderAsync();
                    if (!await reader.ReadAsync())
                    {
                        await reader.CloseAsync();
                        await transaction.RollbackAsync();
                        return NotFound(new { message = "Payment not found." });
                    }

                    appointmentId = Convert.ToInt32(reader["AppointmentId"]);
                    patientId = Convert.ToInt32(reader["PatientId"]);
                    string status = reader["PaymentStatus"].ToString() ?? "";

                    await reader.CloseAsync();

                    if (!status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                    {
                        await transaction.RollbackAsync();
                        return Conflict(new { message = "This payment is not pending." });
                    }
                }

                string receiptNumber =
                    "RCPT-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");

                await using (var updateCmd = new SqlCommand(@"
                    UPDATE dbo.PaymentTbl
                    SET PaymentMethod='Cash',
                        PaymentStatus='Paid',
                        PaymentDate=GETDATE(),
                        ReceiptNumber=@ReceiptNumber
                    WHERE PaymentId=@PaymentId
                      AND PaymentStatus='Pending';",
                    con, transaction))
                {
                    updateCmd.Parameters.Add("@ReceiptNumber", SqlDbType.NVarChar, 50).Value = receiptNumber;
                    updateCmd.Parameters.Add("@PaymentId", SqlDbType.Int).Value = request.PaymentId;

                    if (await updateCmd.ExecuteNonQueryAsync() != 1)
                    {
                        await transaction.RollbackAsync();
                        return Conflict(new { message = "Payment was already processed." });
                    }
                }

                await using (var appointmentCmd = new SqlCommand(@"
                    UPDATE dbo.AppointmentTbl
                    SET Status='Confirmed'
                    WHERE AppointmentId=@AppointmentId
                      AND Status <> 'Cancelled';",
                    con, transaction))
                {
                    appointmentCmd.Parameters.Add("@AppointmentId", SqlDbType.Int).Value = appointmentId;

                    if (await appointmentCmd.ExecuteNonQueryAsync() != 1)
                    {
                        await transaction.RollbackAsync();
                        return Conflict(new { message = "Appointment cannot be confirmed." });
                    }
                }

                await using (var receiptCmd = new SqlCommand(@"
                    INSERT INTO dbo.PaymentReceiptTbl
                    (PaymentId, ReceiptNumber, ReceivedBy, Remarks)
                    VALUES (@PaymentId, @ReceiptNumber, @ReceivedBy, @Remarks);",
                    con, transaction))
                {
                    receiptCmd.Parameters.Add("@PaymentId", SqlDbType.Int).Value = request.PaymentId;
                    receiptCmd.Parameters.Add("@ReceiptNumber", SqlDbType.NVarChar, 50).Value = receiptNumber;
                    receiptCmd.Parameters.Add("@ReceivedBy", SqlDbType.NVarChar, 50).Value = Username;
                    receiptCmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value =
                        (object?)request.Remarks ?? DBNull.Value;

                    await receiptCmd.ExecuteNonQueryAsync();
                }

                await LogActivity(con, transaction, "Cash Payment Collected",
                    $"Cash payment {request.PaymentId} collected. Receipt: {receiptNumber}.",
                    patientId, appointmentId);

                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    paymentId = request.PaymentId,
                    appointmentId,
                    patientId,
                    receiptNumber,
                    paymentStatus = "Paid",
                    appointmentStatus = "Confirmed",
                    message = "Cash payment collected and appointment confirmed."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to collect payment.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // 12. PATIENT MEDICAL HISTORY
        // GET: api/Receptionist/patients/{id}/history
        // =====================================================

        [HttpGet("patients/{id:int}/history")]
        public async Task<IActionResult> PatientHistory(int id)
        {
            if (!DatabaseConfigured) return DatabaseError();

            const string sql = @"
                SELECT
                    RecordId, PatientId, DoctorId, AppointmentId,
                    Diagnosis, Prescription, Notes, RecordDate
                FROM dbo.MedicalRecordsTbl
                WHERE PatientId=@PatientId
                ORDER BY RecordDate DESC;";

            try
            {
                var records = new List<object>();

                await using var con = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@PatientId", SqlDbType.Int).Value = id;

                await con.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    records.Add(new
                    {
                        recordId = Convert.ToInt32(reader["RecordId"]),
                        patientId = Convert.ToInt32(reader["PatientId"]),
                        doctorId = DbValue(reader, "DoctorId"),
                        appointmentId = DbValue(reader, "AppointmentId"),
                        diagnosis = DbValue(reader, "Diagnosis"),
                        prescription = DbValue(reader, "Prescription"),
                        notes = DbValue(reader, "Notes"),
                        recordDate = Convert.ToDateTime(reader["RecordDate"]).ToString("yyyy-MM-dd")
                    });
                }

                return Ok(new { success = true, records });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch medical history.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // 13. UPLOAD PATIENT DOCUMENT
        // POST: api/Receptionist/patients/{id}/documents
        // multipart/form-data: file, documentType
        // =====================================================

        [HttpPost("patients/{id:int}/documents")]
        [RequestSizeLimit(10 * 1024 * 1024)]
        public async Task<IActionResult> UploadPatientDocument(
            int id,
            IFormFile file,
            [FromForm] string? documentType)
        {
            if (!DatabaseConfigured) return DatabaseError();

            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Please select a file." });

            if (file.Length > 10 * 1024 * 1024)
                return BadRequest(new { message = "Maximum file size is 10 MB." });

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            string[] allowedExtensions =
            {
                ".jpg", ".jpeg", ".png", ".pdf", ".doc", ".docx"
            };

            if (!allowedExtensions.Contains(extension))
                return BadRequest(new { message = "File type is not allowed." });

            string[] allowedContentTypes =
            {
                "image/jpeg", "image/png", "application/pdf",
                "application/msword",
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
            };

            if (!allowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
                return BadRequest(new { message = "Invalid file content type." });

            string? storedFileName = null;
            string? physicalPath = null;

            try
            {
                // Confirm patient exists.
                await using (var con = new SqlConnection(_connectionString))
                {
                    await con.OpenAsync();
                    await using var check = new SqlCommand(
                        "SELECT COUNT(1) FROM dbo.PatientTbl WHERE PatientId=@Id", con);
                    check.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                    if (Convert.ToInt32(await check.ExecuteScalarAsync()) == 0)
                        return NotFound(new { message = "Patient not found." });
                }

                string folder = Path.Combine(
                    _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"),
                    "uploads", "patients", id.ToString());

                Directory.CreateDirectory(folder);

                storedFileName = $"{Guid.NewGuid():N}{extension}";
                physicalPath = Path.Combine(folder, storedFileName);

                await using (var stream = new FileStream(physicalPath, FileMode.CreateNew))
                    await file.CopyToAsync(stream);

                string relativePath = $"/uploads/patients/{id}/{storedFileName}";

                await using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                const string sql = @"
                    INSERT INTO dbo.PatientDocumentsTbl
                    (PatientId, FileName, StoredFileName, FilePath,
                     ContentType, FileSize, DocumentType, UploadedBy)
                    VALUES
                    (@PatientId, @FileName, @StoredFileName, @FilePath,
                     @ContentType, @FileSize, @DocumentType, @UploadedBy);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                await using var cmd = new SqlCommand(sql, connection);
                cmd.Parameters.Add("@PatientId", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@FileName", SqlDbType.NVarChar, 255).Value =
                    Path.GetFileName(file.FileName);
                cmd.Parameters.Add("@StoredFileName", SqlDbType.NVarChar, 255).Value = storedFileName;
                cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar, 500).Value = relativePath;
                cmd.Parameters.Add("@ContentType", SqlDbType.NVarChar, 100).Value = file.ContentType;
                cmd.Parameters.Add("@FileSize", SqlDbType.BigInt).Value = file.Length;
                cmd.Parameters.Add("@DocumentType", SqlDbType.NVarChar, 100).Value =
                    (object?)documentType ?? DBNull.Value;
                cmd.Parameters.Add("@UploadedBy", SqlDbType.NVarChar, 50).Value = Username;

                int documentId = Convert.ToInt32(await cmd.ExecuteScalarAsync());

                return Ok(new
                {
                    success = true,
                    documentId,
                    patientId = id,
                    fileName = Path.GetFileName(file.FileName),
                    filePath = relativePath,
                    message = "Patient document uploaded successfully."
                });
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrWhiteSpace(physicalPath) && System.IO.File.Exists(physicalPath))
                    System.IO.File.Delete(physicalPath);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to upload patient document.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // 14. GET PATIENT DOCUMENTS
        // GET: api/Receptionist/patients/{id}/documents
        // =====================================================

        [HttpGet("patients/{id:int}/documents")]
        public async Task<IActionResult> GetPatientDocuments(int id)
        {
            if (!DatabaseConfigured) return DatabaseError();

            const string sql = @"
                SELECT DocumentId, PatientId, FileName, FilePath,
                       ContentType, FileSize, DocumentType, UploadedBy, UploadedAt
                FROM dbo.PatientDocumentsTbl
                WHERE PatientId=@PatientId
                ORDER BY UploadedAt DESC;";

            try
            {
                var documents = new List<object>();

                await using var con = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@PatientId", SqlDbType.Int).Value = id;

                await con.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    documents.Add(new
                    {
                        documentId = Convert.ToInt32(reader["DocumentId"]),
                        patientId = Convert.ToInt32(reader["PatientId"]),
                        fileName = reader["FileName"].ToString(),
                        filePath = reader["FilePath"].ToString(),
                        contentType = DbValue(reader, "ContentType"),
                        fileSize = DbValue(reader, "FileSize"),
                        documentType = DbValue(reader, "DocumentType"),
                        uploadedBy = DbValue(reader, "UploadedBy"),
                        uploadedAt = DbValue(reader, "UploadedAt")
                    });
                }

                return Ok(new { success = true, documents });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch patient documents.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // 15. RECENT RECEPTIONIST ACTIVITY
        // GET: api/Receptionist/activities
        // =====================================================

        [HttpGet("activities")]
        public async Task<IActionResult> Activities()
        {
            if (!DatabaseConfigured) return DatabaseError();

            const string sql = @"
                SELECT TOP 100
                    ActivityId, ReceptionistUsername, ActivityType,
                    Description, PatientId, AppointmentId, ActivityDate
                FROM dbo.ReceptionistActivityTbl
                ORDER BY ActivityDate DESC;";

            try
            {
                var activities = new List<object>();

                await using var con = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand(sql, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    activities.Add(new
                    {
                        activityId = Convert.ToInt32(reader["ActivityId"]),
                        receptionistUsername = reader["ReceptionistUsername"].ToString(),
                        activityType = reader["ActivityType"].ToString(),
                        description = DbValue(reader, "Description"),
                        patientId = DbValue(reader, "PatientId"),
                        appointmentId = DbValue(reader, "AppointmentId"),
                        activityDate = DbValue(reader, "ActivityDate")
                    });
                }

                return Ok(new { success = true, activities });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch activities.",
                    error = ex.Message
                });
            }
        }
    }

    // =====================================================
    // REQUEST MODELS
    // =====================================================

    public class ReceptionistPatientRequest
    {
        public string FullName { get; set; } = "";
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }
        public int? Age { get; set; }
        public string? Address { get; set; }
    }

    public class ReceptionistAppointmentRequest
    {
        public int PatientId { get; set; }
        public string DoctorId { get; set; } = "";
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string Reason { get; set; } = "";
    }

    public class CollectPaymentRequest
    {
        public int PaymentId { get; set; }
        public string? Remarks { get; set; }
    }
}
