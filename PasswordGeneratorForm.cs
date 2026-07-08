using System;
using System.Drawing;
using System.Windows.Forms;

namespace PasswordManager
{
    public class PasswordGeneratorForm : Form
    {
        private TextBox txtGenerated;
        private TrackBar trkLength;
        private Label lblLengthVal;
        private CheckBox chkLower, chkUpper, chkDigits, chkSymbols;
        private Button btnGenerate, btnCopy, btnClose;
        private Label lblStrength;
        private ProgressBar pbStrength;

        public PasswordGeneratorForm()
        {
            InitializeComponent();
            GeneratePassword();
        }

        private void InitializeComponent()
        {
            this.Text = "Password Generator";
            this.Size = new Size(420, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "⚙ Password Generator";
            lblTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 30, 60);
            lblTitle.Location = new Point(25, 20);
            lblTitle.Size = new Size(370, 30);

            // Generated password display
            txtGenerated = new TextBox();
            txtGenerated.Location = new Point(25, 60);
            txtGenerated.Size = new Size(370, 32);
            txtGenerated.Font = new Font("Courier New", 12, FontStyle.Bold);
            txtGenerated.ReadOnly = true;
            txtGenerated.BackColor = Color.FromArgb(240, 245, 255);
            txtGenerated.BorderStyle = BorderStyle.FixedSingle;
            txtGenerated.ForeColor = Color.FromArgb(30, 30, 100);

            // Strength bar
            pbStrength = new ProgressBar();
            pbStrength.Location = new Point(25, 100);
            pbStrength.Size = new Size(280, 10);

            lblStrength = new Label();
            lblStrength.Location = new Point(315, 97);
            lblStrength.Size = new Size(80, 18);
            lblStrength.Font = new Font("Segoe UI", 8, FontStyle.Bold);

            // Length slider
            Label lblLen = new Label();
            lblLen.Text = "Password Length:";
            lblLen.Location = new Point(25, 125);
            lblLen.Size = new Size(130, 20);
            lblLen.Font = new Font("Segoe UI", 9);
            lblLen.ForeColor = Color.FromArgb(60, 60, 90);

            lblLengthVal = new Label();
            lblLengthVal.Text = "16";
            lblLengthVal.Location = new Point(165, 125);
            lblLengthVal.Size = new Size(30, 20);
            lblLengthVal.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblLengthVal.ForeColor = Color.FromArgb(79, 70, 229);

            trkLength = new TrackBar();
            trkLength.Location = new Point(25, 148);
            trkLength.Size = new Size(370, 40);
            trkLength.Minimum = 6;
            trkLength.Maximum = 32;
            trkLength.Value = 16;
            trkLength.TickFrequency = 2;
            trkLength.ValueChanged += (s, e) =>
            {
                lblLengthVal.Text = trkLength.Value.ToString();
                GeneratePassword();
            };

            // Checkboxes
            Label lblOpts = new Label();
            lblOpts.Text = "Include:";
            lblOpts.Location = new Point(25, 195);
            lblOpts.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblOpts.Size = new Size(80, 20);
            lblOpts.ForeColor = Color.FromArgb(60, 60, 90);

            chkLower = MakeCheckBox("Lowercase (a-z)", 25, 215, true);
            chkUpper = MakeCheckBox("Uppercase (A-Z)", 200, 215, true);
            chkDigits = MakeCheckBox("Digits (0-9)", 25, 240, true);
            chkSymbols = MakeCheckBox("Symbols (!@#$)", 200, 240, true);

            chkLower.CheckedChanged += (s, e) => GeneratePassword();
            chkUpper.CheckedChanged += (s, e) => GeneratePassword();
            chkDigits.CheckedChanged += (s, e) => GeneratePassword();
            chkSymbols.CheckedChanged += (s, e) => GeneratePassword();

            // Buttons
            btnGenerate = new Button();
            btnGenerate.Text = "🔄 Regenerate";
            btnGenerate.Location = new Point(25, 285);
            btnGenerate.Size = new Size(140, 38);
            btnGenerate.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnGenerate.BackColor = Color.FromArgb(16, 185, 129);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.Click += (s, e) => GeneratePassword();

            btnCopy = new Button();
            btnCopy.Text = "📋 Copy";
            btnCopy.Location = new Point(180, 285);
            btnCopy.Size = new Size(100, 38);
            btnCopy.Font = new Font("Segoe UI", 9);
            btnCopy.BackColor = Color.FromArgb(79, 70, 229);
            btnCopy.ForeColor = Color.White;
            btnCopy.FlatStyle = FlatStyle.Flat;
            btnCopy.FlatAppearance.BorderSize = 0;
            btnCopy.Cursor = Cursors.Hand;
            btnCopy.Click += (s, e) =>
            {
                Clipboard.SetText(txtGenerated.Text);
                btnCopy.Text = "✓ Copied!";
                var t = new System.Windows. Forms. Timer(); t.Interval = 1500;
                t.Tick += (ts, te) => { btnCopy.Text = "📋 Copy"; t.Stop(); };
                t.Start();
            };

            btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Location = new Point(295, 285);
            btnClose.Size = new Size(100, 38);
            btnClose.Font = new Font("Segoe UI", 9);
            btnClose.BackColor = Color.FromArgb(240, 240, 250);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 220);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblTitle, txtGenerated, pbStrength, lblStrength,
                lblLen, lblLengthVal, trkLength,
                lblOpts, chkLower, chkUpper, chkDigits, chkSymbols,
                btnGenerate, btnCopy, btnClose
            });
        }

        private CheckBox MakeCheckBox(string text, int x, int y, bool isChecked)
        {
            CheckBox chk = new CheckBox();
            chk.Text = text;
            chk.Location = new Point(x, y);
            chk.Size = new Size(170, 22);
            chk.Font = new Font("Segoe UI", 9);
            chk.Checked = isChecked;
            chk.ForeColor = Color.FromArgb(50, 50, 80);
            return chk;
        }

        private void GeneratePassword()
        {
            // At least one option must be selected
            if (!chkLower.Checked && !chkUpper.Checked && !chkDigits.Checked && !chkSymbols.Checked)
            {
                txtGenerated.Text = "(Select at least one option)";
                return;
            }

            string pwd = PasswordGenerator.Generate(
                trkLength.Value,
                chkLower.Checked,
                chkUpper.Checked,
                chkDigits.Checked,
                chkSymbols.Checked
            );

            txtGenerated.Text = pwd;

            int score = PasswordGenerator.GetStrengthScore(pwd);
            pbStrength.Value = score;
            lblStrength.Text = PasswordGenerator.GetStrengthLabel(score);

            if (score < 30) { lblStrength.ForeColor = Color.Crimson; }
            else if (score < 60) { lblStrength.ForeColor = Color.DarkOrange; }
            else if (score < 80) { lblStrength.ForeColor = Color.DarkGoldenrod; }
            else { lblStrength.ForeColor = Color.Green; }
        }
    }
}
