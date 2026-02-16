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
    public partial class EditReaderForm : Form
    {
        private Reader _reader;
        private bool _isNewReader;

        // Конструктор для создания нового читателя
        public EditReaderForm()
        {
            InitializeComponent();
            _reader = new Reader();
            _isNewReader = true;
            this.Text = "Добавление нового читателя";
        }
        // Конструктор для редактирования существующего читателя
        public EditReaderForm(Reader reader)
        {
            InitializeComponent();
            _reader = reader;
            _isNewReader = false;
            this.Text = "Редактирование данных читателя";
            FillFields();
        }
        private void FillFields()
        {
            txtFullName.Text = _reader.FullName;
            txtPhone.Text = _reader.Phone;
            lblRegistrationDate.Text = $"Дата регистрации: {_reader.RegistrationDate:dd.MM.yyyy}";

            // Для существующего читателя показываем ID
            if (!_isNewReader)
            {
            }
        }

        internal object GetReader()
        {
            return _reader;
        }

        private void EditReaderForm_Load(object sender, EventArgs e)
        {
            {
                if (_isNewReader)
                {
                    lblRegistrationDate.Text = $"Дата регистрации: {DateTime.Now:dd.MM.yyyy}";
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblRegistrationDate_Click(object sender, EventArgs e)
        {

        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!ValidateFields())
                return;

            try
            {
                // Заполняем объект читателя данными из формы
                _reader.FullName = txtFullName.Text.Trim();
                _reader.Phone = txtPhone.Text.Trim();

                // Если это новый читатель, устанавливаем дату регистрации
                if (_isNewReader)
                {
                    _reader.RegistrationDate = DateTime.Now;
                }
                // Для существующего читателя дату регистрации не меняем

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool ValidateFields()
        {
            // Проверка ФИО
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО читателя!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            // Проверка ФИО на минимальную длину
            if (txtFullName.Text.Trim().Length < 5)
            {
                MessageBox.Show("ФИО должно содержать минимум 5 символов!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            // Проверка ФИО на максимальную длину
            if (txtFullName.Text.Trim().Length > 100)
            {
                MessageBox.Show("ФИО не должно превышать 100 символов!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            // Проверка телефона (необязательное поле)
            if (!string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                string phone = txtPhone.Text.Trim();

                // Проверка минимальной длины телефона
                if (phone.Length < 10)
                {
                    MessageBox.Show("Телефон должен содержать минимум 10 символов!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    return false;
                }

                // Проверка максимальной длины телефона
                if (phone.Length > 20)
                {
                    MessageBox.Show("Телефон не должен превышать 20 символов!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    return false;
                }

                // Проверка формата телефона
                if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^[\+\-\d\s\(\)]+$"))
                {
                    DialogResult result = MessageBox.Show(
                        "Формат телефона может быть некорректным. Разрешены только цифры, +, -, пробелы и скобки.\n\nПродолжить сохранение?",
                        "Предупреждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.No)
                    {
                        txtPhone.Focus();
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
