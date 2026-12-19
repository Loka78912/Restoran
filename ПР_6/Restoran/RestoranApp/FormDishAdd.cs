using System;
using System.Windows.Forms;
using Restoran;
using Restoran.Models;

namespace RestoranApp
{
    public partial class FormDishAdd : Form
    {
        private readonly RestaurantContext _context;

        public FormDishAdd(RestaurantContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void FormDishAdd_Load(object sender, EventArgs e)
        {
            comboBoxCategory.Items.AddRange(new object[] { "Салаты", "Супы", "Горячие блюда", "Десерты", "Напитки" });
            comboBoxCategory.SelectedIndex = 0;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите название блюда!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var newDish = new Dish
                {
                    Name = textBoxName.Text.Trim(),
                    Description = textBoxDescription.Text.Trim(),
                    Category = comboBoxCategory.SelectedItem.ToString(),
                    Price = numericUpDownPrice.Value
                };

                _context.Dishes.Add(newDish);
                _context.SaveChanges();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении блюда: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void label4_Click(object sender, EventArgs e) { }
    }
}
