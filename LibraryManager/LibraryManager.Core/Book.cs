namespace LibraryManager.Core
{
    public class Book
    {
        public int BookId { get; set; }
        public string? ISBN { get; set; }
        public string Title { get; set; } = string.Empty;
        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Loan>? Loans { get; set; }
        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
        public string? Category { get; set; }
        public string? Publisher { get; set; }
        public int? YearPublished { get; set; }
        public int TotalCopies { get; set; } = 1;
        public int AvailableCopies { get; set; } = 1;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Nếu bạn đang có quan hệ Category thực sự:
        // public int? CategoryId { get; set; }
        // public Category? Category { get; set; }
    }
}
