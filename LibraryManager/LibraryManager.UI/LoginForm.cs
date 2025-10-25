using System;
using System.Linq;
using System.Windows.Forms;
using LibraryManager.Data;
using Microsoft.EntityFrameworkCore;
using LibraryManager.Core;

namespace LibraryManager.UI
{
    public partial class LoginForm : Form
    {
        private readonly LibraryContext _ctx;

        public Staff? LoggedInStaff { get; private set; }

        public LoginForm(LibraryContext ctx)
        {
            InitializeComponent();
            _ctx = ctx;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập username và password.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Truy vấn async
                var staff = await _ctx.Staffs
                    .FirstOrDefaultAsync(u => u.Username == username);

                if (staff == null)
                {
                    MessageBox.Show("Username không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (staff.PasswordHash != password)
                {
                    MessageBox.Show("Sai mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Đăng nhập thành công
                LoggedInStaff = staff;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối DB hoặc truy vấn:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
