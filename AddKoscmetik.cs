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
    public partial class AddKoscmetik : Form
    {
        public string Name { get; set; }
        public string Price { get; set; }
        public string Time { get; set; }
        public AddKoscmetik()
        {
            InitializeComponent();
        }
        public AddKoscmetik(string name,string price, string time)
        {
            InitializeComponent();
            textBox1.Text = name;
            textBox2.Text = price;
            textBox3.Text = time;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Name = textBox1.Text;
            Price = textBox2.Text;
            Time = textBox3.Text;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
