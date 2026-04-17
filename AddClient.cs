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
    public partial class AddClient : Form
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;
        private DataView dataView;
        public AddClient()
        {
            InitializeComponent();
            InitZalid();
            LoadData();
        }
        private void InitZalid()
        {
            string connectionString = "Data Source=0-206-3\\SQLEXPRESS;Initial Catalog=Dobrynin_exam;Integrated Security=True"; //строка подключени бд
            connection = new SqlConnection(connectionString);
        }
        private void LoadData()
        {
            string query = "SELECT * FROM Услуги_для_клиентов"; // выбираем из какой бд данные будут загружаться
            adapter = new SqlDataAdapter(query, connection);
            SqlCommandBuilder sqlCommandBuilder = new SqlCommandBuilder(adapter);
            dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
        }
        private void AddClient_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dobrynin_examDataSet1.Услуги_для_клиентов". При необходимости она может быть перемещена или удалена.
            this.услуги_для_клиентовTableAdapter.Fill(this.dobrynin_examDataSet1.Услуги_для_клиентов);

        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            ClientAdd addClient = new ClientAdd();
            if (addClient.ShowDialog() == DialogResult.OK)
            {
                dataTable.Rows.Add(addClient.FIO,addClient.Price,addClient.Idy,addClient.Idp,addClient.Kk,addClient.Ab); // передаем значение в таблицу
            }
        }

        private void BtnDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    if (MessageBox.Show("Вы уверены, что хотите удалить данную строку?", "Подтверждения удаления", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления ", ex.Message);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.EndEdit();
                adapter.Update(dataTable);
                MessageBox.Show("Данные успешно сохранены");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения данных ", ex.Message);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                dataTable.Clear();
                adapter.Fill(dataTable);
                MessageBox.Show("Данные успешно обновленны");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления данных", ex.Message);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnRed_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Выберите строку для редактирования");
                    return;
                }
                DataRow row = ((DataRowView)dataGridView1.CurrentRow.DataBoundItem).Row;
                string fio = row[0].ToString();
                string price = row[1].ToString();
                string idy = row[2].ToString();
                string idp = row[3].ToString();
                string kk = row[4].ToString();
                string ab = row[5].ToString();
                ClientAdd addData = new ClientAdd(fio, price, idy, idp,kk,ab);
                if (addData.ShowDialog() == DialogResult.Yes)
                {
                    row[0] = fio;
                    row[1] = price;
                    row[2] = idy;
                    row[3] = idp;
                    row[4] = kk;
                    row[5] = ab;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка редактирования", ex.Message);
            }
        }
    }
}
