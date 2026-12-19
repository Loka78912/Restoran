using System;
using System.Linq;
using System.Windows.Forms;
using Restoran;
using Restoran.Models;

namespace RestoranApp
{
    public partial class FormVisitorAdd : Form
    {
        private readonly RestaurantContext _context;

        public FormVisitorAdd(RestaurantContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void FormVisitorAdd_Load(object sender, EventArgs e)
        {
            comboBoxEmployee.DataSource = _context.Employees.ToList();
            comboBoxEmployee.DisplayMember = "LastName";
            comboBoxEmployee.ValueMember = "Id";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxLastName.Text) || string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Заполните имя и фамилию посетителя!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxEmployee.SelectedValue == null)
            {
                MessageBox.Show("Выберите официанта!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var newVisitor = new Category
                {
                    LastName = textBoxLastName.Text.Trim(),
                    Name = textBoxName.Text.Trim(),
                    Patronymic = textBoxPatronymic.Text.Trim(),
                    TableNumber = (int)numericUpDownTable.Value,
                    DateTime = dateTimePickerVisit.Value,
                    EmployeeId = (int)comboBoxEmployee.SelectedValue
                };

                _context.Visitors.Add(newVisitor);
                _context.SaveChanges();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении посетителя: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void label2_Click(object sender, EventArgs e) { }
    }
}
