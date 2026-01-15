using DvDashboard.Database.Entities;
using DvDashboard.Database;
using Microsoft.EntityFrameworkCore;
using DvDashboard.Api.Database.Repositories.Interfaces;

namespace DvDashboard.Api.Database.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ApplicationDbContext _context;

    public RefreshTokenRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(RefreshToken token)
    {
        _context.RefreshTokens.Add(token);
        await _context.SaveChangesAsync();
    }

    public async Task<RefreshToken?> GetByTokenAsync(string token)
    {
        return await _context.RefreshTokens.FirstOrDefaultAsync(x => x.Token == token);
    }

    public async Task InvalidateTokensForUserIdAsync(Guid userId)
    {
        var userRefreshTokens = _context.RefreshTokens.Where(rt => rt.UserId == userId && !rt.IsRevoked);

        foreach (var refreshToken in userRefreshTokens)
        {
            refreshToken.IsRevoked = true;
        }

        await _context.SaveChangesAsync();
    }
}

