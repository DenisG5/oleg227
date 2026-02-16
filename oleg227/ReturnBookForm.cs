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
    public partial class ReturnBookForm : Form
    {
        private LibraryRepository _repository;

        public ReturnBookForm()
        {
            InitializeComponent();
            _repository = new LibraryRepository();
            LoadActiveLoans();
        }
        private void LoadActiveLoans()
        {
            try
            {
                // Просто загружаем данные
                var activeLoans = _repository.GetActiveLoans();
                dataGridView1.DataSource = activeLoans;

                // Настраиваем существующие колонки
                if (dataGridView1.Columns.Count > 0)
                {
                    // Переименовываем заголовки
                    RenameColumnSafely("Id", "№");
                    RenameColumnSafely("BookId", "ID книги");
                    RenameColumnSafely("ReaderId", "ID читателя");
                    RenameColumnSafely("LoanDate", "Дата выдачи");
                    RenameColumnSafely("DueDate", "Срок возврата");
                    RenameColumnSafely("ReturnDate", "Дата возврата");

                    // Устанавливаем ширину и формат для дат
                    SetColumnFormatSafely("Дата выдачи", 130, "dd.MM.yyyy");
                    SetColumnFormatSafely("Срок возврата", 130, "dd.MM.yyyy");
                    SetColumnFormatSafely("Дата возврата", 130, "dd.MM.yyyy");

                    // Скрываем CreatedAt если есть
                    if (dataGridView1.Columns["CreatedAt"] != null)
                        dataGridView1.Columns["CreatedAt"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void RenameColumnSafely(string oldName, string newName)
        {
            if (dataGridView1.Columns[oldName] != null)
                dataGridView1.Columns[oldName].HeaderText = newName;
        }

        private void SetColumnFormatSafely(string columnHeader, int width, string format)
        {
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                if (col.HeaderText == columnHeader)
                {
                    col.Width = width;
                    col.DefaultCellStyle.Format = format;
                    break;
                }
            }
        }
        private void ReturnBookForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libraryDBDataSet4.Loans". При необходимости она может быть перемещена или удалена.
            this.loansTableAdapter1.Fill(this.libraryDBDataSet4.Loans);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libraryDBDataSet3.Loans". При необходимости она может быть перемещена или удалена.
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    var loan = (Loan)dataGridView1.SelectedRows[0].DataBoundItem;

                    if (_repository.ReturnBook(loan.Id))
                    {
                        MessageBox.Show("Книга возвращена");
                        LoadActiveLoans();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при возврате книги");
                    }
                }
            }
        }

        private void btnCheckOverdue_Click(object sender, EventArgs e)
        {
            {
                var overdueLoans = _repository.GetOverdueLoans();
                if (overdueLoans.Any())
                {
                    string message = "Просроченные книги:\n";
                    foreach (var loan in overdueLoans)
                    {
                        message += $"{loan.Book.Title} - {loan.Reader.FullName} (до {loan.DueDate:dd.MM.yyyy})\n";
                    }
                    MessageBox.Show(message, "Просрочки");
                }
                else
                {
                    MessageBox.Show("Просроченных книг нет");
                }
            }
        }
    }

}
