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
    public partial class details : Form
    {
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=C:\\Users\\praka\\OneDrive\\Documents\\project.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
        public details()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button3.BackColor = Color.Blue;
            button4.BackColor = Color.White;
            button5.BackColor = Color.White;
            button10.BackColor = Color.White;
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

            display v = new display();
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

        private void button7_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "insert into details values('" + textBox7.Text + "','" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
            
            disp_data();
            MessageBox.Show("RECORD INERTED SUCCESSFULLY");
        }
        public void disp_data()
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from details";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            con.Close();

        }

        private void button8_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "delete from details where student_id='" + textBox7.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
           
            disp_data();
            MessageBox.Show("RECORD DELETED SUCCESSFULLY");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "update details set father_name='" + textBox1.Text + "',mother_name='" + textBox2.Text + "',mobile_number='" + textBox3.Text + "',occupation='" + textBox4.Text + "',salary='" + textBox5.Text + "' where student_id='" + textBox7.Text + "'";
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
            cmd.CommandText = "select * from details where student_id='" + textBox7.Text + "'";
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

            textBox7.Text = " ";
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            textBox4.Text = " ";
            textBox5.Text = " ";
        }

        private void details_Load(object sender, EventArgs e)
        {
            disp_data();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            marks m = new marks();
            m.Show();
        }
    }
}
