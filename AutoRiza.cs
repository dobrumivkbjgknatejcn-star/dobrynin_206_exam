using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dobrynin_206_exam
{
    public partial class AutoRiza : Form
    {
        string connectionString = "Data Source=0-206-3\\SQLEXPRESS;Initial Catalog=Dobrynin_exam;Integrated Security=True";
        public AutoRiza()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Text;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Роль, ФИО FROM Пользователи WHERE Логин = @login AND Пароль = @password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string fio = reader["ФИО"].ToString();
                        string role = reader["Роль"].ToString();
                        Menu menu = new Menu(fio,role);
                        menu.Show();
                        MessageBox.Show("Вы успешно авторизовались");
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль");
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu("guest", "Гость");
            menu.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
