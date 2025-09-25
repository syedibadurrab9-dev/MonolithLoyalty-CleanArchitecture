using MonolithLoyaltyAbstract.Application.DTOs;
using MonolithLoyaltyAbstract.Application.Interfaces;

namespace MonolithLoyaltyAbstract.Application.Services
{
    public class WalletService : IWalletService
    {
        private readonly IUnitOfWork _unitOfWork;
        public WalletService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<WalletDto?> GetWalletByUserIdAsync(int userId)
        {
            var wallet = await _unitOfWork.Wallets.GetWalletByUserIdAsync(userId);
            return wallet == null ? null : new WalletDto { Id = wallet.Id, UserId = wallet.UserId, Balance = wallet.Balance };
        }

        public async Task<WalletDto> CreditWalletAsync(int walletId, decimal amount)
        {
            var wallet = await _unitOfWork.Wallets.GetByIdAsync(walletId);
            if (wallet == null) throw new Exception("Wallet not found");

            wallet.Balance += amount;
            _unitOfWork.Wallets.Update(wallet);
            await _unitOfWork.CompleteAsync();

            return new WalletDto { Id = wallet.Id, UserId = wallet.UserId, Balance = wallet.Balance };
        }

        public async Task<WalletDto> DebitWalletAsync(int walletId, decimal amount)
        {
            var wallet = await _unitOfWork.Wallets.GetByIdAsync(walletId);
            if (wallet == null) throw new Exception("Wallet not found");
            if (wallet.Balance < amount) throw new Exception("Insufficient balance");

            wallet.Balance -= amount;
            _unitOfWork.Wallets.Update(wallet);
            await _unitOfWork.CompleteAsync();

            return new WalletDto { Id = wallet.Id, UserId = wallet.UserId, Balance = wallet.Balance };
        }
    }
}
