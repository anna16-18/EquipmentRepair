using EquipmentRepair.Data;
using System;
using System.Data;
using System.Windows.Forms;

namespace EquipmentRepair.Forms
{
    public partial class EquipmentForm : Form
    {
        DatabaseHelper db = new DatabaseHelper();


        public EquipmentForm()
        {
            InitializeComponent();

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            LoadTypes();
            LoadEmployees();
            LoadData();
        }

        private void LoadTypes()
        {
            DataTable table =
                db.ExecuteQuery("SELECT * FROM equipment_types ORDER BY name");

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

        private void LoadData()
        {
            DataTable table = db.ExecuteQuery(
                @"SELECT e.id,
                     e.name,
                     e.inventory_number,
                     e.serial_number,
                     e.purchase_date,
                     e.equipment_condition,
                     e.notes,
                     t.name AS equipment_type,
                     s.surname || ' ' || s.name AS employee
              FROM equipment e
              LEFT JOIN equipment_types t
              ON e.type_id = t.id
              LEFT JOIN staff s
              ON e.employee_id = s.id
              ORDER BY e.id");

            dataGridView1.DataSource = table;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            db.ExecuteNonQuery(
                $"INSERT INTO equipment(name, inventory_number, serial_number, purchase_date, equipment_condition, notes, type_id, employee_id) " +
                $"VALUES('{textBox1.Text}', '{textBox3.Text}', '{textBox2.Text}', '{dateTimePicker1.Value:yyyy-MM-dd}', '{textBox5.Text}', '{textBox4.Text}', {comboBox2.SelectedValue}, {comboBox3.SelectedValue})");

            LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите оборудование");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            db.ExecuteNonQuery(
                $"UPDATE equipment SET " +
                $"name='{textBox1.Text}', " +
                $"inventory_number='{textBox3.Text}', " +
                $"serial_number='{textBox2.Text}', " +
                $"purchase_date='{dateTimePicker1.Value:yyyy-MM-dd}', " +
                $"equipment_condition='{textBox5.Text}', " +
                $"notes='{textBox4.Text}', " +
                $"type_id={comboBox2.SelectedValue}, " +
                $"employee_id={comboBox3.SelectedValue} " +
                $"WHERE id={id}");

            LoadData();

            MessageBox.Show("Изменено");
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите оборудование");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            db.ExecuteNonQuery(
                $"DELETE FROM equipment WHERE id={id}");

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
        }
    }


}
