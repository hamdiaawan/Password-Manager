using System;
using System.Drawing;
using System.Windows.Forms;

namespace PasswordManager
{
    public class AddEditForm : Form
    {
        private Label lblTitle;
        private Label lblWebsite, lblUsername, lblPassword, lblNotes;
        private TextBox txtWebsite, txtUsername, txtPassword, txtNotes;
        private Button btnSave, btnCancel, btnGenerate, btnShowHide;
        private Label lblStrength;
        private ProgressBar pbStrength;

        private string _masterPassword;
        private bool _isEdit;
        public PasswordEntry Entry { get; private set; }

        public AddEditForm(string masterPassword, PasswordEntry existingEntry = null)
        {
            _masterPassword = masterPassword;
            _isEdit = existingEntry != null;
            InitializeComponent();

            if (_isEdit)
            {
                lblTitle.Text = "Edit Password";
                txtWebsite.Text = existingEntry.Website;
                txtUsername.Text = existingEntry.Username;
                txtPassword.Text = EncryptionHelper.Decrypt(existingEntry.EncryptedPassword, masterPassword);
                txtNotes.Text = existingEntry.Notes;

                // Keep original entry data
                Entry = existingEntry;
            }
        }

        private void InitializeComponent()
        {
            this.Text = _isEdit ? "Edit Password" : "Add New Password";
            this.Size = new Size(440, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            lblTitle = new Label();
            lblTitle.Text = _isEdit ? "Edit Password" : "Add New Password";
            lblTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 30, 60);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Size = new Size(380, 35);

            // Website
            lblWebsite = MakeLabel("Website / App Name *", 70);
            txtWebsite = MakeTextBox(90);
            txtWebsite.PlaceholderText = "e.g. facebook.com";

            // Username
            lblUsername = MakeLabel("Username / Email *", 130);
            txtUsername = MakeTextBox(150);
            txtUsername.PlaceholderText = "e.g. john@email.com";

            // Password
            lblPassword = MakeLabel("Password *", 190);
            txtPassword = MakeTextBox(210);
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(250, 28);
            txtPassword.TextChanged += TxtPassword_TextChanged;

            btnShowHide = new Button();
            btnShowHide.Text = "Show";
            btnShowHide.Location = new Point(295, 210);
            btnShowHide.Size = new Size(55, 28);
            btnShowHide.Font = new Font("Segoe UI", 8);
            btnShowHide.FlatStyle = FlatStyle.Flat;
            btnShowHide.BackColor = Color.FromArgb(240, 240, 250);
            btnShowHide.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 220);
            btnShowHide.Cursor = Cursors.Hand;
            btnShowHide.Click += (s, e) =>
            {
                txtPassword.PasswordChar = txtPassword.PasswordChar == '●' ? '\0' : '●';
                btnShowHide.Text = txtPassword.PasswordChar == '\0' ? "Hide" : "Show";
            };

            btnGenerate = new Button();
            btnGenerate.Text = "⚙ Generate";
            btnGenerate.Location = new Point(356, 210);
            btnGenerate.Size = new Size(82, 28);
            btnGenerate.Font = new Font("Segoe UI", 8);
            btnGenerate.BackColor = Color.FromArgb(16, 185, 129);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.Click += BtnGenerate_Click;

            // Strength bar
            pbStrength = new ProgressBar();
            pbStrength.Location = new Point(30, 246);
            pbStrength.Size = new Size(250, 8);
            pbStrength.Minimum = 0;
            pbStrength.Maximum = 100;
            pbStrength.Style = ProgressBarStyle.Continuous;

            lblStrength = new Label();
            lblStrength.Text = "";
            lblStrength.Font = new Font("Segoe UI", 7);
            lblStrength.ForeColor = Color.FromArgb(100, 100, 130);
            lblStrength.Location = new Point(290, 240);
            lblStrength.Size = new Size(100, 16);

            // Notes
            lblNotes = MakeLabel("Notes (optional)", 265);
            txtNotes = new TextBox();
            txtNotes.Location = new Point(30, 285);
            txtNotes.Size = new Size(380, 60);
            txtNotes.Multiline = true;
            txtNotes.Font = new Font("Segoe UI", 9);
            txtNotes.BackColor = Color.White;
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.PlaceholderText = "Any extra info about this account...";

            // Buttons
            btnSave = new Button();
            btnSave.Text = _isEdit ? "Save Changes" : "Save Password";
            btnSave.Location = new Point(30, 370);
            btnSave.Size = new Size(180, 40);
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.BackColor = Color.FromArgb(79, 70, 229);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(225, 370);
            btnCancel.Size = new Size(100, 40);
            btnCancel.Font = new Font("Segoe UI", 10);
            btnCancel.BackColor = Color.FromArgb(240, 240, 250);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 220);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] {
                lblTitle, lblWebsite, txtWebsite,
                lblUsername, txtUsername,
                lblPassword, txtPassword, btnShowHide, btnGenerate,
                pbStrength, lblStrength,
                lblNotes, txtNotes,
                btnSave, btnCancel
            });
        }

        private Label MakeLabel(string text, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(80, 80, 110);
            lbl.Location = new Point(30, y);
            lbl.Size = new Size(380, 18);
            return lbl;
        }

        private TextBox MakeTextBox(int y)
        {
            TextBox txt = new TextBox();
            txt.Font = new Font("Segoe UI", 10);
            txt.Location = new Point(30, y);
            txt.Size = new Size(380, 28);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Color.White;
            return txt;
        }

        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            int score = PasswordGenerator.GetStrengthScore(txtPassword.Text);
            pbStrength.Value = score;
            lblStrength.Text = PasswordGenerator.GetStrengthLabel(score);

            // Change color based on strength
            if (score < 30) lblStrength.ForeColor = Color.Crimson;
            else if (score < 60) lblStrength.ForeColor = Color.Orange;
            else if (score < 80) lblStrength.ForeColor = Color.DarkGoldenrod;
            else lblStrength.ForeColor = Color.Green;
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            string generated = PasswordGenerator.Generate(16, true, true, true, true);
            txtPassword.Text = generated;
            txtPassword.PasswordChar = '\0';
            btnShowHide.Text = "Hide";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtWebsite.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Website, Username, and Password are required fields.",
                    "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string encrypted = EncryptionHelper.Encrypt(txtPassword.Text, _masterPassword);

            if (_isEdit)
            {
                Entry.Website = txtWebsite.Text.Trim();
                Entry.Username = txtUsername.Text.Trim();
                Entry.EncryptedPassword = encrypted;
                Entry.Notes = txtNotes.Text.Trim();
                Entry.LastModified = DateTime.Now;
            }
            else
            {
                Entry = new PasswordEntry(
                    txtWebsite.Text.Trim(),
                    txtUsername.Text.Trim(),
                    encrypted,
                    txtNotes.Text.Trim()
                );
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
