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
    public partial class student : Form
    {
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=C:\\Users\\praka\\OneDrive\\Documents\\project.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
        public student()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void student_Load(object sender, EventArgs e)
        {
            disp_data();

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

            button10.BackColor = Color.Blue;
            button12.BackColor = Color.White;
            button9.BackColor = Color.White;
            button8.BackColor = Color.White;
          
            student s = new student();
            s.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            
            button12.BackColor = Color.Blue;
            button10.BackColor = Color.White;
            button9.BackColor = Color.White;
            button8.BackColor = Color.White;
          
            course s = new course();
            s.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {

            button9.BackColor = Color.Blue;
            button10.BackColor = Color.White;
            button12.BackColor = Color.White;
            button8.BackColor = Color.White;
          
            display v = new display();
            v.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
         
            button8.BackColor = Color.Blue;
            button10.BackColor = Color.White;
            button12.BackColor = Color.White;
            button9.BackColor = Color.White;

            Form1 f = new Form1();
            f.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
              con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "insert into stu_student values('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + comboBox1.SelectedItem + "','" + textBox4.Text + "','" + textBox5.Text + "','" + textBox6.Text + "')";
                cmd.ExecuteNonQuery();
                con.Close();

                disp_data();
                MessageBox.Show("INCORRECT DATA FIELD AND INCORRECT PHONE NUMBER!!!");
            
          
        }
        public void disp_data()
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from stu_student";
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
            cmd.CommandText = "delete from stu_student where student_id='" + textBox1.Text + "'";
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
            cmd.CommandText = "update stu_student set phone_number='" + textBox6.Text + "',email_id='" + textBox5.Text + "',address='" + textBox4.Text + "',gender='" + comboBox1.SelectedItem + "',dob='" + textBox3.Text + "',student_name='" + textBox2.Text + "' where student_id='" + textBox1.Text + "'";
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
            cmd.CommandText = "select * from stu_student where student_id='" + textBox1.Text + "'";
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

            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            comboBox1.ResetText();
            textBox4.Text = " ";
            textBox5.Text = " ";
            textBox6.Text = " ";
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {
            details d = new details();
            d.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            marks m = new marks();
            m.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
