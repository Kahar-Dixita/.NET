using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Connected
{
    public partial class Form1 : Form
    {
        SqlConnection cn;
        SqlCommand cmd;
        SqlDataReader rd;
        String str;
        SqlDataAdapter da;
        DataSet ds;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cn = new SqlConnection("Data Source=KAHARDIXITA-153\\SQLEXPRESS;Initial Catalog=connect_f;Persist Security Info=True;User ID=sa;Password=sa123");
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandType = CommandType.Text;
            clear_();
            LoadData();
        }

        private void LoadData()
        {
            str = "select * from org";
            cmd.CommandText = str;
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "org");
            dataGridView1.DataSource = ds.Tables["org"];
            dataGridView1.Refresh();
        }

        private void clear_()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            //button2.Enabled = true;
            //button3.Enabled = false;
            //button4.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            str = "select * from org where id=" + Convert.ToInt32(textBox1.Text);
            cmd.CommandText = str;

            cn.Open();
            rd = cmd.ExecuteReader();
            if (rd.HasRows)
            {
                rd.Read();
                textBox2.Text = rd[1].ToString();
                textBox3.Text = rd[2].ToString();
                textBox4.Text = rd[3].ToString();
            }
            else
            {
                MessageBox.Show("Record not found");
               
            }
            //clear_();
            rd.Close();
            cn.Close();
            //LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            str = "insert into org values(" + Convert.ToInt16(textBox1.Text) + ",'" + textBox2.Text + "'," + Convert.ToInt64(textBox3.Text) + ",'" + textBox4.Text + "')";
            //str = "insert into student(ernollno,rollno,name,class,course,email,mob,dob) values(" + Convert.ToInt32(enroll.Text) + "," + Convert.ToInt32(roll.Text) + ",'" + name.Text + "','" + course.Text + "','"
            //    + classcombo.Text + "','" + email.Text + "'," + Convert.ToInt32(mob.Text) + ",'" + Convert.ToDateTime(date1.Text).ToString("yyyy-MM-dd") + "');";

            //str = "update org set name ='" + textBox2.Text + "',contact_no=" + Convert.ToInt64(textBox3.Text) + ",email='" + textBox4.Text + "'where id=" + Convert.ToInt32(textBox1.Text);

            MessageBox.Show(str);
            cmd.CommandText = str;
            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();
            clear_();
            LoadData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            str="delete from org where id=" + Convert.ToInt32(textBox1.Text);
            cmd.CommandText = str;
            cn.Open();
            int i = cmd.ExecuteNonQuery();
            if (i > 0)
            {
                MessageBox.Show("Record Deleted");
            }else
            {
                MessageBox.Show("Record not Deleted");
            }
            cn.Close();
            LoadData();
            clear_();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            str = "update org set name ='" + textBox2.Text + "',contact_no="+Convert.ToInt64(textBox3.Text)+",email='"+textBox4.Text+"'where id="+Convert.ToInt32(textBox1.Text);
            MessageBox.Show(str);
            cmd.CommandText = str;
            cn.Open();
            int i = cmd.ExecuteNonQuery();
            if(i>0)
            {
                MessageBox.Show("Record update");
            }
            else
            {
                MessageBox.Show("Record not updated");
            }
            cn.Close();
            LoadData();
            clear_();
        }
        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            //str = "insert into org values(" + Convert.ToInt32(textBox1.Text) + ",'"
            //                                                + textBox2.Text + "',"
            //                                                + Convert.ToInt64(textBox3.Text)
            //                                                + ",'" + textBox4.Text + "')";
        }
    
      
    }
}

