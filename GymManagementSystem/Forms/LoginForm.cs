using System;
using System.Drawing;
using System.Windows.Forms;
using GymManagementSystem.Database;

namespace GymManagementSystem.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private Panel panelMain;

        public LoginForm()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase(); // Ensure DB is created on startup
        }

        private void InitializeComponent()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.lblTitle = new Label();
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.panelMain = new Panel();

            // Form
            this.Text = "Gym Management System - Login";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(44, 62, 80); // Dark Blue-Gray

            // Panel
            this.panelMain.BackColor = Color.White;
            this.panelMain.Size = new Size(350, 250);
            this.panelMain.Location = new Point((this.ClientSize.Width - 350) / 2, (this.ClientSize.Height - 250) / 2);
            this.panelMain.BorderStyle = BorderStyle.FixedSingle;

            // Title
            this.lblTitle.Text = "LOGIN";
            this.lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(130, 20);

            // Username Label
            this.lblUsername.Text = "Username:";
            this.lblUsername.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            this.lblUsername.Location = new Point(40, 80);
            this.lblUsername.AutoSize = true;

            // Username Textbox
            this.txtUsername.Location = new Point(40, 105);
            this.txtUsername.Width = 270;
            this.txtUsername.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // Password Label
            this.lblPassword.Text = "Password:";
            this.lblPassword.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            this.lblPassword.Location = new Point(40, 140);
            this.lblPassword.AutoSize = true;

            // Password Textbox
            this.txtPassword.Location = new Point(40, 165);
            this.txtPassword.Width = 270;
            this.txtPassword.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            this.txtPassword.UseSystemPasswordChar = true;

            // Login Button
            this.btnLogin.Text = "LOGIN";
            this.btnLogin.Location = new Point(40, 205);
            this.btnLogin.Width = 270;
            this.btnLogin.Height = 35;
            this.btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnLogin.BackColor = Color.FromArgb(52, 152, 219); // Bright Blue
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.Click += BtnLogin_Click;

            // Add controls to panel
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.lblUsername);
            this.panelMain.Controls.Add(this.txtUsername);
            this.panelMain.Controls.Add(this.lblPassword);
            this.panelMain.Controls.Add(this.txtPassword);
            this.panelMain.Controls.Add(this.btnLogin);

            // Add panel to form
            this.Controls.Add(this.panelMain);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (DatabaseHelper.ValidateUser(username, password))
            {
                this.Hide();
                DashboardForm dashboard = new DashboardForm();
                dashboard.FormClosed += (s, args) => this.Close();
                dashboard.Show();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
