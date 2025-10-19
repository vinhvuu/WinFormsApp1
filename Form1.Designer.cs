namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            lblUsername = new Label();
            lblPassword = new Label();
            chkShowPassword = new CheckBox();
            btnConnect = new Button();
            btnLogin = new Button();
            btnRegister = new Button();
            btnChangePassword = new Button();
            btnDeleteAccount = new Button();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(150, 40);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(220, 34);
            txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(150, 80);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(220, 34);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.Location = new Point(41, 43);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(103, 28);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(41, 83);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(97, 28);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password:";
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.Location = new Point(150, 115);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(153, 29);
            chkShowPassword.TabIndex = 4;
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // btnConnect
            // 
            btnConnect.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConnect.ForeColor = SystemColors.ActiveCaptionText;
            btnConnect.Location = new Point(50, 160);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(120, 35);
            btnConnect.TabIndex = 5;
            btnConnect.Text = "Kết nối DB";
            btnConnect.Click += btnConnect_Click;
            // 
            // btnLogin
            // 
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.Location = new Point(250, 160);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(150, 35);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Đăng nhập";
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegister.Location = new Point(50, 210);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(120, 35);
            btnRegister.TabIndex = 7;
            btnRegister.Text = "Đăng kí";
            btnRegister.Click += btnRegister_Click;
            // 
            // btnChangePassword
            // 
            btnChangePassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnChangePassword.Location = new Point(250, 210);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(150, 35);
            btnChangePassword.TabIndex = 8;
            btnChangePassword.Text = "Đổi mật khẩu";
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // btnDeleteAccount
            // 
            btnDeleteAccount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeleteAccount.Location = new Point(87, 268);
            btnDeleteAccount.Name = "btnDeleteAccount";
            btnDeleteAccount.Size = new Size(260, 35);
            btnDeleteAccount.TabIndex = 9;
            btnDeleteAccount.Text = "Xoá tk k hoạt động";
            btnDeleteAccount.Click += btnDeleteAccount_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(450, 330);
            Controls.Add(btnDeleteAccount);
            Controls.Add(btnChangePassword);
            Controls.Add(btnRegister);
            Controls.Add(btnLogin);
            Controls.Add(btnConnect);
            Controls.Add(chkShowPassword);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Name = "Form1";
            Text = "Account Manager";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnDeleteAccount;
    }
}
