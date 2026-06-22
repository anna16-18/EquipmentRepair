namespace EquipmentRepair
{
    partial class MainForm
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
            panelMenu = new Panel();
            btnExit = new Button();
            btnUsers = new Button();
            btnStatuses = new Button();
            btnTypes = new Button();
            btnDepartments = new Button();
            btnHistory = new Button();
            btnRequests = new Button();
            btnEquipment = new Button();
            btnStaff = new Button();
            panelContent = new Panel();
            label1 = new Label();
            panelMenu.SuspendLayout();
            panelContent.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.Controls.Add(btnExit);
            panelMenu.Controls.Add(btnUsers);
            panelMenu.Controls.Add(btnStatuses);
            panelMenu.Controls.Add(btnTypes);
            panelMenu.Controls.Add(btnDepartments);
            panelMenu.Controls.Add(btnHistory);
            panelMenu.Controls.Add(btnRequests);
            panelMenu.Controls.Add(btnEquipment);
            panelMenu.Controls.Add(btnStaff);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(180, 511);
            panelMenu.TabIndex = 0;
            // 
            // btnExit
            // 
            btnExit.Cursor = Cursors.Hand;
            btnExit.Dock = DockStyle.Bottom;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10F);
            btnExit.Location = new Point(0, 461);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(180, 50);
            btnExit.TabIndex = 8;
            btnExit.Text = "Выход";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnUsers
            // 
            btnUsers.Cursor = Cursors.Hand;
            btnUsers.Dock = DockStyle.Top;
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.Font = new Font("Segoe UI", 10F);
            btnUsers.Location = new Point(0, 350);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(180, 50);
            btnUsers.TabIndex = 7;
            btnUsers.Text = "Пользователи";
            btnUsers.UseVisualStyleBackColor = true;
            btnUsers.Click += btnUsers_Click;
            // 
            // btnStatuses
            // 
            btnStatuses.Cursor = Cursors.Hand;
            btnStatuses.Dock = DockStyle.Top;
            btnStatuses.FlatStyle = FlatStyle.Flat;
            btnStatuses.Font = new Font("Segoe UI", 10F);
            btnStatuses.Location = new Point(0, 300);
            btnStatuses.Name = "btnStatuses";
            btnStatuses.Size = new Size(180, 50);
            btnStatuses.TabIndex = 6;
            btnStatuses.Text = "Статусы заявок";
            btnStatuses.UseVisualStyleBackColor = true;
            btnStatuses.Click += btnStatuses_Click;
            // 
            // btnTypes
            // 
            btnTypes.Cursor = Cursors.Hand;
            btnTypes.Dock = DockStyle.Top;
            btnTypes.FlatStyle = FlatStyle.Flat;
            btnTypes.Font = new Font("Segoe UI", 10F);
            btnTypes.Location = new Point(0, 250);
            btnTypes.Name = "btnTypes";
            btnTypes.Size = new Size(180, 50);
            btnTypes.TabIndex = 5;
            btnTypes.Text = "Типы оборудования";
            btnTypes.UseVisualStyleBackColor = true;
            btnTypes.Click += btnTypes_Click;
            // 
            // btnDepartments
            // 
            btnDepartments.Cursor = Cursors.Hand;
            btnDepartments.Dock = DockStyle.Top;
            btnDepartments.FlatStyle = FlatStyle.Flat;
            btnDepartments.Font = new Font("Segoe UI", 10F);
            btnDepartments.Location = new Point(0, 200);
            btnDepartments.Name = "btnDepartments";
            btnDepartments.Size = new Size(180, 50);
            btnDepartments.TabIndex = 4;
            btnDepartments.Text = "Отделы";
            btnDepartments.UseVisualStyleBackColor = true;
            btnDepartments.Click += btnDepartments_Click;
            // 
            // btnHistory
            // 
            btnHistory.Cursor = Cursors.Hand;
            btnHistory.Dock = DockStyle.Top;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI", 10F);
            btnHistory.Location = new Point(0, 150);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(180, 50);
            btnHistory.TabIndex = 3;
            btnHistory.Text = "История ремонтов";
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnRequests
            // 
            btnRequests.Cursor = Cursors.Hand;
            btnRequests.Dock = DockStyle.Top;
            btnRequests.FlatStyle = FlatStyle.Flat;
            btnRequests.Font = new Font("Segoe UI", 10F);
            btnRequests.Location = new Point(0, 100);
            btnRequests.Name = "btnRequests";
            btnRequests.Size = new Size(180, 50);
            btnRequests.TabIndex = 2;
            btnRequests.Text = "Заявки на ремонт";
            btnRequests.UseVisualStyleBackColor = true;
            btnRequests.Click += btnRequests_Click;
            // 
            // btnEquipment
            // 
            btnEquipment.Cursor = Cursors.Hand;
            btnEquipment.Dock = DockStyle.Top;
            btnEquipment.FlatStyle = FlatStyle.Flat;
            btnEquipment.Font = new Font("Segoe UI", 10F);
            btnEquipment.Location = new Point(0, 50);
            btnEquipment.Name = "btnEquipment";
            btnEquipment.Size = new Size(180, 50);
            btnEquipment.TabIndex = 1;
            btnEquipment.Text = "Оборудование";
            btnEquipment.UseVisualStyleBackColor = true;
            btnEquipment.Click += btnEquipment_Click;
            // 
            // btnStaff
            // 
            btnStaff.Cursor = Cursors.Hand;
            btnStaff.Dock = DockStyle.Top;
            btnStaff.FlatStyle = FlatStyle.Flat;
            btnStaff.Font = new Font("Segoe UI", 10F);
            btnStaff.Location = new Point(0, 0);
            btnStaff.Name = "btnStaff";
            btnStaff.Size = new Size(180, 50);
            btnStaff.TabIndex = 0;
            btnStaff.Text = "Сотрудники";
            btnStaff.UseVisualStyleBackColor = true;
            btnStaff.Click += btnStaff_Click;
            // 
            // panelContent
            // 
            panelContent.Controls.Add(label1);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(180, 0);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(904, 511);
            panelContent.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(700, 20);
            label1.Name = "label1";
            label1.Size = new Size(39, 19);
            label1.TabIndex = 0;
            label1.Text = "Роль";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 511);
            Controls.Add(panelContent);
            Controls.Add(panelMenu);
            Name = "MainForm";
            Text = "Учет оборудования и заявок на ремонт";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            panelMenu.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private Panel panelContent;
        private Button btnExit;
        private Button btnUsers;
        private Button btnStatuses;
        private Button btnTypes;
        private Button btnDepartments;
        private Button btnHistory;
        private Button btnRequests;
        private Button btnEquipment;
        private Button btnStaff;
        private Label label1;
    }
}