using EquipmentRepair.Data;
using System.Data;

namespace EquipmentRepair
{
    public partial class RequestStatusesForm : Form
    {
        DatabaseHelper db = new DatabaseHelper();

        public RequestStatusesForm()
        {
            InitializeComponent();

            dataGridView1.CellClick += dataGridView1_CellClick;

            LoadData();
        }

        private void LoadData()
        {
            DataTable table =
                db.ExecuteQuery("SELECT * FROM request_statuses ORDER BY id");

            dataGridView1.DataSource = table;
        }

        private void RequestStatusesForm_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите статус!");
                return;
            }

            db.ExecuteNonQuery(
                $"INSERT INTO request_statuses(name) VALUES('{textBox1.Text}')");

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
                $"UPDATE request_statuses SET name='{textBox1.Text}' WHERE id={id}");

            LoadData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.IsNewRow)
                return;

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells[0].Value);

            db.ExecuteNonQuery(
                $"DELETE FROM request_statuses WHERE id={id}");

            LoadData();
        }
        private void dataGridView1_CellClick(object sender,
    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text =
                    dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            }
        }
    }
}