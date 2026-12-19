namespace RestoranApp
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControlMain = new TabControl();
            tabPage1 = new TabPage();
            buttonSaveDishes = new Button();
            buttonDeleteDish = new Button();
            buttonAddDish = new Button();
            groupBox1 = new GroupBox();
            buttonResetDish = new Button();
            buttonSearchDish = new Button();
            comboBoxFilterCategory = new ComboBox();
            label2 = new Label();
            textBoxSearchDish = new TextBox();
            label1 = new Label();
            dataGridViewDishes = new DataGridView();
            tabPage2 = new TabPage();
            buttonSaveVisitors = new Button();
            buttonDeleteVisitor = new Button();
            buttonAddVisitor = new Button();
            dataGridViewVisitors = new DataGridView();
            tabPage3 = new TabPage();
            dataGridViewEmployees = new DataGridView();
            tabPage4 = new TabPage();
            labelTotalRevenue = new Label();
            dataGridViewOrders = new DataGridView();
            файлToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            tabControlMain.SuspendLayout();
            tabPage1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDishes).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVisitors).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOrders).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPage1);
            tabControlMain.Controls.Add(tabPage2);
            tabControlMain.Controls.Add(tabPage3);
            tabControlMain.Controls.Add(tabPage4);
            tabControlMain.Location = new Point(0, 31);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(882, 475);
            tabControlMain.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(buttonSaveDishes);
            tabPage1.Controls.Add(buttonDeleteDish);
            tabPage1.Controls.Add(buttonAddDish);
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Controls.Add(dataGridViewDishes);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(874, 442);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Блюда";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // buttonSaveDishes
            // 
            buttonSaveDishes.Location = new Point(317, 410);
            buttonSaveDishes.Name = "buttonSaveDishes";
            buttonSaveDishes.Size = new Size(94, 29);
            buttonSaveDishes.TabIndex = 4;
            buttonSaveDishes.Text = "Сохранить";
            buttonSaveDishes.UseVisualStyleBackColor = true;
            buttonSaveDishes.Click += buttonSaveDishes_Click;
            // 
            // buttonDeleteDish
            // 
            buttonDeleteDish.Location = new Point(168, 410);
            buttonDeleteDish.Name = "buttonDeleteDish";
            buttonDeleteDish.Size = new Size(143, 29);
            buttonDeleteDish.TabIndex = 3;
            buttonDeleteDish.Text = "Удалить блюдо";
            buttonDeleteDish.UseVisualStyleBackColor = true;
            buttonDeleteDish.Click += buttonDeleteDish_Click;
            // 
            // buttonAddDish
            // 
            buttonAddDish.Location = new Point(8, 410);
            buttonAddDish.Name = "buttonAddDish";
            buttonAddDish.Size = new Size(154, 29);
            buttonAddDish.TabIndex = 2;
            buttonAddDish.Text = "Добавить блюдо";
            buttonAddDish.UseVisualStyleBackColor = true;
            buttonAddDish.Click += buttonAddDish_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonResetDish);
            groupBox1.Controls.Add(buttonSearchDish);
            groupBox1.Controls.Add(comboBoxFilterCategory);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBoxSearchDish);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(674, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(201, 195);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Поиск блюда";
            // 
            // buttonResetDish
            // 
            buttonResetDish.Location = new Point(98, 144);
            buttonResetDish.Name = "buttonResetDish";
            buttonResetDish.Size = new Size(94, 29);
            buttonResetDish.TabIndex = 5;
            buttonResetDish.Text = "Сбросить";
            buttonResetDish.UseVisualStyleBackColor = true;
            buttonResetDish.Click += buttonResetDish_Click;
            // 
            // buttonSearchDish
            // 
            buttonSearchDish.Location = new Point(0, 144);
            buttonSearchDish.Name = "buttonSearchDish";
            buttonSearchDish.Size = new Size(94, 29);
            buttonSearchDish.TabIndex = 4;
            buttonSearchDish.Text = "Найти";
            buttonSearchDish.UseVisualStyleBackColor = true;
            buttonSearchDish.Click += buttonSearchDish_Click;
            // 
            // comboBoxFilterCategory
            // 
            comboBoxFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilterCategory.FormattingEnabled = true;
            comboBoxFilterCategory.Location = new Point(6, 99);
            comboBoxFilterCategory.Name = "comboBoxFilterCategory";
            comboBoxFilterCategory.Size = new Size(151, 28);
            comboBoxFilterCategory.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 76);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 2;
            label2.Text = "Категория:";
            // 
            // textBoxSearchDish
            // 
            textBoxSearchDish.Location = new Point(6, 46);
            textBoxSearchDish.Name = "textBoxSearchDish";
            textBoxSearchDish.Size = new Size(125, 27);
            textBoxSearchDish.TabIndex = 1;
            textBoxSearchDish.TextChanged += textBoxSearchDish_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 23);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 0;
            label1.Text = "Название:";
            // 
            // dataGridViewDishes
            // 
            dataGridViewDishes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDishes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDishes.Location = new Point(6, 6);
            dataGridViewDishes.Name = "dataGridViewDishes";
            dataGridViewDishes.RowHeadersWidth = 51;
            dataGridViewDishes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDishes.Size = new Size(662, 396);
            dataGridViewDishes.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(buttonSaveVisitors);
            tabPage2.Controls.Add(buttonDeleteVisitor);
            tabPage2.Controls.Add(buttonAddVisitor);
            tabPage2.Controls.Add(dataGridViewVisitors);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(874, 442);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Посетители";
            tabPage2.UseVisualStyleBackColor = true;
            tabPage2.Click += tabPage2_Click;
            // 
            // buttonSaveVisitors
            // 
            buttonSaveVisitors.Location = new Point(184, 410);
            buttonSaveVisitors.Name = "buttonSaveVisitors";
            buttonSaveVisitors.Size = new Size(94, 29);
            buttonSaveVisitors.TabIndex = 3;
            buttonSaveVisitors.Text = "Сохранить";
            buttonSaveVisitors.UseVisualStyleBackColor = true;
            buttonSaveVisitors.Click += buttonSaveVisitors_Click;
            // 
            // buttonDeleteVisitor
            // 
            buttonDeleteVisitor.Location = new Point(284, 410);
            buttonDeleteVisitor.Name = "buttonDeleteVisitor";
            buttonDeleteVisitor.Size = new Size(94, 29);
            buttonDeleteVisitor.TabIndex = 2;
            buttonDeleteVisitor.Text = " Удалить";
            buttonDeleteVisitor.UseVisualStyleBackColor = true;
            buttonDeleteVisitor.Click += buttonDeleteVisitor_Click;
            // 
            // buttonAddVisitor
            // 
            buttonAddVisitor.Location = new Point(8, 410);
            buttonAddVisitor.Name = "buttonAddVisitor";
            buttonAddVisitor.Size = new Size(170, 29);
            buttonAddVisitor.TabIndex = 1;
            buttonAddVisitor.Text = "Добавить посещение";
            buttonAddVisitor.UseVisualStyleBackColor = true;
            buttonAddVisitor.Click += buttonAddVisitor_Click;
            // 
            // dataGridViewVisitors
            // 
            dataGridViewVisitors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewVisitors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewVisitors.Location = new Point(6, 6);
            dataGridViewVisitors.Name = "dataGridViewVisitors";
            dataGridViewVisitors.RowHeadersWidth = 51;
            dataGridViewVisitors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewVisitors.Size = new Size(860, 396);
            dataGridViewVisitors.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dataGridViewEmployees);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(874, 442);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Сотрудники";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // dataGridViewEmployees
            // 
            dataGridViewEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmployees.Location = new Point(6, 6);
            dataGridViewEmployees.Name = "dataGridViewEmployees";
            dataGridViewEmployees.RowHeadersWidth = 51;
            dataGridViewEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEmployees.Size = new Size(862, 430);
            dataGridViewEmployees.TabIndex = 0;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(labelTotalRevenue);
            tabPage4.Controls.Add(dataGridViewOrders);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(874, 442);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Заказы";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // labelTotalRevenue
            // 
            labelTotalRevenue.AutoSize = true;
            labelTotalRevenue.Location = new Point(8, 414);
            labelTotalRevenue.Name = "labelTotalRevenue";
            labelTotalRevenue.Size = new Size(210, 20);
            labelTotalRevenue.TabIndex = 1;
            labelTotalRevenue.Text = "Общая сумма заказов: 0 руб.";
            labelTotalRevenue.Click += labelTotalRevenue_Click;
            // 
            // dataGridViewOrders
            // 
            dataGridViewOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOrders.Location = new Point(6, 6);
            dataGridViewOrders.Name = "dataGridViewOrders";
            dataGridViewOrders.RowHeadersWidth = 51;
            dataGridViewOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewOrders.Size = new Size(862, 396);
            dataGridViewOrders.TabIndex = 0;
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { выходToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(59, 24);
            файлToolStripMenuItem.Text = "Файл";
            файлToolStripMenuItem.Click += файлToolStripMenuItem_Click;
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(224, 26);
            выходToolStripMenuItem.Text = "Выход";
            выходToolStripMenuItem.Click += выходToolStripMenuItem_Click;
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оПрограммеToolStripMenuItem });
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(81, 24);
            справкаToolStripMenuItem.Text = "Справка";
            справкаToolStripMenuItem.Click += справкаToolStripMenuItem_Click;
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(224, 26);
            оПрограммеToolStripMenuItem.Text = "О программе";
            оПрограммеToolStripMenuItem.Click += оПрограммеToolStripMenuItem_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, справкаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(882, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 503);
            Controls.Add(tabControlMain);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormMain";
            Text = "Информационная система «Ресторан»";
            Load += FormMain_Load;
            tabControlMain.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDishes).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewVisitors).EndInit();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOrders).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TabControl tabControlMain;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private DataGridView dataGridViewDishes;
        private DataGridView dataGridViewVisitors;
        private GroupBox groupBox1;
        private DataGridView dataGridViewEmployees;
        private DataGridView dataGridViewOrders;
        private Button buttonResetDish;
        private Button buttonSearchDish;
        private ComboBox comboBoxFilterCategory;
        private Label label2;
        private TextBox textBoxSearchDish;
        private Label label1;
        private Button buttonSaveDishes;
        private Button buttonDeleteDish;
        private Button buttonAddDish;
        private Button buttonSaveVisitors;
        private Button buttonDeleteVisitor;
        private Button buttonAddVisitor;
        private Label labelTotalRevenue;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private MenuStrip menuStrip1;
    }
}
