namespace LibraryManager.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dataGridViewBooks;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnEditBook;
        private System.Windows.Forms.Button btnDeleteBook;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dataGridViewBooks = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnSearch = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBooks)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // 
            // dataGridViewBooks
            // 
            this.dataGridViewBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBooks.Location = new System.Drawing.Point(20, 60);
            this.dataGridViewBooks.Name = "dataGridViewBooks";
            this.dataGridViewBooks.RowTemplate.Height = 25;
            this.dataGridViewBooks.Size = new System.Drawing.Size(740, 350);
            this.dataGridViewBooks.TabIndex = 0;

            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(20, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Tìm kiếm sách...";
            this.txtSearch.Size = new System.Drawing.Size(600, 23);
            this.txtSearch.TabIndex = 1;

            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(630, 20); // đặt bên cạnh ô tìm kiếm
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(60, 23);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Tìm";
            this.btnSearch.UseVisualStyleBackColor = true;
            //this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // 
            // btnAddBook
            // 
            this.btnAddBook.Location = new System.Drawing.Point(700, 20); // tránh chồng nút tìm
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(120, 23);
            this.btnAddBook.TabIndex = 3;
            this.btnAddBook.Text = "Thêm / Sửa Sách";
            this.btnAddBook.UseVisualStyleBackColor = true;
            //this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);

            // 
            // btnEditBook
            btnEditBook = new Button();
            btnEditBook.Location = new System.Drawing.Point(700, 50);
            btnEditBook.Name = "btnEditBook";
            btnEditBook.Size = new System.Drawing.Size(120, 23);
            btnEditBook.Text = "Sửa sách";
            btnEditBook.UseVisualStyleBackColor = true;
            //btnEditBook.Click += btnEditBook_Click;
            this.Controls.Add(btnEditBook);

            // btnDeleteBook
            btnDeleteBook = new Button();
            btnDeleteBook.Location = new System.Drawing.Point(700, 80);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new System.Drawing.Size(120, 23);
            btnDeleteBook.Text = "Xóa sách";
            btnDeleteBook.UseVisualStyleBackColor = true;
            //btnDeleteBook.Click += btnDeleteBook_Click;
            this.Controls.Add(btnDeleteBook);

            // Thêm vào Controls
            this.Controls.Add(this.btnEditBook);
            this.Controls.Add(this.btnDeleteBook);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 430);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(784, 22);
            this.statusStrip.TabIndex = 4;
            this.statusStrip.Text = "statusStrip1";

            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(100, 17);
            this.toolStripStatusLabel.Text = "Sẵn sàng làm việc";

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.btnAddBook);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.dataGridViewBooks);
            this.Controls.Add(this.statusStrip);
            this.Name = "MainForm";
            this.Text = "Quản lý Thư viện";

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBooks)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
