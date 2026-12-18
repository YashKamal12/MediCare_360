using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly string connectionString;

        public AppointmentController(IConfiguration configuration)
        {
            connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection not found in appsettings.json");
        }

        // =====================================================
        // ADMIN: GET ALL APPOINTMENTS
        // GET: api/Appointment/getdata
        // Existing endpoint retained
        // =====================================================

        [HttpGet("getdata")]
        public IActionResult GetData()
        {
            try
            {
                List<object> appointments = new();

                using SqlConnection con = new(connectionString);

                string query = @"
                    SELECT
                        A.AppointmentId,
                        A.BookingCode,
                        A.PatientId,
                        P.FullName AS PatientName,
                        A.DoctorId,
                        D.doctorname AS DoctorName,
                        D.doctordepartment AS Department,
                        A.AppointmentDate,
                        A.AppointmentTime,
                        A.Status,
                        A.Reason,
                        A.CreatedAt
                    FROM dbo.AppointmentTbl A
                    INNER JOIN dbo.PatientTbl P
                        ON A.PatientId = P.PatientId
                    INNER JOIN dbo.doctorTbl D
                        ON A.DoctorId = D.doctorid
                    ORDER BY A.AppointmentId DESC";

                using SqlCommand cmd = new(query, con);

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    appointments.Add(new
                    {
                        appointmentId = reader["AppointmentId"],
                        bookingCode = reader["BookingCode"] == DBNull.Value ? "" : reader["BookingCode"].ToString(),
                        patientId = reader["PatientId"],
                        patientName = reader["PatientName"]?.ToString(),
                        doctorId = reader["DoctorId"]?.ToString(),
                        doctorName = reader["DoctorName"]?.ToString(),
                        department = reader["Department"]?.ToString(),

                        appointmentDate = Convert.ToDateTime(
                            reader["AppointmentDate"]).ToString("yyyy-MM-dd"),

                        appointmentTime = reader["AppointmentTime"].ToString(),
                        status = reader["Status"]?.ToString(),

                        reason = reader["Reason"] == DBNull.Value
                            ? ""
                            : reader["Reason"].ToString(),

                        createdAt = reader["CreatedAt"] == DBNull.Value
                            ? null
                            : reader["CreatedAt"]
                    });
                }

                return Ok(appointments);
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
        // ADMIN: SEARCH ONE APPOINTMENT USING DAILY BOOKING CODE
        // GET: api/Appointment/search-by-code?bookingCode=APT-20261213-0001
        // =====================================================

        [HttpGet("search-by-code")]
        [Authorize(Roles = "Admin")]
        public IActionResult SearchByBookingCode([FromQuery] string bookingCode)
        {
            if (string.IsNullOrWhiteSpace(bookingCode))
                return BadRequest(new { message = "Booking ID is required." });

            try
            {
                using SqlConnection con = new(connectionString);
                string query = @"
                    SELECT TOP 1
                        A.AppointmentId, A.BookingCode, A.PatientId,
                        P.FullName AS PatientName, A.DoctorId,
                        D.doctorname AS DoctorName,
                        D.doctordepartment AS Department,
                        A.AppointmentDate, A.AppointmentTime,
                        A.Status, A.Reason, A.CreatedAt
                    FROM dbo.AppointmentTbl A
                    LEFT JOIN dbo.PatientTbl P ON P.PatientId = A.PatientId
                    LEFT JOIN dbo.doctortbl D ON D.doctorid = A.DoctorId
                    WHERE A.BookingCode = @BookingCode";

                using SqlCommand cmd = new(query, con);
                cmd.Parameters.Add("@BookingCode", SqlDbType.VarChar, 30).Value = bookingCode.Trim();
                con.Open();
                using SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                    return NotFound(new { message = "No appointment found for this Booking ID." });

                return Ok(new
                {
                    appointmentId = reader["AppointmentId"],
                    bookingCode = reader["BookingCode"],
                    patientId = reader["PatientId"],
                    patientName = reader["PatientName"]?.ToString(),
                    doctorId = reader["DoctorId"]?.ToString(),
                    doctorName = reader["DoctorName"]?.ToString(),
                    department = reader["Department"]?.ToString(),
                    appointmentDate = Convert.ToDateTime(reader["AppointmentDate"]).ToString("yyyy-MM-dd"),
                    appointmentTime = reader["AppointmentTime"].ToString(),
                    status = reader["Status"]?.ToString(),
                    reason = reader["Reason"] == DBNull.Value ? "" : reader["Reason"].ToString(),
                    createdAt = reader["CreatedAt"] == DBNull.Value ? null : reader["CreatedAt"]
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Unable to search appointment.", error = ex.Message });
            }
        }

        // =====================================================
        // CUSTOMER: GET AVAILABLE DOCTORS FOR SELECTED DATE
        // GET: api/Appointment/available-doctors?date=2026-12-15
        // =====================================================

        [HttpGet("available-doctors")]
        [Authorize(Roles = "Customer")]
        public IActionResult GetAvailableDoctors([FromQuery] DateTime date)
        {
            try
            {
                if (date.Date < DateTime.Today)
                {
                    return BadRequest(new
                    {
                        message = "Please select today or a future date."
                    });
                }

                int weekday = GetWeekDayNumber(date);

                List<object> doctors = new();

                using SqlConnection con = new(connectionString);

                string query = @"
                    SELECT DISTINCT
                        D.doctorid AS DoctorId,
                        D.doctorname AS DoctorName,
                        D.doctordepartment AS Department
                    FROM dbo.doctortbl D
                    INNER JOIN dbo.DoctorWeeklySchedule S
                        ON S.DoctorId = D.doctorid
                    WHERE
                        S.WeekDayNumber = @WeekDay
                        AND S.IsActive = 1
                        AND ISNULL(D.EmploymentStatus, '') = 'Active'

                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM dbo.DoctorLeaveTbl L
                            WHERE
                                L.DoctorId = D.doctorid
                                AND L.Status = 'Approved'
                                AND @AppointmentDate
                                    BETWEEN CAST(L.FromDate AS DATE)
                                    AND CAST(L.ToDate AS DATE)
                        )
                    ORDER BY D.doctorname";

                using SqlCommand cmd = new(query, con);

                cmd.Parameters.Add("@WeekDay", SqlDbType.TinyInt)
                    .Value = weekday;

                cmd.Parameters.Add("@AppointmentDate", SqlDbType.Date)
                    .Value = date.Date;

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    doctors.Add(new
                    {
                        doctorId = reader["DoctorId"].ToString(),
                        doctorName = reader["DoctorName"].ToString(),
                        department = reader["Department"].ToString()
                    });
                }

                return Ok(doctors);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Unable to load available doctors.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // CUSTOMER: GET SELECTED DOCTOR WEEKLY SCHEDULE
        // GET: api/Appointment/doctor-schedule/{doctorId}
        // =====================================================

        [HttpGet("doctor-schedule/{doctorId}")]
        [Authorize(Roles = "Customer")]
        public IActionResult GetDoctorWeeklySchedule(string doctorId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(doctorId))
                    return BadRequest(new { message = "Doctor ID is required." });

                List<object> schedule = new();
                using SqlConnection con = new(connectionString);

                string query = @"
                    SELECT WeekDayNumber, StartTime, EndTime, SlotDurationMinutes
                    FROM dbo.DoctorWeeklySchedule
                    WHERE DoctorId = @DoctorId AND IsActive = 1
                    ORDER BY WeekDayNumber, StartTime";

                using SqlCommand cmd = new(query, con);
                cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();
                string[] days = { "", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

                while (reader.Read())
                {
                    int day = Convert.ToInt32(reader["WeekDayNumber"]);
                    schedule.Add(new
                    {
                        weekDayNumber = day,
                        dayName = day >= 1 && day <= 7 ? days[day] : "Unknown",
                        startTime = ((TimeSpan)reader["StartTime"]).ToString(@"hh\:mm"),
                        endTime = ((TimeSpan)reader["EndTime"]).ToString(@"hh\:mm"),
                        slotDurationMinutes = Convert.ToInt32(reader["SlotDurationMinutes"])
                    });
                }

                return Ok(new { doctorId, weeklySchedule = schedule });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Unable to load doctor's weekly schedule.", error = ex.Message });
            }
        }

        // =====================================================
        // CUSTOMER: GET AVAILABLE TIME SLOTS
        // GET: api/Appointment/available-slots?doctorId=D001&date=2026-12-15
        // =====================================================

        [HttpGet("available-slots")]
        [Authorize(Roles = "Customer")]
        public IActionResult GetAvailableSlots(
            [FromQuery] string doctorId,
            [FromQuery] DateTime date)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(doctorId))
                {
                    return BadRequest(new
                    {
                        message = "Doctor ID is required."
                    });
                }

                if (date.Date < DateTime.Today)
                {
                    return BadRequest(new
                    {
                        message = "Past dates are not allowed."
                    });
                }

                int weekday = GetWeekDayNumber(date);

                List<string> slots = new();

                using SqlConnection con = new(connectionString);

                con.Open();

                // Check doctor is active and not on approved leave.
                string doctorQuery = @"
                    SELECT COUNT(1)
                    FROM dbo.doctortbl D
                    WHERE
                        D.doctorid = @DoctorId
                        AND ISNULL(D.EmploymentStatus, '') = 'Active'
                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM dbo.DoctorLeaveTbl L
                            WHERE
                                L.DoctorId = D.doctorid
                                AND L.Status = 'Approved'
                                AND @AppointmentDate
                                    BETWEEN CAST(L.FromDate AS DATE)
                                    AND CAST(L.ToDate AS DATE)
                        )";

                using (SqlCommand doctorCmd = new(doctorQuery, con))
                {
                    doctorCmd.Parameters.AddWithValue("@DoctorId", doctorId);

                    doctorCmd.Parameters.Add("@AppointmentDate", SqlDbType.Date)
                        .Value = date.Date;

                    int doctorExists =
                        Convert.ToInt32(doctorCmd.ExecuteScalar());

                    if (doctorExists == 0)
                    {
                        return Ok(new
                        {
                            doctorId,
                            date = date.ToString("yyyy-MM-dd"),
                            slots = new List<string>(),
                            message = "Doctor is inactive or on approved leave."
                        });
                    }
                }

                // Read doctor's schedule for selected weekday.
                string scheduleQuery = @"
                    SELECT
                        StartTime,
                        EndTime,
                        SlotDurationMinutes
                    FROM dbo.DoctorWeeklySchedule
                    WHERE
                        DoctorId = @DoctorId
                        AND WeekDayNumber = @WeekDay
                        AND IsActive = 1
                    ORDER BY StartTime";

                using SqlCommand scheduleCmd =
                    new(scheduleQuery, con);

                scheduleCmd.Parameters.AddWithValue("@DoctorId", doctorId);

                scheduleCmd.Parameters.Add("@WeekDay", SqlDbType.TinyInt)
                    .Value = weekday;

                using SqlDataReader scheduleReader =
                    scheduleCmd.ExecuteReader();

                List<(TimeSpan Start, TimeSpan End, int Duration)> schedules = new();

                while (scheduleReader.Read())
                {
                    schedules.Add((
                        (TimeSpan)scheduleReader["StartTime"],
                        (TimeSpan)scheduleReader["EndTime"],
                        Convert.ToInt32(scheduleReader["SlotDurationMinutes"])
                    ));
                }

                scheduleReader.Close();

                if (schedules.Count == 0)
                {
                    return Ok(new
                    {
                        doctorId,
                        date = date.ToString("yyyy-MM-dd"),
                        slots = new List<string>(),
                        message = "Doctor is not scheduled on this day."
                    });
                }

                // Fetch already booked appointment times.
                string bookedQuery = @"
                    SELECT AppointmentTime
                    FROM dbo.AppointmentTbl
                    WHERE
                        DoctorId = @DoctorId
                        AND CAST(AppointmentDate AS DATE) = @AppointmentDate
                        AND ISNULL(Status, '') NOT IN ('Cancelled', 'Rejected')";

                List<TimeSpan> bookedSlots = new();

                using (SqlCommand bookedCmd = new(bookedQuery, con))
                {
                    bookedCmd.Parameters.AddWithValue("@DoctorId", doctorId);

                    bookedCmd.Parameters.Add("@AppointmentDate", SqlDbType.Date)
                        .Value = date.Date;

                    using SqlDataReader bookedReader =
                        bookedCmd.ExecuteReader();

                    while (bookedReader.Read())
                    {
                        bookedSlots.Add(
                            (TimeSpan)bookedReader["AppointmentTime"]);
                    }
                }

                DateTime now = DateTime.Now;

                foreach (var schedule in schedules)
                {
                    TimeSpan current = schedule.Start;

                    while (current.Add(
                        TimeSpan.FromMinutes(schedule.Duration))
                        <= schedule.End)
                    {
                        bool alreadyBooked =
                            bookedSlots.Any(x => x == current);

                        bool isPastTime =
                            date.Date == DateTime.Today &&
                            current <= now.TimeOfDay;

                        if (!alreadyBooked && !isPastTime)
                        {
                            slots.Add(current.ToString(@"hh\:mm"));
                        }

                        current = current.Add(
                            TimeSpan.FromMinutes(schedule.Duration));
                    }
                }

                return Ok(new
                {
                    doctorId,
                    date = date.ToString("yyyy-MM-dd"),
                    slots = slots.Distinct().OrderBy(x => x).ToList()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Unable to load available time slots.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // CUSTOMER: BOOK APPOINTMENT
        // POST: api/Appointment/book
        // Automatically confirms valid bookings.
        // =====================================================

        [HttpPost("book")]
        [Authorize(Roles = "Customer")]
        public IActionResult BookAppointment(
            [FromBody] AppointmentModel model)
        {
            if (model == null)
            {
                return BadRequest(new
                {
                    message = "Invalid appointment data."
                });
            }

            string? patientClaim =
                User.FindFirst("PatientId")?.Value;

            if (!int.TryParse(patientClaim, out int patientId))
            {
                return Unauthorized(new
                {
                    message = "Patient ID not found in token. Please login again."
                });
            }

            if (string.IsNullOrWhiteSpace(model.DoctorId))
            {
                return BadRequest(new
                {
                    message = "Please select a doctor."
                });
            }

            if (string.IsNullOrWhiteSpace(model.Reason))
            {
                return BadRequest(new
                {
                    message = "Reason is required."
                });
            }

            if (model.AppointmentDate.Date < DateTime.Today)
            {
                return BadRequest(new
                {
                    message = "Appointment date cannot be in the past."
                });
            }

            if (model.AppointmentTime < TimeSpan.Zero ||
                model.AppointmentTime >= TimeSpan.FromDays(1))
            {
                return BadRequest(new
                {
                    message = "Invalid appointment time."
                });
            }

            int weekday = GetWeekDayNumber(model.AppointmentDate);

            using SqlConnection con = new(connectionString);

            con.Open();

            using SqlTransaction transaction =
                con.BeginTransaction(IsolationLevel.Serializable);

            try
            {
                // 1. Verify doctor is active and not on approved leave.
                string doctorQuery = @"
                    SELECT COUNT(1)
                    FROM dbo.doctortbl D
                    WHERE
                        D.doctorid = @DoctorId
                        AND ISNULL(D.EmploymentStatus, '') = 'Active'
                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM dbo.DoctorLeaveTbl L
                            WHERE
                                L.DoctorId = D.doctorid
                                AND L.Status = 'Approved'
                                AND @AppointmentDate
                                    BETWEEN CAST(L.FromDate AS DATE)
                                    AND CAST(L.ToDate AS DATE)
                        )";

                using (SqlCommand doctorCmd =
                    new(doctorQuery, con, transaction))
                {
                    doctorCmd.Parameters.AddWithValue(
                        "@DoctorId", model.DoctorId);

                    doctorCmd.Parameters.Add("@AppointmentDate", SqlDbType.Date)
                        .Value = model.AppointmentDate.Date;

                    int doctorExists =
                        Convert.ToInt32(doctorCmd.ExecuteScalar());

                    if (doctorExists == 0)
                    {
                        transaction.Rollback();

                        return BadRequest(new
                        {
                            message = "This doctor is inactive or on approved leave."
                        });
                    }
                }

                // 2. Verify doctor works on selected day and time.
                string scheduleQuery = @"
                    SELECT COUNT(1)
                    FROM dbo.DoctorWeeklySchedule
                    WHERE
                        DoctorId = @DoctorId
                        AND WeekDayNumber = @WeekDay
                        AND IsActive = 1
                        AND @AppointmentTime >= StartTime
                        AND DATEADD(
                            MINUTE,
                            SlotDurationMinutes,
                            CAST(@AppointmentTime AS DATETIME)
                        ) <= CAST(EndTime AS DATETIME)
                        AND DATEDIFF(
                            MINUTE,
                            StartTime,
                            @AppointmentTime
                        ) % SlotDurationMinutes = 0";

                using (SqlCommand scheduleCmd =
                    new(scheduleQuery, con, transaction))
                {
                    scheduleCmd.Parameters.AddWithValue(
                        "@DoctorId", model.DoctorId);

                    scheduleCmd.Parameters.Add("@WeekDay", SqlDbType.TinyInt)
                        .Value = weekday;

                    scheduleCmd.Parameters.Add("@AppointmentTime", SqlDbType.Time)
                        .Value = model.AppointmentTime;

                    int scheduleExists =
                        Convert.ToInt32(scheduleCmd.ExecuteScalar());

                    if (scheduleExists == 0)
                    {
                        transaction.Rollback();

                        return BadRequest(new
                        {
                            message = "Doctor is not available at this time."
                        });
                    }
                }

                // 3. Prevent double booking.
                string bookingCheckQuery = @"
                    SELECT COUNT(1)
                    FROM dbo.AppointmentTbl WITH (UPDLOCK, HOLDLOCK)
                    WHERE
                        DoctorId = @DoctorId
                        AND CAST(AppointmentDate AS DATE) = @AppointmentDate
                        AND AppointmentTime = @AppointmentTime
                        AND ISNULL(Status, '') NOT IN ('Cancelled', 'Rejected')";

                using (SqlCommand checkCmd =
                    new(bookingCheckQuery, con, transaction))
                {
                    checkCmd.Parameters.AddWithValue(
                        "@DoctorId", model.DoctorId);

                    checkCmd.Parameters.Add("@AppointmentDate", SqlDbType.Date)
                        .Value = model.AppointmentDate.Date;

                    checkCmd.Parameters.Add("@AppointmentTime", SqlDbType.Time)
                        .Value = model.AppointmentTime;

                    int alreadyBooked =
                        Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (alreadyBooked > 0)
                    {
                        transaction.Rollback();

                        return Conflict(new
                        {
                            message = "This time slot has already been booked. Please select another slot."
                        });
                    }
                }

                // 4. Generate a daily readable booking code safely.
                // Transaction + serializable isolation prevents duplicate numbers.
                DateTime bookingDate = DateTime.Today; // Date on which the patient makes the booking
                int dailyNumber;

                string counterUpdateQuery = @"
                    UPDATE dbo.AppointmentDailyCounter WITH (UPDLOCK, HOLDLOCK)
                    SET LastNumber = LastNumber + 1
                    OUTPUT inserted.LastNumber
                    WHERE BookingDate = @BookingDate;";

                using (SqlCommand counterCmd = new(counterUpdateQuery, con, transaction))
                {
                    counterCmd.Parameters.Add("@BookingDate", SqlDbType.Date).Value = bookingDate;
                    object? counterResult = counterCmd.ExecuteScalar();

                    if (counterResult == null || counterResult == DBNull.Value)
                    {
                        string counterInsertQuery = @"
                            INSERT INTO dbo.AppointmentDailyCounter (BookingDate, LastNumber)
                            VALUES (@BookingDate, 1);
                            SELECT 1;";

                        using SqlCommand counterInsertCmd = new(counterInsertQuery, con, transaction);
                        counterInsertCmd.Parameters.Add("@BookingDate", SqlDbType.Date).Value = bookingDate;
                        dailyNumber = Convert.ToInt32(counterInsertCmd.ExecuteScalar());
                    }
                    else
                    {
                        dailyNumber = Convert.ToInt32(counterResult);
                    }
                }

                string bookingCode = $"APT-{bookingDate:yyyyMMdd}-{dailyNumber:000000}";

                // 5. Insert appointment with Confirmed status and daily booking code.
                string insertQuery = @"
                    INSERT INTO dbo.AppointmentTbl
                    (
                        BookingCode,
                        PatientId,
                        DoctorId,
                        AppointmentDate,
                        AppointmentTime,
                        Status,
                        Reason,
                        CreatedAt
                    )
                    VALUES
                    (
                        @BookingCode,
                        @PatientId,
                        @DoctorId,
                        @AppointmentDate,
                        @AppointmentTime,
                        'Confirmed',
                        @Reason,
                        GETDATE()
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int appointmentId;

                using (SqlCommand insertCmd = new(insertQuery, con, transaction))
                {
                    insertCmd.Parameters.Add("@BookingCode", SqlDbType.VarChar, 30).Value = bookingCode;
                    insertCmd.Parameters.Add("@PatientId", SqlDbType.Int).Value = patientId;
                    insertCmd.Parameters.AddWithValue("@DoctorId", model.DoctorId);
                    insertCmd.Parameters.Add("@AppointmentDate", SqlDbType.Date).Value = model.AppointmentDate.Date;
                    insertCmd.Parameters.Add("@AppointmentTime", SqlDbType.Time).Value = model.AppointmentTime;
                    insertCmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 500).Value = model.Reason.Trim();
                    appointmentId = Convert.ToInt32(insertCmd.ExecuteScalar());
                }

                transaction.Commit();

                return Ok(new
                {
                    success = true,
                    appointmentId,
                    bookingCode,
                    patientId,
                    doctorId = model.DoctorId,
                    appointmentDate =
                        model.AppointmentDate.ToString("yyyy-MM-dd"),
                    appointmentTime =
                        model.AppointmentTime.ToString(@"hh\:mm"),
                    status = "Confirmed",
                    reason = model.Reason.Trim(),
                    message = "Appointment booked and confirmed successfully."
                });
            }
            catch (Exception ex)
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                    // Transaction may already be completed.
                }

                return StatusCode(500, new
                {
                    success = false,
                    message = "Appointment booking failed.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // CUSTOMER: GET ONLY LOGGED-IN CUSTOMER APPOINTMENTS
        // GET: api/Appointment/my
        // Existing endpoint retained
        // =====================================================

        [HttpGet("my")]
        [Authorize(Roles = "Customer")]
        public IActionResult GetMyAppointments()
        {
            try
            {
                string? patientClaim =
                    User.FindFirst("PatientId")?.Value;

                if (!int.TryParse(patientClaim, out int patientId))
                {
                    return Unauthorized(new
                    {
                        message = "Patient ID not found in token."
                    });
                }

                List<object> appointments = new();

                using SqlConnection con = new(connectionString);

                string query = @"
                    SELECT
                        A.AppointmentId,
                        A.BookingCode,
                        A.PatientId,
                        A.DoctorId,
                        D.doctorname AS DoctorName,
                        D.doctordepartment AS Department,
                        A.AppointmentDate,
                        A.AppointmentTime,
                        A.Status,
                        A.Reason,
                        A.CreatedAt
                    FROM dbo.AppointmentTbl A
                    LEFT JOIN dbo.doctortbl D
                        ON A.DoctorId = D.doctorid
                    WHERE A.PatientId = @PatientId
                    ORDER BY
                        A.AppointmentDate DESC,
                        A.AppointmentTime DESC";

                using SqlCommand cmd = new(query, con);

                cmd.Parameters.Add("@PatientId", SqlDbType.Int)
                    .Value = patientId;

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    appointments.Add(new
                    {
                        appointmentId = reader["AppointmentId"],
                        bookingCode = reader["BookingCode"] == DBNull.Value ? "" : reader["BookingCode"].ToString(),
                        patientId = reader["PatientId"],
                        doctorId = reader["DoctorId"],

                        doctorName = reader["DoctorName"] == DBNull.Value
                            ? ""
                            : reader["DoctorName"].ToString(),

                        department = reader["Department"] == DBNull.Value
                            ? ""
                            : reader["Department"].ToString(),

                        appointmentDate = Convert.ToDateTime(
                            reader["AppointmentDate"]).ToString("yyyy-MM-dd"),

                        appointmentTime =
                            reader["AppointmentTime"].ToString(),

                        status = reader["Status"]?.ToString(),

                        reason = reader["Reason"] == DBNull.Value
                            ? ""
                            : reader["Reason"].ToString(),

                        createdAt = reader["CreatedAt"] == DBNull.Value
                            ? null
                            : reader["CreatedAt"]
                    });
                }

                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Unable to fetch your appointments.",
                    error = ex.Message
                });
            }
        }

        // =====================================================
        // HELPER: MONDAY = 1, SUNDAY = 7
        // =====================================================

        private static int GetWeekDayNumber(DateTime date)
        {
            return ((int)date.DayOfWeek + 6) % 7 + 1;
        }
    }

    // =========================================================
    // APPOINTMENT MODEL
    // =========================================================

    public class AppointmentModel
    {
        public string DoctorId { get; set; } = "";

        public DateTime AppointmentDate { get; set; }

        public TimeSpan AppointmentTime { get; set; }

        public string Reason { get; set; } = "";
    }
}