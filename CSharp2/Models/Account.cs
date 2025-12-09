using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EtoileBank.Models
{
    public class Account
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string AccountNumber { get; set; } = string.Empty;

        public string OwnerName { get; set; } = string.Empty;

        public double Balance { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
