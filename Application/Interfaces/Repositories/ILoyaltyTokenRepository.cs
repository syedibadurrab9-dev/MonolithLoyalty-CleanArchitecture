using MonolithLoyaltyAbstract.Domain.Entities;

namespace MonolithLoyaltyAbstract.Application.Interfaces.Repositories
{
   
        public interface ILoyaltyTokenRepository : IRepositoryBase<LoyaltyToken>
        {
            Task<LoyaltyToken> GetTokenByUserIdAsync(int userId);
        }
    
}
