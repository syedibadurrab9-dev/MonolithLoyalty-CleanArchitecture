using MonolithLoyaltyAbstract.Application.Interfaces;
using MonolithLoyaltyAbstract.Application.Interfaces.Repositories;
using MonolithLoyaltyAbstract.Entities;
using MonolithLoyaltyAbstract.Infrastructure.Data;

namespace MonolithLoyaltyAbstract.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public IUserRepository Users { get; }
        public ILoyaltyTokenRepository LoyaltyTokens { get; }
        public IWalletRepository Wallets { get; }
        public UnitOfWork(AppDbContext context, IUserRepository userRepository, ILoyaltyTokenRepository loyaltyTokenRepository,IWalletRepository walletRepository)
        {
            _context = context;
            Users = userRepository;
            LoyaltyTokens = loyaltyTokenRepository;
            Wallets = walletRepository;

        }

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();
    }
}
