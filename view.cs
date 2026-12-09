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
    public partial class view : Form
    {
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=C:\\Users\\praka\\OneDrive\\Documents\\project.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
        public view()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "insert into view_stu values('" + textBox4.Text + "','" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
            textBox4.Text = "";
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            disp_data();
            MessageBox.Show("RECORD INSERTED SUCCESSFULLY");
        }
        public void disp_data()
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from view_stu";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            con.Close();

        }

        private void view_Load(object sender, EventArgs e)
        {
            disp_data();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "delete from view_stu where student_id='" + textBox4.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            textBox4.Text = "";
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            disp_data();
            MessageBox.Show("RECORD DELETED SUCCESSFULLY");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "update view_stu set student_name='"+textBox1.Text+"',course='" + textBox2.Text + "',fee='" + textBox3 + "' where student_id='" + textBox4.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            textBox4.Text = "";
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            disp_data();
            MessageBox.Show("RECORD UPDATED SUCCESSFULLY");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            disp_data();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from view_stu where student_id='" + textBox4.Text + "'";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            con.Close();
            textBox4.Text = "";
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";

            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button3.BackColor = Color.Blue;
            button4.BackColor = Color.White;
            button10.BackColor = Color.White;
            button5.BackColor = Color.White;
            button6.BackColor = Color.White;

            student s = new student();
            s.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            button3.BackColor = Color.White;
            button4.BackColor = Color.Blue;
            button10.BackColor = Color.White;
            button5.BackColor = Color.White;
            button6.BackColor = Color.White;

            course s = new course();
            s.Show();

        }

        private void button10_Click(object sender, EventArgs e)
        {
            button3.BackColor = Color.White;
            button4.BackColor = Color.White;
            button10.BackColor = Color.Blue;
            button5.BackColor = Color.White;
            button6.BackColor = Color.White;

            details d = new details();
            d.Show();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            button3.BackColor = Color.White;
            button4.BackColor = Color.White;
            button10.BackColor = Color.White;
            button5.BackColor = Color.Blue;
            button6.BackColor = Color.White;

            view v = new view();
            v.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            button3.BackColor = Color.White;
            button4.BackColor = Color.White;
            button10.BackColor = Color.White;
            button5.BackColor = Color.White;
            button6.BackColor = Color.Blue;

            Form1 f = new Form1();
            f.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            marks m = new marks();
            m.Show();
        }
    }
}
