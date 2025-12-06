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

namespace connecttwotabledone
{
    public partial class Form1 : Form
    {
        SqlConnection cn;
        SqlCommand cmd;
        SqlDataReader rd;
        String str;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dbstudDataSet2._class' table. You can move, or remove it, as needed.
            this.classTableAdapter.Fill(this.dbstudDataSet2._class);
            // TODO: This line of code loads data into the 'dbstudDataSet1.course' table. You can move, or remove it, as needed.
            this.courseTableAdapter.Fill(this.dbstudDataSet1.course);
            // TODO: This line of code loads data into the 'dbstudDataSet.student' table. You can move, or remove it, as needed.
            this.studentTableAdapter.Fill(this.dbstudDataSet.student);

            cn = new SqlConnection("Data Source=KAHARDIXITA-153\\SQLEXPRESS;Initial Catalog=dbstud;Persist Security Info=True;User ID=sa;Password=sa123");
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = str;
            clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //DateTime dob = Convert.ToDateTime(date1.Text);
            //string formattedDob = dob.ToString("yyyy-MM-dd");
            str = "insert into student(ernollno,rollno,name,class,course,email,mob,dob) values(" + Convert.ToInt32(enroll.Text) + "," +Convert.ToInt32(roll.Text) + ",'" + name.Text + "','" + course.Text + "','" + classcombo.Text + "','" + email.Text + "'," + Convert.ToInt32(mob.Text) + ",'" + Convert.ToDateTime(date1.Text).ToString("yyyy-MM-dd") + "');";

            cmd.CommandText = str;
            MessageBox.Show(str);
            cn.Open();
            int i = cmd.ExecuteNonQuery();
            if (i > 0)
            {
                MessageBox.Show("Inserted successfully");
            }
            else
            {
                MessageBox.Show("Not Inserted successfully");
            }
            cn.Close();
            this.studentTableAdapter.Fill(this.dbstudDataSet.student);
            clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            short rollno = (short)Convert.ToInt32(roll.Text);
            str = "update student set email = '" + email.Text + "',mob=" + Convert.ToUInt32(mob.Text) + ",dob='" + Convert.ToDateTime(date1.Text).ToString("yyyy-MM-dd") + "' where rollno=" + rollno;

            cmd.CommandText = str;
            MessageBox.Show(str);
            cn.Open();
            int i = cmd.ExecuteNonQuery();
            if (i > 0)
            {
                MessageBox.Show("Updateed successfully");
            }
            else
            {
                MessageBox.Show("Not Updateed successfully");
            }
            cn.Close();
            clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            

            str = "select * from student where ernollno=" + Convert.ToInt32(enroll.Text);
            cmd.CommandText = str;

            cn.Open();
            rd = cmd.ExecuteReader();
            if (rd.HasRows)
            {
                rd.Read();
                roll.Text = rd[1].ToString();
                name.Text = rd[2].ToString();
                course.Text = rd[3].ToString();
                classcombo.Text = rd[4].ToString();
                email.Text = rd[5].ToString();
                mob.Text = rd[6].ToString();
                date1.Text = rd[7].ToString();
            }
            else
            {
                MessageBox.Show("Record not found");

            }
            rd.Close();
            cn.Close();


            //DATE TO SEARCH

            //DateTime selectedDate = Convert.ToDateTime(date1.Text);

            //str = "SELECT * FROM student WHERE dob = @dob";
            //cmd.CommandText = str;
            //////cmd.Parameters.Clear(); // clear any previously added parameters
            //////cmd.Parameters.AddWithValue("@dob", selectedDate);

            //cn.Open();
            //rd = cmd.ExecuteReader();
            //if (rd.HasRows)
            //{
            //    rd.Read();
            //    roll.Text = rd[1].ToString();
            //    name.Text = rd[2].ToString();
            //    course.Text = rd[3].ToString();
            //    classcombo.Text = rd[4].ToString();
            //    email.Text = rd[5].ToString();
            //    mob.Text = rd[6].ToString();
            //    date1.Text = rd[7].ToString();
            //}
            //else
            //{
            //    MessageBox.Show("Record not found");
            //}
            //rd.Close();
            //cn.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            short rollno = (short)Convert.ToInt64(roll.Text);
            str = "delete from student where rollno=" + rollno;
            cmd.CommandText = str;
            MessageBox.Show(str);
            cn.Open();
            int i = cmd.ExecuteNonQuery();
            if (i > 0)
            {
                MessageBox.Show("Deleted successfully");
            }
            else
            {
                MessageBox.Show("Not Deleted successfully");
            }
            cn.Close();
            clear();
        } 
        protected void clear()
        {
            enroll.Text = "";
            roll.Text = "";
            name.Text = "";
            course.Text = "";
            classcombo.Text = "";
            email.Text = "";
            mob.Text = "";
            date1.Text = "";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            clear();
        }
    }
}
