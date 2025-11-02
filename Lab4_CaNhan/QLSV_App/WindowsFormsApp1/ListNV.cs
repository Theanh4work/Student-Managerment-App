using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ListNV : Form
    {
        private string connectionString = "Data Source=LAPTOP-PCJITTQT\\THEANH;Initial Catalog=QuanLySinhVienDonGian;Integrated Security=True;Encrypt=False;";

        public ListNV()
        {
            InitializeComponent();
            CenterToScreen();
            ListLoad();
            
        }

        private void ListNV_Load(object sender, EventArgs e)
        {

           
        }

        private void ListLoad()
        {

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();


                    using (SqlCommand cmd = new SqlCommand("SP_SEL_ENCRYPT_NHANVIEN", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;


                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        using (SqlCommand cmdDecrypt = new SqlCommand("SP_SEL_DECRYPT_LUONG_NHANVIEN", conn))
                        {
                            cmdDecrypt.CommandType = CommandType.StoredProcedure;

                            SqlDataAdapter decryptAdapter = new SqlDataAdapter(cmdDecrypt);
                            DataTable decryptTable = new DataTable();
                            decryptAdapter.Fill(decryptTable);
                            dataGridView1.DataSource = decryptTable;
                        }
                    }

                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



        private void btn_InsertNV_Click(object sender, EventArgs e)
        {
            
            string manv = txtMaNV.Text;
            string hoten = txtHoTen.Text;
            string email = txtEmail.Text;
            string luong = txtLuong.Text;
            string tendn = txtTenDN.Text;
            string matkhau = txtMK.Text;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INS_ENCRYPT_NV", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                   
                    cmd.Parameters.AddWithValue("@MANV", manv);
                    cmd.Parameters.AddWithValue("@HOTEN", hoten);
                    cmd.Parameters.AddWithValue("@EMAIL", email);
                    cmd.Parameters.AddWithValue("@LUONG", luong);
                    cmd.Parameters.AddWithValue("@TENDN", tendn);
                    cmd.Parameters.AddWithValue("@MATKHAU", matkhau);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery(); 
                        MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ListLoad();

                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btn_esc_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
