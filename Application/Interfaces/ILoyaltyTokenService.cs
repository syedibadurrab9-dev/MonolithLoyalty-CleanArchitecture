using MonolithLoyaltyAbstract.Application.DTOs;

namespace MonolithLoyaltyAbstract.Application.Interfaces
{
    public interface ILoyaltyTokenService
    {
        Task<IEnumerable<LoyaltyTokenDto>> GetTokensByWalletIdAsync(int walletId);
        Task<LoyaltyTokenDto> IssueTokenAsync(int walletId, decimal amount);
    }
}
