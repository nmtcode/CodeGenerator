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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;


namespace CodeGenerator
{
    public partial class frmMain : Form
    {
        private string _Username = "";
        private string _Password = "";
        private string connectionString = "";
        public frmMain(string Username, string Password)
        {
            InitializeComponent();
            _Username = Username;
            _Password = Password;
            connectionString = $@"Server=.;Database=master;User Id={_Username};Password={_Password};";
    }
        private void frmMain_Load(object sender, EventArgs e)
        {
            FillComboBoxDataBaseSelection();
        }
        public static DataTable GetData(string Query)
        {
            string connectionString = "Data Source=DESKTOP-3LBP28J;Initial Catalog=master;Integrated Security=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(Query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);
                return dt;
            }
        }
        private void FillComboBoxDataBaseSelection()
        {
            DataTable dt = GetData("SELECT name \r\nFROM sys.databases\r\nWHERE name NOT IN ('master', 'tempdb', 'model', 'msdb');\r\n");

            foreach (DataRow row in dt.Rows)
            {
                cbDataBaseSelection.Items.Add(row[0].ToString());
            }
        }
        private void FillComboBoxTablesSelection(string DBName)
        {
            DataTable dt = GetData($"EXEC dbo.GetTablesFromDatabase @DBName = '{DBName}';\r\n");

            // إضافة أسماء الجداول من dt
            foreach (DataRow row in dt.Rows)
            {
                LBTables.Items.Add(row[0].ToString());
            }
        }
        private void cbDataBaseSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            LBTables.Items.Clear();
            FillComboBoxTablesSelection(cbDataBaseSelection.Text);
        }
        private void chBAllTables_CheckedChanged(object sender, EventArgs e)
        {
            LBTables.Enabled = !chBAllTables.Checked;
        }
        private void Browse_Click(object sender, EventArgs e)
        {
            if(folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                lblBrowse.Text = folderBrowserDialog1.SelectedPath;
            }
        }
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if ( lblBrowse.Text == "." || cbDataBaseSelection.Text == "" || (LBTables.CheckedItems.Count == 0 && !chBAllTables.Checked) || string.IsNullOrWhiteSpace(txtNamespace.Text) )
                return;
        }
    }
}
