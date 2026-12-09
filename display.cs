using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace stu_mag_sys
{
    public partial class display : Form
    {
        
        public display()
        {
            InitializeComponent();
        }


        private void button3_Click(object sender, EventArgs e)
        {
            student S = new student();
            S.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            course c = new course();
            c.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            details d = new details();
            d.Show();
        }

        private void display_Load(object sender, EventArgs e)
        {
           


        }

        private void button2_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Data Source=.\\SQLEXPRESS;AttachDbFilename=C:\\Users\\praka\\OneDrive\\Documents\\project.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True";


            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select * from stu_student inner join mark on stu_student.student_id=mark.student_id";
            SqlDataAdapter Da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            Da.Fill(ds);
            dataGridView2.DataSource = ds.Tables[0];
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Data Source=.\\SQLEXPRESS;AttachDbFilename=C:\\Users\\praka\\OneDrive\\Documents\\project.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True";


            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select * from stu_student inner join course on stu_student.student_id=course.student_id";
            SqlDataAdapter Da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            Da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
        }

        private void button11_Click(object sender, EventArgs e)
        {
            marks m = new marks();
            m.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            display d = new display();
            d.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
        }
        

        
    }
}
