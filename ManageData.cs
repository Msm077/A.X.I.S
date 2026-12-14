using DBapplication;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace A.X.I.S
{
    public class ManageData : Form
    {
        // table name -> primary key columns
        static readonly string[,] Tables =
        {
            {"SCHOOL","CEEB"}, {"TEACHER","TID"}, {"TEACHER_PHONE","TID,Phone"}, {"STUDENT","SID"},
            {"STUDENT_PHONE","SID,Phone"}, {"TEAM","Team_ID"}, {"PROJECT","PID"}, {"JUDGE","JID"},
            {"JUDGE_PHONE","JID,Phone"}, {"JUDGES","PID,JID"}, {"SCHEDULE","Team_ID,JID,Building,Floor,Hall_No"},
            {"HALL","Building,Floor,Hall_No"}, {"ORGANIZER","OID"}, {"ORGANIZER_PHONE","OID,Phone"},
            {"PREPARE","Building,Floor,Hall_No,OID"}, {"SPONSOR","Sponsor_ID"},
            {"SPONSOR_PHONE","Sponsor_ID,Phone"}, {"AWARD","Award_Name"}, {"ADMIN","AID"}
        };

        // TABLE.Column -> list of allowed values (foreign keys)
        static readonly Dictionary<string, string> Lookups = new Dictionary<string, string>();
        static ManageData()
        {
            Add("SELECT CEEB, Name FROM SCHOOL", "TEACHER.School_CEEB", "STUDENT.School_CEEB");
            Add("SELECT TID, Fname + ' ' + Lname FROM TEACHER", "TEACHER_PHONE.TID", "TEAM.Supervisor_TID");
            Add("SELECT SID, Fname + ' ' + Lname FROM STUDENT", "STUDENT_PHONE.SID", "TEAM.Leader_SID");
            Add("SELECT Team_ID, 'Team' FROM TEAM", "STUDENT.Team_ID", "PROJECT.Team_ID", "SCHEDULE.Team_ID");
            Add("SELECT PID, Name FROM PROJECT", "JUDGES.PID", "AWARD.PID");
            Add("SELECT JID, Fname + ' ' + Lname FROM JUDGE", "JUDGE_PHONE.JID", "JUDGES.JID", "SCHEDULE.JID");
            Add("SELECT OID, Name FROM ORGANIZER", "ORGANIZER_PHONE.OID", "PREPARE.OID");
            Add("SELECT Sponsor_ID, Name FROM SPONSOR", "SPONSOR_PHONE.Sponsor_ID", "AWARD.Sponsor_ID");
        }
        static void Add(string sql, params string[] columns) { foreach (string c in columns) Lookups[c] = sql; }

        readonly Controller controller = new Controller();
        readonly int adminId;
        readonly ComboBox cmbTable = new ComboBox { Left = 15, Top = 15, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
        readonly TextBox txtSearch = new TextBox { Left = 320, Top = 15, Width = 355 };
        readonly DataGridView grid = new DataGridView
        {
            Left = 15, Top = 50, Width = 660, Height = 555, ReadOnly = true, MultiSelect = false,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
        };
        readonly FlowLayoutPanel fields = new FlowLayoutPanel
        {
            Left = 690, Top = 50, Width = 295, Height = 470, AutoScroll = true,
            FlowDirection = FlowDirection.TopDown, WrapContents = false
        };
        readonly Dictionary<string, Control> inputs = new Dictionary<string, Control>();
        DataTable data;
        DataRow selected;

        string Table { get { return Tables[cmbTable.SelectedIndex, 0]; } }
        List<string> Keys { get { return Tables[cmbTable.SelectedIndex, 1].Split(',').ToList(); } }
        bool HasPassword { get { return data.Columns.Contains("PasswordHash"); } }

        public ManageData(int aId)
        {
            adminId = aId;
            Text = "A.X.I.S | Manage Data";
            ClientSize = new Size(1000, 620);
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(245, 247, 250);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            Controls.AddRange(new Control[] { cmbTable, txtSearch, grid, fields,
                new Label { Text = "Search", Left = 260, Top = 18, AutoSize = true } });
            AddButton("Add", 690, 530, (s, e) => Save(false));
            AddButton("Update", 840, 530, (s, e) => Save(true));
            AddButton("Delete", 690, 570, (s, e) => Delete());
            AddButton("Clear", 840, 570, (s, e) => ClearInputs());

            for (int i = 0; i < Tables.GetLength(0); i++) cmbTable.Items.Add(Tables[i, 0]);
            cmbTable.SelectedIndexChanged += (s, e) => { txtSearch.Clear(); LoadTable(); };
            txtSearch.TextChanged += (s, e) => Filter();
            grid.CellClick += (s, e) => { if (e.RowIndex >= 0) ShowRow(((DataRowView)grid.Rows[e.RowIndex].DataBoundItem).Row); };
            Load += (s, e) => cmbTable.SelectedIndex = 0;
            FormClosed += (s, e) => controller.TerminateConnection();
        }

        void AddButton(string text, int x, int y, EventHandler click)
        {
            var b = new Button { Text = text, Left = x, Top = y, Width = 145, Height = 34, FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(20, 35, 60), ForeColor = Color.White };
            b.Click += click;
            Controls.Add(b);
        }

        void LoadTable()
        {
            try
            {
                data = controller.AdminQuery("SELECT * FROM [" + Table + "];");
                grid.DataSource = data.DefaultView;
                if (HasPassword) grid.Columns["PasswordHash"].Visible = false;

                fields.Controls.Clear();
                inputs.Clear();
                foreach (DataColumn col in data.Columns)
                {
                    string name = col.ColumnName;
                    if (col.AutoIncrement || (Table == "ADMIN" && name == "AID")) continue;
                    bool password = name == "PasswordHash";
                    fields.Controls.Add(new Label { AutoSize = true, Text = password ? "Password (blank = keep current)" : name });

                    Control input;
                    string sql;
                    if (Lookups.TryGetValue(Table + "." + name, out sql))
                    {
                        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
                        combo.Items.Add("");
                        foreach (DataRow r in controller.AdminQuery(sql).Rows) combo.Items.Add(r[0] + " - " + r[1]);
                        input = combo;
                    }
                    else input = new TextBox { UseSystemPasswordChar = password };
                    input.Width = 260;
                    inputs[name] = input;
                    fields.Controls.Add(input);
                }
                ClearInputs();
            }
            catch (SqlException ex) { ShowError(ex); }
        }

        void Filter()
        {
            if (data == null) return;
            string t = txtSearch.Text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
            data.DefaultView.RowFilter = t == "" ? "" : string.Join(" OR ", data.Columns.Cast<DataColumn>()
                .Where(c => c.ColumnName != "PasswordHash")
                .Select(c => "Convert([" + c.ColumnName + "], 'System.String') LIKE '%" + t + "%'"));
        }

        static string Format(object v)
        {
            if (v is DateTime) return ((DateTime)v).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return Convert.ToString(v, CultureInfo.InvariantCulture);
        }

        void ShowRow(DataRow row)
        {
            selected = row;
            foreach (var pair in inputs)
            {
                string value = pair.Key == "PasswordHash" ? "" : Format(row[pair.Key]);
                var combo = pair.Value as ComboBox;
                if (combo == null) pair.Value.Text = value;
                else combo.SelectedItem = combo.Items.Cast<string>().FirstOrDefault(i => i.Split(' ')[0] == value) ?? "";
                if (Keys.Contains(pair.Key)) pair.Value.Enabled = false;
            }
        }

        void ClearInputs()
        {
            selected = null;
            grid.ClearSelection();
            foreach (Control c in inputs.Values)
            {
                c.Enabled = true;
                if (c is ComboBox) ((ComboBox)c).SelectedIndex = 0;
                else c.Text = "";
            }
        }

        string Read(string column)
        {
            Control c = inputs[column];
            return c is ComboBox ? c.Text.Split(' ')[0] : c.Text.Trim();
        }

        void Save(bool update)
        {
            if (update && selected == null) { MessageBox.Show("Select a row first."); return; }
            var cols = new List<string>();
            var values = new List<object>();
            foreach (string name in inputs.Keys)
            {
                if (update && Keys.Contains(name)) continue;
                string text = Read(name);
                if (name == "PasswordHash")
                {
                    if (text == "") 
                    {
                        if (update) continue;
                        MessageBox.Show("Enter a password for the new account.");
                        return;
                    }
                    text = BCrypt.Net.BCrypt.HashPassword(inputs[name].Text);
                }
                cols.Add(name);
                values.Add(text == "" ? (object)DBNull.Value : text);
            }
            if (cols.Count == 0) { MessageBox.Show("This record is only a key. Delete it and add a new one."); return; }

            try
            {
                if (update)
                    controller.AdminUpdate(Table, cols, values, Keys, Keys.Select(k => selected[k]).ToList());
                else
                {
                    controller.AdminInsert(Table, cols, values);
                    // the leader of a new team must also be a member of it
                    if (Table == "TEAM")
                        controller.AdminUpdate("STUDENT", new List<string> { "Team_ID" }, new List<object> { Read("Team_ID") },
                            new List<string> { "SID" }, new List<object> { Read("Leader_SID") });
                }
                LoadTable();
                Filter();
                MessageBox.Show("Saved.");
            }
            catch (SqlException ex) { ShowError(ex); }
        }

        void Delete()
        {
            if (selected == null) { MessageBox.Show("Select a row first."); return; }
            if (Table == "ADMIN" && Convert.ToInt32(selected["AID"]) == adminId)
            {
                MessageBox.Show("You cannot delete your own account.");
                return;
            }
            if (MessageBox.Show("Delete the selected record?", "Confirm", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                controller.AdminDelete(Table, Keys, Keys.Select(k => selected[k]).ToList());
                LoadTable();
                Filter();
            }
            catch (SqlException ex) { ShowError(ex); }
        }

        static void ShowError(SqlException ex)
        {
            string hint = ex.Number == 547 ? "This conflicts with related records or a value rule. Check linked records first.\n\n" : "";
            MessageBox.Show(hint + ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
