namespace EquipmentRepair.Forms
{
    partial class StaffForm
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
            panel1 = new Panel();
            comboBox1 = new ComboBox();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Фамилия = new DataGridViewTextBoxColumn();
            Имя = new DataGridViewTextBoxColumn();
            Отчество = new DataGridViewTextBoxColumn();
            Должность = new DataGridViewTextBoxColumn();
            Телефон = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            Отдел = new DataGridViewTextBoxColumn();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonHighlight;
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textBox6);
            panel1.Controls.Add(textBox5);
            panel1.Controls.Add(textBox4);
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(textBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.ForeColor = SystemColors.ActiveCaptionText;
            panel1.Location = new Point(0, 0);
            panel1.MaximumSize = new Size(1084, 511);
            panel1.MinimumSize = new Size(1084, 511);
            panel1.Name = "panel1";
            panel1.Size = new Size(1084, 511);
            panel1.TabIndex = 0;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(90, 280);
            comboBox1.MaximumSize = new Size(160, 0);
            comboBox1.MinimumSize = new Size(160, 0);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(160, 23);
            comboBox1.TabIndex = 20;
            // 
            // button4
            // 
            button4.Location = new Point(740, 390);
            button4.MaximumSize = new Size(120, 35);
            button4.MinimumSize = new Size(120, 35);
            button4.Name = "button4";
            button4.Size = new Size(120, 35);
            button4.TabIndex = 19;
            button4.Text = "Очистить";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(600, 390);
            button3.MaximumSize = new Size(120, 35);
            button3.MinimumSize = new Size(120, 35);
            button3.Name = "button3";
            button3.Size = new Size(120, 35);
            button3.TabIndex = 18;
            button3.Text = "Удалить";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(460, 390);
            button2.MaximumSize = new Size(120, 35);
            button2.MinimumSize = new Size(120, 35);
            button2.Name = "button2";
            button2.Size = new Size(120, 35);
            button2.TabIndex = 17;
            button2.Text = "Изменить";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(320, 390);
            button1.MaximumSize = new Size(120, 35);
            button1.MinimumSize = new Size(120, 35);
            button1.Name = "button1";
            button1.RightToLeft = RightToLeft.Yes;
            button1.Size = new Size(120, 35);
            button1.TabIndex = 16;
            button1.Text = "Добавить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, Фамилия, Имя, Отчество, Должность, Телефон, Email, Отдел });
            dataGridView1.Location = new Point(290, 35);
            dataGridView1.MaximumSize = new Size(760, 340);
            dataGridView1.MinimumSize = new Size(760, 340);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(760, 340);
            dataGridView1.TabIndex = 15;
            // 
            // ID
            // 
            ID.DataPropertyName = "id";
            ID.HeaderText = "ID";
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // Фамилия
            // 
            Фамилия.DataPropertyName = "surname";
            Фамилия.HeaderText = "Фамилия";
            Фамилия.Name = "Фамилия";
            Фамилия.ReadOnly = true;
            // 
            // Имя
            // 
            Имя.DataPropertyName = "name";
            Имя.HeaderText = "Имя";
            Имя.Name = "Имя";
            Имя.ReadOnly = true;
            // 
            // Отчество
            // 
            Отчество.DataPropertyName = "patronymic";
            Отчество.HeaderText = "Отчество";
            Отчество.Name = "Отчество";
            Отчество.ReadOnly = true;
            // 
            // Должность
            // 
            Должность.DataPropertyName = "position";
            Должность.HeaderText = "Должность";
            Должность.Name = "Должность";
            Должность.ReadOnly = true;
            // 
            // Телефон
            // 
            Телефон.DataPropertyName = "phone";
            Телефон.HeaderText = "Телефон";
            Телефон.Name = "Телефон";
            Телефон.ReadOnly = true;
            // 
            // Email
            // 
            Email.DataPropertyName = "email";
            Email.HeaderText = "Email";
            Email.Name = "Email";
            Email.ReadOnly = true;
            // 
            // Отдел
            // 
            Отдел.DataPropertyName = "department";
            Отдел.HeaderText = "Отдел";
            Отдел.Name = "Отдел";
            Отдел.ReadOnly = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 280);
            label7.Name = "label7";
            label7.Size = new Size(40, 15);
            label7.TabIndex = 13;
            label7.Text = "Отдел";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 80);
            label6.Name = "label6";
            label6.Size = new Size(31, 15);
            label6.TabIndex = 12;
            label6.Text = "Имя";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 120);
            label5.Name = "label5";
            label5.Size = new Size(58, 15);
            label5.TabIndex = 11;
            label5.Text = "Отчество";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 160);
            label4.Name = "label4";
            label4.Size = new Size(69, 15);
            label4.TabIndex = 10;
            label4.Text = "Должность";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 200);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 9;
            label3.Text = "Телефон";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 240);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 8;
            label2.Text = "Email";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 40);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 7;
            label1.Text = "Фамилия";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(90, 235);
            textBox6.MaximumSize = new Size(160, 30);
            textBox6.MinimumSize = new Size(160, 30);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(160, 30);
            textBox6.TabIndex = 5;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(90, 195);
            textBox5.MaximumSize = new Size(160, 30);
            textBox5.MinimumSize = new Size(160, 30);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(160, 30);
            textBox5.TabIndex = 4;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(90, 155);
            textBox4.MaximumSize = new Size(160, 30);
            textBox4.MinimumSize = new Size(160, 30);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(160, 30);
            textBox4.TabIndex = 3;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(90, 115);
            textBox3.MaximumSize = new Size(160, 30);
            textBox3.MinimumSize = new Size(160, 30);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(160, 30);
            textBox3.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(90, 75);
            textBox2.MaximumSize = new Size(160, 30);
            textBox2.MinimumSize = new Size(160, 30);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(160, 30);
            textBox2.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(90, 35);
            textBox1.MaximumSize = new Size(160, 30);
            textBox1.MinimumSize = new Size(160, 30);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(160, 30);
            textBox1.TabIndex = 0;
            // 
            // StaffForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1068, 472);
            Controls.Add(panel1);
            MaximumSize = new Size(1084, 511);
            MinimumSize = new Size(1084, 511);
            Name = "StaffForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сотрудники";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox textBox1;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dataGridView1;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private ComboBox comboBox1;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Фамилия;
        private DataGridViewTextBoxColumn Имя;
        private DataGridViewTextBoxColumn Отчество;
        private DataGridViewTextBoxColumn Должность;
        private DataGridViewTextBoxColumn Телефон;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn Отдел;
    }
}