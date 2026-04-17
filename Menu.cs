using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dobrynin_206_exam
{
    public partial class Menu : Form
    {
        string userRole;
        string userFio;
        public Menu(string fio, string role)
        {
            InitializeComponent();
            userFio = fio;
            userRole = role;
            userRole =role?.Trim();
            userFio=string.IsNullOrWhiteSpace(fio) ? "Клиент" : fio.Trim();

            label1.Text = $"Пользователь: {userFio}";
            if(userRole =="Гость") // если гость то скрываем кнопку
            {
                BtnAddclient.Visible = false;
            }
        }

        private void BtnFitnes_Click(object sender, EventArgs e)
        {
            FitnesClub fitnesClub = new FitnesClub();
            fitnesClub.Show();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnKosmetic_Click(object sender, EventArgs e)
        {
            KosmeticClub kosmeticClub = new KosmeticClub();
            kosmeticClub.Show();
        }

        private void BtnAddclient_Click(object sender, EventArgs e)
        {
            AddClient addClient = new AddClient();
            addClient.Show();
        }
    }
}
