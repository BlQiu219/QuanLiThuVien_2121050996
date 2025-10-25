namespace LibraryManager.UI
{
    partial class LoginForm
    {
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnCancel;

        private void InitializeComponent()
        {
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            // Thiết lập vị trí, text, size...
            this.lblUsername.Text = "Username";
            this.lblUsername.Location = new System.Drawing.Point(20, 20);

            this.txtUsername.Location = new System.Drawing.Point(130, 20);
            this.txtUsername.Width = 200;

            this.lblPassword.Text = "Password";
            this.lblPassword.Location = new System.Drawing.Point(20, 60);

            this.txtPassword.Location = new System.Drawing.Point(130, 60);
            this.txtPassword.Width = 200;
            this.txtPassword.PasswordChar = '*';

            this.btnLogin.Text = "Login";
            this.btnLogin.Location = new System.Drawing.Point(100, 100);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new System.Drawing.Point(200, 100);
            this.btnCancel.Click += (s, e) => this.Close();

            // Thêm controls vào Form
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnCancel);

            this.ClientSize = new System.Drawing.Size(350, 150);
            this.Text = "Staff Login";
        }
    }
}
