namespace LibraryManager.Core
{
    public class Fine
    {
        public int FineId { get; set; }
        public int LoanId { get; set; }
        public Loan? Loan { get; set; }
        public decimal Amount { get; set; }
        public string? Reason { get; set; }
        public bool Paid { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
