using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EtoileBank.Data;
using EtoileBank.Models;

namespace EtoileBank.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AccountController(ApplicationDbContext db) { _db = db; }

        // Simple index listing accounts (for convenience)
        public async Task<IActionResult> Index()
        {
            var accounts = await _db.Accounts.ToListAsync();
            return View(accounts);
        }

        // Details: by default shows only the small input. If ?accountNumber=... provided, show account info and paginated transactions
        public async Task<IActionResult> Details(string? accountNumber, string filter = "All", int page = 1, int pageSize = 7)
        {
            ViewBag.AccountNumber = accountNumber;
            ViewBag.Filter = filter;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;

            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                // no account entered -> show only input
                return View();
            }

            var account = await _db.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);
            if (account == null)
            {
                ViewBag.NotFound = true;
                return View();
            }

            var txsQuery = _db.Transactions.Where(t => t.AccountId == account.Id);

            if (filter == "Deposit")
                txsQuery = txsQuery.Where(t => t.Type == TransactionType.Deposit);
            else if (filter == "Withdrawal")
                txsQuery = txsQuery.Where(t => t.Type == TransactionType.Withdrawal);

            var totalTx = await txsQuery.CountAsync();
            var totalPages = (int)Math.Ceiling(totalTx / (double)pageSize);
            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages == 0 ? 1 : totalPages;

            var txs = await txsQuery.OrderByDescending(t => t.CreatedAt)
                                    .Skip((page - 1) * pageSize)
                                    .Take(pageSize)
                                    .ToListAsync();

            ViewBag.TotalTx = totalTx;
            ViewBag.TotalPages = totalPages;

            var stats = new
            {
                TotalDeposits = _db.Transactions.Where(t => t.AccountId == account.Id && t.Type == TransactionType.Deposit).Sum(t => (double?)t.Amount) ?? 0,
                TotalWithdrawals = _db.Transactions.Where(t => t.AccountId == account.Id && t.Type == TransactionType.Withdrawal).Sum(t => (double?)t.Amount) ?? 0,
                CountDeposits = _db.Transactions.Count(t => t.AccountId == account.Id && t.Type == TransactionType.Deposit),
                CountWithdrawals = _db.Transactions.Count(t => t.AccountId == account.Id && t.Type == TransactionType.Withdrawal)
            };

            ViewBag.Stats = stats;

            var model = new AccountDetailsViewModel
            {
                Account = account,
                Transactions = txs
            };

            return View(model);
        }
    }

    // Small view model for passing data to the view
    public class AccountDetailsViewModel
    {
        public Account? Account { get; set; }
        public List<Transaction>? Transactions { get; set; }
    }
}
