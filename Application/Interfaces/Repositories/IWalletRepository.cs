using MonolithLoyaltyAbstract.Domain.Entities;

namespace MonolithLoyaltyAbstract.Application.Interfaces.Repositories
{
    public interface IWalletRepository : IRepositoryBase<Wallet>
    {
        Task<Wallet> GetWalletByUserIdAsync(int userId);
    }
}
