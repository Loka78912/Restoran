using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FastReport;
using FastReport.Export.PdfSimple;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.WinForms;
using Microsoft.EntityFrameworkCore;
using Restoran;
using Restoran.Models;

namespace RestoranApp
{
    public partial class FormMain : Form
    {
        private readonly RestaurantContext _context;

        public FormMain()
        {
            InitializeComponent();
            _context = new RestaurantContext();
            SetupAdditionalTabControls();
        }

        private void SetupAdditionalTabControls()
        {
            // Пункт меню «Аналитика» (для ПР № 5)
            var analyticsMenuItem = new ToolStripMenuItem("Аналитика");
            var openChartsItem = new ToolStripMenuItem("Диаграммы продаж и меню");
            openChartsItem.Click += (s, e) => new FormCharts(_context).ShowDialog();
            analyticsMenuItem.DropDownItems.Add(openChartsItem);
            menuStrip1.Items.Insert(1, analyticsMenuItem);

            // Пункт меню «Отчёты» (для ПР № 6)
            var reportsMenuItem = new ToolStripMenuItem("Отчёты");
            var openReportItem = new ToolStripMenuItem("Сформировать отчёт по меню (PDF)");
            openReportItem.Click += (s, e) => new FormReport(_context).ShowDialog();
            reportsMenuItem.DropDownItems.Add(openReportItem);
            menuStrip1.Items.Insert(2, reportsMenuItem);

            // Вкладка «Сотрудники» (tabPage3)
            dataGridViewEmployees.Size = new Size(862, 396);

            var btnAddEmp = new Button { Text = "Добавить сотрудника", Location = new Point(8, 410), Size = new Size(170, 29) };
            var btnSaveEmp = new Button { Text = "Сохранить", Location = new Point(184, 410), Size = new Size(94, 29) };
            var btnDelEmp = new Button { Text = "Удалить", Location = new Point(284, 410), Size = new Size(94, 29) };

            btnAddEmp.Click += buttonAddEmployee_Click;
            btnSaveEmp.Click += buttonSaveEmployees_Click;
            btnDelEmp.Click += buttonDeleteEmployee_Click;

            tabPage3.Controls.AddRange(new Control[] { btnAddEmp, btnSaveEmp, btnDelEmp });

            // Вкладка «Заказы» (tabPage4)
            var btnAddOrd = new Button { Text = "Добавить заказ", Location = new Point(8, 410), Size = new Size(140, 29) };
            var btnSaveOrd = new Button { Text = "Сохранить", Location = new Point(154, 410), Size = new Size(94, 29) };
            var btnDelOrd = new Button { Text = "Удалить", Location = new Point(254, 410), Size = new Size(94, 29) };
            var btnChartsOrd = new Button { Text = "Диаграммы", Location = new Point(690, 410), Size = new Size(170, 29) };
            labelTotalRevenue.Location = new Point(370, 414);

            btnAddOrd.Click += buttonAddOrder_Click;
            btnSaveOrd.Click += buttonSaveOrders_Click;
            btnDelOrd.Click += buttonDeleteOrder_Click;
            btnChartsOrd.Click += (s, e) => new FormCharts(_context).ShowDialog();

            tabPage4.Controls.AddRange(new Control[] { btnAddOrd, btnSaveOrd, btnDelOrd, btnChartsOrd });
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            _context.Database.EnsureCreated();
            SeedInitialDataIfEmpty();

            comboBoxFilterCategory.Items.AddRange(new object[] { "Все категории", "Салаты", "Супы", "Горячие блюда", "Десерты", "Напитки" });
            comboBoxFilterCategory.SelectedIndex = 0;

            LoadAllData();
        }

        private void SeedInitialDataIfEmpty()
        {
            if (!_context.Employees.Any())
            {
                _context.Employees.AddRange(
                    new Employee { Name = "Иван", LastName = "Соколов", Patronymic = "Андреевич", Post = "Официант", Number = "+7 (900) 111-22-33" },
                    new Employee { Name = "Мария", LastName = "Волкова", Patronymic = "Сергеевна", Post = "Старший официант", Number = "+7 (900) 444-55-66" }
                );
                _context.SaveChanges();
            }

            if (!_context.Dishes.Any())
            {
                _context.Dishes.AddRange(
                    new Dish { Name = "Цезарь с курицей", Description = "Классический салат с соусом цезарь", Category = "Салаты", Price = 450 },
                    new Dish { Name = "Борщ украинский", Description = "Подается со сметаной и пампушками", Category = "Супы", Price = 380 },
                    new Dish { Name = "Стейк Рибай", Description = "Мраморная говядина прожарки Medium", Category = "Горячие блюда", Price = 1650 },
                    new Dish { Name = "Чизкейк Нью-Йорк", Description = "Нежный сливочный десерт", Category = "Десерты", Price = 320 }
                );
                _context.SaveChanges();
            }
        }

        private void LoadAllData()
        {
            LoadDishes();
            LoadVisitors();
            LoadEmployees();
            LoadOrders();
            CalculateTotalOrders();
        }

        private void LoadDishes()
        {
            dataGridViewDishes.DataSource = _context.Dishes.ToList();
            if (dataGridViewDishes.Columns["Orders"] != null)
                dataGridViewDishes.Columns["Orders"].Visible = false;
        }

        private void LoadVisitors()
        {
            dataGridViewVisitors.DataSource = _context.Visitors.ToList();
            if (dataGridViewVisitors.Columns["Employee"] != null)
                dataGridViewVisitors.Columns["Employee"].Visible = false;
            if (dataGridViewVisitors.Columns["Orders"] != null)
                dataGridViewVisitors.Columns["Orders"].Visible = false;
        }

        private void LoadEmployees()
        {
            dataGridViewEmployees.DataSource = _context.Employees.ToList();
            if (dataGridViewEmployees.Columns["Visitors"] != null)
                dataGridViewEmployees.Columns["Visitors"].Visible = false;
        }

        private void LoadOrders()
        {
            dataGridViewOrders.DataSource = _context.Orders.ToList();
            if (dataGridViewOrders.Columns["Id"] != null)
                dataGridViewOrders.Columns["Id"].Visible = false;
            if (dataGridViewOrders.Columns["Visitor"] != null)
                dataGridViewOrders.Columns["Visitor"].Visible = false;
            if (dataGridViewOrders.Columns["Dish"] != null)
                dataGridViewOrders.Columns["Dish"].Visible = false;

            if (dataGridViewOrders.Columns["CategoryId"] != null)
                dataGridViewOrders.Columns["CategoryId"].HeaderText = "ID посетителя";
            if (dataGridViewOrders.Columns["DishId"] != null)
                dataGridViewOrders.Columns["DishId"].HeaderText = "ID блюда";
            if (dataGridViewOrders.Columns["Quantity"] != null)
                dataGridViewOrders.Columns["Quantity"].HeaderText = "Количество";
        }

        private void CalculateTotalOrders()
        {
            decimal total = _context.Orders
                .Include(o => o.Dish)
                .ToList()
                .Sum(o => (o.Dish?.Price ?? 0) * o.Quantity);

            labelTotalRevenue.Text = $"Общая сумма заказов: {total} руб.";
        }

        // --- БЛЮДА ---
        private void buttonAddDish_Click(object sender, EventArgs e)
        {
            var form = new FormDishAdd(_context);
            if (form.ShowDialog() == DialogResult.OK)
                LoadDishes();
        }

        private void buttonDeleteDish_Click(object sender, EventArgs e)
        {
            if (dataGridViewDishes.CurrentRow?.DataBoundItem is Dish selectedDish)
            {
                if (MessageBox.Show($"Удалить блюдо «{selectedDish.Name}»?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        _context.Dishes.Remove(selectedDish);
                        _context.SaveChanges();
                        LoadDishes();
                        CalculateTotalOrders();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void buttonSaveDishes_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewDishes.EndEdit();
                _context.SaveChanges();
                CalculateTotalOrders();
                MessageBox.Show("Изменения в таблице блюд сохранены в БД!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSearchDish_Click(object sender, EventArgs e)
        {
            string query = textBoxSearchDish.Text.Trim();
            string category = comboBoxFilterCategory.SelectedItem?.ToString();

            var dishesQuery = _context.Dishes.AsQueryable();

            if (!string.IsNullOrEmpty(query))
                dishesQuery = dishesQuery.Where(d => d.Name.Contains(query));

            if (!string.IsNullOrEmpty(category) && category != "Все категории")
                dishesQuery = dishesQuery.Where(d => d.Category == category);

            dataGridViewDishes.DataSource = dishesQuery.ToList();
        }

        private void buttonResetDish_Click(object sender, EventArgs e)
        {
            textBoxSearchDish.Clear();
            comboBoxFilterCategory.SelectedIndex = 0;
            LoadDishes();
        }

        // --- ПОСЕТИТЕЛИ ---
        private void buttonAddVisitor_Click(object sender, EventArgs e)
        {
            var form = new FormVisitorAdd(_context);
            if (form.ShowDialog() == DialogResult.OK)
                LoadVisitors();
        }

        private void buttonDeleteVisitor_Click(object sender, EventArgs e)
        {
            if (dataGridViewVisitors.CurrentRow?.DataBoundItem is Category selectedVisitor)
            {
                if (MessageBox.Show($"Удалить посетителя {selectedVisitor.LastName}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        _context.Visitors.Remove(selectedVisitor);
                        _context.SaveChanges();
                        LoadVisitors();
                        LoadOrders();
                        CalculateTotalOrders();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void buttonSaveVisitors_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewVisitors.EndEdit();
                _context.SaveChanges();
                MessageBox.Show("Данные о посетителях сохранены в БД!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- СОТРУДНИКИ ---
        private void buttonAddEmployee_Click(object? sender, EventArgs e)
        {
            var form = new FormEmployeeAdd(_context);
            if (form.ShowDialog() == DialogResult.OK)
                LoadEmployees();
        }

        private void buttonSaveEmployees_Click(object? sender, EventArgs e)
        {
            try
            {
                dataGridViewEmployees.EndEdit();
                _context.SaveChanges();
                MessageBox.Show("Данные о сотрудниках сохранены в БД!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeleteEmployee_Click(object? sender, EventArgs e)
        {
            if (dataGridViewEmployees.CurrentRow?.DataBoundItem is Employee selectedEmp)
            {
                if (MessageBox.Show($"Удалить сотрудника {selectedEmp.LastName}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        _context.Employees.Remove(selectedEmp);
                        _context.SaveChanges();
                        LoadEmployees();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Нельзя удалить сотрудника, пока за ним закреплены посетители: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // --- ЗАКАЗЫ ---
        private void buttonAddOrder_Click(object? sender, EventArgs e)
        {
            var form = new FormOrderAdd(_context);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
                CalculateTotalOrders();
            }
        }

        private void buttonSaveOrders_Click(object? sender, EventArgs e)
        {
            try
            {
                dataGridViewOrders.EndEdit();
                _context.SaveChanges();
                CalculateTotalOrders();
                MessageBox.Show("Данные о заказах сохранены в БД!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeleteOrder_Click(object? sender, EventArgs e)
        {
            if (dataGridViewOrders.CurrentRow?.DataBoundItem is OrderItem selectedOrder)
            {
                if (MessageBox.Show("Удалить выбранную позицию заказа?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        _context.Orders.Remove(selectedOrder);
                        _context.SaveChanges();
                        LoadOrders();
                        CalculateTotalOrders();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosing(e);
        }

        // Заглушки событий
        private void tabPage1_Click(object sender, EventArgs e) { }
        private void tabPage2_Click(object sender, EventArgs e) { }
        private void textBoxSearchDish_TextChanged(object sender, EventArgs e) { }
        private void labelTotalRevenue_Click(object sender, EventArgs e) { }
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }
        private void файлToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void справкаToolStripMenuItem_Click(object sender, EventArgs e) { }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormAbout().ShowDialog();
        }
    }

    // --- ФОРМА ФОРМИРОВАНИЯ PDF-ОТЧЁТА (ПРАКТИЧЕСКАЯ РАБОТА № 6) ---
    public class FormReport : Form
    {
        private readonly RestaurantContext _context;
        private readonly ComboBox comboBoxCategory;

        public FormReport(RestaurantContext context)
        {
            _context = context;
            Text = "Формирование отчёта по меню (FastReport PDF)";
            Size = new Size(400, 190);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Controls.Add(new Label
            {
                Text = "Выберите категорию блюд:",
                Location = new Point(20, 22),
                AutoSize = true
            });

            comboBoxCategory = new ComboBox
            {
                Location = new Point(20, 48),
                Width = 340,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var btnGenerate = new Button
            {
                Text = "Сформировать отчёт (PDF)",
                Location = new Point(20, 95),
                Width = 210,
                Height = 32
            };
            btnGenerate.Click += BtnGenerate_Click;

            var btnClose = new Button
            {
                Text = "Закрыть",
                Location = new Point(245, 95),
                Width = 115,
                Height = 32
            };
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { comboBoxCategory, btnGenerate, btnClose });
            Load += FormReport_Load;
        }

        private void FormReport_Load(object? sender, EventArgs e)
        {
            var categories = _context.Dishes
                .Select(d => d.Category)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            if (categories.Count == 0)
            {
                categories.AddRange(new[] { "Салаты", "Супы", "Горячие блюда", "Десерты", "Напитки" });
            }

            comboBoxCategory.DataSource = categories;
        }

        private void BtnGenerate_Click(object? sender, EventArgs e)
        {
            if (comboBoxCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию блюд!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedCategory = comboBoxCategory.SelectedItem.ToString()!;

            var dishes = _context.Dishes
                .Where(d => d.Category == selectedCategory)
                .Select(d => new
                {
                    d.Id,
                    d.Name,
                    Description = string.IsNullOrWhiteSpace(d.Description) ? "-" : d.Description,
                    Price = d.Price.ToString("N2")
                })
                .ToList();

            if (dishes.Count == 0)
            {
                MessageBox.Show($"В категории «{selectedCategory}» пока нет блюд.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dishes.frx");
                if (!File.Exists(templatePath))
                {
                    MessageBox.Show("Не найден файл шаблона dishes.frx рядом с программой!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using Report report = new();
                report.Load(templatePath);
                report.RegisterData(dishes, "Dishes");
                report.SetParameterValue("CategoryName", selectedCategory);

                report.Prepare();

                PDFSimpleExport pdfExport = new();
                string pdfDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pdf");
                Directory.CreateDirectory(pdfDirectory);

                string pdfPath = Path.Combine(pdfDirectory, $"{DateTime.Now:yyyy-MM-dd_HH_mm_ss}_menu_{selectedCategory}.pdf");
                pdfExport.Export(report, pdfPath);

                MessageBox.Show("PDF-отчёт успешно сформирован:\n" + pdfPath, "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ProcessStartInfo startInfo = new()
                {
                    FileName = "explorer.exe"
                };
                startInfo.ArgumentList.Add(pdfDirectory);
                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при формировании отчёта: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // --- ФОРМА АНАЛИЗА ДАННЫХ И ДИАГРАММ (ПРАКТИЧЕСКАЯ РАБОТА № 5) ---
    public class FormCharts : Form
    {
        private readonly RestaurantContext _context;
        private readonly CartesianChart chartOrdersByDish;
        private readonly PieChart chartDishesByCategory;

        public FormCharts(RestaurantContext context)
        {
            _context = context;
            Text = "Аналитика продаж и меню ресторана (LiveCharts2)";
            Size = new Size(1050, 560);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            var lblLeft = new Label
            {
                Text = "Количество заказанных порций по блюдам",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            chartOrdersByDish = new CartesianChart
            {
                Location = new Point(20, 45),
                Size = new Size(540, 420)
            };

            var lblRight = new Label
            {
                Text = "Распределение блюд меню по категориям",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(580, 15),
                AutoSize = true
            };

            chartDishesByCategory = new PieChart
            {
                Location = new Point(580, 45),
                Size = new Size(430, 420),
                LegendPosition = LegendPosition.Bottom
            };

            var btnRefresh = new Button
            {
                Text = "Обновить данные",
                Location = new Point(20, 478),
                Size = new Size(150, 30)
            };
            btnRefresh.Click += (s, e) => LoadChartsData();

            var btnClose = new Button
            {
                Text = "Закрыть",
                Location = new Point(910, 478),
                Size = new Size(100, 30)
            };
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                lblLeft, chartOrdersByDish,
                lblRight, chartDishesByCategory,
                btnRefresh, btnClose
            });

            Load += (s, e) => LoadChartsData();
        }

        private void LoadChartsData()
        {
            var orderData = _context.Orders
                .GroupBy(o => o.DishId)
                .Select(g => new
                {
                    DishId = g.Key,
                    TotalQuantity = g.Sum(x => x.Quantity)
                })
                .ToList();

            var dishes = _context.Dishes
                .OrderBy(d => d.Name)
                .ToList();

            var dishNames = dishes.Select(d => d.Name).ToList();
            var dishQuantities = dishes
                .Select(d => (double)(orderData.FirstOrDefault(x => x.DishId == d.Id)?.TotalQuantity ?? 0))
                .ToList();

            chartOrdersByDish.Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "Заказано порций",
                    Values = dishQuantities
                }
            };

            chartOrdersByDish.XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = dishNames,
                    LabelsRotation = 20
                }
            };

            chartOrdersByDish.YAxes = new Axis[]
            {
                new Axis
                {
                    Name = "Количество (шт.)",
                    MinLimit = 0
                }
            };

            var categoryData = _context.Dishes
                .GroupBy(d => d.Category)
                .Select(g => new
                {
                    CategoryName = string.IsNullOrWhiteSpace(g.Key) ? "Без категории" : g.Key,
                    Count = g.Count()
                })
                .ToList();

            chartDishesByCategory.Series = categoryData
                .Select(c => new PieSeries<double>
                {
                    Name = c.CategoryName,
                    Values = new[] { (double)c.Count }
                })
                .ToArray();
        }
    }

    // --- ОКНО ДОБАВЛЕНИЯ СОТРУДНИКА ---
    public class FormEmployeeAdd : Form
    {
        private readonly RestaurantContext _context;
        private TextBox textBoxLastName, textBoxName, textBoxPatronymic, textBoxPost, textBoxNumber;

        public FormEmployeeAdd(RestaurantContext context)
        {
            _context = context;
            Text = "Новый сотрудник";
            Size = new Size(340, 290);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Controls.Add(new Label { Text = "Фамилия:", Location = new Point(15, 20), AutoSize = true });
            textBoxLastName = new TextBox { Location = new Point(120, 17), Width = 180 };

            Controls.Add(new Label { Text = "Имя:", Location = new Point(15, 55), AutoSize = true });
            textBoxName = new TextBox { Location = new Point(120, 52), Width = 180 };

            Controls.Add(new Label { Text = "Отчество:", Location = new Point(15, 90), AutoSize = true });
            textBoxPatronymic = new TextBox { Location = new Point(120, 87), Width = 180 };

            Controls.Add(new Label { Text = "Должность:", Location = new Point(15, 125), AutoSize = true });
            textBoxPost = new TextBox { Location = new Point(120, 122), Width = 180, Text = "Официант" };

            Controls.Add(new Label { Text = "Телефон:", Location = new Point(15, 160), AutoSize = true });
            textBoxNumber = new TextBox { Location = new Point(120, 157), Width = 180 };

            var btnSave = new Button { Text = "Сохранить", Location = new Point(120, 200), Width = 85 };
            var btnCancel = new Button { Text = "Отмена", Location = new Point(215, 200), Width = 85 };

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { textBoxLastName, textBoxName, textBoxPatronymic, textBoxPost, textBoxNumber, btnSave, btnCancel });
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxLastName.Text) || string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите фамилию и имя сотрудника!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _context.Employees.Add(new Employee
                {
                    LastName = textBoxLastName.Text.Trim(),
                    Name = textBoxName.Text.Trim(),
                    Patronymic = textBoxPatronymic.Text.Trim(),
                    Post = textBoxPost.Text.Trim(),
                    Number = textBoxNumber.Text.Trim()
                });
                _context.SaveChanges();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // --- ОКНО ДОБАВЛЕНИЯ ЗАКАЗА ---
    public class FormOrderAdd : Form
    {
        private readonly RestaurantContext _context;
        private ComboBox comboBoxVisitor, comboBoxDish;
        private NumericUpDown numericQuantity;

        public FormOrderAdd(RestaurantContext context)
        {
            _context = context;
            Text = "Добавить позицию в заказ";
            Size = new Size(360, 220);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Controls.Add(new Label { Text = "Посетитель:", Location = new Point(15, 22), AutoSize = true });
            comboBoxVisitor = new ComboBox { Location = new Point(115, 19), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };

            Controls.Add(new Label { Text = "Блюдо:", Location = new Point(15, 62), AutoSize = true });
            comboBoxDish = new ComboBox { Location = new Point(115, 59), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };

            Controls.Add(new Label { Text = "Количество:", Location = new Point(15, 102), AutoSize = true });
            numericQuantity = new NumericUpDown { Location = new Point(115, 99), Width = 80, Minimum = 1, Maximum = 50, Value = 1 };

            var btnSave = new Button { Text = "Добавить", Location = new Point(145, 140), Width = 85 };
            var btnCancel = new Button { Text = "Отмена", Location = new Point(240, 140), Width = 85 };

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { comboBoxVisitor, comboBoxDish, numericQuantity, btnSave, btnCancel });
            Load += FormOrderAdd_Load;
        }

        private void FormOrderAdd_Load(object? sender, EventArgs e)
        {
            var visitors = _context.Visitors
                .Select(v => new { v.Id, Info = $"{v.LastName} {v.Name} (Стол №{v.TableNumber})" })
                .ToList();
            comboBoxVisitor.DataSource = visitors;
            comboBoxVisitor.DisplayMember = "Info";
            comboBoxVisitor.ValueMember = "Id";

            var dishes = _context.Dishes
                .Select(d => new { d.Id, Info = $"{d.Name} — {d.Price} руб." })
                .ToList();
            comboBoxDish.DataSource = dishes;
            comboBoxDish.DisplayMember = "Info";
            comboBoxDish.ValueMember = "Id";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (comboBoxVisitor.SelectedValue == null || comboBoxDish.SelectedValue == null)
            {
                MessageBox.Show("Сначала добавьте хотя бы одного посетителя и блюдо!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _context.Orders.Add(new OrderItem
                {
                    CategoryId = (int)comboBoxVisitor.SelectedValue,
                    DishId = (int)comboBoxDish.SelectedValue,
                    Quantity = (int)numericQuantity.Value
                });
                _context.SaveChanges();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении заказа: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
