using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EtoileBank.Models
{
    public enum TransactionType
    {
        Deposit,
        Withdrawal
    }

    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AccountId { get; set; }

        public TransactionType Type { get; set; }

        public double Amount { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
