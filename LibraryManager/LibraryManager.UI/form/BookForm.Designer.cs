namespace LibraryManager.UI
{
    partial class BookForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtTitle;
        private TextBox txtAuthor;
        private NumericUpDown numCopies;
        private Button btnSave;
        private Label lblTitle;
        private Label lblAuthor;
        private Label lblCopies;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtTitle = new TextBox();
            this.txtAuthor = new TextBox();
            this.numCopies = new NumericUpDown();
            this.btnSave = new Button();
            this.lblTitle = new Label();
            this.lblAuthor = new Label();
            this.lblCopies = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.numCopies)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(30, 30);
            this.lblTitle.Text = "Tên sách:";

            // txtTitle
            this.txtTitle.Location = new System.Drawing.Point(120, 27);
            this.txtTitle.Width = 200;

            // lblAuthor
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Location = new System.Drawing.Point(30, 70);
            this.lblAuthor.Text = "Tác giả:";

            // txtAuthor
            this.txtAuthor.Location = new System.Drawing.Point(120, 67);
            this.txtAuthor.Width = 200;

            // lblCopies
            this.lblCopies.AutoSize = true;
            this.lblCopies.Location = new System.Drawing.Point(30, 110);
            this.lblCopies.Text = "Số lượng:";

            // numCopies
            this.numCopies.Location = new System.Drawing.Point(120, 107);
            this.numCopies.Width = 100;
            this.numCopies.Minimum = 1;
            this.numCopies.Maximum = 1000;
            this.numCopies.Value = 1;

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(120, 160);
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // BookForm
            this.ClientSize = new System.Drawing.Size(370, 230);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblAuthor);
            this.Controls.Add(this.txtAuthor);
            this.Controls.Add(this.lblCopies);
            this.Controls.Add(this.numCopies);
            this.Controls.Add(this.btnSave);
            this.Name = "BookForm";
            this.Text = "Thêm / Sửa Sách";
            ((System.ComponentModel.ISupportInitialize)(this.numCopies)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
