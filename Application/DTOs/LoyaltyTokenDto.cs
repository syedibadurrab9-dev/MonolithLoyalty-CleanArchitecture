namespace MonolithLoyaltyAbstract.Application.DTOs
{
    public class LoyaltyTokenDto
    {
        public int Id { get; set; }
        public int WalletId { get; set; }
        public decimal Amount { get; set; }
        public DateTime IssuedAt { get; set; }
    }
}
