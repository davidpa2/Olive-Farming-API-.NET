namespace OliveFarmingAPI.DTOs
{
    public class CreateFinancialRecordDto
    {
        public string SeasonName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Type { get; set; } = "Expense"; // "Income" | "Expense"
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class EditFinancialRecordDto : CreateFinancialRecordDto
    {
        public int Id { get; set; }
    }

    public class BalanceSeasonSummaryDto
    {
        public string SeasonName { get; set; } = string.Empty;
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal NetBalance { get; set; }
    }
}