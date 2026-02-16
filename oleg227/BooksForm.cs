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
using tests.Models;

namespace oleg227
{
    public partial class BooksForm : Form
    {
        private LibraryRepository _repository;

        public BooksForm()
        {
            InitializeComponent();  
            _repository = new LibraryRepository();
        }

        private void LoadBooks()
        {
            {
                // Проверяем, что dataGridView1 не null перед использованием
                if (dataGridView1 != null)
                {
                    dataGridView1.DataSource = null; // Очищаем перед установкой нового источника
                    dataGridView1.DataSource = _repository.GetAllBooks();

                    // Настройка отображения колонок (опционально)
                    SetupDataGridViewColumns();
                }
            }
        }

        private void SetupDataGridViewColumns()
        {
            // Настройка заголовков колонок
            if (dataGridView1.Columns.Count > 0)
            {
                if (dataGridView1.Columns["Id"] != null)
                    dataGridView1.Columns["Id"].HeaderText = "ID";

                if (dataGridView1.Columns["Title"] != null)
                    dataGridView1.Columns["Title"].HeaderText = "Название";

                if (dataGridView1.Columns["Author"] != null)
                    dataGridView1.Columns["Author"].HeaderText = "Автор";

                if (dataGridView1.Columns["Year"] != null)
                    dataGridView1.Columns["Year"].HeaderText = "Год";

                if (dataGridView1.Columns["ISBN"] != null)
                    dataGridView1.Columns["ISBN"].HeaderText = "ISBN";

                if (dataGridView1.Columns["TotalCopies"] != null)
                    dataGridView1.Columns["TotalCopies"].HeaderText = "Всего копий";

                if (dataGridView1.Columns["AvailableCopies"] != null)
                    dataGridView1.Columns["AvailableCopies"].HeaderText = "Доступно";
            }
        }

        private void BooksForm_Load(object sender, EventArgs e)
        {
            LoadBooks();
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libraryDBDataSet.Books". При необходимости она может быть перемещена или удалена.
            this.booksTableAdapter.Fill(this.libraryDBDataSet.Books);

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            {
                using (var addForm = new AddBookForm())
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        var book = addForm.GetBook();
                        _repository.AddBook(book);
                        LoadBooks();
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    var book = (Book)dataGridView1.SelectedRows[0].DataBoundItem;
                    using (var editForm = new EditBookForm(book))
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            _repository.UpdateBook(editForm.GetBook());
                            LoadBooks();
                        }
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    var book = (Book)dataGridView1.SelectedRows[0].DataBoundItem;
                    if (MessageBox.Show($"Удалить книгу '{book.Title}'?", "Подтверждение",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _repository.DeleteBook(book.Id);
                        LoadBooks();
                    }
                }
            }
        }
 private void BooksForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _repository?.Dispose();
        }
    }
}

