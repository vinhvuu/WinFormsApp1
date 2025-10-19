using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        string connStr = "server=127.0.0.1;port=3306;database=testdb;user=root;password=Vinhmaxdz192005@;";

        public Form1()
        {
            InitializeComponent();
        }

        // ================= KẾT NỐI MYSQL =================
        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    // Đếm số account đang hoạt động
                    string sql = "SELECT COUNT(*) FROM Account WHERE Active = TRUE";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    MessageBox.Show("✅ Kết nối MySQL thành công!\nSố tài khoản đang hoạt động: " + count);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Kết nối thất bại: " + ex.Message);
            }
        }

        // ================= ĐĂNG NHẬP =================
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("⚠️ Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM Account WHERE AccountName=@user AND Password=@pass AND Active=TRUE";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    if (count > 0)
                        MessageBox.Show("✅ Đăng nhập thành công!");
                    else
                        MessageBox.Show("❌ Sai tài khoản hoặc mật khẩu!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập: " + ex.Message);
            }

            ClearTextBoxes();
        }

        // ================= ĐĂNG KÝ =================
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("⚠️ Vui lòng nhập tài khoản và mật khẩu!");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    // Kiểm tra tồn tại
                    string checkSql = "SELECT COUNT(*) FROM Account WHERE AccountName=@user";
                    MySqlCommand checkCmd = new MySqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@user", username);
                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (exists > 0)
                    {
                        MessageBox.Show("❌ Tên tài khoản đã tồn tại!");
                        return;
                    }

                    string insertSql = "INSERT INTO Account(AccountName, Password, Active) VALUES(@user, @pass, TRUE)";
                    MySqlCommand insertCmd = new MySqlCommand(insertSql, conn);
                    insertCmd.Parameters.AddWithValue("@user", username);
                    insertCmd.Parameters.AddWithValue("@pass", password);
                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("✅ Đăng ký thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng ký: " + ex.Message);
            }

            ClearTextBoxes();
        }

        // ================= ĐỔI MẬT KHẨU =================
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string newpass = txtPassword.Text.Trim();

            if (username == "" || newpass == "")
            {
                MessageBox.Show("⚠️ Vui lòng nhập tài khoản và mật khẩu mới!");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string sql = "UPDATE Account SET Password=@newpass WHERE AccountName=@user AND Active=TRUE";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@newpass", newpass);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        MessageBox.Show("✅ Đổi mật khẩu thành công!");
                    else
                        MessageBox.Show("❌ Không tìm thấy tài khoản hoạt động!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đổi mật khẩu: " + ex.Message);
            }

            ClearTextBoxes();
        }

        // ================= XÓA ACCOUNT KHÔNG HOẠT ĐỘNG =================
        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "DELETE FROM Account WHERE Active=FALSE";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    int rows = cmd.ExecuteNonQuery();

                    MessageBox.Show("🗑️ Đã xóa " + rows + " tài khoản không hoạt động!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa tài khoản: " + ex.Message);
            }

            ClearTextBoxes();
        }

        // ================= HIỆN / ẨN MẬT KHẨU =================
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        // ================= XÓA TEXTBOX =================
        private void ClearTextBoxes()
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
        }
    }
}
