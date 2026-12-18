

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Clinic_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class CustomerController : ControllerBase
    {
        [HttpGet("dashboard")]
        public IActionResult Dashboard()
        {
            string username =
                User.Identity?.Name ?? "";

            string patientId =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";

            if (string.IsNullOrEmpty(patientId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Patient ID not found in token"
                });
            }

            return Ok(new
            {
                success = true,
                username = username,
                patientId = patientId,
                message = "Welcome to Customer Dashboard"
            });
        }
    }
}