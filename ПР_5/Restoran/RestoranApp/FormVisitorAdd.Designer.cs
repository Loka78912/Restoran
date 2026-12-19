namespace RestoranApp
{
    partial class FormVisitorAdd
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            textBoxLastName = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBoxName = new TextBox();
            textBoxPatronymic = new TextBox();
            numericUpDownTable = new NumericUpDown();
            dateTimePickerVisit = new DateTimePicker();
            comboBoxEmployee = new ComboBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTable).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 0;
            label1.Text = "Фамилия:";
            // 
            // textBoxLastName
            // 
            textBoxLastName.Location = new Point(94, 6);
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(258, 27);
            textBoxLastName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 42);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 2;
            label2.Text = "Имя:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 79);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 3;
            label3.Text = "Отчество: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 141);
            label4.Name = "label4";
            label4.Size = new Size(102, 20);
            label4.TabIndex = 4;
            label4.Text = "Номер стола:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 197);
            label5.Name = "label5";
            label5.Size = new Size(105, 20);
            label5.TabIndex = 5;
            label5.Text = "Дата и время:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 253);
            label6.Name = "label6";
            label6.Size = new Size(85, 20);
            label6.TabIndex = 6;
            label6.Text = "Сотрудник:";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(94, 39);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(258, 27);
            textBoxName.TabIndex = 7;
            // 
            // textBoxPatronymic
            // 
            textBoxPatronymic.Location = new Point(94, 75);
            textBoxPatronymic.Name = "textBoxPatronymic";
            textBoxPatronymic.Size = new Size(258, 27);
            textBoxPatronymic.TabIndex = 8;
            // 
            // numericUpDownTable
            // 
            numericUpDownTable.Location = new Point(123, 139);
            numericUpDownTable.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numericUpDownTable.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownTable.Name = "numericUpDownTable";
            numericUpDownTable.Size = new Size(150, 27);
            numericUpDownTable.TabIndex = 9;
            numericUpDownTable.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dateTimePickerVisit
            // 
            dateTimePickerVisit.Location = new Point(123, 192);
            dateTimePickerVisit.Name = "dateTimePickerVisit";
            dateTimePickerVisit.Size = new Size(250, 27);
            dateTimePickerVisit.TabIndex = 10;
            // 
            // comboBoxEmployee
            // 
            comboBoxEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEmployee.FormattingEnabled = true;
            comboBoxEmployee.Location = new Point(123, 250);
            comboBoxEmployee.Name = "comboBoxEmployee";
            comboBoxEmployee.Size = new Size(151, 28);
            comboBoxEmployee.TabIndex = 11;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(583, 409);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(105, 29);
            buttonSave.TabIndex = 12;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(694, 409);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 13;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormVisitorAdd
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(comboBoxEmployee);
            Controls.Add(dateTimePickerVisit);
            Controls.Add(numericUpDownTable);
            Controls.Add(textBoxPatronymic);
            Controls.Add(textBoxName);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBoxLastName);
            Controls.Add(label1);
            Name = "FormVisitorAdd";
            Text = "Новое посещение";
            Load += FormVisitorAdd_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxLastName;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBoxName;
        private TextBox textBoxPatronymic;
        private NumericUpDown numericUpDownTable;
        private DateTimePicker dateTimePickerVisit;
        private ComboBox comboBoxEmployee;
        private Button buttonSave;
        private Button buttonCancel;
    }
}