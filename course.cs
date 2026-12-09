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
    public partial class course : Form
    {
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=C:\\Users\\praka\\OneDrive\\Documents\\project.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
        public course()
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

 
        private void button2_Click(object sender, EventArgs e)
        {
            button1.BackColor = Color.White;
            button2.BackColor = Color.Blue;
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
            button3.BackColor = Color.White;
            button6.BackColor = Color.Blue;


            Form1 f = new Form1();
            f.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "insert into course values('" + textBox1.Text + "','" + comboBox1.SelectedItem + "','" + comboBox2.SelectedItem + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
           
            disp_data();
            MessageBox.Show("RECORD INSERED SUCCESSFULLY");
        }
        public void disp_data()
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from course";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;

           
            con.Close();

        }

        private void button9_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "delete from course where student_id='" + textBox1.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
           
            disp_data();
            MessageBox.Show("RECORD DELETED SUCCESSFULLY");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "update course set course='" + comboBox1.SelectedItem + "',college='" + comboBox2.SelectedItem + "',fee='"+textBox2.Text+"',start_date='"+textBox3.Text+"',end_date='"+textBox4.Text+"' where student_id='" + textBox1.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            
            disp_data();
            MessageBox.Show("RECORD UPDATED SUCCESSFULLY");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            disp_data();

            textBox1.Text = " ";
            comboBox1.ResetText();
            comboBox2.ResetText();
            textBox2.Text = " ";
            textBox3.Text = " ";
            textBox4.Text = " ";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from course where student_id='" + textBox1.Text + "'";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            
        }

        private void course_Load(object sender, EventArgs e)
        {
            disp_data();

           
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            marks m = new marks();
            m.Show();
        }
        }
    }
