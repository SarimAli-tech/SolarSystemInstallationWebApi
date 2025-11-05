using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SolarSystemInstallation.Domain.Models;
using SolarSystemInstallation.Infrastructure.Repositories;
using System.Data.SqlClient;
using System.Security.Claims;

namespace SolarSystemInstallation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MenuController : ControllerBase
    {
        private readonly MenuRepository _repo;
        public MenuController(MenuRepository repo)
        {
            _repo = repo;
        }

        // 1. Get menus based on role from token
        [HttpGet("GetMenu")]
        public IActionResult GetMenu()
        {
            try
            {
                // Extract user role from token
                var role = User.FindFirst(ClaimTypes.Role)?.Value;

                if (string.IsNullOrEmpty(role))
                    return Unauthorized(new { Message = "Invalid or missing role in token." });

                // Fetch menus based on role
                var menus = _repo.GetMenuByRole(role);

                if (menus == null || menus.Count == 0)
                    return NotFound(new { Message = $"No menus found for role: {role}" });

                // Return successful response
                return Ok(new
                {
                    Role = role,
                    TotalMenus = menus.Count,
                    Menus = menus
                });
            }
            catch (SqlException sqlEx)
            {
                // For database-related errors
                // (Later: log this into DB or file)
                return StatusCode(500, new
                {
                    Message = "A database error occurred while fetching menus.",
                    Details = sqlEx.Message
                });
            }
            catch (Exception ex)
            {
                // General fallback
                return StatusCode(500, new
                {
                    Message = "An unexpected error occurred.",
                    Details = ex.Message
                });
            }
        }


        // 2. Add new menu (only Admin)
        [HttpPost("AddMenu")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddMenu([FromBody] MenuModel model)
        {
            try
            {
                // Only allow certain roles for menus
                var allowedRoles = new[] { "Admin" };
                if (!allowedRoles.Contains(model.Role))
                {
                    return BadRequest("Invalid role for menu.");
                }
                var createdBy = User.FindFirst(ClaimTypes.Name)?.Value ?? "System";
                model.CreatedBy = createdBy;
                _repo.AddMenu(model);
                return Ok("Menu added successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}
