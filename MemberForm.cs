using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Gym_and_Fitness_Club_Management_System_1
{
    public partial class MemberForm : Form
    {
        // 0 = we are adding a new member, anything else = we are editing that member
        private int memberId;

        public MemberForm() : this(0) { }

        public MemberForm(int id)
        {
            InitializeComponent();
            memberId = id;

            // fixed choices
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbStatus.Items.AddRange(new object[] { "Active", "Pending", "Expired", "Frozen" });
            cmbGender.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;

            btnSave.Click += btnSave_Click;
            btnCancel.DialogResult = DialogResult.Cancel;   // Cancel closes the form by itself
            AcceptButton = btnSave;
            CancelButton = btnCancel;

            try
            {
                // plans and trainers come from the database
                FillCombo(cmbPlan, "SELECT PlanId, PlanName FROM MembershipPlans", "PlanId", "PlanName");
                FillCombo(cmbTrainer, "SELECT TrainerId, FullName FROM Trainers", "TrainerId", "FullName");

                if (memberId != 0) LoadMember();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n\n" + ex.Message);
            }
        }

        private void FillCombo(ComboBox box, string sql, string idColumn, string nameColumn)
        {
            DataTable table = Db.Query(sql);
            box.DataSource = table;
            box.ValueMember = idColumn;      // what we save (the id)
            box.DisplayMember = nameColumn;  // what the user sees (the name)
        }

        // fills the boxes with the data of the member we are editing
        private void LoadMember()
        {
            DataTable table = Db.Query("SELECT * FROM Members WHERE MemberId = " + memberId);
            if (table.Rows.Count == 0) return;
            DataRow r = table.Rows[0];

            lblTitle.Text = "EDIT MEMBER";
            txtName.Text = r["FullName"].ToString();
            cmbGender.SelectedItem = r["Gender"].ToString();
            numAge.Value = Convert.ToDecimal(r["Age"]);
            txtPhone.Text = r["Phone"].ToString();
            txtEmail.Text = r["Email"].ToString();
            dtpJoin.Value = Convert.ToDateTime(r["JoinDate"]);
            cmbStatus.SelectedItem = r["Status"].ToString();
            cmbPlan.SelectedValue = r["PlanId"];
            cmbTrainer.SelectedValue = r["TrainerId"];
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // simple checks
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the full name.");
                return;
            }
            if (txtPhone.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the phone number.");
                return;
            }
            if (cmbPlan.SelectedValue == null || cmbTrainer.SelectedValue == null)
            {
                MessageBox.Show("Please add a membership plan and a trainer first.");
                return;
            }

            // @name, @age ... are placeholders in the SQL; the real values are sent here
            SqlParameter[] values =
            {
                new SqlParameter("@name", txtName.Text.Trim()),
                new SqlParameter("@gender", cmbGender.Text),
                new SqlParameter("@age", (int)numAge.Value),
                new SqlParameter("@phone", txtPhone.Text.Trim()),
                new SqlParameter("@email", txtEmail.Text.Trim()),
                new SqlParameter("@joined", dtpJoin.Value.Date),
                new SqlParameter("@plan", cmbPlan.SelectedValue),
                new SqlParameter("@trainer", cmbTrainer.SelectedValue),
                new SqlParameter("@status", cmbStatus.Text)
            };

            try
            {
                if (memberId == 0)
                {
                    Db.Run("INSERT INTO Members (FullName, Gender, Age, Phone, Email, JoinDate, PlanId, TrainerId, Status) " +
                           "VALUES (@name, @gender, @age, @phone, @email, @joined, @plan, @trainer, @status)", values);
                }
                else
                {
                    Db.Run("UPDATE Members SET FullName = @name, Gender = @gender, Age = @age, Phone = @phone, " +
                           "Email = @email, JoinDate = @joined, PlanId = @plan, TrainerId = @trainer, Status = @status " +
                           "WHERE MemberId = " + memberId, values);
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