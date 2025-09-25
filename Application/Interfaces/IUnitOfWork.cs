using MonolithLoyaltyAbstract.Application.Interfaces.Repositories;
using System.Threading.Tasks;

namespace MonolithLoyaltyAbstract.Application.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        ILoyaltyTokenRepository LoyaltyTokens { get; }
        IWalletRepository Wallets { get; }
        Task<int> CompleteAsync();
    }
}
