using SolarSystemInstallation.Infrastructure.Repositories;

namespace SolarSystemInstallation.Application.Services;

public class AuthService
{
    private readonly UserRepository _repo;
    private readonly JwtTokenService _jwt;

    public AuthService(UserRepository repo, JwtTokenService jwt)
    {
        _repo = repo;
        _jwt = jwt;
    }

    public string? Login(string username, string password)
    {
        var user = _repo.ValidateUser(username, password);
        if (user == null) return null;
        return _jwt.GenerateToken(user.Username, user.Role);
    }
}
