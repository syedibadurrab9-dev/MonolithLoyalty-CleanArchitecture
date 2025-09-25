using Microsoft.EntityFrameworkCore;
using System;

namespace MonolithLoyaltyAbstract.Domain.Entities
{
    public class LoyaltyToken
    {
        public int Id { get; set; }
        public int WalletId { get; set; }
        [Precision(18, 2)]
        public decimal Amount { get; set; }
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

        public Wallet Wallet { get; set; }
    }
}
