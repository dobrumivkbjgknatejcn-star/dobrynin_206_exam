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
    public partial class FitnesClub : Form
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private DataTable dataTable;
        private DataView dataView;
        public FitnesClub()
        {
            InitializeComponent();
            InitZalid();
            LoadData();
        }

        private void FitnesClub_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dobrynin_examDataSet.Фитнес_услуги". При необходимости она может быть перемещена или удалена.
            this.фитнес_услугиTableAdapter.Fill(this.dobrynin_examDataSet.Фитнес_услуги);

        }
        private void InitZalid()
        {
            string connectionString = "Data Source=0-206-3\\SQLEXPRESS;Initial Catalog=Dobrynin_exam;Integrated Security=True";
            connection = new SqlConnection(connectionString);
        }
        private void LoadData()
        {
            string query = "SELECT * FROM Фитнес_услуги";
            adapter = new SqlDataAdapter(query,connection);
            SqlCommandBuilder sqlCommandBuilder = new SqlCommandBuilder(adapter); 
            dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
        }

        private void button2_Click(object sender, EventArgs e)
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

        private void button3_Click(object sender, EventArgs e)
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

        private void button4_Click(object sender, EventArgs e)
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

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            AddData addData = new AddData();
            if (addData.ShowDialog() == DialogResult.Yes)
            {
                dataTable.Rows.Add(addData.Proga, addData.Time, addData.Price);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
                try
                {
                    if (dataGridView1.CurrentRow == null)
                    {
                      MessageBox.Show("Выберите строку для редактирования");
                        return;
                    }
                    DataRow row = ((DataRowView)dataGridView1.CurrentRow.DataBoundItem).Row;
                    string proga = row[0].ToString();
                    string time = row[1].ToString();
                    string price = row[2].ToString();
                    AddData addData = new AddData(proga,time,price);
                    if (addData.ShowDialog() == DialogResult.Yes)
                    {
                    row[0] = proga;
                    row[1] = time;
                    row[2] = price;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка редактирования", ex.Message);
                }
        }
    }
}
