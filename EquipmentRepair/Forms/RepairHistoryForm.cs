using EquipmentRepair.Data;
using System;
using System.Data;
using System.Windows.Forms;

namespace EquipmentRepair.Forms
{
    public partial class RepairHistoryForm : Form
    {
        DatabaseHelper db = new DatabaseHelper();

        public RepairHistoryForm()
        {
            InitializeComponent();

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            LoadRequests();
            LoadData();
        }

        private void LoadRequests()
        {
            DataTable table = db.ExecuteQuery(
                "SELECT id FROM repair_requests ORDER BY id");

            comboBox1.DataSource = table;
            comboBox1.DisplayMember = "id";
            comboBox1.ValueMember = "id";
        }

        private void LoadData()
        {
            DataTable table = db.ExecuteQuery(
                @"SELECT h.id,
                         h.repair_date,
                         h.repair_description,
                         h.repair_cost,
                         h.technician_name,
                         h.request_id
                  FROM repair_history h
                  ORDER BY h.id");

            dataGridView1.DataSource = table;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            db.ExecuteNonQuery(
                $"INSERT INTO repair_history(repair_date, repair_description, repair_cost, technician_name, request_id) " +
                $"VALUES('{dateTimePicker1.Value:yyyy-MM-dd}', '{textBox1.Text}', {textBox2.Text.Replace(',', '.')}, '{textBox3.Text}', {comboBox1.SelectedValue})");

            LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            db.ExecuteNonQuery(
                $"UPDATE repair_history SET " +
                $"repair_date='{dateTimePicker1.Value:yyyy-MM-dd}', " +
                $"repair_description='{textBox1.Text}', " +
                $"repair_cost={textBox2.Text.Replace(',', '.')}, " +
                $"technician_name='{textBox3.Text}', " +
                $"request_id={comboBox1.SelectedValue} " +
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
                $"DELETE FROM repair_history WHERE id={id}");

            LoadData();

            MessageBox.Show("Удалено");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }
    }
}