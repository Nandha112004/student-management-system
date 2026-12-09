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
    public partial class marks : Form
    {
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=C:\\Users\\praka\\OneDrive\\Documents\\project.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
        public marks()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            button9.BackColor = Color.White;
            button8.BackColor = Color.White;
            button10.BackColor = Color.White;
            button5.BackColor = Color.Blue;
            button12.BackColor = Color.White;

            view v = new view();
            v.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            

            
            
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "insert into mark values('" + textBox4.Text + "','" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox5.Text + "','" + textBox6.Text + "','" + textBox7.Text + "','" + textBox8.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
            
            disp_data();
            MessageBox.Show("RECORD INSERTED SUCCESSFULLY");
        }
        public void disp_data()
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select *from mark";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;

           
            con.Close();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "delete from mark where student_id='" + textBox4.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            
            disp_data();
            MessageBox.Show("RECORD DELETED SUCCESSFULLY");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "update mark set internal_1='" + textBox1.Text + "',internal_2='" + textBox2.Text + "',total='" + textBox3 + "',percentage='" + textBox5 + "',college_days='" + textBox6 + "',leave_days='" + textBox7 + "',present_days ='" + textBox8 + "' where student_id='" + textBox4.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
           
            disp_data();
            MessageBox.Show("RECORD UPDATED SUCCESSFULLY");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from mark where student_id='" + textBox4.Text + "'";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            disp_data();

            textBox4.Text = "";
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            textBox5.Text = " ";
            textBox6.Text = " ";
            textBox7.Text = " ";
            textBox8.Text = " ";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int internal1 = Convert.ToInt32(textBox1.Text);
            int internal2 = Convert.ToInt32(textBox2.Text);
            int total = internal1 + internal2;
            textBox3.Text = Convert.ToString(total);
            int percentage = total / 2;
            textBox5.Text = Convert.ToString(percentage);

            int college_days = Convert.ToInt32(textBox6.Text);
            int leave_days = Convert.ToInt32(textBox7.Text);
            int present_days = college_days - leave_days;
            textBox8.Text = Convert.ToString(present_days);


        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox4.Text = "";
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            textBox5.Text = " ";
            textBox6.Text = " ";
            textBox7.Text = " ";
            textBox8.Text = " ";
        }

        private void button9_Click(object sender, EventArgs e)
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

        private void button12_Click(object sender, EventArgs e)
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

        private void button13_Click(object sender, EventArgs e)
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

        private void button8_Click(object sender, EventArgs e)
        {
            button9.BackColor = Color.White;
            button10.BackColor = Color.White;
            button12.BackColor = Color.White;
            button6.BackColor = Color.White;
            button5.BackColor = Color.White;
            button8.BackColor = Color.Blue;

            Form1 f = new Form1();
            f.Show();
        }
    }
}
