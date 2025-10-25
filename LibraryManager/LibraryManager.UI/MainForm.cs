using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryManager.Data;
using LibraryManager.Core;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.UI
{
    public partial class MainForm : Form
    {
        private readonly Staff? _currentStaff;
        private readonly string _connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=LibraryDB;Trusted_Connection=True;";

        public MainForm(Staff? staff = null)
        {
            InitializeComponent();
            _currentStaff = staff;

            if (_currentStaff != null)
            {
                toolStripStatusLabel.Text = $"Đăng nhập: {_currentStaff.FullName} ({_currentStaff.Role})";
            }

            InitButtons();
            InitEvents();
        }

        private void InitButtons()
        {
            bool canEdit = _currentStaff != null && _currentStaff.Role == "Admin";
            btnEditBook.Enabled = canEdit;
            btnDeleteBook.Enabled = canEdit;
        }

        private void InitEvents()
        {
            txtSearch.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    await LoadBooksAsync(txtSearch.Text.Trim());
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };

            dataGridViewBooks.CellDoubleClick += async (s, e) =>
            {
                if (e.RowIndex >= 0)
                    await EditSelectedBookAsync();
            };

            btnAddBook.Click += async (s, e) => await AddBookAsync();
            btnEditBook.Click += async (s, e) => await EditSelectedBookAsync();
            btnDeleteBook.Click += async (s, e) => await DeleteSelectedBookAsync();
            btnSearch.Click += async (s, e) => await LoadBooksAsync(txtSearch.Text.Trim());
        }

        private LibraryContext CreateNewContext()
        {
            var options = new DbContextOptionsBuilder<LibraryContext>()
                .UseSqlServer(_connectionString)
                .Options;
            return new LibraryContext(options);
        }

        private async Task LoadBooksAsync(string filter = "")
        {
            using var ctx = CreateNewContext();
            var query = ctx.Books
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter))
            {
                query = query.Where(b =>
                    b.Title.Contains(filter) ||
                    b.BookAuthors.Any(ba => ba.Author.Name.Contains(filter))
                );
            }

            var list = await query.OrderBy(b => b.Title).ToListAsync();

            dataGridViewBooks.DataSource = list.Select(b => new
            {
                b.BookId,
                b.Title,
                Authors = string.Join(", ", b.BookAuthors?.Select(ba => ba.Author.Name) ?? Array.Empty<string>()),
                b.TotalCopies,
                b.AvailableCopies
            }).ToList();

            dataGridViewBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async Task AddBookAsync()
        {
            using var form = new BookForm(); // chỉ truyền null
            if (form.ShowDialog() == DialogResult.OK)
            {
                await LoadBooksAsync(txtSearch.Text.Trim());
            }
        }

        private async Task EditSelectedBookAsync()
        {
            var currentRow = dataGridViewBooks.CurrentRow;
            if (currentRow == null) return;

            var bookIdValue = currentRow.Cells["BookId"]?.Value;
            if (bookIdValue == null) return;

            int bookId = (int)bookIdValue;

            using var ctx = CreateNewContext();
            var book = await ctx.Books
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .SingleOrDefaultAsync(b => b.BookId == bookId);

            if (book == null) return;

            using var form = new BookForm(book); // chỉ truyền Book
            if (form.ShowDialog() == DialogResult.OK)
            {
                await LoadBooksAsync(txtSearch.Text.Trim());
            }
        }

        private async Task DeleteSelectedBookAsync()
        {
            var currentRow = dataGridViewBooks.CurrentRow;
            if (currentRow == null) return;

            var bookIdValue = currentRow.Cells["BookId"]?.Value;
            if (bookIdValue == null) return;

            int bookId = (int)bookIdValue;

            using var ctx = CreateNewContext();
            var book = await ctx.Books
                .Include(b => b.BookAuthors)
                .Include(b => b.Loans)
                .Include(b => b.Reservations)
                .SingleOrDefaultAsync(b => b.BookId == bookId);

            if (book == null) return;

            if ((book.Loans?.Any() ?? false) || (book.Reservations?.Any() ?? false))
            {
                MessageBox.Show("Không thể xóa sách đang được mượn hoặc đặt trước.",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc muốn xóa sách '{book.Title}'?",
                                         "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                if (book.BookAuthors != null && book.BookAuthors.Count > 0)
                    ctx.BookAuthors.RemoveRange(book.BookAuthors);

                ctx.Books.Remove(book);
                await ctx.SaveChangesAsync();
                await LoadBooksAsync(txtSearch.Text.Trim());
            }
        }

        private async void MainForm_Load(object? sender, EventArgs e)
        {
            await LoadBooksAsync();
        }
    }
}
