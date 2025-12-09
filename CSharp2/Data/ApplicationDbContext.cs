using Microsoft.EntityFrameworkCore;
using EtoileBank.Models;

namespace EtoileBank.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }

    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext db)
        {
            if (db.Accounts.Any()) return;

            var rnd = new Random();
            for (int a = 1; a <= 5; a++)
            {
                var acc = new Account
                {
                    AccountNumber = $"ACC000{a}",
                    OwnerName = $"Client {a}",
                    Balance = Math.Round(rnd.Next(1000, 10000) + rnd.NextDouble(), 2),
                    CreatedAt = DateTime.UtcNow.AddDays(-rnd.Next(30, 100))
                };
                db.Accounts.Add(acc);
                db.SaveChanges();

                for (int t = 1; t <= 15; t++)
                {
                    var isDeposit = rnd.NextDouble() > 0.5;
                    var amount = Math.Round(rnd.Next(100, 2000) + rnd.NextDouble(), 2);
                    var tx = new Transaction
                    {
                        AccountId = acc.Id,
                        Type = isDeposit ? TransactionType.Deposit : TransactionType.Withdrawal,
                        Amount = amount,
                        Description = isDeposit ? "Dépôt" : "Retrait",
                        CreatedAt = DateTime.UtcNow.AddDays(-rnd.Next(0, 90))
                    };
                    db.Transactions.Add(tx);
                }
                db.SaveChanges();
            }
        }
    }
}
