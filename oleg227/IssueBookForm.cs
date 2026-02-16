using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tests.Data;

namespace oleg227
{
    public partial class IssueBookForm : Form
    {
        private LibraryRepository _repository;

        public IssueBookForm()
        {
            InitializeComponent();
            _repository = new LibraryRepository();
            LoadData();
        }

        private void LoadData()
        {
            // Загружаем доступные книги
            cmbBooks.DataSource = _repository.GetAvailableBooks();
            cmbBooks.DisplayMember = "Title";
            cmbBooks.ValueMember = "Id";

            // Загружаем читателей
            cmbReaders.DataSource = _repository.GetAllReaders();
            cmbReaders.DisplayMember = "FullName";
            cmbReaders.ValueMember = "Id";
        }


        private void IssueBookForm_Load(object sender, EventArgs e)
        {

        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            {
                if (cmbBooks.SelectedValue == null || cmbReaders.SelectedValue == null)
                {
                    MessageBox.Show("Выберите книгу и читателя");
                    return;
                }

                int bookId = (int)cmbBooks.SelectedValue;
                int readerId = (int)cmbReaders.SelectedValue;

                if (_repository.IssueBook(bookId, readerId))
                {
                    MessageBox.Show("Книга успешно выдана");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при выдаче книги");
                }
            }
        }
    }

}
