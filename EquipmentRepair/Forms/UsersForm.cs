using EquipmentRepair.Data;
using System;
using System.Data;
using System.Windows.Forms;

namespace EquipmentRepair.Forms
{
    public partial class UsersForm : Form
    {
        DatabaseHelper db = new DatabaseHelper();

        public UsersForm()
        {
            InitializeComponent();

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            LoadRoles();
            LoadEmployees();
            LoadData();
        }

        private void LoadRoles()
        {
            comboBox2.Items.Clear();

            comboBox2.Items.Add("Администратор");
            comboBox2.Items.Add("Техник");
            comboBox2.Items.Add("Пользователь");

            comboBox2.SelectedIndex = 0;
        }

        private void LoadEmployees()
        {
            DataTable table = db.ExecuteQuery(
                "SELECT id, surname || ' ' || name AS fio FROM staff ORDER BY surname");

            comboBox1.DataSource = table;
            comboBox1.DisplayMember = "fio";
            comboBox1.ValueMember = "id";
        }

        private void LoadData()
        {
            DataTable table = db.ExecuteQuery(
                @"SELECT u.id,
                         u.surname,
                         u.name,
                         u.patronymic,
                         u.login,
                         u.password,
                         u.role,
                         s.surname || ' ' || s.name AS employee
                  FROM users u
                  LEFT JOIN staff s
                  ON u.employee_id = s.id
                  ORDER BY u.id");

            dataGridView1.DataSource = table;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            db.ExecuteNonQuery(
                $"INSERT INTO users(surname,name,patronymic,login,password,role,employee_id) " +
                $"VALUES('{textBox1.Text}','{textBox5.Text}','{textBox4.Text}','{textBox3.Text}','{textBox2.Text}','{comboBox2.Text}',{comboBox1.SelectedValue})");

            LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            db.ExecuteNonQuery(
                $"UPDATE users SET " +
                $"surname='{textBox1.Text}'," +
                $"name='{textBox5.Text}'," +
                $"patronymic='{textBox4.Text}'," +
                $"login='{textBox3.Text}'," +
                $"password='{textBox2.Text}'," +
                $"role='{comboBox2.Text}'," +
                $"employee_id={comboBox1.SelectedValue} " +
                $"WHERE id={id}");

            LoadData();

            MessageBox.Show("Изменено");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            db.ExecuteNonQuery(
                $"DELETE FROM users WHERE id={id}");

            LoadData();

            MessageBox.Show("Удалено");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();

            comboBox2.SelectedIndex = 0;
        }
    }
}