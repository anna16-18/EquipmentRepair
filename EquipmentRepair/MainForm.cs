using EquipmentRepair.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EquipmentRepair
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            if (LoginForm.UserRole == "Пользователь")
            {
                btnStaff.Visible = false;
                btnDepartments.Visible = false;
                btnTypes.Visible = false;
                btnStatuses.Visible = false;
                btnUsers.Visible = false;
            }

            if (LoginForm.UserRole == "Техник")
            {
                btnDepartments.Visible = false;
                btnUsers.Visible = false;
            }
            label1.Text = "Роль: " + LoginForm.UserRole;
        }

        private void btnStatuses_Click(object sender, EventArgs e)
        {
            RequestStatusesForm form = new RequestStatusesForm();
            form.Show();
        }

        private void btnTypes_Click(object sender, EventArgs e)
        {
            EquipmentTypesForm form = new EquipmentTypesForm();
            form.ShowDialog();
        }

        private void btnDepartments_Click(object sender, EventArgs e)
        {
            DepartmentsForm form = new DepartmentsForm();
            form.ShowDialog();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            StaffForm form = new StaffForm();
            form.ShowDialog();
        }

        private void btnEquipment_Click(object sender, EventArgs e)
        {
            EquipmentForm form = new EquipmentForm();
            form.ShowDialog();
        }

        private void btnRequests_Click(object sender, EventArgs e)
        {
            RepairRequestsForm form = new RepairRequestsForm();
            form.ShowDialog();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            RepairHistoryForm form = new RepairHistoryForm();
            form.ShowDialog();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            UsersForm form = new UsersForm();
            form.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();

            this.Hide();
        }

    }
}
