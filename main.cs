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
    public partial class main : Form
    {
        public main()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.BackColor = Color.Blue;
            button2.BackColor = Color.White;
            button5.BackColor = Color.White;
            button3.BackColor = Color.White;
            button6.BackColor = Color.White;

            student s = new student();
            s.Show();
        }

        private void main_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            button1.BackColor = Color.White;
            button2.BackColor = Color.Blue;
            button4.BackColor = Color.White;
            button5.BackColor = Color.White;
            button3.BackColor = Color.White;
            button6.BackColor = Color.White;

            course s = new course();
            s.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            button1.BackColor = Color.White;
            button2.BackColor = Color.White;
            button5.BackColor = Color.Blue;
            button4.BackColor = Color.White;
            button3.BackColor = Color.White;
            button6.BackColor = Color.White;

            display v = new display();
            v.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button1.BackColor = Color.White;
            button2.BackColor = Color.White;
            button5.BackColor = Color.White;
            button4.BackColor = Color.White;
            button3.BackColor = Color.Blue;
            button6.BackColor = Color.White;

            details d = new details();
            d.Show();


        }

        private void button6_Click(object sender, EventArgs e)
        {
            button1.BackColor = Color.White;
            button2.BackColor = Color.White;
            button5.BackColor = Color.White;
            button4.BackColor = Color.White;
            button3.BackColor = Color.White;
            button6.BackColor = Color.Blue;

            Form1 f = new Form1();
            f.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            button1.BackColor = Color.White;
            button2.BackColor = Color.White;
            button5.BackColor = Color.White;
            button4.BackColor = Color.Blue;
            button3.BackColor = Color.White;
            button6.BackColor = Color.White;

            marks m = new marks();
            m.Show();
        }
    }
}
       
