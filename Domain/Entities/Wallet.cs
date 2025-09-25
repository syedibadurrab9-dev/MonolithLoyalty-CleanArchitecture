using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace MonolithLoyaltyAbstract.Domain.Entities
{
    public class Wallet
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        [Precision(18, 2)]
        public decimal Balance { get; set; }

        public User User { get; set; }
        public ICollection<LoyaltyToken> LoyaltyTokens { get; set; }
    }
}
