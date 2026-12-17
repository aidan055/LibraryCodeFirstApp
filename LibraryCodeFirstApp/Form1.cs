using LibraryCodeFirstApp.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace LibraryCodeFirstApp
{
    public partial class Form1 : Form
    {
        private readonly LibraryContext _context = new LibraryContext();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            cmbAuthors.DataSource = _context.Authors.ToList();
            cmbAuthors.DisplayMember = "FullName";
            cmbAuthors.ValueMember = "AuthorId";

            dgvBooks.DataSource = _context.Books
                .Include(b => b.Author)
                .Select(b => new
                {
                    b.BookId,
                    Kitab = b.Title,
                    Muellif = b.Author.FullName,
                    Qiymet = b.Price
                })
                .ToList();

            cmbLoanBooks.DataSource = _context.Books.ToList();
            cmbLoanBooks.DisplayMember = "Title";
            cmbLoanBooks.ValueMember = "BookId";

            cmbLoanMembers.DataSource = _context.Members.ToList();
            cmbLoanMembers.DisplayMember = "FullName";
            cmbLoanMembers.ValueMember = "MemberId";

            LoadLoans();
        }

        private void LoadLoans()
        {
            var query = _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsQueryable();

            if (chkOnlyUnreturned.Checked)
            {
                query = query.Where(l => l.ReturnDate == null);
            }

            dgvLoans.DataSource = query.Select(l => new
            {
                l.LoanId,
                Kitab = l.Book.Title,
                Uzv = l.Member.FullName,
                VerilmeTarixi = l.LoanDate,
                QaytarilmaTarixi = l.ReturnDate
            }).ToList();
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            try
            {
                _context.Books.Add(new Book
                {
                    Title = txtBookTitle.Text.Trim(),
                    Price = decimal.Parse(txtBookPrice.Text.Trim()),
                    AuthorId = Convert.ToInt32(cmbAuthors.SelectedValue)
                });
                _context.SaveChanges();

                txtBookTitle.Clear();
                txtBookPrice.Clear();
                LoadData();
                MessageBox.Show("Kitab əlavə olundu!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnLendBook_Click(object sender, EventArgs e)
        {
            try
            {
                int bookId = Convert.ToInt32(cmbLoanBooks.SelectedValue);
                if (_context.Loans.Any(l => l.BookId == bookId && l.ReturnDate == null))
                {
                    MessageBox.Show("Bu kitab hazırda icarədədir!");
                    return;
                }

                _context.Loans.Add(new Loan
                {
                    BookId = bookId,
                    MemberId = Convert.ToInt32(cmbLoanMembers.SelectedValue),
                    LoanDate = DateTime.Now,
                    ReturnDate = null
                });
                _context.SaveChanges();

                LoadLoans();
                MessageBox.Show("Kitab icarəyə verildi!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLoans.CurrentRow == null) return;
                int loanId = Convert.ToInt32(dgvLoans.CurrentRow.Cells["LoanId"].Value);

                var loan = _context.Loans.Find(loanId);
                if (loan != null && loan.ReturnDate == null)
                {
                    loan.ReturnDate = DateTime.Now;
                    _context.SaveChanges();
                    LoadLoans();
                    MessageBox.Show("Kitab geri qaytarıldı!");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void chkOnlyUnreturned_CheckedChanged(object sender, EventArgs e)
        {
            LoadLoans();
        }
    }
}