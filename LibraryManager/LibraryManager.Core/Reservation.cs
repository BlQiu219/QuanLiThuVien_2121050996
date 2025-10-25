namespace LibraryManager.Core
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        public int MemberId { get; set; }
        public Member? Member { get; set; }

        public int BookId { get; set; }
        public Book? Book { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending";
    }
}
