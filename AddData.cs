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
    public partial class AddData : Form
    {
        public string Proga {  get; set; }
        public string Time { get; set; }
        public string Price { get; set; } // Передача между формами
        
        public AddData()
        {
            InitializeComponent();
        }
        public AddData(string proga, string time, string price)
        {
            InitializeComponent();
            textBox1.Text = proga;
            textBox2.Text  = time;
            textBox3.Text = price;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Proga = textBox1.Text;
            Time = textBox2.Text;
            Price = textBox3.Text;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
