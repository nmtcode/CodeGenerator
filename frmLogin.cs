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

namespace CodeGenerator
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!(string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text)))
            {
                if(!IsConnected(txtUsername.Text, txtPassword.Text))
                {
                    MessageBox.Show("Wrong Username/Password");
                }
                else
                {
                    Form frm = new frmMain(txtUsername.Text, txtPassword.Text);
                    this.Hide();
                    frm.ShowDialog();
                    this.Show();
                }
            }
        }

        bool IsConnected(string Username, string Password)
        {
            string connectionString = $@"Server=.;Database=master;User Id={Username};Password={Password};";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // محاولة فتح الاتصال
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

        }
    }
}
