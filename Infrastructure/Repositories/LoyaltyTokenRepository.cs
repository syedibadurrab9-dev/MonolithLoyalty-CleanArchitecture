using Microsoft.EntityFrameworkCore;
using MonolithLoyaltyAbstract.Application.Interfaces.Repositories;
using MonolithLoyaltyAbstract.Domain.Entities;
using MonolithLoyaltyAbstract.Infrastructure.Data;

namespace MonolithLoyaltyAbstract.Infrastructure.Repositories
{
    public class LoyaltyTokenRepository : RepositoryBase<LoyaltyToken>, ILoyaltyTokenRepository
    {
        public LoyaltyTokenRepository(AppDbContext context) : base(context) { }

        public async Task<LoyaltyToken?> GetTokenByUserIdAsync(int userId)
        {
            return await _context.LoyaltyTokens
                .Include(t => t.Wallet)
                .FirstOrDefaultAsync(t => t.Wallet.UserId == userId);
        }
    }
}
