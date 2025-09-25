using Microsoft.EntityFrameworkCore;
using MonolithLoyaltyAbstract.Application.Interfaces.Repositories;
using MonolithLoyaltyAbstract.Domain.Entities;
using MonolithLoyaltyAbstract.Infrastructure.Data;

namespace MonolithLoyaltyAbstract.Infrastructure.Repositories
{
    public class WalletRepository : RepositoryBase<Wallet>, IWalletRepository
    {
        private readonly AppDbContext _context;

        public WalletRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Wallet> GetWalletByUserIdAsync(int userId)
        {
            return await _context.Wallets
                .Include(w => w.LoyaltyTokens) // include tokens for details
                .FirstOrDefaultAsync(w => w.UserId == userId);
        }
    }
}
