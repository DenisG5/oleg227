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
    public partial class EditBookForm : Form
    {
        private Book _book;
        private bool _isNewBook;

        // Конструктор для создания новой книги
        public EditBookForm()
        {
            InitializeComponent();
            _book = new Book();
            _isNewBook = true;
            this.Text = "Добавление новой книги";
        }
        public EditBookForm(Book book)
        {
            InitializeComponent();
            _book = book;
            _isNewBook = false;
            this.Text = "Редактирование книги";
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

        private void EditBookForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            {
                if (!ValidateFields())
                    return;

                try
                {
                    // Заполняем объект книги данными из формы
                    _book.Title = txtTitle.Text.Trim();
                    _book.Author = txtAuthor.Text.Trim();
                    _book.Year = int.Parse(txtYear.Text);
                    _book.ISBN = txtISBN.Text.Trim();
                    _book.TotalCopies = int.Parse(numTotalCopies.Text);

                    // Если это новая книга, устанавливаем доступные копии равными общему количеству
                    if (_isNewBook)
                    {
                        _book.AvailableCopies = _book.TotalCopies;
                    }
                    else
                    {
                        // При редактировании проверяем, чтобы доступных копий не было больше общего количества
                        int newAvailableCopies = int.Parse(numAvailableCopies.Text);
                        if (newAvailableCopies > _book.TotalCopies)
                        {
                            MessageBox.Show("Доступных копий не может быть больше общего количества!",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            numAvailableCopies.Focus();
                            return;
                        }
                        _book.AvailableCopies = newAvailableCopies;
                    }

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateFields()
        {
            // Проверка названия
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название книги!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            // Проверка автора
            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Введите автора книги!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAuthor.Focus();
                return false;
            }

            // Проверка года
            if (!int.TryParse(txtYear.Text, out int year) || year < 1000 || year > DateTime.Now.Year)
            {
                MessageBox.Show($"Введите корректный год (1000-{DateTime.Now.Year})!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtYear.Focus();
                return false;
            }

            // Проверка ISBN (необязательное поле, но если заполнено - проверяем формат)
            if (!string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                string isbn = txtISBN.Text.Trim();
                // Простая проверка формата ISBN (можно усложнить при необходимости)
                if (!System.Text.RegularExpressions.Regex.IsMatch(isbn, @"^(97(8|9))?\d{9}(\d|X)$")
                    && !isbn.Contains("-"))
                {
                    MessageBox.Show("Формат ISBN не распознан. Проверьте ввод!",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            // Проверка общего количества
            if (!int.TryParse(numTotalCopies.Text, out int totalCopies) || totalCopies < 1)
            {
                MessageBox.Show("Введите корректное количество копий (минимум 1)!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numTotalCopies.Focus();
                return false;
            }

            // Для существующей книги проверяем доступные копии
            if (!_isNewBook)
            {
                if (!int.TryParse(numAvailableCopies.Text, out int availableCopies) || availableCopies < 0)
                {
                    MessageBox.Show("Введите корректное количество доступных копий (0 или больше)!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numAvailableCopies.Focus();
                    return false;
                }
            }

            return true;
        }

        internal Book GetBook()
        {
            return _book;
        }
    }
}
