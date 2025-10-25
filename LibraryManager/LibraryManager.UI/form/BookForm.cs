using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryManager.Data;
using LibraryManager.Core;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.UI
{
    public partial class BookForm : Form
    {
        private readonly Book? _book;
        private readonly string _connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=LibraryDB;Trusted_Connection=True;";

        public BookForm(Book? book = null)
        {
            InitializeComponent();
            _book = book;

            if (_book != null)
            {
                txtTitle.Text = _book.Title;
                txtAuthor.Text = string.Join(", ", _book.BookAuthors.Select(ba => ba.Author.Name));
                numCopies.Value = _book.TotalCopies;
            }
        }

        private LibraryContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlServer(_connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,              // số lần thử lại
                    maxRetryDelay: TimeSpan.FromSeconds(10), // độ trễ giữa các lần
                    errorNumbersToAdd: null         // các lỗi SQL riêng nếu muốn
                );
            })
            .Options;
            return new LibraryContext(options);
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var authorNames = txtAuthor.Text.Split(',')
                .Select(a => a.Trim())
                .Where(a => !string.IsNullOrEmpty(a))
                .ToList();

            try
            {
                using var ctx = CreateContext();

                // 1. Lấy danh sách tác giả đã có trong DB
                var existingAuthors = await ctx.Authors
                    .Where(a => authorNames.Contains(a.Name))
                    .ToListAsync();

                // 2. Thêm tác giả mới nếu chưa có
                var newAuthorNames = authorNames.Except(existingAuthors.Select(a => a.Name)).ToList();
                foreach (var name in newAuthorNames)
                {
                    var newAuthor = new Author { Name = name };
                    ctx.Authors.Add(newAuthor);
                    existingAuthors.Add(newAuthor); // đưa vào danh sách tổng hợp
                }

                await ctx.SaveChangesAsync(); // Save để tạo AuthorId cho tác giả mới

                if (_book == null)
                {
                    // Thêm mới sách
                    var newBook = new Book
                    {
                        Title = txtTitle.Text,
                        TotalCopies = (int)numCopies.Value,
                        BookAuthors = existingAuthors.Select(a => new BookAuthor { AuthorId = a.AuthorId }).ToList()
                    };

                    ctx.Books.Add(newBook);
                }
                else
                {
                    // Cập nhật sách
                    var bookToUpdate = await ctx.Books
                        .Include(b => b.BookAuthors)
                        .SingleOrDefaultAsync(b => b.BookId == _book.BookId);

                    if (bookToUpdate == null)
                    {
                        MessageBox.Show("Không tìm thấy sách để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    bookToUpdate.Title = txtTitle.Text;
                    bookToUpdate.TotalCopies = (int)numCopies.Value;

                    // Xóa BookAuthors cũ
                    if (bookToUpdate.BookAuthors.Any())
                        ctx.BookAuthors.RemoveRange(bookToUpdate.BookAuthors);

                    // Thêm BookAuthors mới
                    bookToUpdate.BookAuthors = existingAuthors.Select(a => new BookAuthor { AuthorId = a.AuthorId }).ToList();
                }

                await ctx.SaveChangesAsync();

                MessageBox.Show("Đã lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
