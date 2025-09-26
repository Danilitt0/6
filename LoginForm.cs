using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace masterpol1
{
	public partial class LoginForm : Form
	{
		public LoginForm()
		{
			InitializeComponent();
		}

		private TextBox txtLogin;
		private TextBox txtPassword;
		private Button btnLogin;
		private Label lblError;
		private Label lblLogin;
		private Label lblPassword;

		private void InitializeComponent()
		{
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtLogin
            // 
            this.txtLogin.Location = new System.Drawing.Point(24, 24);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(220, 22);
            this.txtLogin.TabIndex = 0;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(24, 64);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '•';
            this.txtPassword.Size = new System.Drawing.Size(220, 22);
            this.txtPassword.TabIndex = 1;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.btnLogin.Location = new System.Drawing.Point(24, 100);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(220, 28);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Войти";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.ForeColor = System.Drawing.Color.Firebrick;
            this.lblError.Location = new System.Drawing.Point(24, 138);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(0, 16);
            this.lblError.TabIndex = 3;
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(24, 6);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(46, 16);
            this.lblLogin.TabIndex = 100;
            this.lblLogin.Text = "Логин";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(24, 46);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(56, 16);
            this.lblPassword.TabIndex = 101;
            this.lblPassword.Text = "Пароль";
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnLogin;
            this.ClientSize = new System.Drawing.Size(270, 175);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.lblPassword);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Авторизация";
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		private void btnLogin_Click(object sender, EventArgs e)
		{
            var login = (txtLogin.Text ?? "").Trim();
            var pass = txtPassword.Text ?? "";
            if (login.Length == 0 || pass.Length == 0)
            {
                lblError.Text = "Введите логин и пароль";
                return;
            }

            try
            {
                using (var conn = new SqlConnection(Properties.Settings.Default.Иванов_Данила_УПConnectionString))
                using (var cmd = new SqlCommand("SELECT TOP 1 [Роль] FROM dbo.[Пользователи] WHERE [Логин]=@l AND [Пароль]=@p", conn))
                {
                    cmd.Parameters.Add("@l", SqlDbType.NVarChar, 50).Value = login;
                    cmd.Parameters.Add("@p", SqlDbType.NVarChar, 255).Value = pass;
                    conn.Open();
                    var roleObj = cmd.ExecuteScalar();
                    if (roleObj == null || roleObj == DBNull.Value)
                    {
                        lblError.Text = "Неверный логин или пароль";
                        return;
                    }

                    var roleStr = Convert.ToString(roleObj);
                    var role = MapRole(roleStr);
                    UserSession.SignIn(login, role);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
		}

        private UserRole MapRole(string roleStr)
        {
            switch ((roleStr ?? string.Empty).Trim())
            {
                case "Администратор": return UserRole.Администратор;
                case "Менеджер": return UserRole.Менеджер;
                case "Поставщик": return UserRole.Поставщик;
                case "Партнёр": return UserRole.Партнёр;
                default: return UserRole.Партнёр;
            }
        }
	}
}


