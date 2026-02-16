using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tests.Models;

namespace oleg227
{
    public partial class AddBookForm : Form
    {
        private Book _book;

        public AddBookForm()
        {
            InitializeComponent();
            _book = new Book();
        }

        public AddBookForm(Book book)
        {
            InitializeComponent();
            _book = book;
            FillFields();
        }

        private void FillFields()
        {
            txtTitle.Text = _book.Title;
            txtAuthor.Text = _book.Author;
            txtYear.Text = _book.Year.ToString();
            txtISBN.Text = _book.ISBN;
            numTotalCopies.Value = _book.TotalCopies;
            numAvailableCopies.Value = _book.AvailableCopies;
        }


        private void AddBookForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            {
                if (ValidateInput())
                {
                    _book.Title = txtTitle.Text;
                    _book.Author = txtAuthor.Text;
                    _book.Year = int.Parse(txtYear.Text);
                    _book.ISBN = txtISBN.Text;
                    _book.TotalCopies = (int)numTotalCopies.Value;
                    _book.AvailableCopies = (int)numAvailableCopies.Value;

                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
        }
private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название книги");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Введите автора");
                return false;
            }

            if (!int.TryParse(txtYear.Text, out int year) || year < 1000 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Введите корректный год издания");
                return false;
            }

            return true;
        }

        public Book GetBook() => _book;
    }
}

