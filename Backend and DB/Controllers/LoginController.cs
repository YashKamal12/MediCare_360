

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        private readonly string connectionString =
            "Data Source=DESKTOP-JE09TUR;Initial Catalog=Clinic Project;Integrated Security=True;TrustServerCertificate=True";

        public LoginController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("logindata")]
        public IActionResult LoginData([FromBody] LoginModel model)
        {
            if (model == null ||
                string.IsNullOrWhiteSpace(model.Username) ||
                string.IsNullOrWhiteSpace(model.Password))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Username and Password are required."
                });
            }

            try
            {
                string username = model.Username.Trim();

                using SqlConnection connection =
                    new SqlConnection(connectionString);

                string query = @"
                    SELECT
                        L.username,
                        L.role,

                        P.PatientId,
                        P.FullName,

                        D.doctorid,
                        D.doctorname,
                        D.doctordepartment,
                        D.EmploymentStatus

                    FROM dbo.LoginTbl L

                    LEFT JOIN dbo.PatientTbl P
                        ON LOWER(LTRIM(RTRIM(L.username))) =
                           LOWER(LTRIM(RTRIM(P.Username)))

                    LEFT JOIN dbo.doctortbl D
                        ON (
                            LOWER(LTRIM(RTRIM(L.username))) =
                            LOWER(LTRIM(RTRIM(D.Username)))

                            OR

                            LOWER(LTRIM(RTRIM(L.username))) =
                            LOWER(LTRIM(RTRIM(D.doctorname)))
                        )

                    WHERE LOWER(LTRIM(RTRIM(L.username))) =
                          LOWER(LTRIM(RTRIM(@username)))

                    AND L.password = @password";

                using SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@username", username);

                command.Parameters.AddWithValue(
                    "@password", model.Password);

                connection.Open();

                using SqlDataReader reader =
                    command.ExecuteReader();

                if (!reader.Read())
                {
                    return Unauthorized(new
                    {
                        success = false,
                        message = "Invalid Username or Password."
                    });
                }

                string loginUsername =
                    reader["username"]?.ToString() ?? "";

                string role =
                    reader["role"] == DBNull.Value
                    ? ""
                    : reader["role"].ToString()!.Trim();

                int? patientId = null;
                string fullName = "";

                string? doctorId = null;
                string doctorName = "";
                string department = "";

                // CUSTOMER LOGIN
                if (role.Equals(
                    "Customer",
                    StringComparison.OrdinalIgnoreCase))
                {
                    role = "Customer";

                    if (reader["PatientId"] == DBNull.Value)
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "Patient account is not linked with PatientTbl."
                        });
                    }

                    patientId =
                        Convert.ToInt32(reader["PatientId"]);

                    fullName =
                        reader["FullName"] == DBNull.Value
                        ? loginUsername
                        : reader["FullName"].ToString()!;
                }

                // ADMIN LOGIN
                else if (role.Equals(
                    "Admin",
                    StringComparison.OrdinalIgnoreCase))
                {
                    role = "Admin";
                }

                // DOCTOR LOGIN
                else if (role.Equals(
                    "Doctor",
                    StringComparison.OrdinalIgnoreCase))
                {
                    role = "Doctor";

                    if (reader["doctorid"] == DBNull.Value)
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "Doctor account is not linked with doctorTbl. Check LoginTbl username and doctorTbl Username/doctorname."
                        });
                    }

                    doctorId =
                        reader["doctorid"].ToString();

                    doctorName =
                        reader["doctorname"] == DBNull.Value
                        ? loginUsername
                        : reader["doctorname"].ToString()!;

                    department =
                        reader["doctordepartment"] == DBNull.Value
                        ? ""
                        : reader["doctordepartment"].ToString()!;

                    // BLOCK INACTIVE DOCTORS
                    string employmentStatus =
                        reader["EmploymentStatus"] == DBNull.Value
                        ? ""
                        : reader["EmploymentStatus"].ToString()!.Trim();

                    if (!employmentStatus.Equals(
                        "Active",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return Unauthorized(new
                        {
                            success = false,
                            message = "Your doctor account is not active. Please contact administrator."
                        });
                    }
                }

                // RECEPTIONIST LOGIN
                else if (role.Equals(
                    "Receptionist",
                    StringComparison.OrdinalIgnoreCase))
                {
                    role = "Receptionist";
                }

                // INVALID ROLE
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid User Role."
                    });
                }

                // JWT CLAIMS
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, loginUsername),
                    new Claim(ClaimTypes.Role, role)
                };

                // CUSTOMER CLAIMS
                if (role == "Customer" && patientId.HasValue)
                {
                    claims.Add(new Claim(
                        "PatientId",
                        patientId.Value.ToString()));

                    claims.Add(new Claim(
                        "FullName",
                        fullName));
                }

                // DOCTOR CLAIMS
                if (role == "Doctor" && doctorId != null)
                {
                    claims.Add(new Claim(
                        "DoctorId", doctorId));

                    claims.Add(new Claim(
                        "DoctorName", doctorName));

                    claims.Add(new Claim(
                        "Department", department));
                }

                // JWT CONFIGURATION
                string? jwtKey = _configuration["Jwt:Key"];
                string? issuer = _configuration["Jwt:Issuer"];
                string? audience = _configuration["Jwt:Audience"];
                string? expiryValue =
                    _configuration["Jwt:ExpiryMinutes"];

                if (string.IsNullOrWhiteSpace(jwtKey) ||
                    string.IsNullOrWhiteSpace(issuer) ||
                    string.IsNullOrWhiteSpace(audience) ||
                    string.IsNullOrWhiteSpace(expiryValue))
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "JWT configuration is missing."
                    });
                }

                double expiryMinutes =
                    Convert.ToDouble(expiryValue);

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey));

                var credentials = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                    signingCredentials: credentials
                );

                string jwtToken =
                    new JwtSecurityTokenHandler()
                    .WriteToken(token);

                return Ok(new
                {
                    success = true,
                    username = loginUsername,
                    role = role,

                    patientId = patientId,
                    fullName = fullName,

                    doctorId = doctorId,
                    doctorName = doctorName,
                    department = department,

                    token = jwtToken,
                    message = "Login Successful"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Something went wrong during login.",
                    error = ex.Message
                });
            }
        }
    }

    public class LoginModel
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
