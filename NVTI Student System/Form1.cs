using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace NVTI_Student_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            dbconnect();
            displaydata();
            
        }

        MySqlConnection con;


        void dbconnect()
        {
            try
            {
                con = new MySqlConnection("server=localhost; user=root; pwd=; database=NVTI_s_s");
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }           



        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            

        }

        private void btsave_Click(object sender, EventArgs e)
        {

            con.Open();

            try
            {
                string sql = "insert into students (id,stname,address,sex,course,contact) values ('" + txtid.Text + "','" + txtstname.Text + "','" + txtaddress.Text + "','" + txtsex.Text + "','" + txtcourse.Text + "','" + txtcontact.Text + "')";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Records Successfully Served...", "User conformation");

                displaydata();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }

            

        }

        void clearall()
        {
            txtid.Clear();
            txtstname.Clear();
            txtaddress.Clear();
            txtsex.Clear();
            txtcourse.Clear();
            txtcontact.Clear();

            txtid.Focus();
        }

        void displaydata()
        {
            try
            {
                string sql = "select * from students";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void btnew_Click(object sender, EventArgs e)
        {
            clearall();
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtstname.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtaddress.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtsex.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtcourse.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            txtcontact.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
        }

        private void btupdate_Click(object sender, EventArgs e)
        {

            try
            {
                string sql = "update students set stname='" + txtstname.Text + "',address='" + txtaddress.Text + "',sex='" + txtsex.Text + "',course='" + txtcourse.Text + "',contact='" + txtcontact.Text + "' where id='" + txtid.Text + "'";

                con.Open();

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Record successfully updated....", "Information");

                displaydata();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }


        }

        private void btdelete_Click(object sender, EventArgs e)
        {

            try
            {
                con.Open();

                string sql = "delete from students where id='" + txtid.Text + "'";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.ExecuteNonQuery();

                
                displaydata();
                clearall();

                MessageBox.Show("Record successfully deleted....", "Conformation");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                con.Close();
            }


        }

        private void btlogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            string sql = "select * from students where id like '%" + txtsearch.Text + "%' or stname like '%"+txtsearch.Text+"%'";

            MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }
    }
}
