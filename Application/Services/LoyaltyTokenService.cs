using MonolithLoyaltyAbstract.Application.DTOs;
using MonolithLoyaltyAbstract.Application.Interfaces;
using MonolithLoyaltyAbstract.Entities;

namespace MonolithLoyaltyAbstract.Application.Services
{
    public class LoyaltyTokenService : ILoyaltyTokenService
    {
        private readonly IUnitOfWork _unitOfWork;
        public LoyaltyTokenService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IEnumerable<LoyaltyTokenDto>> GetTokensByWalletIdAsync(int walletId)
        {
            var tokens = await _unitOfWork.LoyaltyTokens.FindAsync(t => t.WalletId == walletId);
            return tokens.Select(t => new LoyaltyTokenDto
            {
                Id = t.Id,
                WalletId = t.WalletId,
                Amount = t.Amount,
                IssuedAt = t.IssuedAt
            });
        }

        public async Task<LoyaltyTokenDto> IssueTokenAsync(int walletId, decimal amount)
        {
            var token = new LoyaltyToken
            {
                WalletId = walletId,
                Amount = amount,
                IssuedAt = DateTime.UtcNow
            };

            await _unitOfWork.LoyaltyTokens.AddAsync(token);
            await _unitOfWork.CompleteAsync();

            return new LoyaltyTokenDto { Id = token.Id, WalletId = token.WalletId, Amount = token.Amount, IssuedAt = token.IssuedAt };
        }
    }
}
