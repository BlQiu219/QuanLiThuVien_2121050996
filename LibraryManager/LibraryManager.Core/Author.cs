namespace LibraryManager.Core
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Nationality { get; set; }
        public DateTime? BirthDate { get; set; }

        public ICollection<BookAuthor>? BookAuthors { get; set; }
    }
}
