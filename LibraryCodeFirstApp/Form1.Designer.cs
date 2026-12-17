namespace LibraryCodeFirstApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpBook = new System.Windows.Forms.GroupBox();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.txtBookPrice = new System.Windows.Forms.TextBox();
            this.cmbAuthors = new System.Windows.Forms.ComboBox();
            this.txtBookTitle = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();

            this.grpLoan = new System.Windows.Forms.GroupBox();
            this.dgvLoans = new System.Windows.Forms.DataGridView();
            this.chkOnlyUnreturned = new System.Windows.Forms.CheckBox();
            this.btnReturnBook = new System.Windows.Forms.Button();
            this.btnLendBook = new System.Windows.Forms.Button();
            this.cmbLoanMembers = new System.Windows.Forms.ComboBox();
            this.cmbLoanBooks = new System.Windows.Forms.ComboBox();
            this.lblMember = new System.Windows.Forms.Label();
            this.lblLoanBook = new System.Windows.Forms.Label();

            this.grpBook.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.grpLoan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).BeginInit();
            this.SuspendLayout();

            // --- GROUP 1: BOOKS ---
            this.grpBook.Controls.Add(this.dgvBooks);
            this.grpBook.Controls.Add(this.btnAddBook);
            this.grpBook.Controls.Add(this.txtBookPrice);
            this.grpBook.Controls.Add(this.cmbAuthors);
            this.grpBook.Controls.Add(this.txtBookTitle);
            this.grpBook.Controls.Add(this.lblPrice);
            this.grpBook.Controls.Add(this.lblAuthor);
            this.grpBook.Controls.Add(this.lblTitle);
            this.grpBook.Location = new System.Drawing.Point(12, 12);
            this.grpBook.Size = new System.Drawing.Size(820, 250);
            this.grpBook.Text = "Kitablar (Müəllif adı ilə)";

            this.lblTitle.Location = new System.Drawing.Point(15, 28);
            this.lblTitle.Text = "Kitab adı:";
            this.lblTitle.AutoSize = true;
            this.txtBookTitle.Location = new System.Drawing.Point(80, 25);
            this.txtBookTitle.Size = new System.Drawing.Size(170, 22);

            this.lblAuthor.Location = new System.Drawing.Point(265, 28);
            this.lblAuthor.Text = "Müəllif:";
            this.lblAuthor.AutoSize = true;
            this.cmbAuthors.Location = new System.Drawing.Point(315, 25);
            this.cmbAuthors.Size = new System.Drawing.Size(170, 24);
            this.cmbAuthors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblPrice.Location = new System.Drawing.Point(500, 28);
            this.lblPrice.Text = "Qiymət:";
            this.lblPrice.AutoSize = true;
            this.txtBookPrice.Location = new System.Drawing.Point(555, 25);
            this.txtBookPrice.Size = new System.Drawing.Size(80, 22);

            this.btnAddBook.Location = new System.Drawing.Point(655, 23);
            this.btnAddBook.Size = new System.Drawing.Size(145, 26);
            this.btnAddBook.Text = "Kitab Əlavə Et";
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);

            this.dgvBooks.Location = new System.Drawing.Point(15, 60);
            this.dgvBooks.Size = new System.Drawing.Size(785, 175);
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // --- GROUP 2: LOANS ---
            this.grpLoan.Controls.Add(this.dgvLoans);
            this.grpLoan.Controls.Add(this.chkOnlyUnreturned);
            this.grpLoan.Controls.Add(this.btnReturnBook);
            this.grpLoan.Controls.Add(this.btnLendBook);
            this.grpLoan.Controls.Add(this.cmbLoanMembers);
            this.grpLoan.Controls.Add(this.cmbLoanBooks);
            this.grpLoan.Controls.Add(this.lblMember);
            this.grpLoan.Controls.Add(this.lblLoanBook);
            this.grpLoan.Location = new System.Drawing.Point(12, 270);
            this.grpLoan.Size = new System.Drawing.Size(820, 270);
            this.grpLoan.Text = "İcarəyə vermə və Qaytarma";

            this.lblLoanBook.Location = new System.Drawing.Point(15, 28);
            this.lblLoanBook.Text = "Kitab:";
            this.lblLoanBook.AutoSize = true;
            this.cmbLoanBooks.Location = new System.Drawing.Point(60, 25);
            this.cmbLoanBooks.Size = new System.Drawing.Size(180, 24);
            this.cmbLoanBooks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblMember.Location = new System.Drawing.Point(255, 28);
            this.lblMember.Text = "Üzv:";
            this.lblMember.AutoSize = true;
            this.cmbLoanMembers.Location = new System.Drawing.Point(295, 25);
            this.cmbLoanMembers.Size = new System.Drawing.Size(170, 24);
            this.cmbLoanMembers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnLendBook.Location = new System.Drawing.Point(480, 23);
            this.btnLendBook.Size = new System.Drawing.Size(105, 26);
            this.btnLendBook.Text = "İcarəyə ver";
            this.btnLendBook.Click += new System.EventHandler(this.btnLendBook_Click);

            this.btnReturnBook.Location = new System.Drawing.Point(595, 23);
            this.btnReturnBook.Size = new System.Drawing.Size(105, 26);
            this.btnReturnBook.Text = "Geri qaytar";
            this.btnReturnBook.Click += new System.EventHandler(this.btnReturnBook_Click);

            this.chkOnlyUnreturned.Location = new System.Drawing.Point(15, 58);
            this.chkOnlyUnreturned.Text = "Yalnız hələ qaytarılmamış kitabları göstər (ReturnDate == null)";
            this.chkOnlyUnreturned.AutoSize = true;
            this.chkOnlyUnreturned.CheckedChanged += new System.EventHandler(this.chkOnlyUnreturned_CheckedChanged);

            this.dgvLoans.Location = new System.Drawing.Point(15, 85);
            this.dgvLoans.Size = new System.Drawing.Size(785, 170);
            this.dgvLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // Form1
            this.ClientSize = new System.Drawing.Size(844, 552);
            this.Controls.Add(this.grpLoan);
            this.Controls.Add(this.grpBook);
            this.Name = "Form1";
            this.Text = "Kitabxana (Code First)";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.grpBook.ResumeLayout(false);
            this.grpBook.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.grpLoan.ResumeLayout(false);
            this.grpLoan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpBook;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.TextBox txtBookPrice;
        private System.Windows.Forms.ComboBox cmbAuthors;
        private System.Windows.Forms.TextBox txtBookTitle;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpLoan;
        private System.Windows.Forms.DataGridView dgvLoans;
        private System.Windows.Forms.CheckBox chkOnlyUnreturned;
        private System.Windows.Forms.Button btnReturnBook;
        private System.Windows.Forms.Button btnLendBook;
        private System.Windows.Forms.ComboBox cmbLoanMembers;
        private System.Windows.Forms.ComboBox cmbLoanBooks;
        private System.Windows.Forms.Label lblMember;
        private System.Windows.Forms.Label lblLoanBook;
    }
}