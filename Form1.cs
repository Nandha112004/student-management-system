using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace stu_mag_sys
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string uname = textBox1.Text;
            string pass = textBox2.Text;

            if (uname == "Nandha" && pass == "1234")
            {
                MessageBox.Show("WELCOME TO STUDENT MANAGEMENT");
            }
            else
            {
                MessageBox.Show("INVALID USERNAME & PASSWORD");
            }
            main m = new main();
            m.Show();

            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
        }
    }
}
