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
using System.Security.Cryptography;

namespace WindowsFormsApp1
{
    public partial class LoginApp : Form
    {
        private string connectstring = "Data Source=LAPTOP-PCJITTQT\\THEANH;Initial Catalog=QuanLySinhVienDonGian;Integrated Security=True;";
        public LoginApp()
        {
            InitializeComponent();
            CenterToScreen();
        }

        private void btnEsc_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public static string user;

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            user = username;

            using (SqlConnection conn = new SqlConnection(connectstring))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("SP_LOGIN_NV", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TENDN", username);
                    cmd.Parameters.AddWithValue("@MATKHAU", password);

                    try
                    {

                        cmd.ExecuteNonQuery();


                        MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        ListNV nV = new ListNV();
                        nV.ShowDialog();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }





        private string ComputeMD5Hash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        private string ComputeSHA1Hash(string input)
        {
            using (SHA1 sha1 = SHA1.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = sha1.ComputeHash(inputBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }







    }
}
