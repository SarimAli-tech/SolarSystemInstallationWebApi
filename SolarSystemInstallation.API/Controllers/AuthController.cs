using Microsoft.AspNetCore.Mvc;
using SolarSystemInstallation.Domain.Models;
using SolarSystemInstallation.Application.Services;

namespace SolarSystemInstallation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] UserModel model)
    {
        if (model is null) return BadRequest("Invalid payload");
        var token = _auth.Login(model.Username, model.Password);
        if (token == null)
            return Unauthorized(new { message = "Invalid credentials" });
        return Ok(new { token });
    }
}
