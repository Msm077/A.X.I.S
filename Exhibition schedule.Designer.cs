namespace A.X.I.S
{
    partial class Exhibition_schedule
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dgvScheduleHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvScheduleAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvScheduleCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvTeamsHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvTeamsAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle teamsCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvSchedule = new System.Windows.Forms.DataGridView();
            this.colTeam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBuilding = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFloor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHall = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSchool = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTeams = new System.Windows.Forms.DataGridView();
            this.colTmTeam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTmProject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTmJudge1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTmJudge2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTmJudge3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnWhoAreOurJudges = new System.Windows.Forms.Button();
            this.btnShowJudges = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblJudge1 = new System.Windows.Forms.Label();
            this.lblJudge2 = new System.Windows.Forms.Label();
            this.lblJudge3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedule)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTeams)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSchedule  (the whole exhibition schedule - everyone sees it)
            // 
            dgvScheduleHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvScheduleHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            dgvScheduleHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dgvScheduleHeaderStyle.ForeColor = System.Drawing.Color.White;
            dgvScheduleHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            dgvScheduleHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            dgvScheduleAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.dgvSchedule.AlternatingRowsDefaultCellStyle = dgvScheduleAltStyle;
            this.dgvSchedule.BackgroundColor = System.Drawing.Color.White;
            this.dgvSchedule.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSchedule.ColumnHeadersDefaultCellStyle = dgvScheduleHeaderStyle;
            this.dgvSchedule.EnableHeadersVisualStyles = false;
            this.dgvSchedule.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(232)))));
            this.dgvSchedule.RowHeadersVisible = false;
            dgvScheduleCellStyle.BackColor = System.Drawing.Color.White;
            dgvScheduleCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            dgvScheduleCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            dgvScheduleCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(190)))), ((int)(((byte)(220)))));
            dgvScheduleCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.dgvSchedule.DefaultCellStyle = dgvScheduleCellStyle;
            this.dgvSchedule.AllowUserToAddRows = false;
            this.dgvSchedule.AllowUserToDeleteRows = false;
            this.dgvSchedule.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSchedule.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTeam,
            this.colProject,
            this.colBuilding,
            this.colFloor,
            this.colHall,
            this.colDate,
            this.colTime,
            this.colSchool});
            this.dgvSchedule.Location = new System.Drawing.Point(7, 37);
            this.dgvSchedule.Name = "dgvSchedule";
            this.dgvSchedule.ReadOnly = true;
            this.dgvSchedule.RowHeadersWidth = 62;
            this.dgvSchedule.RowTemplate.Height = 28;
            this.dgvSchedule.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSchedule.Size = new System.Drawing.Size(1100, 560);
            this.dgvSchedule.TabIndex = 0;
            // 
            // colTeam
            // 
            this.colTeam.DataPropertyName = "Team";
            this.colTeam.FillWeight = 60F;
            this.colTeam.HeaderText = "Team";
            this.colTeam.MinimumWidth = 8;
            this.colTeam.Name = "colTeam";
            this.colTeam.ReadOnly = true;
            // 
            // colProject
            // 
            this.colProject.DataPropertyName = "Project";
            this.colProject.FillWeight = 180F;
            this.colProject.HeaderText = "Project";
            this.colProject.MinimumWidth = 8;
            this.colProject.Name = "colProject";
            this.colProject.ReadOnly = true;
            // 
            // colBuilding
            // 
            this.colBuilding.DataPropertyName = "Building";
            this.colBuilding.FillWeight = 90F;
            this.colBuilding.HeaderText = "Building";
            this.colBuilding.MinimumWidth = 8;
            this.colBuilding.Name = "colBuilding";
            this.colBuilding.ReadOnly = true;
            // 
            // colFloor
            // 
            this.colFloor.DataPropertyName = "Floor";
            this.colFloor.FillWeight = 60F;
            this.colFloor.HeaderText = "Floor";
            this.colFloor.MinimumWidth = 8;
            this.colFloor.Name = "colFloor";
            this.colFloor.ReadOnly = true;
            // 
            // colHall
            // 
            this.colHall.DataPropertyName = "Hall";
            this.colHall.FillWeight = 70F;
            this.colHall.HeaderText = "Hall";
            this.colHall.MinimumWidth = 8;
            this.colHall.Name = "colHall";
            this.colHall.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.DataPropertyName = "Date";
            dateStyle.Format = "dd/MM/yyyy";
            this.colDate.DefaultCellStyle = dateStyle;
            this.colDate.FillWeight = 100F;
            this.colDate.HeaderText = "Date";
            this.colDate.MinimumWidth = 8;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colTime
            // 
            this.colTime.DataPropertyName = "Time";
            this.colTime.FillWeight = 110F;
            this.colTime.HeaderText = "Time";
            this.colTime.MinimumWidth = 8;
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            // 
            // colSchool
            // 
            this.colSchool.DataPropertyName = "School";
            this.colSchool.FillWeight = 180F;
            this.colSchool.HeaderText = "School";
            this.colSchool.MinimumWidth = 8;
            this.colSchool.Name = "colSchool";
            this.colSchool.ReadOnly = true;
            // 
            // dgvTeams  (teacher only: supervised teams + their judges, hidden until "Show judges")
            // 
            dgvTeamsHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvTeamsHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            dgvTeamsHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dgvTeamsHeaderStyle.ForeColor = System.Drawing.Color.White;
            dgvTeamsHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            dgvTeamsHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            dgvTeamsAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.dgvTeams.AlternatingRowsDefaultCellStyle = dgvTeamsAltStyle;
            this.dgvTeams.BackgroundColor = System.Drawing.Color.White;
            this.dgvTeams.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTeams.ColumnHeadersDefaultCellStyle = dgvTeamsHeaderStyle;
            this.dgvTeams.EnableHeadersVisualStyles = false;
            this.dgvTeams.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(232)))));
            this.dgvTeams.RowHeadersVisible = false;
            this.dgvTeams.AllowUserToAddRows = false;
            this.dgvTeams.AllowUserToDeleteRows = false;
            this.dgvTeams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTeams.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvTeams.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTeams.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTmTeam,
            this.colTmProject,
            this.colTmJudge1,
            this.colTmJudge2,
            this.colTmJudge3});
            teamsCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            teamsCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            teamsCellStyle.BackColor = System.Drawing.Color.White;
            teamsCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            teamsCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            teamsCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(190)))), ((int)(((byte)(220)))));
            teamsCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.dgvTeams.DefaultCellStyle = teamsCellStyle;
            this.dgvTeams.Location = new System.Drawing.Point(1115, 37);
            this.dgvTeams.Name = "dgvTeams";
            this.dgvTeams.ReadOnly = true;
            this.dgvTeams.RowHeadersWidth = 62;
            this.dgvTeams.RowTemplate.Height = 28;
            this.dgvTeams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTeams.Size = new System.Drawing.Size(820, 560);
            this.dgvTeams.TabIndex = 7;
            this.dgvTeams.Visible = false;
            // 
            // colTmTeam
            // 
            this.colTmTeam.DataPropertyName = "Team";
            this.colTmTeam.FillWeight = 40F;
            this.colTmTeam.HeaderText = "Team";
            this.colTmTeam.MinimumWidth = 8;
            this.colTmTeam.Name = "colTmTeam";
            this.colTmTeam.ReadOnly = true;
            // 
            // colTmProject
            // 
            this.colTmProject.DataPropertyName = "Project";
            this.colTmProject.FillWeight = 100F;
            this.colTmProject.HeaderText = "Project";
            this.colTmProject.MinimumWidth = 8;
            this.colTmProject.Name = "colTmProject";
            this.colTmProject.ReadOnly = true;
            // 
            // colTmJudge1
            // 
            this.colTmJudge1.DataPropertyName = "Judge1";
            this.colTmJudge1.FillWeight = 100F;
            this.colTmJudge1.HeaderText = "Judge 1";
            this.colTmJudge1.MinimumWidth = 8;
            this.colTmJudge1.Name = "colTmJudge1";
            this.colTmJudge1.ReadOnly = true;
            // 
            // colTmJudge2
            // 
            this.colTmJudge2.DataPropertyName = "Judge2";
            this.colTmJudge2.FillWeight = 100F;
            this.colTmJudge2.HeaderText = "Judge 2";
            this.colTmJudge2.MinimumWidth = 8;
            this.colTmJudge2.Name = "colTmJudge2";
            this.colTmJudge2.ReadOnly = true;
            // 
            // colTmJudge3
            // 
            this.colTmJudge3.DataPropertyName = "Judge3";
            this.colTmJudge3.FillWeight = 100F;
            this.colTmJudge3.HeaderText = "Judge 3";
            this.colTmJudge3.MinimumWidth = 8;
            this.colTmJudge3.Name = "colTmJudge3";
            this.colTmJudge3.ReadOnly = true;
            // 
            // btnWhoAreOurJudges  (student only)
            // 
            this.btnWhoAreOurJudges.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnWhoAreOurJudges.FlatAppearance.BorderSize = 0;
            this.btnWhoAreOurJudges.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWhoAreOurJudges.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnWhoAreOurJudges.ForeColor = System.Drawing.Color.White;
            this.btnWhoAreOurJudges.UseVisualStyleBackColor = false;
            this.btnWhoAreOurJudges.Location = new System.Drawing.Point(32, 612);
            this.btnWhoAreOurJudges.Name = "btnWhoAreOurJudges";
            this.btnWhoAreOurJudges.Size = new System.Drawing.Size(201, 37);
            this.btnWhoAreOurJudges.TabIndex = 1;
            this.btnWhoAreOurJudges.Text = "Who are our judges";
            this.btnWhoAreOurJudges.Visible = false;
            this.btnWhoAreOurJudges.Click += new System.EventHandler(this.btnWhoAreOurJudges_Click);
            // 
            // btnShowJudges  (teacher only, same place as the student button)
            // 
            this.btnShowJudges.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnShowJudges.FlatAppearance.BorderSize = 0;
            this.btnShowJudges.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowJudges.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShowJudges.ForeColor = System.Drawing.Color.White;
            this.btnShowJudges.UseVisualStyleBackColor = false;
            this.btnShowJudges.Location = new System.Drawing.Point(32, 612);
            this.btnShowJudges.Name = "btnShowJudges";
            this.btnShowJudges.Size = new System.Drawing.Size(201, 37);
            this.btnShowJudges.TabIndex = 2;
            this.btnShowJudges.Text = "Show judges";
            this.btnShowJudges.Visible = false;
            this.btnShowJudges.Click += new System.EventHandler(this.btnShowJudges_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(190)))), ((int)(((byte)(220)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Location = new System.Drawing.Point(1007, 790);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(103, 31);
            this.btnBack.TabIndex = 3;
            this.btnBack.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblJudge1  (student only: shown after "Who are our judges")
            // 
            this.lblJudge1.BackColor = System.Drawing.Color.White;
            this.lblJudge1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblJudge1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblJudge1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblJudge1.Location = new System.Drawing.Point(32, 665);
            this.lblJudge1.Name = "lblJudge1";
            this.lblJudge1.Padding = new System.Windows.Forms.Padding(6);
            this.lblJudge1.Size = new System.Drawing.Size(300, 105);
            this.lblJudge1.TabIndex = 4;
            this.lblJudge1.Visible = false;
            // 
            // lblJudge2
            // 
            this.lblJudge2.BackColor = System.Drawing.Color.White;
            this.lblJudge2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblJudge2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblJudge2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblJudge2.Location = new System.Drawing.Point(352, 665);
            this.lblJudge2.Name = "lblJudge2";
            this.lblJudge2.Padding = new System.Windows.Forms.Padding(6);
            this.lblJudge2.Size = new System.Drawing.Size(300, 105);
            this.lblJudge2.TabIndex = 5;
            this.lblJudge2.Visible = false;
            // 
            // lblJudge3
            // 
            this.lblJudge3.BackColor = System.Drawing.Color.White;
            this.lblJudge3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblJudge3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblJudge3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblJudge3.Location = new System.Drawing.Point(672, 665);
            this.lblJudge3.Name = "lblJudge3";
            this.lblJudge3.Padding = new System.Windows.Forms.Padding(6);
            this.lblJudge3.Size = new System.Drawing.Size(300, 105);
            this.lblJudge3.TabIndex = 6;
            this.lblJudge3.Visible = false;
            // 
            // Exhibition_schedule
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "A.X.I.S | Exhibition Schedule";
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1125, 840);
            this.Controls.Add(this.dgvTeams);
            this.Controls.Add(this.lblJudge3);
            this.Controls.Add(this.lblJudge2);
            this.Controls.Add(this.lblJudge1);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnShowJudges);
            this.Controls.Add(this.btnWhoAreOurJudges);
            this.Controls.Add(this.dgvSchedule);
            this.Name = "Exhibition_schedule";
            this.Load += new System.EventHandler(this.Exhibition_schedule_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedule)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTeams)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSchedule;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTeam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBuilding;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFloor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHall;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSchool;
        private System.Windows.Forms.DataGridView dgvTeams;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTmTeam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTmProject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTmJudge1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTmJudge2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTmJudge3;
        private System.Windows.Forms.Button btnWhoAreOurJudges;
        private System.Windows.Forms.Button btnShowJudges;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblJudge1;
        private System.Windows.Forms.Label lblJudge2;
        private System.Windows.Forms.Label lblJudge3;
    }
}
