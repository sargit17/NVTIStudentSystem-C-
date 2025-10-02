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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            dbconnect();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        MySqlConnection con;

        void dbconnect()
        {
            try
            {
                con = new MySqlConnection("server=localhost; user=root; pwd=; database=NVTI 1");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btexit_Click(object sender, EventArgs e)
        {
           
        }

        Form1 a = new Form1();

        private void btlogin_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string sql = "select * from adminuser where Username='" + txtusername.Text + "' And Password='" + txtpassword.Text + "' ";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                if ((dt.Rows.Count) == 0)
                {
                    MessageBox.Show("Sorry wrong Username or Password... Try Again", "User Alert");
                    txtusername.Clear();
                    txtpassword.Clear();
                    txtusername.Focus();
                    return;

                }
                else
                {
                    this.Hide();
                    a.Show();
                }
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
    }
}
