using System;
using System.Drawing;
using System.Windows.Forms;

namespace CybersecurityChatbotGUI
{
    // ── Dialog for adding a new cybersecurity task ────────────────────────────
    public class AddTaskDialog : Form
    {
        private TextBox txtTitle;
        private TextBox txtDescription;
        private TextBox txtReminder;
        private Button  btnOk;
        private Button  btnCancel;

        public string TaskTitle       => txtTitle.Text.Trim();
        public string TaskDescription => txtDescription.Text.Trim();
        public string TaskReminder    => txtReminder.Text.Trim();

        public AddTaskDialog()
        {
            Text            = "Add Cybersecurity Task";
            Size            = new Size(480, 310);
            MinimumSize     = new Size(420, 280);
            StartPosition   = FormStartPosition.CenterParent;
            BackColor       = Color.FromArgb(20, 30, 60);
            ForeColor       = Color.White;
            Font            = new Font("Segoe UI", 10f);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;

            int lx = 18, fx = 140, fw = 300, ly = 20;

            AddLabel("Task Title: *",  lx, ly);
            txtTitle = AddTextBox(fx, ly, fw);

            ly += 50;
            AddLabel("Description:", lx, ly);
            txtDescription = AddTextBox(fx, ly, fw);

            ly += 50;
            AddLabel("Reminder:", lx, ly);
            txtReminder = AddTextBox(fx, ly, fw);
            txtReminder.PlaceholderText = "e.g. 2026-07-01  or  in 3 days";

            ly += 50;
            var note = new Label
            {
                Text      = "* Title is required. Reminder is optional — enter a date or timeframe.",
                ForeColor = Color.FromArgb(120, 160, 200),
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                Location  = new Point(lx, ly),
                Size      = new Size(440, 35)
            };
            Controls.Add(note);

            ly += 50;
            btnOk = new Button
            {
                Text      = "Add Task ✔",
                Location  = new Point(fx, ly),
                Size      = new Size(130, 32),
                BackColor = Color.FromArgb(0, 120, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                DialogResult = DialogResult.OK,
                Cursor    = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;

            btnCancel = new Button
            {
                Text      = "Cancel",
                Location  = new Point(fx + 140, ly),
                Size      = new Size(90, 32),
                BackColor = Color.FromArgb(60, 30, 30),
                ForeColor = Color.FromArgb(255, 120, 120),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel,
                Cursor    = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            Controls.Add(btnOk);
            Controls.Add(btnCancel);

            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text     = text,
                Location = new Point(x, y + 4),
                AutoSize = true,
                ForeColor = Color.FromArgb(150, 200, 240)
            });
        }

        private TextBox AddTextBox(int x, int y, int w)
        {
            var tb = new TextBox
            {
                Location    = new Point(x, y),
                Size        = new Size(w, 28),
                BackColor   = Color.FromArgb(30, 45, 80),
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font        = new Font("Segoe UI", 10f)
            };
            Controls.Add(tb);
            return tb;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a task title.", "Title Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                DialogResult = DialogResult.None;  // Keep dialog open
            }
        }
    }
}
