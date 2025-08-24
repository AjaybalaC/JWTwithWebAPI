using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace SimpleApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class UsersController : ControllerBase
    {
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            // Get user information from JWT token claims
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            return Ok(new
            {
                id = userId,
                username = username,
                email = email,
                message = "This is a protected endpoint - you're authenticated!"
            });
        }

        [HttpGet("all")]
        public IActionResult GetAllUsers()
        {
            // This would normally return all users from database
            // For demo purposes, just return a message
            return Ok(new
            {
                message = "This endpoint returns all users (protected)",
                authenticatedUser = User.FindFirst(ClaimTypes.Name)?.Value
            });
        }
    }

}
