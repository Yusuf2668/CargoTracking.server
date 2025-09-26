using CargoTracking.server.Domain.Users;

namespace CargoTracking.server.Application.Services;
public interface IJwtProvider
{
    public Task<string> CreateTokenAsync(AppUser user, string password, CancellationToken cancellationToken = default);
}
