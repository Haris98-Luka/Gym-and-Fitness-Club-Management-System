using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Gym_and_Fitness_Club_Management_System_1
{
    // One page for many tables: Plans, Trainers, Fees, Equipment, Attendance, Classes
    public partial class TablePage : UserControl
    {
        private string singular;      // for example "Trainer"
        private string tableName;     // for example "Trainers"
        private string pkColumn;      // for example "TrainerId"
        private string selectSql;     // the SELECT that fills the table
        private DataTable data;

        // the Visual Studio designer uses this one
        public TablePage()
        {
            InitializeComponent();
        }

        // we use this one: new TablePage("TRAINERS", "Trainer", "Trainers", "TrainerId", "SELECT ...")
        public TablePage(string title, string singularName, string table, string pk, string sql) : this()
        {
            lblTitle.Text = title;
            singular = singularName;
            tableName = table;
            pkColumn = pk;
            selectSql = sql;
            btnAdd.Text = "ADD " + singularName.ToUpper();

            SetupGrid();

            // connect the events here in code
            dgvData.CellFormatting += dgvData_CellFormatting;
            txtSearch.TextChanged += (s, e) => ApplySearch();
            btnRefresh.Click += (s, e) => LoadData();
            btnDelete.Click += btnDelete_Click;
            btnAdd.Click += (s, e) => OpenForm(0);
            btnEdit.Click += (s, e) => EditSelected();
            dgvData.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };

            LoadData();
        }

        // colours and behaviour of the table
        private void SetupGrid()
        {
            Color dark = Color.FromArgb(22, 10, 18);

            dgvData.BackgroundColor = dark;
            dgvData.BorderStyle = BorderStyle.None;
            dgvData.GridColor = Color.FromArgb(70, 45, 60);
            dgvData.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvData.RowHeadersVisible = false;
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.ReadOnly = true;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.MultiSelect = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.RowTemplate.Height = 34;

            // header row (red)
            dgvData.EnableHeadersVisualStyles = false;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvData.ColumnHeadersHeight = 38;
            dgvData.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(150, 10, 20);
            dgvData.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(150, 10, 20);
            dgvData.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvData.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            // normal rows
            dgvData.DefaultCellStyle.BackColor = dark;
            dgvData.DefaultCellStyle.ForeColor = Color.White;
            dgvData.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 20, 20);
            dgvData.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvData.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvData.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 14, 24);
        }

        // "FullName" becomes "Full Name"
        private static string Nice(string name)
        {
            return Regex.Replace(name, "(?<=[a-z])(?=[A-Z])", " ");
        }

        // reads the rows from the database and shows them in the table
        private void LoadData()
        {
            try
            {
                data = Db.Query(selectSql);
                dgvData.DataSource = data.DefaultView;

                foreach (DataGridViewColumn col in dgvData.Columns)
                {
                    col.HeaderText = Nice(col.Name);

                    // money is shown like Rs.27000
                    if (col.Name == "Price" || col.Name == "Salary" || col.Name == "Amount" || col.Name == "Cost")
                        col.DefaultCellStyle.Format = "'Rs.'0";

                    // dates are shown like 10 Jun 2026
                    if (col.ValueType == typeof(DateTime))
                        col.DefaultCellStyle.Format = "dd MMM yyyy";
                }

                // the first column is the id, keep it narrow
                if (dgvData.Columns.Count > 0) dgvData.Columns[0].FillWeight = 40;

                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n\n" + ex.Message + "\n\nDid you run GymDB.sql? Is the server name in Db.cs correct?");
            }
        }

        // shows only the rows where some text column contains the search text
        private void ApplySearch()
        {
            if (data == null) return;

            string text = txtSearch.Text.Trim().Replace("'", "''");
            try
            {
                if (text == "")
                {
                    data.DefaultView.RowFilter = "";
                    return;
                }

                List<string> parts = new List<string>();
                foreach (DataColumn c in data.Columns)
                {
                    if (c.DataType == typeof(string))
                        parts.Add("[" + c.ColumnName + "] LIKE '%" + text + "%'");
                }
                data.DefaultView.RowFilter = string.Join(" OR ", parts.ToArray());
            }
            catch { }
        }

        // the Status column gets a colour
        private void dgvData_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (dgvData.Columns[e.ColumnIndex].Name != "Status") return;

            string v = e.Value.ToString();
            if (v == "Active" || v == "Paid" || v == "Working")
                e.CellStyle.ForeColor = Color.FromArgb(70, 225, 130);
            else if (v == "Pending" || v == "Frozen" || v == "Maintenance")
                e.CellStyle.ForeColor = Color.FromArgb(255, 200, 70);
            else if (v == "Expired" || v == "Out of Order")
                e.CellStyle.ForeColor = Color.FromArgb(255, 90, 90);
        }

        // id of the selected row (-1 if nothing is selected). The id is always the first column.
        private int SelectedId()
        {
            if (dgvData.CurrentRow == null) return -1;
            return Convert.ToInt32(dgvData.CurrentRow.Cells[0].Value);
        }

        // opens the Add / Edit form. id = 0 means "add new"
        private void OpenForm(int id)
        {
            using (RecordForm form = new RecordForm(singular, tableName, pkColumn, id))
            {
                // if the user pressed Save, reload the table
                if (form.ShowDialog() == DialogResult.OK) LoadData();
            }
        }

        private void EditSelected()
        {
            int id = SelectedId();
            if (id == -1)
            {
                MessageBox.Show("Please select a row in the table first.");
                return;
            }
            OpenForm(id);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = SelectedId();
            if (id == -1)
            {
                MessageBox.Show("Please select a row in the table first.");
                return;
            }

            DialogResult answer = MessageBox.Show("Do you really want to delete this " + singular.ToLower() + "?",
                "Delete " + singular.ToLower(), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            try
            {
                Db.Run("DELETE FROM " + tableName + " WHERE " + pkColumn + " = " + id);
                LoadData();
            }
            catch (SqlException ex)
            {
                // error 547 = this row is used by another table
                if (ex.Number == 547)
                    MessageBox.Show("This record is used in another table (for example a trainer who has members), so it cannot be deleted.");
                else
                    MessageBox.Show("Could not delete:\n\n" + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete:\n\n" + ex.Message);
            }
        }
    }
}