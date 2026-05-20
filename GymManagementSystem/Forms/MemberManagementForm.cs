using System;
using System.Drawing;
using System.Windows.Forms;
using GymManagementSystem.Database;
using GymManagementSystem.Models;
using System.Collections.Generic;

namespace GymManagementSystem.Forms
{
    public class MemberManagementForm : Form
    {
        private DataGridView dgvMembers;
        
        // Form Controls
        private GroupBox gbDetails;
        private TextBox txtFullName;
        private NumericUpDown nudAge;
        private ComboBox cmbGender;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private DateTimePicker dtpJoinDate;
        private ComboBox cmbMembershipPlan;
        private TextBox txtMonthlyFee;
        
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        
        private int selectedMemberId = 0;

        public MemberManagementForm()
        {
            InitializeComponent();
            LoadMembers();
        }

        private void InitializeComponent()
        {
            this.Text = "Manage Members";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // DataGridView
            this.dgvMembers = new DataGridView();
            this.dgvMembers.Location = new Point(20, 20);
            this.dgvMembers.Size = new Size(600, 520);
            this.dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMembers.MultiSelect = false;
            this.dgvMembers.ReadOnly = true;
            this.dgvMembers.AllowUserToAddRows = false;
            this.dgvMembers.BackgroundColor = Color.White;
            this.dgvMembers.CellClick += DgvMembers_CellClick;

            // GroupBox for details
            this.gbDetails = new GroupBox();
            this.gbDetails.Text = "Member Details";
            this.gbDetails.Location = new Point(640, 20);
            this.gbDetails.Size = new Size(320, 420);
            this.gbDetails.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Inside GroupBox Y-offset tracker
            int startY = 30;
            int inputOffset = 25;
            int rowHeight = 60;
            Font regularFont = new Font("Segoe UI", 10, FontStyle.Regular);

            // Full Name
            Label lblFullName = new Label { Text = "Full Name:", Location = new Point(15, startY), AutoSize = true, Font = regularFont };
            this.txtFullName = new TextBox { Location = new Point(15, startY + inputOffset), Width = 280, Font = regularFont };
            
            // Age
            Label lblAge = new Label { Text = "Age:", Location = new Point(15, startY + rowHeight), AutoSize = true, Font = regularFont };
            this.nudAge = new NumericUpDown { Location = new Point(15, startY + rowHeight + inputOffset), Width = 135, Font = regularFont, Maximum = 100, Minimum = 10 };
            
            // Gender
            Label lblGender = new Label { Text = "Gender:", Location = new Point(160, startY + rowHeight), AutoSize = true, Font = regularFont };
            this.cmbGender = new ComboBox { Location = new Point(160, startY + rowHeight + inputOffset), Width = 135, DropDownStyle = ComboBoxStyle.DropDownList, Font = regularFont };
            this.cmbGender.Items.AddRange(new string[] { "Male", "Female", "Other" });
            this.cmbGender.SelectedIndex = 0;

            // Phone
            Label lblPhone = new Label { Text = "Phone:", Location = new Point(15, startY + rowHeight * 2), AutoSize = true, Font = regularFont };
            this.txtPhone = new TextBox { Location = new Point(15, startY + rowHeight * 2 + inputOffset), Width = 280, Font = regularFont };

            // Address
            Label lblAddress = new Label { Text = "Address:", Location = new Point(15, startY + rowHeight * 3), AutoSize = true, Font = regularFont };
            this.txtAddress = new TextBox { Location = new Point(15, startY + rowHeight * 3 + inputOffset), Width = 280, Multiline = true, Height = 50, Font = regularFont };

            // Join Date
            Label lblJoinDate = new Label { Text = "Join Date:", Location = new Point(15, startY + rowHeight * 4 + 10), AutoSize = true, Font = regularFont };
            this.dtpJoinDate = new DateTimePicker { Location = new Point(15, startY + rowHeight * 4 + 35), Width = 280, Format = DateTimePickerFormat.Short, Font = regularFont };

            // Plan & Fee
            Label lblMembershipPlan = new Label { Text = "Plan:", Location = new Point(15, startY + rowHeight * 5 + 10), AutoSize = true, Font = regularFont };
            this.cmbMembershipPlan = new ComboBox { Location = new Point(15, startY + rowHeight * 5 + 35), Width = 135, DropDownStyle = ComboBoxStyle.DropDownList, Font = regularFont };
            this.cmbMembershipPlan.Items.AddRange(new string[] { "Basic", "Standard", "Premium" });
            this.cmbMembershipPlan.SelectedIndex = 0;

            Label lblMonthlyFee = new Label { Text = "Fee ($):", Location = new Point(160, startY + rowHeight * 5 + 10), AutoSize = true, Font = regularFont };
            this.txtMonthlyFee = new TextBox { Location = new Point(160, startY + rowHeight * 5 + 35), Width = 135, Font = regularFont };

            // Add fields to GroupBox
            this.gbDetails.Controls.Add(lblFullName); this.gbDetails.Controls.Add(txtFullName);
            this.gbDetails.Controls.Add(lblAge); this.gbDetails.Controls.Add(nudAge);
            this.gbDetails.Controls.Add(lblGender); this.gbDetails.Controls.Add(cmbGender);
            this.gbDetails.Controls.Add(lblPhone); this.gbDetails.Controls.Add(txtPhone);
            this.gbDetails.Controls.Add(lblAddress); this.gbDetails.Controls.Add(txtAddress);
            this.gbDetails.Controls.Add(lblJoinDate); this.gbDetails.Controls.Add(dtpJoinDate);
            this.gbDetails.Controls.Add(lblMembershipPlan); this.gbDetails.Controls.Add(cmbMembershipPlan);
            this.gbDetails.Controls.Add(lblMonthlyFee); this.gbDetails.Controls.Add(txtMonthlyFee);

            // Buttons
            this.btnAdd = CreateButton("Add", 640, 460, Color.FromArgb(46, 204, 113));
            this.btnAdd.Click += BtnAdd_Click;

            this.btnUpdate = CreateButton("Update", 755, 460, Color.FromArgb(52, 152, 219));
            this.btnUpdate.Click += BtnUpdate_Click;

            this.btnDelete = CreateButton("Delete", 640, 500, Color.FromArgb(231, 76, 60));
            this.btnDelete.Click += BtnDelete_Click;

            this.btnClear = CreateButton("Clear", 755, 500, Color.Gray);
            this.btnClear.Click += BtnClear_Click;

            // Add controls to form
            this.Controls.Add(this.dgvMembers);
            this.Controls.Add(this.gbDetails);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
        }

        private Button CreateButton(string text, int x, int y, Color bg)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Width = 105;
            btn.Height = 35;
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            return btn;
        }

        private void LoadMembers()
        {
            List<Member> members = DatabaseHelper.GetAllMembers();
            dgvMembers.DataSource = null;
            dgvMembers.DataSource = members;
        }

        private void DgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMembers.Rows[e.RowIndex];
                selectedMemberId = Convert.ToInt32(row.Cells["Id"].Value);
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                nudAge.Value = Convert.ToInt32(row.Cells["Age"].Value);
                cmbGender.SelectedItem = row.Cells["Gender"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
                dtpJoinDate.Value = Convert.ToDateTime(row.Cells["JoinDate"].Value);
                cmbMembershipPlan.SelectedItem = row.Cells["MembershipPlan"].Value.ToString();
                txtMonthlyFee.Text = row.Cells["MonthlyFee"].Value.ToString();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please fill at least Full Name and Phone.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal fee = 0;
            decimal.TryParse(txtMonthlyFee.Text, out fee);

            var member = new Member
            {
                FullName = txtFullName.Text.Trim(),
                Age = (int)nudAge.Value,
                Gender = cmbGender.SelectedItem.ToString(),
                Phone = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                JoinDate = dtpJoinDate.Value,
                MembershipPlan = cmbMembershipPlan.SelectedItem.ToString(),
                MonthlyFee = fee
            };

            DatabaseHelper.AddMember(member);
            MessageBox.Show("Member Added Successfully!");
            BtnClear_Click(null, null);
            LoadMembers();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedMemberId == 0)
            {
                MessageBox.Show("Please select a member to update.");
                return;
            }

            decimal fee = 0;
            decimal.TryParse(txtMonthlyFee.Text, out fee);

            var member = new Member
            {
                Id = selectedMemberId,
                FullName = txtFullName.Text.Trim(),
                Age = (int)nudAge.Value,
                Gender = cmbGender.SelectedItem.ToString(),
                Phone = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                JoinDate = dtpJoinDate.Value,
                MembershipPlan = cmbMembershipPlan.SelectedItem.ToString(),
                MonthlyFee = fee
            };

            DatabaseHelper.UpdateMember(member);
            MessageBox.Show("Member Updated Successfully!");
            BtnClear_Click(null, null);
            LoadMembers();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedMemberId == 0)
            {
                MessageBox.Show("Please select a member to delete.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this member?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                DatabaseHelper.DeleteMember(selectedMemberId);
                MessageBox.Show("Member Deleted Successfully!");
                BtnClear_Click(null, null);
                LoadMembers();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            selectedMemberId = 0;
            txtFullName.Clear();
            nudAge.Value = nudAge.Minimum;
            cmbGender.SelectedIndex = 0;
            txtPhone.Clear();
            txtAddress.Clear();
            dtpJoinDate.Value = DateTime.Now;
            cmbMembershipPlan.SelectedIndex = 0;
            txtMonthlyFee.Clear();
        }
    }
}
