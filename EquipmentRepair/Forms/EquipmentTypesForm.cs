using EquipmentRepair.Data;
using System;
using System.Data;
using System.Windows.Forms;

namespace EquipmentRepair.Forms
{
    public partial class EquipmentTypesForm : Form
    {
        DatabaseHelper db = new DatabaseHelper();

        public EquipmentTypesForm()
        {
            InitializeComponent();

            dataGridView1.CellClick += dataGridView1_CellClick;

            LoadData();
        }

        private void LoadData()
        {
            DataTable table =
                db.ExecuteQuery("SELECT * FROM equipment_types ORDER BY id");

            dataGridView1.DataSource = table;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите тип оборудования!");
                return;
            }

            db.ExecuteNonQuery(
                $"INSERT INTO equipment_types(name) VALUES('{textBox1.Text}')");

            LoadData();
            textBox1.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells[0].Value);

            db.ExecuteNonQuery(
                $"UPDATE equipment_types SET name='{textBox1.Text}' WHERE id={id}");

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
                    $"DELETE FROM equipment_types WHERE id={id}");

                LoadData();
            }
            catch
            {
                MessageBox.Show("Нельзя удалить тип оборудования, который используется.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text =
                    dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
