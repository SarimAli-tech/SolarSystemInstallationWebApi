namespace SolarSystemInstallation.Domain.Models;

public class CustomerModel
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
