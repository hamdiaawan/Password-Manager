using System;
using System.Drawing;
using System.Windows.Forms;

namespace PasswordManager
{
    public class LoginForm : Form
    {
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblMasterPassword;
        private TextBox txtMasterPassword;
        private Button btnLogin;
        private Label lblStatus;
        private CheckBox chkShowPassword;
        private PictureBox picLock;

        private readonly DataManager _dataManager;
        private bool _isFirstTime;

        public LoginForm()
        {
            _dataManager = new DataManager();
            _isFirstTime = !_dataManager.MasterPasswordExists();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Password Manager - Login";
            this.Size = new Size(420, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Lock icon area (using text as icon)
            picLock = new PictureBox();
            picLock.Location = new Point(170, 40);
            picLock.Size = new Size(60, 60);
            picLock.BackColor = Color.FromArgb(79, 70, 229);
            // We'll draw a lock symbol using a label instead
            Label lblIcon = new Label();
            lblIcon.Text = "🔐";
            lblIcon.Font = new Font("Segoe UI Emoji", 28);
            lblIcon.Location = new Point(155, 35);
            lblIcon.Size = new Size(80, 70);
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;

            lblTitle = new Label();
            lblTitle.Text = _isFirstTime ? "Create Master Password" : "Welcome Back";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 30, 60);
            lblTitle.Location = new Point(40, 115);
            lblTitle.Size = new Size(340, 35);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblSubtitle = new Label();
            lblSubtitle.Text = _isFirstTime
                ? "Set a master password to protect all your passwords"
                : "Enter your master password to unlock your vault";
            lblSubtitle.Font = new Font("Segoe UI", 9);
            lblSubtitle.ForeColor = Color.FromArgb(120, 120, 140);
            lblSubtitle.Location = new Point(40, 155);
            lblSubtitle.Size = new Size(340, 40);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            lblMasterPassword = new Label();
            lblMasterPassword.Text = _isFirstTime ? "Choose Master Password:" : "Master Password:";
            lblMasterPassword.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblMasterPassword.ForeColor = Color.FromArgb(60, 60, 90);
            lblMasterPassword.Location = new Point(60, 210);
            lblMasterPassword.Size = new Size(200, 20);

            txtMasterPassword = new TextBox();
            txtMasterPassword.Location = new Point(60, 235);
            txtMasterPassword.Size = new Size(300, 30);
            txtMasterPassword.Font = new Font("Segoe UI", 11);
            txtMasterPassword.PasswordChar = '●';
            txtMasterPassword.BorderStyle = BorderStyle.FixedSingle;
            txtMasterPassword.BackColor = Color.White;
            txtMasterPassword.KeyPress += TxtMasterPassword_KeyPress;

            chkShowPassword = new CheckBox();
            chkShowPassword.Text = "Show password";
            chkShowPassword.Location = new Point(60, 270);
            chkShowPassword.Size = new Size(150, 22);
            chkShowPassword.Font = new Font("Segoe UI", 8);
            chkShowPassword.ForeColor = Color.FromArgb(100, 100, 130);
            chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;

            btnLogin = new Button();
            btnLogin.Text = _isFirstTime ? "Create Vault  →" : "Unlock Vault  →";
            btnLogin.Location = new Point(60, 310);
            btnLogin.Size = new Size(300, 42);
            btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(79, 70, 229);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;

            lblStatus = new Label();
            lblStatus.Text = "";
            lblStatus.Font = new Font("Segoe UI", 9);
            lblStatus.ForeColor = Color.Crimson;
            lblStatus.Location = new Point(60, 362);
            lblStatus.Size = new Size(300, 22);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            Label lblFooter = new Label();
            lblFooter.Text = "Advanced Programming Project — Password Manager";
            lblFooter.Font = new Font("Segoe UI", 7);
            lblFooter.ForeColor = Color.FromArgb(180, 180, 200);
            lblFooter.Location = new Point(40, 410);
            lblFooter.Size = new Size(340, 20);
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;

            this.Controls.AddRange(new Control[] {
                lblIcon, lblTitle, lblSubtitle, lblMasterPassword,
                txtMasterPassword, chkShowPassword, btnLogin, lblStatus, lblFooter
            });

            txtMasterPassword.Focus();
        }

        private void TxtMasterPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                BtnLogin_Click(sender, EventArgs.Empty);
        }

        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtMasterPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string password = txtMasterPassword.Text.Trim();

            if (string.IsNullOrEmpty(password))
            {
                lblStatus.Text = "⚠ Please enter a password.";
                return;
            }

            if (_isFirstTime)
            {
                // Setting up for the first time
                if (password.Length < 6)
                {
                    lblStatus.Text = "⚠ Password must be at least 6 characters.";
                    return;
                }

                string hash = EncryptionHelper.HashPassword(password);
                _dataManager.SaveMasterPasswordHash(hash);

                MessageBox.Show(
                    "Your vault has been created!\n\nRemember your master password — it cannot be recovered if forgotten.",
                    "Vault Created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                OpenMainForm(password);
            }
            else
            {
                // Verify existing master password
                string storedHash = _dataManager.LoadMasterPasswordHash();
                string enteredHash = EncryptionHelper.HashPassword(password);

                if (storedHash == enteredHash)
                {
                    OpenMainForm(password);
                }
                else
                {
                    lblStatus.Text = "✗ Wrong password. Please try again.";
                    txtMasterPassword.Clear();
                    txtMasterPassword.Focus();
                }
            }
        }

        private void OpenMainForm(string masterPassword)
        {
            MainForm mainForm = new MainForm(masterPassword, _dataManager);
            mainForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            mainForm.Show();
        }
    }
}
