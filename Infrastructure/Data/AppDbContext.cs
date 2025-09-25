using Microsoft.EntityFrameworkCore;
using MonolithLoyaltyAbstract.Domain.Entities;
using System;

namespace MonolithLoyaltyAbstract.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<LoyaltyToken> LoyaltyTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relationships
            modelBuilder.Entity<User>()
                .HasOne(u => u.Wallet)
                .WithOne(w => w.User)
                .HasForeignKey<Wallet>(w => w.UserId);

            modelBuilder.Entity<Wallet>()
                .HasMany(w => w.LoyaltyTokens)
                .WithOne(t => t.Wallet)
                .HasForeignKey(t => t.WalletId);

            // --- Data Seeding ---
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Alice", Email = "alice@example.com" },
                new User { Id = 2, Name = "Bob", Email = "bob@example.com" }
            );

            modelBuilder.Entity<Wallet>().HasData(
                new Wallet { Id = 1, UserId = 1, Balance = 100.50m },
                new Wallet { Id = 2, UserId = 2, Balance = 250.00m }
            );

            modelBuilder.Entity<LoyaltyToken>().HasData(
                new LoyaltyToken { Id = 1, WalletId = 1, Amount = 50.00m, IssuedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc) },
                new LoyaltyToken { Id = 2, WalletId = 2, Amount = 75.25m, IssuedAt = new DateTime(2025, 01, 15, 0, 0, 0, DateTimeKind.Utc) }
            );
        }
    }
}
