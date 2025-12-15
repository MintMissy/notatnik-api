using notatnik_api.Models;

namespace notatnik_api.Services;

public interface IJwtService
{
    string GenerateToken(ApplicationUser user);
}

