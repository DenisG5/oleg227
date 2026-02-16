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
    public partial class AddReaderForm : Form
    {
        private Reader _reader;

        public AddReaderForm()
        {
            InitializeComponent();
            _reader = new Reader();
            this.Text = "Добавление нового читателя";
        }


        internal Reader GetReader()
        {
            return _reader;
        }

        private void AddReaderForm_Load(object sender, EventArgs e)
        {
            // Устанавливаем текущую дату как дату регистрации по умолчанию
            lblRegistrationDate.Text = $"Дата регистрации: {DateTime.Now:dd.MM.yyyy}";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            {
                if (ValidateInput())
                {
                    _reader.FullName = txtFullName.Text.Trim();
                    _reader.Phone = txtPhone.Text.Trim();
                    _reader.RegistrationDate = DateTime.Now;

                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
        }
             private bool ValidateInput()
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

                // Простая проверка формата телефона (цифры, +, -, пробелы, скобки)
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
