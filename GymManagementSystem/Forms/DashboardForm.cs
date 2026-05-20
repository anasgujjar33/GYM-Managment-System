using System;
using System.Drawing;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public class DashboardForm : Form
    {
        private Label lblWelcome;
        private Label lblSubtitle;
        private Button btnManageMembers;
        private Button btnLogout;
        private Panel panelHeader;

        public DashboardForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblWelcome = new Label();
            this.lblSubtitle = new Label();
            this.btnManageMembers = new Button();
            this.btnLogout = new Button();
            this.panelHeader = new Panel();

            // Form
            this.Text = "Gym Management System - Dashboard";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.WhiteSmoke;

            // Header Panel
            this.panelHeader.BackColor = Color.FromArgb(44, 62, 80);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 80;

            // Welcome
            this.lblWelcome.Text = "GYM DASHBOARD";
            this.lblWelcome.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            this.lblWelcome.ForeColor = Color.White;
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new Point(20, 20);
            this.panelHeader.Controls.Add(this.lblWelcome);

            // Subtitle
            this.lblSubtitle.Text = "Manage your gym efficiently and track your members.";
            this.lblSubtitle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            this.lblSubtitle.ForeColor = Color.DimGray;
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new Point(40, 110);

            // Manage Members Button
            this.btnManageMembers.Text = "Manage Members";
            this.btnManageMembers.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.btnManageMembers.BackColor = Color.FromArgb(46, 204, 113); // Green
            this.btnManageMembers.ForeColor = Color.White;
            this.btnManageMembers.FlatStyle = FlatStyle.Flat;
            this.btnManageMembers.FlatAppearance.BorderSize = 0;
            this.btnManageMembers.Cursor = Cursors.Hand;
            this.btnManageMembers.Location = new Point(190, 170);
            this.btnManageMembers.Width = 220;
            this.btnManageMembers.Height = 60;
            this.btnManageMembers.Click += BtnManageMembers_Click;

            // Logout Button
            this.btnLogout.Text = "Logout";
            this.btnLogout.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.btnLogout.BackColor = Color.FromArgb(231, 76, 60); // Red
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.Location = new Point(190, 250);
            this.btnLogout.Width = 220;
            this.btnLogout.Height = 60;
            this.btnLogout.Click += BtnLogout_Click;

            // Add controls
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.btnManageMembers);
            this.Controls.Add(this.btnLogout);
        }

        private void BtnManageMembers_Click(object sender, EventArgs e)
        {
            MemberManagementForm membersForm = new MemberManagementForm();
            membersForm.ShowDialog();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close(); // Will trigger application close since it's chained to LoginForm
        }
    }
}
