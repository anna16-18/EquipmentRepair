using EquipmentRepair.Data;
using System;
using System.Data;
using System.Windows.Forms;

namespace EquipmentRepair.Forms
{
    public partial class StaffForm : Form
    {
        DatabaseHelper db = new DatabaseHelper();


        public StaffForm()
        {
            InitializeComponent();

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;

            LoadDepartments();
            LoadData();
        }

        private void LoadDepartments()
        {
            DataTable table =
                db.ExecuteQuery("SELECT * FROM departments ORDER BY name");

            comboBox1.DataSource = table;
            comboBox1.DisplayMember = "name";
            comboBox1.ValueMember = "id";
        }

        private void LoadData()
        {
            DataTable table = db.ExecuteQuery(
                @"SELECT s.id,
                     s.surname,
                     s.name,
                     s.patronymic,
                     s.position,
                     s.phone,
                     s.email,
                     d.name AS department
              FROM staff s
              LEFT JOIN departments d
              ON s.department_id = d.id
              ORDER BY s.id");

            dataGridView1.DataSource = table;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            db.ExecuteNonQuery(
                $"INSERT INTO staff(surname,name,patronymic,position,phone,email,department_id) " +
                $"VALUES('{textBox1.Text}','{textBox2.Text}','{textBox3.Text}','{textBox4.Text}','{textBox5.Text}','{textBox6.Text}',{comboBox1.SelectedValue})");

            LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника");
                return;
            }

            int id = Convert.ToInt32(
                dataGridView1.SelectedRows[0].Cells["id"].Value);

            db.ExecuteNonQuery(
                $"UPDATE staff SET " +
                $"surname='{textBox1.Text}', " +
                $"name='{textBox2.Text}', " +
                $"patronymic='{textBox3.Text}', " +
                $"position='{textBox4.Text}', " +
                $"phone='{textBox5.Text}', " +
                $"email='{textBox6.Text}', " +
                $"department_id={comboBox1.SelectedValue} " +
                $"WHERE id={id}");

            LoadData();

            MessageBox.Show("Изменено");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника");
                return;
            }

            int id = Convert.ToInt32(
                dataGridView1.SelectedRows[0].Cells["id"].Value);

            db.ExecuteNonQuery(
                $"DELETE FROM staff WHERE id={id}");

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
            textBox6.Clear();
        }
    }


}
