using oleg227;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using tests.Data;

namespace tests.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Инициализируем БД при запуске
            DatabaseHelper.InitializeDatabase();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
this.Close();
        }

        private void btnBooks_Click_1(object sender, EventArgs e)
        {
            {
                var form = new BooksForm();
                form.ShowDialog();
            }
        }

        private void ReadersForm_Click(object sender, EventArgs e)
        {
            {
                var form = new ReadersForm();
                form.ShowDialog();
            }
        }

        private void IssueBookForm_Click(object sender, EventArgs e)
        {
            {
                var form = new IssueBookForm();
                form.ShowDialog();
            }
        }

        private void ReturnBookForm_Click(object sender, EventArgs e)
        {
            {
                var form = new ReturnBookForm();
                form.ShowDialog();
            }
        }

        private void btnReports_Click_1(object sender, EventArgs e)
        {
            {
                using (var repository = new LibraryRepository())
                {
                    string report = "Статистика библиотеки:\n\n";

                    var books = repository.GetAllBooks();
                    report += $"Всего книг: {books.Count}\n";
                    report += $"Доступно для выдачи: {books.Sum(b => b.AvailableCopies)}\n\n";

                    var activeLoans = repository.GetActiveLoans();
                    report += $"Выдано книг: {activeLoans.Count}\n";

                    var overdueLoans = repository.GetOverdueLoans();
                    report += $"Просрочено: {overdueLoans.Count}\n\n";

                    var readers = repository.GetAllReaders();
                    report += $"Зарегистрировано читателей: {readers.Count}";

                    MessageBox.Show(report, "Отчет");
                }
            }
        }
    }
}
