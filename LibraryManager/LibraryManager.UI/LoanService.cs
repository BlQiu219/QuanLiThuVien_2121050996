using LibraryManager.Data;
using LibraryManager.Core;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.Services
{
    public class LoanService
    {
        private readonly LibraryContext _ctx;
        public LoanService(LibraryContext ctx) { _ctx = ctx; }

        public async Task<(bool ok, string message)> BorrowAsync(int bookId, int memberId, int days = 14)
        {
            var book = await _ctx.Books.FindAsync(bookId);
            if (book == null) return (false, "Sách không tồn tại");
            if (book.AvailableCopies <= 0) return (false, "Không còn bản sao khả dụng");

            using var tx = await _ctx.Database.BeginTransactionAsync();
            try
            {
                book.AvailableCopies -= 1;
                var loan = new Loan
                {
                    BookId = bookId,
                    MemberId = memberId,
                    LoanDate = DateTime.UtcNow,
                    DueDate = DateTime.UtcNow.AddDays(days),
                    Status = "Borrowed"
                };
                _ctx.Loans.Add(loan);
                await _ctx.SaveChangesAsync();
                await tx.CommitAsync();
                return (true, "Mượn thành công");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return (false, ex.Message);
            }
        }

        public async Task<(bool ok, string message)> ReturnAsync(int loanId)
        {
            var loan = await _ctx.Loans.Include(l => l.Book).FirstOrDefaultAsync(l => l.LoanId == loanId);
            if (loan == null) return (false, "Phiếu mượn không tồn tại");
            if (loan.ReturnDate != null) return (false, "Đã trả trước đó");

            using var tx = await _ctx.Database.BeginTransactionAsync();
            try
            {
                loan.ReturnDate = DateTime.UtcNow;
                loan.Status = "Returned";
                if (loan.Book != null) loan.Book.AvailableCopies += 1;
                await _ctx.SaveChangesAsync();
                await tx.CommitAsync();
                return (true, "Trả thành công");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return (false, ex.Message);
            }
        }
    }
}
