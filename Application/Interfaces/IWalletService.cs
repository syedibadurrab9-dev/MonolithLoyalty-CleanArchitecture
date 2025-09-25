using MonolithLoyaltyAbstract.Application.DTOs;

namespace MonolithLoyaltyAbstract.Application.Interfaces
{
    public interface IWalletService
    {
        Task<WalletDto?> GetWalletByUserIdAsync(int userId);
        Task<WalletDto> CreditWalletAsync(int walletId, decimal amount);
        Task<WalletDto> DebitWalletAsync(int walletId, decimal amount);


    }
}
