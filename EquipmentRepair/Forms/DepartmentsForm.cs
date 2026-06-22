using EquipmentRepair.Data;
using System;
using System.Data;
using System.Windows.Forms;

namespace EquipmentRepair.Forms
{
    public partial class DepartmentsForm : Form
    {
        DatabaseHelper db = new DatabaseHelper();


    public DepartmentsForm()
        {
            InitializeComponent();

            dataGridView1.CellClick += dataGridView1_CellClick;

            LoadData();
        }

        private void LoadData()
        {
            DataTable table =
                db.ExecuteQuery("SELECT * FROM departments ORDER BY id");

            dataGridView1.DataSource = table;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите название отдела!");
                return;
            }

            db.ExecuteNonQuery(
                $"INSERT INTO departments(name, description) VALUES('{textBox1.Text}', '{textBox2.Text}')");

            LoadData();

            textBox1.Clear();
            textBox2.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells[0].Value);

            db.ExecuteNonQuery(
                $"UPDATE departments SET name='{textBox1.Text}', description='{textBox2.Text}' WHERE id={id}");

            LoadData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.IsNewRow)
                return;

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells[0].Value);

            try
            {
                db.ExecuteNonQuery(
                    $"DELETE FROM departments WHERE id={id}");

                LoadData();
            }
            catch
            {
                MessageBox.Show("Нельзя удалить отдел, который используется.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text =
                    dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();

                textBox2.Text =
                    dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
