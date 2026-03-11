using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace AkademikADOApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Connection String
        string connString = "Data Source=DESKTOP-9CO1LSM\\SQLDEVNEW;Initial Catalog=DBAkademikADO;Integrated Security=True";

        // SqlConnection object
        SqlConnection conn;

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(connString);
                conn.Open();
                lblStatus.Text = "Status: Database Connected";
                MessageBox.Show("Koneksi ke database berhasil!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi gagal: " + ex.Message);
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn != null && conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                    lblStatus.Text = "Status: Database Disconnected";
                    MessageBox.Show("Koneksi ke database ditutup!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menutup koneksi: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
