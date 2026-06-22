using EquipmentRepair.Data;
using System;
using System.Data;
using System.Windows.Forms;

namespace EquipmentRepair.Forms
{
    public partial class RepairRequestsForm : Form
    {
        DatabaseHelper db = new DatabaseHelper();

        public RepairRequestsForm()
        {
            InitializeComponent();

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            LoadPriorities();
            LoadEquipment();
            LoadEmployees();
            LoadStatuses();
            LoadData();
        }

        private void LoadPriorities()
        {
            comboBox1.Items.Clear();

            comboBox1.Items.Add("Низкий");
            comboBox1.Items.Add("Средний");
            comboBox1.Items.Add("Высокий");

            comboBox1.SelectedIndex = 0;
        }

        private void LoadEquipment()
        {
            DataTable table =
                db.ExecuteQuery("SELECT id, name FROM equipment ORDER BY name");

            comboBox2.DataSource = table;
            comboBox2.DisplayMember = "name";
            comboBox2.ValueMember = "id";
        }

        private void LoadEmployees()
        {
            DataTable table =
                db.ExecuteQuery("SELECT id, surname || ' ' || name AS fio FROM staff ORDER BY surname");

            comboBox3.DataSource = table;
            comboBox3.DisplayMember = "fio";
            comboBox3.ValueMember = "id";
        }

        private void LoadStatuses()
        {
            DataTable table =
                db.ExecuteQuery("SELECT id, name FROM request_statuses ORDER BY id");

            comboBox4.DataSource = table;
            comboBox4.DisplayMember = "name";
            comboBox4.ValueMember = "id";
        }

        private void LoadData()
        {
            DataTable table = db.ExecuteQuery(
                @"SELECT r.id,
                         r.request_date,
                         r.completion_date,
                         r.priority,
                         r.problem_description,
                         e.name AS equipment,
                         s.surname || ' ' || s.name AS employee,
                         rs.name AS status
                  FROM repair_requests r
                  LEFT JOIN equipment e ON r.equipment_id = e.id
                  LEFT JOIN staff s ON r.employee_id = s.id
                  LEFT JOIN request_statuses rs ON r.status_id = rs.id
                  ORDER BY r.id");

            dataGridView1.DataSource = table;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            db.ExecuteNonQuery(
                $"INSERT INTO repair_requests(request_date, completion_date, priority, problem_description, equipment_id, employee_id, status_id) " +
                $"VALUES('{dateTimePicker1.Value:yyyy-MM-dd}', '{dateTimePicker2.Value:yyyy-MM-dd}', '{comboBox1.Text}', '{textBox1.Text}', {comboBox2.SelectedValue}, {comboBox3.SelectedValue}, {comboBox4.SelectedValue})");

            LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            db.ExecuteNonQuery(
                $"UPDATE repair_requests SET " +
                $"request_date='{dateTimePicker1.Value:yyyy-MM-dd}', " +
                $"completion_date='{dateTimePicker2.Value:yyyy-MM-dd}', " +
                $"priority='{comboBox1.Text}', " +
                $"problem_description='{textBox1.Text}', " +
                $"equipment_id={comboBox2.SelectedValue}, " +
                $"employee_id={comboBox3.SelectedValue}, " +
                $"status_id={comboBox4.SelectedValue} " +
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
                $"DELETE FROM repair_requests WHERE id={id}");

            LoadData();

            MessageBox.Show("Удалено");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();

            comboBox1.SelectedIndex = 0;
        }
    }
}