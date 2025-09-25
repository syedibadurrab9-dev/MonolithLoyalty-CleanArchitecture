using MonolithLoyaltyAbstract.Domain.Entities;

namespace MonolithLoyaltyAbstract.Application.Interfaces.Repositories
{
    public interface IUserRepository : IRepositoryBase<User>
    {
        Task<User> GetUserWithWalletAsync(int id);
    }
}
