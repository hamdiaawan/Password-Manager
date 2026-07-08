using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PasswordManager
{
    public class MainForm : Form
    {
        private Label lblAppName;
        private Button btnAdd;
        private Button btnGenerator;
        private Button btnLock;
        private TextBox txtSearch;
        private ListView listPasswords;
        private Panel panelDetail;
        private Label lblDetailWebsite;
        private Label lblDetailUsername;
        private TextBox txtDetailPassword;
        private Label lblDetailNotes;
        private Label lblDetailDate;
        private Button btnCopyPassword;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnShowHide;
        private Label lblNoSelection;
        private StatusStrip statusBar;
        private ToolStripStatusLabel lblStatusMsg;
        private ToolStripStatusLabel lblCount;

        private string _masterPassword;
        private DataManager _dataManager;
        private List<PasswordEntry> _entries;
        private PasswordEntry _selectedEntry;

        public MainForm(string masterPassword, DataManager dataManager)
        {
            _masterPassword = masterPassword;
            _dataManager = dataManager;
            _entries = _dataManager.LoadEntries();
            InitializeComponent();
            LoadPasswordList();
        }

        private void InitializeComponent()
        {
            this.Text = "Password Manager";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // STATUS BAR
            statusBar = new StatusStrip();
            statusBar.BackColor = Color.FromArgb(240, 240, 250);
            lblStatusMsg = new ToolStripStatusLabel("Ready");
            lblCount = new ToolStripStatusLabel();
            lblCount.Alignment = ToolStripItemAlignment.Right;
            statusBar.Items.AddRange(new ToolStripItem[] {
                lblStatusMsg,
                new ToolStripStatusLabel() { Spring = true },
                lblCount
            });

            // TOP PANEL
            Panel topBar = new Panel();
            topBar.Dock = DockStyle.Top;
            topBar.Height = 55;
            topBar.BackColor = Color.FromArgb(30, 30, 60);

            lblAppName = new Label();
            lblAppName.Text = "My Password Vault";
            lblAppName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(10, 12);
            lblAppName.Size = new Size(200, 30);

            txtSearch = new TextBox();
            txtSearch.PlaceholderText = "Search...";
            txtSearch.Font = new Font("Segoe UI", 10);
            txtSearch.Location = new Point(220, 14);
            txtSearch.Size = new Size(200, 28);
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtSearch.TextChanged += TxtSearch_TextChanged;

            btnAdd = MakeBtn("+ Add New", Color.FromArgb(79, 70, 229));
            btnAdd.Click += BtnAdd_Click;

            btnGenerator = MakeBtn("Generator", Color.FromArgb(16, 185, 129));
            btnGenerator.Click += BtnGenerator_Click;

            btnLock = MakeBtn("Lock", Color.FromArgb(220, 53, 69));
            btnLock.Click += BtnLock_Click;

            // Anchor buttons to right side
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGenerator.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLock.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            topBar.Controls.AddRange(new Control[] { lblAppName, txtSearch, btnAdd, btnGenerator, btnLock });
            topBar.SizeChanged += (s, e) => PositionButtons(topBar);
            topBar.Controls[0].Parent = topBar;
            PositionButtons(topBar);

            // LEFT PANEL
            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 320;
            leftPanel.BackColor = Color.White;

            Label lblHeader = new Label();
            lblHeader.Text = "  Saved Passwords";
            lblHeader.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(100, 100, 130);
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 28;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.BackColor = Color.FromArgb(248, 248, 252);

            listPasswords = new ListView();
            listPasswords.View = View.Details;
            listPasswords.FullRowSelect = true;
            listPasswords.HeaderStyle = ColumnHeaderStyle.None;
            listPasswords.Font = new Font("Segoe UI", 10);
            listPasswords.BorderStyle = BorderStyle.None;
            listPasswords.BackColor = Color.White;
            listPasswords.Dock = DockStyle.Fill;
            listPasswords.Columns.Add("Site", 155);
            listPasswords.Columns.Add("User", 145);
            listPasswords.SelectedIndexChanged += ListPasswords_SelectedIndexChanged;
            leftPanel.Controls.Add(listPasswords);
            leftPanel.Controls.Add(lblHeader);

            // RIGHT DETAIL PANEL
            panelDetail = new Panel();
            panelDetail.Dock = DockStyle.Fill;
            panelDetail.BackColor = Color.White;
            panelDetail.Padding = new Padding(25);

            lblNoSelection = new Label();
            lblNoSelection.Text = "Select a password from the list\nor click Add New to add one";
            lblNoSelection.Font = new Font("Segoe UI", 12);
            lblNoSelection.ForeColor = Color.FromArgb(180, 180, 200);
            lblNoSelection.TextAlign = ContentAlignment.MiddleCenter;
            lblNoSelection.Dock = DockStyle.Fill;

            lblDetailWebsite = DL("", 30, 15, FontStyle.Bold);
            Label la = DL("Username", 72, 8, FontStyle.Bold); la.ForeColor = Color.Gray;
            lblDetailUsername = DL("", 90, 10, FontStyle.Regular);
            Label lb = DL("Password", 125, 8, FontStyle.Bold); lb.ForeColor = Color.Gray;

            txtDetailPassword = new TextBox();
            txtDetailPassword.Location = new Point(25, 145);
            txtDetailPassword.Size = new Size(240, 28);
            txtDetailPassword.Font = new Font("Segoe UI", 10);
            txtDetailPassword.PasswordChar = '●';
            txtDetailPassword.ReadOnly = true;
            txtDetailPassword.BackColor = Color.FromArgb(248, 248, 252);

            btnShowHide = new Button();
            btnShowHide.Text = "Show";
            btnShowHide.Location = new Point(275, 145);
            btnShowHide.Size = new Size(60, 28);
            btnShowHide.FlatStyle = FlatStyle.Flat;
            btnShowHide.Click += BtnShowHide_Click;

            btnCopyPassword = new Button();
            btnCopyPassword.Text = "Copy Password";
            btnCopyPassword.Location = new Point(25, 185);
            btnCopyPassword.Size = new Size(150, 34);
            btnCopyPassword.BackColor = Color.FromArgb(79, 70, 229);
            btnCopyPassword.ForeColor = Color.White;
            btnCopyPassword.FlatStyle = FlatStyle.Flat;
            btnCopyPassword.FlatAppearance.BorderSize = 0;
            btnCopyPassword.Click += BtnCopyPassword_Click;

            Label lc = DL("Notes", 232, 8, FontStyle.Bold); lc.ForeColor = Color.Gray;
            lblDetailNotes = DL("", 252, 9, FontStyle.Regular);
            lblDetailDate = DL("", 288, 8, FontStyle.Italic);
            lblDetailDate.ForeColor = Color.LightGray;

            btnEdit = new Button();
            btnEdit.Text = "Edit";
            btnEdit.Location = new Point(25, 325);
            btnEdit.Size = new Size(90, 32);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Button();
            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(125, 325);
            btnDelete.Size = new Size(90, 32);
            btnDelete.ForeColor = Color.Crimson;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Click += BtnDelete_Click;

            panelDetail.Controls.AddRange(new Control[] {
                lblNoSelection, lblDetailWebsite, la, lblDetailUsername,
                lb, txtDetailPassword, btnShowHide, btnCopyPassword,
                lc, lblDetailNotes, lblDetailDate, btnEdit, btnDelete
            });
            HideDetailControls();

            this.Controls.Add(panelDetail);
            this.Controls.Add(leftPanel);
            this.Controls.Add(topBar);
            this.Controls.Add(statusBar);
        }

        private void PositionButtons(Panel topBar)
        {
            int w = topBar.Width;
            btnLock.Location = new Point(w - 110, 10);
            btnGenerator.Location = new Point(w - 215, 10);
            btnAdd.Location = new Point(w - 320, 10);
            btnLock.Size = new Size(100, 34);
            btnGenerator.Size = new Size(100, 34);
            btnAdd.Size = new Size(100, 34);
        }

        private Button MakeBtn(string text, Color color)
        {
            var btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private Label DL(string text, int y, int size, FontStyle style)
        {
            var lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", size, style);
            lbl.Location = new Point(25, y);
            lbl.Size = new Size(400, size + 12);
            return lbl;
        }

        private void LoadPasswordList(string filter = "")
        {
            listPasswords.Items.Clear();
            var list = string.IsNullOrEmpty(filter) ? _entries
                : _entries.Where(e => e.Website.Contains(filter, StringComparison.OrdinalIgnoreCase)
                    || e.Username.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var entry in list)
            {
                var item = new ListViewItem(entry.Website);
                item.SubItems.Add(entry.Username);
                item.Tag = entry;
                listPasswords.Items.Add(item);
            }
            lblCount.Text = $"Total: {_entries.Count}  ";
        }

        private void ListPasswords_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listPasswords.SelectedItems.Count == 0) { HideDetailControls(); return; }
            _selectedEntry = (PasswordEntry)listPasswords.SelectedItems[0].Tag;
            ShowEntryDetails(_selectedEntry);
        }

        private void ShowEntryDetails(PasswordEntry entry)
        {
            lblNoSelection.Visible = false;
            string pwd = EncryptionHelper.Decrypt(entry.EncryptedPassword, _masterPassword);
            lblDetailWebsite.Text = entry.Website;
            foreach (Control c in panelDetail.Controls)
                if (c != lblNoSelection) c.Visible = true;
            lblDetailUsername.Text = entry.Username;
            txtDetailPassword.Text = pwd ?? "[Error]";
            txtDetailPassword.PasswordChar = '●';
            btnShowHide.Text = "Show";
            lblDetailNotes.Text = string.IsNullOrEmpty(entry.Notes) ? "(no notes)" : entry.Notes;
            lblDetailDate.Text = $"Added: {entry.DateAdded:dd MMM yyyy}";
        }

        private void HideDetailControls()
        {
            lblNoSelection.Visible = true;
            foreach (Control c in panelDetail.Controls)
                if (c != lblNoSelection) c.Visible = false;
        }

        private void BtnShowHide_Click(object sender, EventArgs e)
        {
            txtDetailPassword.PasswordChar = txtDetailPassword.PasswordChar == '●' ? '\0' : '●';
            btnShowHide.Text = txtDetailPassword.PasswordChar == '\0' ? "Hide" : "Show";
        }

        private void BtnCopyPassword_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDetailPassword.Text))
            { Clipboard.SetText(txtDetailPassword.Text); SetStatus("Password copied!"); }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e) { LoadPasswordList(txtSearch.Text); }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var f = new AddEditForm(_masterPassword);
            if (f.ShowDialog() == DialogResult.OK)
            { _entries.Add(f.Entry); _dataManager.SaveEntries(_entries); LoadPasswordList(); SetStatus("Password saved!"); }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedEntry == null) return;
            var f = new AddEditForm(_masterPassword, _selectedEntry);
            if (f.ShowDialog() == DialogResult.OK)
            {
                int i = _entries.FindIndex(x => x.Id == _selectedEntry.Id);
                if (i >= 0) { _entries[i] = f.Entry; _selectedEntry = f.Entry; }
                _dataManager.SaveEntries(_entries); LoadPasswordList(); SetStatus("Updated!");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedEntry == null) return;
            if (MessageBox.Show($"Delete \"{_selectedEntry.Website}\"?", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            { _entries.RemoveAll(x => x.Id == _selectedEntry.Id); _dataManager.SaveEntries(_entries); _selectedEntry = null; HideDetailControls(); LoadPasswordList(); }
        }

        private void BtnGenerator_Click(object sender, EventArgs e) { new PasswordGeneratorForm().ShowDialog(); }

        private void BtnLock_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Lock vault?", "Lock", MessageBoxButtons.YesNo) == DialogResult.Yes) this.Close();
        }

        private void SetStatus(string msg)
        {
            lblStatusMsg.Text = msg;
            var t = new System.Windows.Forms.Timer(); t.Interval = 3000;
            t.Tick += (s, ev) => { lblStatusMsg.Text = "Ready"; t.Stop(); }; t.Start();
        }
    }
}