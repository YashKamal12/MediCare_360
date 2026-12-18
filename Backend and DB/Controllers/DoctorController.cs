
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;
using System.Text.Json.Serialization;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly string connectionString =
            "Data Source=DESKTOP-JE09TUR;Initial Catalog=\"Clinic Project\";Integrated Security=True;TrustServerCertificate=True";

        // =========================================
        // GET LOGGED-IN DOCTOR ID FROM JWT
        // =========================================

        private string? GetLoggedInDoctorId()
        {
            return User.FindFirst("DoctorId")?.Value
                ?? User.FindFirst("doctorId")?.Value;
        }

        // =========================================
        // 1. GET ALL DOCTORS
        // GET: api/Doctor/getdata
        // EXISTING API - KEEP AS IT IS
        // =========================================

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
                        message = "Database connection string is missing."
                    });
                }

                var doctors = new List<DoctorListResponse>();

                using SqlConnection con = new SqlConnection(connectionString);

                // Show On Leave only while an approved leave is active today.
                // The underlying EmploymentStatus remains unchanged, so it returns
                // to Active automatically after the approved leave ToDate.
                const string query = @"
                    SELECT
                        D.doctorid,
                        D.doctorname,
                        D.doctordepartment,
                        D.Username,
                        D.Phone,
                        D.Email,
                        D.ConsultationFee,
                        D.MonthlySalary,
                        CASE
                            WHEN EXISTS
                            (
                                SELECT 1
                                FROM dbo.DoctorLeaveTbl L
                                WHERE L.DoctorId = D.doctorid
                                  AND LOWER(LTRIM(RTRIM(L.Status))) = 'approved'
                                  AND CAST(GETDATE() AS date)
                                      BETWEEN CAST(L.FromDate AS date) AND CAST(L.ToDate AS date)
                            )
                            THEN 'On Leave'
                            ELSE D.EmploymentStatus
                        END AS EmploymentStatus,
                        D.ActiveDate,
                        D.InactiveDate
                    FROM dbo.doctortbl D
                    ORDER BY D.doctorname";

                using SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    doctors.Add(MapDoctorListResponse(reader));
                }

                return Ok(doctors);
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "SQL error while fetching doctors.",
                    sqlErrorNumber = ex.Number,
                    error = ex.Message
                });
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


        // =========================================
        // ACTIVE DOCTORS FOR PATIENT / RECEPTIONIST
        // GET: api/Doctor/active-doctors
        // Returns consultation fee; never returns password.
        // =========================================
        [HttpGet("active-doctors")]
        public IActionResult GetActiveDoctors()
        {
            try
            {
                var doctors = new List<DoctorListResponse>();

                using SqlConnection con = new SqlConnection(connectionString);

                const string query = @"
                    SELECT
                        D.doctorid,
                        D.doctorname,
                        D.doctordepartment,
                        D.Username,
                        D.Phone,
                        D.Email,
                        D.ConsultationFee,
                        D.MonthlySalary,
                        D.EmploymentStatus,
                        D.ActiveDate,
                        D.InactiveDate
                    FROM dbo.doctortbl D
                    WHERE LOWER(LTRIM(RTRIM(D.EmploymentStatus))) = 'active'
                      AND NOT EXISTS
                      (
                          SELECT 1
                          FROM dbo.DoctorLeaveTbl L
                          WHERE L.DoctorId = D.doctorid
                            AND LOWER(LTRIM(RTRIM(L.Status))) = 'approved'
                            AND CAST(GETDATE() AS date)
                                BETWEEN CAST(L.FromDate AS date) AND CAST(L.ToDate AS date)
                      )
                    ORDER BY D.doctorname";

                using SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    doctors.Add(MapDoctorListResponse(reader));
                }

                return Ok(doctors);
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "SQL error while fetching active doctors.",
                    sqlErrorNumber = ex.Number,
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch active doctors.",
                    error = ex.Message
                });
            }
        }

        // Map one database row to one DTO. Keep JSON property names unique.
        private static DoctorListResponse MapDoctorListResponse(SqlDataReader reader)
        {
            return new DoctorListResponse
            {
                DoctorId = reader["doctorid"] == DBNull.Value ? "" : Convert.ToString(reader["doctorid"]) ?? "",
                DoctorName = reader["doctorname"] == DBNull.Value ? "" : Convert.ToString(reader["doctorname"]) ?? "",
                Department = reader["doctordepartment"] == DBNull.Value ? "" : Convert.ToString(reader["doctordepartment"]) ?? "",
                Username = reader["Username"] == DBNull.Value ? "" : Convert.ToString(reader["Username"]) ?? "",
                Phone = reader["Phone"] == DBNull.Value ? "" : Convert.ToString(reader["Phone"]) ?? "",
                Email = reader["Email"] == DBNull.Value ? "" : Convert.ToString(reader["Email"]) ?? "",
                ConsultationFee = reader["ConsultationFee"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["ConsultationFee"]),
                MonthlySalary = reader["MonthlySalary"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["MonthlySalary"]),
                EmploymentStatus = reader["EmploymentStatus"] == DBNull.Value ? "Active" : Convert.ToString(reader["EmploymentStatus"]) ?? "Active",
                ActiveDate = reader["ActiveDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["ActiveDate"]).ToString("yyyy-MM-dd"),
                InactiveDate = reader["InactiveDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["InactiveDate"]).ToString("yyyy-MM-dd")
            };
        }

        // =========================================
        // 2. GET LOGGED-IN DOCTOR PROFILE
        // GET: api/Doctor/myprofile
        // =========================================

        [Authorize(Roles = "Doctor")]
        [HttpGet("myprofile")]
        public IActionResult MyProfile()
        {
            try
            {
                string? doctorId = GetLoggedInDoctorId();

                if (string.IsNullOrEmpty(doctorId))
                {
                    return Unauthorized(new
                    {
                        success = false,
                        message = "Doctor ID not found in JWT token."
                    });
                }

                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query = @"
                    SELECT
                        doctorid,
                        doctorname,
                        doctordepartment,
                        Username,
                        Phone,
                        Email,
                        ConsultationFee,
                        MonthlySalary,
                        EmploymentStatus,
                        ActiveDate,
                        InactiveDate
                    FROM doctortbl
                    WHERE doctorid = @DoctorId";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.Add(
                    "@DoctorId",
                    SqlDbType.VarChar,
                    50
                ).Value = doctorId;

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Doctor profile not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    doctorId = reader["doctorid"].ToString(),
                    doctorName = reader["doctorname"].ToString(),
                    department = reader["doctordepartment"].ToString(),
                    username = reader["Username"] == DBNull.Value ? "" : reader["Username"].ToString(),
                    phone = reader["Phone"] == DBNull.Value ? "" : reader["Phone"].ToString(),
                    email = reader["Email"] == DBNull.Value ? "" : reader["Email"].ToString(),
                    consultationFee = reader["ConsultationFee"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["ConsultationFee"]),
                    monthlySalary = reader["MonthlySalary"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["MonthlySalary"]),
                    employmentStatus = reader["EmploymentStatus"] == DBNull.Value ? "Active" : reader["EmploymentStatus"].ToString(),
                    activeDate = reader["ActiveDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["ActiveDate"]).ToString("yyyy-MM-dd"),
                    inactiveDate = reader["InactiveDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["InactiveDate"]).ToString("yyyy-MM-dd")
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch doctor profile.",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // 3. GET ONLY LOGGED-IN DOCTOR'S PATIENTS
        // GET: api/Doctor/mypatients
        // =========================================

        [Authorize(Roles = "Doctor")]
        [HttpGet("mypatients")]
        public IActionResult MyPatients()
        {
            try
            {
                string? doctorId = GetLoggedInDoctorId();

                if (string.IsNullOrEmpty(doctorId))
                {
                    return Unauthorized(new
                    {
                        success = false,
                        message = "Doctor ID not found in JWT token."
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
                        P.Address
                    FROM PatientTbl P
                    INNER JOIN AppointmentTbl A
                        ON P.PatientId = A.PatientId
                    WHERE A.DoctorId = @DoctorId
                    ORDER BY P.FullName";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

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

                        fullName = reader["FullName"].ToString(),

                        phone = reader["Phone"] == DBNull.Value
                            ? ""
                            : reader["Phone"].ToString(),

                        email = reader["Email"] == DBNull.Value
                            ? ""
                            : reader["Email"].ToString(),

                        gender = reader["Gender"] == DBNull.Value
                            ? ""
                            : reader["Gender"].ToString(),

                        age = reader["Age"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(reader["Age"]),

                        address = reader["Address"] == DBNull.Value
                            ? ""
                            : reader["Address"].ToString()
                    });
                }

                return Ok(patients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch your patients.",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // 4. GET ONLY LOGGED-IN DOCTOR'S APPOINTMENTS
        // GET: api/Doctor/myappointments
        // =========================================

        [Authorize(Roles = "Doctor")]
        [HttpGet("myappointments")]
        public IActionResult MyAppointments()
        {
            try
            {
                string? doctorId = GetLoggedInDoctorId();

                if (string.IsNullOrEmpty(doctorId))
                {
                    return Unauthorized(new
                    {
                        success = false,
                        message = "Doctor ID not found in JWT token."
                    });
                }

                List<object> appointments = new List<object>();

                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query = @"
                    SELECT
                        A.AppointmentId,
                        A.PatientId,
                        P.FullName,
                        A.DoctorId,
                        A.AppointmentDate,
                        A.AppointmentTime,
                        A.Status,
                        A.Reason
                    FROM AppointmentTbl A
                    INNER JOIN PatientTbl P
                        ON A.PatientId = P.PatientId
                    WHERE A.DoctorId = @DoctorId
                    ORDER BY
                        A.AppointmentDate DESC,
                        A.AppointmentTime ASC";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.Add(
                    "@DoctorId",
                    SqlDbType.VarChar,
                    50
                ).Value = doctorId;

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    TimeSpan appointmentTime =
                        (TimeSpan)reader["AppointmentTime"];

                    appointments.Add(new
                    {
                        id = Convert.ToInt32(reader["AppointmentId"]),

                        patientId = Convert.ToInt32(reader["PatientId"]),

                        patient = reader["FullName"].ToString(),

                        doctorId = reader["DoctorId"].ToString(),

                        date = Convert.ToDateTime(
                            reader["AppointmentDate"]
                        ).ToString("yyyy-MM-dd"),

                        time = DateTime.Today
                            .Add(appointmentTime)
                            .ToString("hh:mm tt"),

                        status = reader["Status"].ToString(),

                        reason = reader["Reason"] == DBNull.Value
                            ? ""
                            : reader["Reason"].ToString()
                    });
                }

                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to fetch your appointments.",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // 5. UPDATE APPOINTMENT STATUS
        // PUT: api/Doctor/appointments/{id}/status
        // =========================================

        [Authorize(Roles = "Doctor")]
        [HttpPut("appointments/{appointmentId:int}/status")]
        public IActionResult UpdateAppointmentStatus(
            int appointmentId,
            [FromBody] UpdateAppointmentStatusRequest request)
        {
            try
            {
                string? doctorId = GetLoggedInDoctorId();

                if (string.IsNullOrEmpty(doctorId))
                {
                    return Unauthorized(new
                    {
                        success = false,
                        message = "Doctor ID not found in JWT token."
                    });
                }

                if (request == null ||
                    string.IsNullOrWhiteSpace(request.Status))
                {
                    return BadRequest(new
                    {
                        message = "Appointment status is required."
                    });
                }

                string[] allowedStatuses =
                {
                    "Pending",
                    "Confirmed",
                    "Completed",
                    "Cancelled"
                };

                string? validStatus = allowedStatuses.FirstOrDefault(
                    s => s.Equals(
                        request.Status.Trim(),
                        StringComparison.OrdinalIgnoreCase
                    )
                );

                if (validStatus == null)
                {
                    return BadRequest(new
                    {
                        message = "Invalid appointment status."
                    });
                }

                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query = @"
                    UPDATE AppointmentTbl
                    SET Status = @Status
                    WHERE AppointmentId = @AppointmentId
                    AND DoctorId = @DoctorId";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.Add(
                    "@Status",
                    SqlDbType.NVarChar,
                    60
                ).Value = validStatus;

                cmd.Parameters.Add(
                    "@AppointmentId",
                    SqlDbType.Int
                ).Value = appointmentId;

                cmd.Parameters.Add(
                    "@DoctorId",
                    SqlDbType.VarChar,
                    50
                ).Value = doctorId;

                con.Open();

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    return NotFound(new
                    {
                        message = "Appointment not found for this doctor."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Appointment status updated successfully.",
                    appointmentId = appointmentId,
                    status = validStatus
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to update appointment status.",
                    error = ex.Message
                });
            }
        }



        // APPLY LEAVE
        [Authorize(Roles = "Doctor")]
        [HttpPost("applyleave")]
        public IActionResult ApplyLeave([FromBody] DoctorLeaveRequest request)
        {
            try
            {
                string? doctorId = GetLoggedInDoctorId();

                if (string.IsNullOrEmpty(doctorId))
                    return Unauthorized(new { message = "Doctor ID not found." });

                if (request == null ||
                    string.IsNullOrWhiteSpace(request.LeaveType) ||
                    string.IsNullOrWhiteSpace(request.Reason))
                {
                    return BadRequest(new { message = "All fields are required." });
                }

                if (request.ToDate < request.FromDate)
                    return BadRequest(new { message = "Invalid leave dates." });

                using SqlConnection con = new SqlConnection(connectionString);

                string query = @"
            INSERT INTO DoctorLeaveTbl
            (DoctorId, LeaveType, FromDate, ToDate, Reason)
            VALUES
            (@DoctorId, @LeaveType, @FromDate, @ToDate, @Reason);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@DoctorId", SqlDbType.VarChar, 50).Value = doctorId;
                cmd.Parameters.Add("@LeaveType", SqlDbType.NVarChar, 50).Value = request.LeaveType;
                cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = request.FromDate.Date;
                cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value = request.ToDate.Date;
                cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 500).Value = request.Reason;

                con.Open();

                int leaveId = Convert.ToInt32(cmd.ExecuteScalar());

                return Ok(new
                {
                    success = true,
                    leaveId,
                    message = "Leave request saved successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Unable to apply leave.",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // DOCTOR - SUBMIT RESIGNATION REQUEST
        // POST: api/Doctor/applyresignation
        // Also supports POST: api/Doctor/resign
        // =========================================
        [Authorize(Roles = "Doctor")]
        [HttpPost("applyresignation")]
        [HttpPost("resign")]
        public IActionResult ApplyResignation([FromBody] DoctorResignationRequest request)
        {
            try
            {
                string? doctorId = GetLoggedInDoctorId();
                if (string.IsNullOrWhiteSpace(doctorId))
                    return Unauthorized(new { success = false, message = "Doctor ID not found in login token." });

                if (request == null || string.IsNullOrWhiteSpace(request.Reason))
                    return BadRequest(new { success = false, message = "Resignation reason is required." });

                if (request.ProposedLastWorkingDate.HasValue &&
                    request.ProposedLastWorkingDate.Value.Date < DateTime.Today)
                    return BadRequest(new { success = false, message = "Proposed last working date cannot be in the past." });

                using SqlConnection con = new SqlConnection(connectionString);
                const string query = @"
                    IF EXISTS
                    (
                        SELECT 1
                        FROM dbo.DoctorResignationTbl
                        WHERE DoctorId = @DoctorId
                          AND LOWER(LTRIM(RTRIM(Status))) = 'pending'
                    )
                    BEGIN
                        SELECT CAST(0 AS int);
                    END
                    ELSE
                    BEGIN
                        INSERT INTO dbo.DoctorResignationTbl
                            (DoctorId, Reason, ProposedLastWorkingDate, Status)
                        VALUES
                            (@DoctorId, @Reason, @ProposedLastWorkingDate, 'Pending');
                        SELECT CAST(SCOPE_IDENTITY() AS int);
                    END";

                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@DoctorId", SqlDbType.NVarChar, 100).Value = doctorId;
                cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 2000).Value = request.Reason.Trim();
                cmd.Parameters.Add("@ProposedLastWorkingDate", SqlDbType.DateTime2).Value =
                    request.ProposedLastWorkingDate.HasValue
                        ? request.ProposedLastWorkingDate.Value
                        : (object)DBNull.Value;

                con.Open();
                int resignationId = Convert.ToInt32(cmd.ExecuteScalar());
                if (resignationId == 0)
                    return Conflict(new { success = false, message = "You already have a pending resignation request." });

                return Ok(new
                {
                    success = true,
                    resignationId,
                    status = "Pending",
                    message = "Resignation request submitted successfully and sent to Admin."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to submit resignation request.",
                    error = ex.Message
                });
            }
        }

        // GET ONLY LOGGED-IN DOCTOR'S RESIGNATION HISTORY
        [Authorize(Roles = "Doctor")]
        [HttpGet("myresignations")]
        public IActionResult MyResignations()
        {
            try
            {
                string? doctorId = GetLoggedInDoctorId();
                if (string.IsNullOrWhiteSpace(doctorId))
                    return Unauthorized(new { success = false, message = "Doctor ID not found in login token." });

                var items = new List<object>();
                using SqlConnection con = new SqlConnection(connectionString);
                const string query = @"
                    SELECT ResignationId, DoctorId, Reason, RequestDate,
                           ProposedLastWorkingDate, Status, AdminRemarks, ReviewedAt
                    FROM dbo.DoctorResignationTbl
                    WHERE DoctorId = @DoctorId
                    ORDER BY RequestDate DESC;";
                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@DoctorId", SqlDbType.NVarChar, 100).Value = doctorId;
                con.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    items.Add(new
                    {
                        resignationId = Convert.ToInt32(reader["ResignationId"]),
                        doctorId = Convert.ToString(reader["DoctorId"]),
                        reason = Convert.ToString(reader["Reason"]),
                        requestDate = Convert.ToDateTime(reader["RequestDate"]).ToString("yyyy-MM-dd"),
                        proposedLastWorkingDate = reader["ProposedLastWorkingDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["ProposedLastWorkingDate"]).ToString("yyyy-MM-dd"),
                        status = Convert.ToString(reader["Status"]),
                        adminRemarks = reader["AdminRemarks"] == DBNull.Value ? "" : Convert.ToString(reader["AdminRemarks"]),
                        reviewedAt = reader["ReviewedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["ReviewedAt"]).ToString("yyyy-MM-dd HH:mm")
                    });
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Unable to fetch resignation history.", error = ex.Message });
            }
        }

        // GET ONLY LOGGED-IN DOCTOR'S LEAVE HISTORY
        [Authorize(Roles = "Doctor")]
        [HttpGet("myleaves")]
        public IActionResult MyLeaves()
        {
            try
            {
                string? doctorId = GetLoggedInDoctorId();

                if (string.IsNullOrEmpty(doctorId))
                    return Unauthorized(new { message = "Doctor ID not found." });

                var leaves = new List<object>();

                using SqlConnection con = new SqlConnection(connectionString);

                string query = @"
            SELECT LeaveId, DoctorId, LeaveType,
                   FromDate, ToDate, Reason, Status, CreatedAt
            FROM DoctorLeaveTbl
            WHERE DoctorId = @DoctorId
            ORDER BY CreatedAt DESC";

                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@DoctorId", SqlDbType.VarChar, 50).Value = doctorId;

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    leaves.Add(new
                    {
                        leaveId = Convert.ToInt32(reader["LeaveId"]),
                        doctorId = reader["DoctorId"].ToString(),
                        type = reader["LeaveType"].ToString(),
                        from = Convert.ToDateTime(reader["FromDate"]).ToString("yyyy-MM-dd"),
                        to = Convert.ToDateTime(reader["ToDate"]).ToString("yyyy-MM-dd"),
                        reason = reader["Reason"].ToString(),
                        status = reader["Status"].ToString(),
                        createdAt = Convert.ToDateTime(reader["CreatedAt"])
                    });
                }

                return Ok(leaves);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Unable to fetch leave history.",
                    error = ex.Message
                });
            }
        }


        // =========================================
        // ADMIN - ADD DOCTOR + LOGIN ACCOUNT
        // POST: api/Doctor/add
        // LoginTbl is used by the existing LoginController:
        // LoginTbl.username = doctortbl.Username
        // =========================================
        [Authorize(Roles = "Admin")]
        [HttpPost("add")]
        public IActionResult AddDoctor([FromBody] AddDoctorRequest request)
        {
            if (request == null)
                return BadRequest(new { success = false, message = "Doctor details are required." });

            if (string.IsNullOrWhiteSpace(request.DoctorName) ||
                string.IsNullOrWhiteSpace(request.Department) ||
                string.IsNullOrWhiteSpace(request.Phone) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { success = false, message = "Please fill all required doctor fields." });
            }

            if (request.MonthlySalary < 0 || request.ConsultationFee < 0)
                return BadRequest(new { success = false, message = "Salary and consultation fee cannot be negative." });

            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            using SqlTransaction transaction = con.BeginTransaction();

            try
            {
                const string duplicateQuery = @"
                    SELECT COUNT(1)
                    FROM dbo.LoginTbl
                    WHERE LTRIM(RTRIM(username)) = LTRIM(RTRIM(@Username));";

                using (SqlCommand duplicateCmd = new SqlCommand(duplicateQuery, con, transaction))
                {
                    duplicateCmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = request.Username.Trim();
                    int exists = Convert.ToInt32(duplicateCmd.ExecuteScalar());
                    if (exists > 0)
                    {
                        transaction.Rollback();
                        return Conflict(new { success = false, message = "This username is already in use." });
                    }
                }

                // Existing doctor IDs include D001...D006. Generate the next D### ID.
                const string idQuery = @"
                    SELECT ISNULL(MAX(TRY_CONVERT(int, SUBSTRING(doctorid, 2, 50))), 0)
                    FROM dbo.doctortbl WITH (UPDLOCK, HOLDLOCK)
                    WHERE doctorid LIKE 'D[0-9]%';";

                int nextNumber;
                using (SqlCommand idCmd = new SqlCommand(idQuery, con, transaction))
                {
                    nextNumber = Convert.ToInt32(idCmd.ExecuteScalar()) + 1;
                }

                string doctorId = "D" + nextNumber.ToString("D3");

                const string doctorInsert = @"
                    INSERT INTO dbo.doctortbl
                    (
                        doctorid, doctorname, doctordepartment, Username,
                        Phone, Email, ConsultationFee, MonthlySalary,
                        EmploymentStatus, ActiveDate, InactiveDate
                    )
                    VALUES
                    (
                        @DoctorId, @DoctorName, @Department, @Username,
                        @Phone, @Email, @ConsultationFee, @MonthlySalary,
                        'Active', GETDATE(), NULL
                    );";

                using (SqlCommand doctorCmd = new SqlCommand(doctorInsert, con, transaction))
                {
                    doctorCmd.Parameters.Add("@DoctorId", SqlDbType.NVarChar, 100).Value = doctorId;
                    doctorCmd.Parameters.Add("@DoctorName", SqlDbType.NVarChar, 150).Value = request.DoctorName.Trim();
                    doctorCmd.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = request.Department.Trim();
                    doctorCmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = request.Username.Trim();
                    doctorCmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 30).Value = request.Phone.Trim();
                    doctorCmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = request.Email.Trim();
                    doctorCmd.Parameters.Add("@ConsultationFee", SqlDbType.Decimal).Value = request.ConsultationFee;
                    doctorCmd.Parameters["@ConsultationFee"].Precision = 18;
                    doctorCmd.Parameters["@ConsultationFee"].Scale = 2;
                    doctorCmd.Parameters.Add("@MonthlySalary", SqlDbType.Decimal).Value = request.MonthlySalary;
                    doctorCmd.Parameters["@MonthlySalary"].Precision = 18;
                    doctorCmd.Parameters["@MonthlySalary"].Scale = 2;
                    doctorCmd.ExecuteNonQuery();
                }

                // This matches the current LoginController's LoginTbl username/password/role contract.
                // Password storage is kept compatible with the existing plain-text LoginController.
                const string loginInsert = @"
                    INSERT INTO dbo.LoginTbl (username, password, role)
                    VALUES (@Username, @Password, 'Doctor');";

                using (SqlCommand loginCmd = new SqlCommand(loginInsert, con, transaction))
                {
                    loginCmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = request.Username.Trim();
                    loginCmd.Parameters.Add("@Password", SqlDbType.NVarChar, 200).Value = request.Password;
                    loginCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return Ok(new
                {
                    success = true,
                    message = "Doctor and login account created successfully.",
                    doctorId
                });
            }
            catch (SqlException ex)
            {
                try { transaction.Rollback(); } catch { }
                return StatusCode(500, new
                {
                    success = false,
                    message = "Database error while adding doctor.",
                    sqlErrorNumber = ex.Number,
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                try { transaction.Rollback(); } catch { }
                return StatusCode(500, new { success = false, message = "Unable to add doctor.", error = ex.Message });
            }
        }

        // =========================================
        // ADMIN - DIRECTLY DEACTIVATE A DOCTOR
        // PUT: api/Doctor/admin/doctors/{doctorId}/deactivate
        // This is a soft removal: keep appointment, patient and salary history.
        // =========================================
        [Authorize(Roles = "Admin")]
        [HttpPut("admin/doctors/{doctorId}/deactivate")]
        public IActionResult DeactivateDoctor(string doctorId)
        {
            if (string.IsNullOrWhiteSpace(doctorId))
                return BadRequest(new { success = false, message = "Doctor ID is required." });

            try
            {
                using SqlConnection con = new SqlConnection(connectionString);
                const string query = @"
                    UPDATE dbo.doctortbl
                    SET EmploymentStatus = 'Inactive',
                        InactiveDate = GETDATE()
                    WHERE doctorid = @DoctorId
                      AND LOWER(LTRIM(RTRIM(ISNULL(EmploymentStatus, 'Active')))) <> 'inactive';";

                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@DoctorId", SqlDbType.NVarChar, 100).Value = doctorId.Trim();
                con.Open();
                int affected = cmd.ExecuteNonQuery();

                if (affected == 0)
                {
                    // Distinguish a missing doctor from an already inactive doctor.
                    using SqlCommand check = new SqlCommand(
                        "SELECT EmploymentStatus FROM dbo.doctortbl WHERE doctorid = @DoctorId;", con);
                    check.Parameters.Add("@DoctorId", SqlDbType.NVarChar, 100).Value = doctorId.Trim();
                    object? currentStatus = check.ExecuteScalar();

                    if (currentStatus == null || currentStatus == DBNull.Value)
                        return NotFound(new { success = false, message = "Doctor not found." });

                    return Ok(new { success = true, message = "Doctor is already Inactive.", doctorId, employmentStatus = "Inactive" });
                }

                return Ok(new
                {
                    success = true,
                    message = "Doctor has been marked Inactive successfully. Existing records have been preserved.",
                    doctorId,
                    employmentStatus = "Inactive"
                });
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Database error while deactivating doctor.",
                    sqlErrorNumber = ex.Number,
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Unable to deactivate doctor.", error = ex.Message });
            }
        }

        // =========================================
        // ADMIN - GET ALL DOCTOR LEAVE REQUESTS
        // GET: api/Doctor/admin/leaves
        // =========================================
        [Authorize(Roles = "Admin")]
        [HttpGet("admin/leaves")]
        public IActionResult GetAllDoctorLeaves()
        {
            try
            {
                var leaves = new List<object>();
                using SqlConnection con = new SqlConnection(connectionString);

                const string query = @"
                    SELECT
                        L.LeaveId,
                        L.DoctorId,
                        D.doctorname AS DoctorName,
                        L.LeaveType,
                        L.FromDate,
                        L.ToDate,
                        L.Reason,
                        L.Status,
                        L.CreatedAt
                    FROM dbo.DoctorLeaveTbl AS L
                    LEFT JOIN dbo.doctortbl AS D ON D.doctorid = L.DoctorId
                    ORDER BY L.CreatedAt DESC;";

                using SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    leaves.Add(new
                    {
                        leaveId = Convert.ToInt32(reader["LeaveId"]),
                        doctorId = reader["DoctorId"] == DBNull.Value ? "" : reader["DoctorId"].ToString(),
                        doctorName = reader["DoctorName"] == DBNull.Value ? "" : reader["DoctorName"].ToString(),
                        leaveType = reader["LeaveType"] == DBNull.Value ? "" : reader["LeaveType"].ToString(),
                        fromDate = reader["FromDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["FromDate"]).ToString("yyyy-MM-dd"),
                        toDate = reader["ToDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["ToDate"]).ToString("yyyy-MM-dd"),
                        reason = reader["Reason"] == DBNull.Value ? "" : reader["Reason"].ToString(),
                        status = reader["Status"] == DBNull.Value ? "Pending" : reader["Status"].ToString(),
                        createdAt = reader["CreatedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["CreatedAt"]).ToString("yyyy-MM-dd HH:mm")
                    });
                }
                return Ok(leaves);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Unable to fetch doctor leave requests.", error = ex.Message });
            }
        }

        // =========================================
        // ADMIN - GET ALL DOCTOR RESIGNATIONS
        // GET: api/Doctor/admin/resignations
        // Uses the exact DoctorResignationTbl schema provided.
        // =========================================
        [Authorize(Roles = "Admin")]
        [HttpGet("admin/resignations")]
        public IActionResult GetAllDoctorResignations()
        {
            try
            {
                var resignations = new List<object>();
                using SqlConnection con = new SqlConnection(connectionString);

                const string query = @"
                    SELECT
                        R.ResignationId,
                        R.DoctorId,
                        D.doctorname AS DoctorName,
                        R.Reason,
                        R.RequestDate,
                        R.ProposedLastWorkingDate,
                        R.Status,
                        R.AdminRemarks,
                        R.ReviewedAt
                    FROM dbo.DoctorResignationTbl AS R
                    LEFT JOIN dbo.doctortbl AS D ON D.doctorid = R.DoctorId
                    ORDER BY R.RequestDate DESC;";

                using SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    resignations.Add(new
                    {
                        resignationId = Convert.ToInt32(reader["ResignationId"]),
                        doctorId = reader["DoctorId"] == DBNull.Value ? "" : reader["DoctorId"].ToString(),
                        doctorName = reader["DoctorName"] == DBNull.Value ? "" : reader["DoctorName"].ToString(),
                        reason = reader["Reason"] == DBNull.Value ? "" : reader["Reason"].ToString(),
                        requestDate = reader["RequestDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["RequestDate"]).ToString("yyyy-MM-dd"),
                        proposedLastWorkingDate = reader["ProposedLastWorkingDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["ProposedLastWorkingDate"]).ToString("yyyy-MM-dd"),
                        status = reader["Status"] == DBNull.Value ? "Pending" : reader["Status"].ToString(),
                        adminRemarks = reader["AdminRemarks"] == DBNull.Value ? "" : reader["AdminRemarks"].ToString(),
                        reviewedAt = reader["ReviewedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["ReviewedAt"]).ToString("yyyy-MM-dd HH:mm")
                    });
                }

                return Ok(resignations);
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { success = false, message = "SQL error while fetching resignations.", sqlErrorNumber = ex.Number, error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Unable to fetch resignations.", error = ex.Message });
            }
        }

        // =========================================
        // ADMIN - APPROVE / REJECT RESIGNATION
        // PUT: api/Doctor/admin/resignations/{id}
        // =========================================
        [Authorize(Roles = "Admin")]
        [HttpPut("admin/resignations/{id:int}")]
        public IActionResult UpdateDoctorResignation(int id, [FromBody] AdminDecisionRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Status))
                return BadRequest(new { success = false, message = "Status is required." });

            string status = request.Status.Trim();
            if (!status.Equals("Approved", StringComparison.OrdinalIgnoreCase) &&
                !status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { success = false, message = "Status must be Approved or Rejected." });

            status = status.Equals("Approved", StringComparison.OrdinalIgnoreCase) ? "Approved" : "Rejected";

            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            using SqlTransaction transaction = con.BeginTransaction();
            try
            {
                string doctorId;
                const string updateQuery = @"
                    UPDATE dbo.DoctorResignationTbl
                    SET Status = @Status,
                        AdminRemarks = @AdminRemarks,
                        ReviewedAt = GETDATE()
                    OUTPUT INSERTED.DoctorId
                    WHERE ResignationId = @Id
                      AND LOWER(LTRIM(RTRIM(Status))) = 'pending';";

                using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                {
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 40).Value = status;
                    cmd.Parameters.Add("@AdminRemarks", SqlDbType.NVarChar, 1000).Value = string.IsNullOrWhiteSpace(request.AdminRemarks ?? request.Remarks) ? (object)DBNull.Value : (request.AdminRemarks ?? request.Remarks)!.Trim();
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    object? result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        transaction.Rollback();
                        return NotFound(new { success = false, message = "Resignation request not found." });
                    }
                    doctorId = Convert.ToString(result) ?? "";
                }

                if (status == "Approved")
                {
                    const string doctorUpdate = @"
                        UPDATE dbo.doctortbl
                        SET EmploymentStatus = 'Inactive', InactiveDate = GETDATE()
                        WHERE doctorid = @DoctorId;";
                    using SqlCommand doctorCmd = new SqlCommand(doctorUpdate, con, transaction);
                    doctorCmd.Parameters.Add("@DoctorId", SqlDbType.NVarChar, 100).Value = doctorId;
                    doctorCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return Ok(new { success = true, message = "Resignation " + status.ToLowerInvariant() + " successfully." });
            }
            catch (Exception ex)
            {
                try { transaction.Rollback(); } catch { }
                return StatusCode(500, new { success = false, message = "Unable to update resignation.", error = ex.Message });
            }
        }

        // =========================================
        // ADMIN - APPROVE / REJECT DOCTOR LEAVE
        // PUT: api/Doctor/admin/leaves/{id}
        // Updates only the known Status column in DoctorLeaveTbl.
        // =========================================
        [Authorize(Roles = "Admin")]
        [HttpPut("admin/leaves/{id:int}")]
        public IActionResult UpdateDoctorLeave(int id, [FromBody] AdminDecisionRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Status))
                return BadRequest(new { success = false, message = "Status is required." });

            string status = request.Status.Trim();
            if (!status.Equals("Approved", StringComparison.OrdinalIgnoreCase) &&
                !status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { success = false, message = "Status must be Approved or Rejected." });

            status = status.Equals("Approved", StringComparison.OrdinalIgnoreCase) ? "Approved" : "Rejected";

            try
            {
                using SqlConnection con = new SqlConnection(connectionString);
                const string query = @"
                    UPDATE dbo.DoctorLeaveTbl
                    SET Status = @Status
                    WHERE LeaveId = @Id
                      AND LOWER(LTRIM(RTRIM(Status))) = 'pending';";
                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 40).Value = status;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                con.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    return NotFound(new { success = false, message = "Leave request not found." });
                return Ok(new { success = true, message = "Leave " + status.ToLowerInvariant() + " successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Unable to update leave request.", error = ex.Message });
            }
        }


    }

    // DTO for admin doctor list. Keep ONE property per field name.
    // Do not add both DoctorId and doctorId: System.Text.Json treats them as a collision.
    public class DoctorListResponse
    {
        [JsonPropertyName("doctorId")]
        public string DoctorId { get; set; } = "";

        [JsonPropertyName("doctorName")]
        public string DoctorName { get; set; } = "";

        [JsonPropertyName("department")]
        public string Department { get; set; } = "";

        [JsonPropertyName("username")]
        public string Username { get; set; } = "";

        [JsonPropertyName("phone")]
        public string Phone { get; set; } = "";

        [JsonPropertyName("email")]
        public string Email { get; set; } = "";

        [JsonPropertyName("consultationFee")]
        public decimal ConsultationFee { get; set; }

        [JsonPropertyName("monthlySalary")]
        public decimal MonthlySalary { get; set; }

        [JsonPropertyName("employmentStatus")]
        public string EmploymentStatus { get; set; } = "Active";

        [JsonPropertyName("activeDate")]
        public string? ActiveDate { get; set; }

        [JsonPropertyName("inactiveDate")]
        public string? InactiveDate { get; set; }
    }

    // =========================================
    // DETAILS MODEL
    // =========================================

    public class Details
    {
        public string id { get; set; } = "";
        public string name { get; set; } = "";
        public string department { get; set; } = "";
    }

    // =========================================
    // UPDATE APPOINTMENT STATUS MODEL
    // =========================================

    public class UpdateAppointmentStatusRequest
    {
        public string Status { get; set; } = "";
    }

    public class DoctorLeaveRequest
    {
        public string LeaveType { get; set; } = "";
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Reason { get; set; } = "";
    }

    public class DoctorResignationRequest
    {
        public string Reason { get; set; } = "";
        public DateTime? ProposedLastWorkingDate { get; set; }
    }

    public class AddDoctorRequest
    {
        public string DoctorName { get; set; } = "";
        public string Department { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public decimal MonthlySalary { get; set; }
        public decimal ConsultationFee { get; set; }
    }

    public class AdminDecisionRequest
    {
        public string Status { get; set; } = "";
        public string? Remarks { get; set; }
        public string? AdminRemarks { get; set; }
    }
}
