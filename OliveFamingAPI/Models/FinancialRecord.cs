using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OliveFarmingAPI.Models
{
    public class FinancialRecord
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int SeasonId { get; set; }

        public DateTime Date { get; set; }

        // "Income" or "Expense"
        [Required]
        [MaxLength(20)]
        public string Type { get; set; } = "Expense";

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
    }
}