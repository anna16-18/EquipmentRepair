using EquipmentRepair.Data;
using System;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EquipmentRepair.Forms
{
    public partial class LoginForm : Form
    {
        DatabaseHelper db = new DatabaseHelper();

        public static string UserRole = "";

        public LoginForm()
        {
            InitializeComponent();

            textBox2.PasswordChar = '*';
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            DataTable table = db.ExecuteQuery(
                $"SELECT * FROM users " +
                $"WHERE login='{textBox1.Text}' " +
                $"AND password='{textBox2.Text}'");

            if (table.Rows.Count > 0)
            {
                UserRole = table.Rows[0]["role"].ToString();

                MainForm form = new MainForm();
                form.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }
    }
}