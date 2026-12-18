using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Gym_and_Fitness_Club_Management_System_1
{
    public partial class MembersPage : UserControl
    {
        // all members are kept here; the search only hides rows, it does not ask the database again
        private DataTable memberTable;

        public MembersPage()
        {
            InitializeComponent();

            // the Visual Studio designer must not touch the database
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            SetupGrid();

            // connect the events here in code
            dgvMembers.CellFormatting += dgvMembers_CellFormatting;
            txtSearch.TextChanged += (s, e) => ApplySearch();
            btnRefresh.Click += (s, e) => LoadMembers();
            btnDelete.Click += btnDelete_Click;
            btnAdd.Click += (s, e) => OpenForm(0);
            btnEdit.Click += (s, e) => EditSelected();
            dgvMembers.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };

            LoadMembers();
        }

        // colours and behaviour of the table
        private void SetupGrid()
        {
            Color dark = Color.FromArgb(22, 10, 18);

            dgvMembers.BackgroundColor = dark;
            dgvMembers.BorderStyle = BorderStyle.None;
            dgvMembers.GridColor = Color.FromArgb(70, 45, 60);
            dgvMembers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvMembers.RowHeadersVisible = false;
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.AllowUserToDeleteRows = false;
            dgvMembers.ReadOnly = true;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.MultiSelect = false;
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembers.RowTemplate.Height = 34;

            // header row (red)
            dgvMembers.EnableHeadersVisualStyles = false;
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMembers.ColumnHeadersHeight = 38;
            dgvMembers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(150, 10, 20);
            dgvMembers.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(150, 10, 20);
            dgvMembers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMembers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            // normal rows
            dgvMembers.DefaultCellStyle.BackColor = dark;
            dgvMembers.DefaultCellStyle.ForeColor = Color.White;
            dgvMembers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 20, 20);
            dgvMembers.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvMembers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvMembers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 14, 24);
        }

        // reads the members from the database and shows them in the table
        private void LoadMembers()
        {
            try
            {
                memberTable = Db.Query(
                    "SELECT m.MemberId, m.FullName, m.Gender, m.Age, m.Phone, m.JoinDate, p.PlanName, t.FullName AS TrainerName, m.Status " +
                    "FROM Members m " +
                    "JOIN MembershipPlans p ON p.PlanId = m.PlanId " +
                    "JOIN Trainers t ON t.TrainerId = m.TrainerId");

                dgvMembers.DataSource = memberTable.DefaultView;

                // "FullName" is shown as "Full Name", and so on
                foreach (DataGridViewColumn col in dgvMembers.Columns)
                    col.HeaderText = Regex.Replace(col.Name, "(?<=[a-z])(?=[A-Z])", " ");

                dgvMembers.Columns["MemberId"].FillWeight = 40;
                dgvMembers.Columns["Age"].FillWeight = 40;
                dgvMembers.Columns["JoinDate"].DefaultCellStyle.Format = "dd MMM yyyy";

                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n\n" + ex.Message + "\n\nDid you run GymDB.sql? Is the server name in Db.cs correct?");
            }
        }

        // shows only the rows that match the search text
        private void ApplySearch()
        {
            if (memberTable == null) return;

            string text = txtSearch.Text.Trim().Replace("'", "''");
            try
            {
                if (text == "")
                    memberTable.DefaultView.RowFilter = "";
                else
                    memberTable.DefaultView.RowFilter =
                        "FullName LIKE '%" + text + "%' OR Phone LIKE '%" + text + "%' OR PlanName LIKE '%" + text + "%'";
            }
            catch { }
        }

        // the Status column gets a colour
        private void dgvMembers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (dgvMembers.Columns[e.ColumnIndex].Name != "Status") return;

            string v = e.Value.ToString();
            if (v == "Active") e.CellStyle.ForeColor = Color.FromArgb(70, 225, 130);
            else if (v == "Pending" || v == "Frozen") e.CellStyle.ForeColor = Color.FromArgb(255, 200, 70);
            else if (v == "Expired") e.CellStyle.ForeColor = Color.FromArgb(255, 90, 90);
        }

        // MemberId of the selected row (-1 if nothing is selected)
        private int SelectedId()
        {
            if (dgvMembers.CurrentRow == null) return -1;
            return Convert.ToInt32(dgvMembers.CurrentRow.Cells["MemberId"].Value);
        }

        // opens the Add / Edit form. id = 0 means "add new"
        private void OpenForm(int id)
        {
            using (MemberForm form = new MemberForm(id))
            {
                // if the user pressed Save, reload the table
                if (form.ShowDialog() == DialogResult.OK) LoadMembers();
            }
        }

        private void EditSelected()
        {
            int id = SelectedId();
            if (id == -1)
            {
                MessageBox.Show("Please select a member in the table first.");
                return;
            }
            OpenForm(id);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = SelectedId();
            if (id == -1)
            {
                MessageBox.Show("Please select a member in the table first.");
                return;
            }

            string name = dgvMembers.CurrentRow.Cells["FullName"].Value.ToString();
            DialogResult answer = MessageBox.Show("Do you really want to delete " + name + "?",
                "Delete member", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            try
            {
                Db.Run("DELETE FROM Members WHERE MemberId = " + id);
                LoadMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete:\n\n" + ex.Message);
            }
        }
    }
}