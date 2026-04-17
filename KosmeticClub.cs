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
    public partial class KosmeticClub : Form
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;
        private DataView dataView;
        public KosmeticClub()
        {
            InitializeComponent();
            InitZalid();
            LoadData();
        }

        private void KosmeticClub_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dobrynin_examDataSet2.Косметические_услуги". При необходимости она может быть перемещена или удалена.
            this.косметические_услугиTableAdapter.Fill(this.dobrynin_examDataSet2.Косметические_услуги);

        }
        private void InitZalid()
        {
            string connectionString = "Data Source=0-206-3\\SQLEXPRESS;Initial Catalog=Dobrynin_exam;Integrated Security=True";
            connection = new SqlConnection(connectionString);
        }
        private void LoadData()
        {
            string query = "SELECT * FROM Косметические_услуги";
            adapter = new SqlDataAdapter(query, connection);
            SqlCommandBuilder sqlCommandBuilder = new SqlCommandBuilder(adapter);
            dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            AddKoscmetik addKoscmetik = new AddKoscmetik();
            if (addKoscmetik.ShowDialog() == DialogResult.OK)
            {
                dataTable.Rows.Add(addKoscmetik.Name,addKoscmetik.Price,addKoscmetik.Time);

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
                string name = row[0].ToString();
                string price = row[1].ToString();
                string time = row[2].ToString();
                
                AddKoscmetik addData = new AddKoscmetik(name, price, time);
                if (addData.ShowDialog() == DialogResult.Yes)
                {
                    row[0] = name;
                    row[1] = price;
                    row[2] = time;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка редактирования", ex.Message);
            }
        }
    }
}
