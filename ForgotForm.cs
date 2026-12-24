using System;
using System.Drawing;
using System.Windows.Forms;

namespace Gym_and_Fitness_Club_Management_System_1
{
    // "Forgot password" window. Its controls are made in code.
    public class ForgotForm : Form
    {
        private TextBox txtUser, txtWord, txtNew, txtConfirm;

        public ForgotForm()
        {
            Text = "Forgot Password";
            ClientSize = new Size(360, 340);
            BackColor = Color.FromArgb(22, 10, 18);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;

            txtUser = AddField("USERNAME", 20, false);
            txtWord = AddField("SECRET RECOVERY WORD", 82, true);
            txtNew = AddField("NEW PASSWORD", 144, true);
            txtConfirm = AddField("CONFIRM PASSWORD", 206, true);

            Button btnReset = new Button();
            btnReset.Text = "RESET PASSWORD";
            btnReset.SetBounds(30, 278, 300, 40);
            btnReset.BackColor = Color.FromArgb(225, 20, 20);
            btnReset.ForeColor = Color.White;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Click += btnReset_Click;
            Controls.Add(btnReset);
            AcceptButton = btnReset;
        }

        private TextBox AddField(string title, int top, bool hidden)
        {
            Label label = new Label();
            label.Text = title;
            label.ForeColor = Color.White;
            label.SetBounds(30, top, 300, 18);

            TextBox box = new TextBox();
            box.SetBounds(30, top + 22, 300, 24);
            box.UseSystemPasswordChar = hidden;

            Controls.Add(label);
            Controls.Add(box);
            return box;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (txtNew.Text.Length < 6)
            {
                MessageBox.Show("New password must have at least 6 characters.");
                return;
            }
            if (txtNew.Text != txtConfirm.Text)
            {
                MessageBox.Show("The two passwords do not match.");
                return;
            }

            try
            {
                if (Auth.ResetPassword(txtUser.Text.Trim().ToLower(), txtWord.Text, txtNew.Text))
                {
                    MessageBox.Show("Password changed. Now log in with the new password.");
                    Close();
                }
                else
                {
                    MessageBox.Show("Wrong username or secret word.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n\n" + ex.Message);
            }
        }
    }
}
