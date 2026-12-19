using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Gym_and_Fitness_Club_Management_System_1
{
    // One Add / Edit form for many tables. The input boxes are made by code from the table columns.
    public partial class RecordForm : Form
    {
        private string tableName;
        private string pkColumn;
        private int recordId;                 // 0 = add new, anything else = edit that row
        private DataTable schema;             // an empty copy of the table, only used to read the columns

        private List<string> colNames = new List<string>();
        private Dictionary<string, Control> inputs = new Dictionary<string, Control>();

        // fixed choices for some columns ("Table.Column" -> list)
        private static readonly Dictionary<string, string[]> Options = new Dictionary<string, string[]>
        {
            { "Fees.PaymentMethod", new[] { "Cash", "Card", "EasyPaisa", "JazzCash", "Bank Transfer" } },
            { "Fees.Status", new[] { "Paid", "Pending" } },
            { "Equipment.Category", new[] { "Cardio", "Strength", "Free Weights", "Functional", "Accessories" } },
            { "Equipment.Status", new[] { "Working", "Maintenance", "Out of Order" } },
            { "GymClasses.ClassDay", new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" } }
        };

        // the Visual Studio designer uses this one
        public RecordForm()
        {
            InitializeComponent();
        }

        // we use this one: new RecordForm("Trainer", "Trainers", "TrainerId", 0)
        public RecordForm(string singularName, string table, string pk, int id) : this()
        {
            tableName = table;
            pkColumn = pk;
            recordId = id;

            lblTitle.Text = (id == 0 ? "ADD " : "EDIT ") + singularName.ToUpper();

            btnSave.Click += btnSave_Click;
            btnCancel.DialogResult = DialogResult.Cancel;   // Cancel closes the form by itself
            AcceptButton = btnSave;
            CancelButton = btnCancel;

            try
            {
                BuildFields();
                if (recordId != 0) LoadRecord();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n\n" + ex.Message);
            }
        }

        private static string Nice(string name)
        {
            return Regex.Replace(name, "(?<=[a-z])(?=[A-Z])", " ");
        }

        // these columns may stay empty
        private static bool IsOptional(string name)
        {
            return name == "Email" || name == "Description" || name == "CheckOut";
        }

        // makes one label + one input box for every column of the table (except the id)
        private void BuildFields()
        {
            schema = Db.Query("SELECT * FROM " + tableName + " WHERE 1 = 0");

            int i = 0;
            foreach (DataColumn c in schema.Columns)
            {
                if (c.ColumnName == pkColumn) continue;

                // two boxes in every row
                int x = (i % 2) * 260;
                int y = (i / 2) * 72;

                Label lbl = new Label();
                lbl.Text = Nice(c.ColumnName).ToUpper();
                lbl.AutoSize = true;
                lbl.ForeColor = Color.FromArgb(175, 155, 165);
                lbl.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                lbl.Location = new Point(x, y);

                Control input = MakeInput(c);
                input.Location = new Point(x, y + 22);
                input.Width = 240;

                pnlFields.Controls.Add(lbl);
                pnlFields.Controls.Add(input);

                inputs[c.ColumnName] = input;
                colNames.Add(c.ColumnName);
                i++;
            }
        }

        // decides which kind of input box a column needs
        private Control MakeInput(DataColumn c)
        {
            string name = c.ColumnName;
            string key = tableName + "." + name;

            // ids that point to another table: show names, save the id
            if (name == "MemberId") return MakeLookup("SELECT MemberId, FullName FROM Members", "MemberId", "FullName");
            if (name == "PlanId") return MakeLookup("SELECT PlanId, PlanName FROM MembershipPlans", "PlanId", "PlanName");
            if (name == "TrainerId") return MakeLookup("SELECT TrainerId, FullName FROM Trainers", "TrainerId", "FullName");

            // fixed list of choices
            if (Options.ContainsKey(key))
            {
                ComboBox box = NewCombo();
                box.Items.AddRange(Options[key]);
                box.SelectedIndex = 0;
                return box;
            }

            // date
            if (c.DataType == typeof(DateTime))
            {
                DateTimePicker dt = new DateTimePicker();
                dt.Format = DateTimePickerFormat.Short;
                dt.Font = new Font("Segoe UI", 11f);
                return dt;
            }

            // numbers
            if (c.DataType == typeof(int) || c.DataType == typeof(decimal))
            {
                NumericUpDown num = new NumericUpDown();
                num.Minimum = 0;
                num.Maximum = 99999999;
                num.DecimalPlaces = 0;
                num.BackColor = Color.FromArgb(30, 18, 28);
                num.ForeColor = Color.White;
                num.Font = new Font("Segoe UI", 11f);
                return num;
            }

            // everything else is text
            TextBox tb = new TextBox();
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.BackColor = Color.FromArgb(30, 18, 28);
            tb.ForeColor = Color.White;
            tb.Font = new Font("Segoe UI", 11f);
            return tb;
        }

        private ComboBox NewCombo()
        {
            ComboBox box = new ComboBox();
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.FlatStyle = FlatStyle.Flat;
            box.BackColor = Color.FromArgb(30, 18, 28);
            box.ForeColor = Color.White;
            box.Font = new Font("Segoe UI", 11f);
            return box;
        }

        // a drop-down filled from the database
        private ComboBox MakeLookup(string sql, string idColumn, string nameColumn)
        {
            ComboBox box = NewCombo();
            box.DataSource = Db.Query(sql);
            box.ValueMember = idColumn;       // what we save (the id)
            box.DisplayMember = nameColumn;   // what the user sees (the name)
            return box;
        }

        // fills the boxes with the data of the row we are editing
        private void LoadRecord()
        {
            DataTable table = Db.Query("SELECT * FROM " + tableName + " WHERE " + pkColumn + " = " + recordId);
            if (table.Rows.Count == 0) return;
            DataRow row = table.Rows[0];

            foreach (string name in colNames)
            {
                Control input = inputs[name];
                object value = row[name];

                ComboBox combo = input as ComboBox;
                NumericUpDown num = input as NumericUpDown;
                DateTimePicker dt = input as DateTimePicker;

                if (combo != null)
                {
                    if (combo.DataSource != null) combo.SelectedValue = value;
                    else combo.SelectedItem = value.ToString();
                }
                else if (dt != null)
                {
                    dt.Value = Convert.ToDateTime(value);
                }
                else if (num != null)
                {
                    decimal d = Convert.ToDecimal(value);
                    if (d < num.Minimum) d = num.Minimum;
                    if (d > num.Maximum) d = num.Maximum;
                    num.Value = d;
                }
                else
                {
                    input.Text = value.ToString();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            List<string> paramNames = new List<string>();
            List<SqlParameter> values = new List<SqlParameter>();

            for (int i = 0; i < colNames.Count; i++)
            {
                string name = colNames[i];
                Control input = inputs[name];
                object value;

                ComboBox combo = input as ComboBox;
                NumericUpDown num = input as NumericUpDown;
                DateTimePicker dt = input as DateTimePicker;

                if (combo != null)
                {
                    if (combo.DataSource != null) value = combo.SelectedValue;
                    else value = combo.Text;

                    if (value == null)
                    {
                        MessageBox.Show("Please choose a value for " + Nice(name) + " (add it first if the list is empty).");
                        return;
                    }
                }
                else if (dt != null)
                {
                    value = dt.Value.Date;
                }
                else if (num != null)
                {
                    // an INT column needs a whole number, a DECIMAL column can take the decimal as it is
                    if (schema.Columns[name].DataType == typeof(int)) value = (int)num.Value;
                    else value = num.Value;
                }
                else
                {
                    string text = input.Text.Trim();
                    if (text == "" && !IsOptional(name))
                    {
                        MessageBox.Show(Nice(name) + " cannot be empty.");
                        input.Focus();
                        return;
                    }
                    value = text;
                }

                paramNames.Add("@p" + i);
                values.Add(new SqlParameter("@p" + i, value));
            }

            try
            {
                if (recordId == 0)
                {
                    Db.Run("INSERT INTO " + tableName + " (" + string.Join(", ", colNames.ToArray()) + ") " +
                           "VALUES (" + string.Join(", ", paramNames.ToArray()) + ")", values.ToArray());
                }
                else
                {
                    List<string> sets = new List<string>();
                    for (int i = 0; i < colNames.Count; i++)
                        sets.Add(colNames[i] + " = " + paramNames[i]);

                    Db.Run("UPDATE " + tableName + " SET " + string.Join(", ", sets.ToArray()) +
                           " WHERE " + pkColumn + " = " + recordId, values.ToArray());
                }

                DialogResult = DialogResult.OK;   // saved, close the form
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save:\n\n" + ex.Message);
            }
        }
    }
}