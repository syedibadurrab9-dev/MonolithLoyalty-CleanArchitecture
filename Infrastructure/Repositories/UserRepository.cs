using Microsoft.EntityFrameworkCore;
using MonolithLoyaltyAbstract.Application.Interfaces.Repositories;
using MonolithLoyaltyAbstract.Domain.Entities;
using MonolithLoyaltyAbstract.Infrastructure.Data;

namespace MonolithLoyaltyAbstract.Infrastructure.Repositories
{
    public class UserRepository : RepositoryBase<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public async Task<User> GetUserWithWalletAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Wallet)
                .ThenInclude(w => w.LoyaltyTokens)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
