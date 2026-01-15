using DvDashboard.Database.Entities;

namespace DvDashboard.Api.Database.Repositories.Interfaces;
public interface IRefreshTokenRepository
{
    public Task AddAsync(RefreshToken token);
    public Task<RefreshToken?> GetByTokenAsync(string token);
    public Task InvalidateTokensForUserIdAsync(Guid userId);
}
