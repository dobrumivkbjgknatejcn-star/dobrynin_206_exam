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
    public partial class ClientAdd : Form
    {
        public string FIO {  get; set; }
        public string Price { get; set; }
        public string Idy { get; set; }
        public string Idp { get; set; }
        public string Kk { get; set; }
        public string Ab { get; set; }
        public ClientAdd()
        {
            InitializeComponent();
        }
        public ClientAdd(string fio, string price, string idy, string idp, string kk, string ab)
        {
            InitializeComponent();
            textBox1.Text = fio;
            textBox2.Text = price;
            textBox3.Text = idy;
            textBox4.Text = idp;
            textBox5.Text = kk;
            textBox6.Text = ab;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FIO = textBox1.Text;
            Price = textBox2.Text;
            Idy = textBox3.Text;
            Idp = textBox4.Text;
            Kk = textBox5.Text;
            Ab = textBox6.Text;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
