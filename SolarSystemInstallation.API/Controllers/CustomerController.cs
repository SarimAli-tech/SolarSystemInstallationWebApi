using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SolarSystemInstallation.Domain.Models;
using SolarSystemInstallation.Infrastructure.Repositories;

namespace SolarSystemInstallation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomerController : ControllerBase
{
    private readonly UserRepository _repo;

    public CustomerController(UserRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult GetAll()
    {
        var customers = _repo.GetCustomers();
        return Ok(customers);
    }

    [HttpPost("update")]
    [Authorize(Roles = "Admin")]
    public IActionResult Update([FromBody] CustomerModel model)
    {
        if (model == null) return BadRequest();
        _repo.UpdateCustomer(model);
        return Ok(new { message = "Customer updated successfully" });
    }
}
