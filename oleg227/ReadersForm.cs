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
    public partial class ReadersForm : Form
    {
        private LibraryRepository _repository;

        public ReadersForm()
        {
            InitializeComponent();
            _repository = new LibraryRepository();
            LoadReaders();
        }
        private void LoadReaders()
        {
            try
            {
                var readers = _repository.GetAllReaders();
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = readers;

                // Настройка отображения колонок
                SetupDataGridViewColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке читателей: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SetupDataGridViewColumns()
        {
            if (dataGridView1.Columns.Count > 0)
            {
                // Настройка заголовков
                if (dataGridView1.Columns["Id"] != null)
                {
                    dataGridView1.Columns["Id"].HeaderText = "ID";
                    dataGridView1.Columns["Id"].Width = 50;
                }

                if (dataGridView1.Columns["FullName"] != null)
                {
                    dataGridView1.Columns["FullName"].HeaderText = "ФИО";
                    dataGridView1.Columns["FullName"].Width = 250;
                }

                if (dataGridView1.Columns["Phone"] != null)
                {
                    dataGridView1.Columns["Phone"].HeaderText = "Телефон";
                    dataGridView1.Columns["Phone"].Width = 150;
                }

                if (dataGridView1.Columns["RegistrationDate"] != null)
                {
                    dataGridView1.Columns["RegistrationDate"].HeaderText = "Дата регистрации";
                    dataGridView1.Columns["RegistrationDate"].Width = 150;
                    dataGridView1.Columns["RegistrationDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
            }
        }


        private void ReadersForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libraryDBDataSet2.Readers". При необходимости она может быть перемещена или удалена.
            this.readersTableAdapter1.Fill(this.libraryDBDataSet2.Readers);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            {
                using (var addForm = new AddReaderForm())
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        var reader = addForm.GetReader();
                        _repository.AddReader(reader);
                        LoadReaders();
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    var reader = (Reader)dataGridView1.SelectedRows[0].DataBoundItem;
                    using (var editForm = new EditReaderForm(reader))
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            _repository.UpdateReader((Reader)editForm.GetReader());
                            LoadReaders();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Выберите читателя для редактирования!",
                        "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    var reader = (Reader)dataGridView1.SelectedRows[0].DataBoundItem;

                    // Проверяем, есть ли у читателя активные выдачи
                    if (_repository.HasActiveLoans(reader.Id))
                    {
                        MessageBox.Show("Нельзя удалить читателя с активными выдачами!",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (MessageBox.Show($"Удалить читателя '{reader.FullName}'?",
                        "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _repository.DeleteReader(reader.Id);
                        LoadReaders();
                    }
                }
                else
                {
                    MessageBox.Show("Выберите читателя для удаления!",
                        "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
             private void ReadersForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _repository?.Dispose();
        }
    }
}
