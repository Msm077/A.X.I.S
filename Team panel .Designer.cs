namespace A.X.I.S
{
    partial class Team_panel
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
            System.Windows.Forms.DataGridViewCellStyle dgvMembersHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvMembersAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvMembersCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTeamId = new System.Windows.Forms.Label();
            this.dgvMembers = new System.Windows.Forms.DataGridView();
            this.colMemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnShowSupervisor = new System.Windows.Forms.Button();
            this.lblSupervisor = new System.Windows.Forms.Label();
            this.gbProject = new System.Windows.Forms.GroupBox();
            this.btnEditProject = new System.Windows.Forms.Button();
            this.txtProjDesc = new System.Windows.Forms.TextBox();
            this.lblProjDesc = new System.Windows.Forms.Label();
            this.txtProjType = new System.Windows.Forms.TextBox();
            this.lblProjType = new System.Windows.Forms.Label();
            this.txtProjField = new System.Windows.Forms.TextBox();
            this.lblProjField = new System.Windows.Forms.Label();
            this.txtProjName = new System.Windows.Forms.TextBox();
            this.lblProjName = new System.Windows.Forms.Label();
            this.btnShowEvaluation = new System.Windows.Forms.Button();
            this.lblEval1 = new System.Windows.Forms.Label();
            this.lblEval2 = new System.Windows.Forms.Label();
            this.lblEval3 = new System.Windows.Forms.Label();
            this.gbLeader = new System.Windows.Forms.GroupBox();
            this.btnRemoveMember = new System.Windows.Forms.Button();
            this.txtRemoveMember = new System.Windows.Forms.TextBox();
            this.lblRemoveMember = new System.Windows.Forms.Label();
            this.btnAddMember = new System.Windows.Forms.Button();
            this.txtAddMember = new System.Windows.Forms.TextBox();
            this.lblAddMember = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.btnShowNotes = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).BeginInit();
            this.gbProject.SuspendLayout();
            this.gbLeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTeamId
            // 
            this.lblTeamId.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTeamId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.lblTeamId.AutoSize = true;
            this.lblTeamId.Location = new System.Drawing.Point(20, 12);
            this.lblTeamId.Name = "lblTeamId";
            this.lblTeamId.Size = new System.Drawing.Size(119, 29);
            this.lblTeamId.TabIndex = 0;
            this.lblTeamId.Text = "Team ID:";
            // 
            // dgvMembers
            // 
            dgvMembersHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvMembersHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            dgvMembersHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dgvMembersHeaderStyle.ForeColor = System.Drawing.Color.White;
            dgvMembersHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            dgvMembersHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            dgvMembersAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.dgvMembers.AlternatingRowsDefaultCellStyle = dgvMembersAltStyle;
            this.dgvMembers.BackgroundColor = System.Drawing.Color.White;
            this.dgvMembers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMembers.ColumnHeadersDefaultCellStyle = dgvMembersHeaderStyle;
            this.dgvMembers.EnableHeadersVisualStyles = false;
            this.dgvMembers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(232)))));
            this.dgvMembers.RowHeadersVisible = false;
            dgvMembersCellStyle.BackColor = System.Drawing.Color.White;
            dgvMembersCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            dgvMembersCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            dgvMembersCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(190)))), ((int)(((byte)(220)))));
            dgvMembersCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.dgvMembers.DefaultCellStyle = dgvMembersCellStyle;
            this.dgvMembers.AllowUserToAddRows = false;
            this.dgvMembers.AllowUserToDeleteRows = false;
            this.dgvMembers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMembers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMembers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMemName,
            this.colMemEmail});
            this.dgvMembers.Location = new System.Drawing.Point(20, 50);
            this.dgvMembers.Name = "dgvMembers";
            this.dgvMembers.ReadOnly = true;
            this.dgvMembers.RowHeadersWidth = 62;
            this.dgvMembers.RowTemplate.Height = 28;
            this.dgvMembers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMembers.Size = new System.Drawing.Size(590, 180);
            this.dgvMembers.TabIndex = 1;
            // 
            // colMemName
            // 
            this.colMemName.DataPropertyName = "Name";
            this.colMemName.HeaderText = "Name";
            this.colMemName.MinimumWidth = 8;
            this.colMemName.Name = "colMemName";
            this.colMemName.ReadOnly = true;
            // 
            // colMemEmail
            // 
            this.colMemEmail.DataPropertyName = "Email";
            this.colMemEmail.FillWeight = 160F;
            this.colMemEmail.HeaderText = "Email";
            this.colMemEmail.MinimumWidth = 8;
            this.colMemEmail.Name = "colMemEmail";
            this.colMemEmail.ReadOnly = true;
            // 
            // btnShowSupervisor
            // 
            this.btnShowSupervisor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnShowSupervisor.FlatAppearance.BorderSize = 0;
            this.btnShowSupervisor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowSupervisor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShowSupervisor.ForeColor = System.Drawing.Color.White;
            this.btnShowSupervisor.UseVisualStyleBackColor = false;
            this.btnShowSupervisor.Location = new System.Drawing.Point(640, 50);
            this.btnShowSupervisor.Name = "btnShowSupervisor";
            this.btnShowSupervisor.Size = new System.Drawing.Size(240, 36);
            this.btnShowSupervisor.TabIndex = 2;
            this.btnShowSupervisor.Text = "Show supervisor info";
            this.btnShowSupervisor.Click += new System.EventHandler(this.btnShowSupervisor_Click);
            // 
            // lblSupervisor
            // 
            this.lblSupervisor.BackColor = System.Drawing.Color.White;
            this.lblSupervisor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSupervisor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblSupervisor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSupervisor.Location = new System.Drawing.Point(640, 95);
            this.lblSupervisor.Name = "lblSupervisor";
            this.lblSupervisor.Padding = new System.Windows.Forms.Padding(6);
            this.lblSupervisor.Size = new System.Drawing.Size(570, 135);
            this.lblSupervisor.TabIndex = 3;
            this.lblSupervisor.Visible = false;
            // 
            // gbProject
            // 
            this.gbProject.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbProject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.gbProject.Controls.Add(this.btnEditProject);
            this.gbProject.Controls.Add(this.txtProjDesc);
            this.gbProject.Controls.Add(this.lblProjDesc);
            this.gbProject.Controls.Add(this.txtProjType);
            this.gbProject.Controls.Add(this.lblProjType);
            this.gbProject.Controls.Add(this.txtProjField);
            this.gbProject.Controls.Add(this.lblProjField);
            this.gbProject.Controls.Add(this.txtProjName);
            this.gbProject.Controls.Add(this.lblProjName);
            this.gbProject.Location = new System.Drawing.Point(20, 250);
            this.gbProject.Name = "gbProject";
            this.gbProject.Size = new System.Drawing.Size(590, 385);
            this.gbProject.TabIndex = 4;
            this.gbProject.TabStop = false;
            this.gbProject.Text = "Project details";
            // 
            // btnEditProject
            // 
            this.btnEditProject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnEditProject.FlatAppearance.BorderSize = 0;
            this.btnEditProject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditProject.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEditProject.ForeColor = System.Drawing.Color.White;
            this.btnEditProject.UseVisualStyleBackColor = false;
            this.btnEditProject.Location = new System.Drawing.Point(190, 320);
            this.btnEditProject.Name = "btnEditProject";
            this.btnEditProject.Size = new System.Drawing.Size(200, 36);
            this.btnEditProject.TabIndex = 8;
            this.btnEditProject.Text = "Edit project details";
            this.btnEditProject.Click += new System.EventHandler(this.btnEditProject_Click);
            // 
            // txtProjDesc
            // 
            this.txtProjDesc.BackColor = System.Drawing.Color.White;
            this.txtProjDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtProjDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.txtProjDesc.Location = new System.Drawing.Point(190, 190);
            this.txtProjDesc.Multiline = true;
            this.txtProjDesc.Name = "txtProjDesc";
            this.txtProjDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtProjDesc.Size = new System.Drawing.Size(370, 110);
            this.txtProjDesc.TabIndex = 7;
            // 
            // lblProjDesc
            // 
            this.lblProjDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProjDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblProjDesc.AutoSize = true;
            this.lblProjDesc.Location = new System.Drawing.Point(20, 195);
            this.lblProjDesc.Name = "lblProjDesc";
            this.lblProjDesc.Size = new System.Drawing.Size(125, 20);
            this.lblProjDesc.TabIndex = 6;
            this.lblProjDesc.Text = "New description:";
            // 
            // txtProjType
            // 
            this.txtProjType.BackColor = System.Drawing.Color.White;
            this.txtProjType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtProjType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.txtProjType.Location = new System.Drawing.Point(190, 140);
            this.txtProjType.Name = "txtProjType";
            this.txtProjType.Size = new System.Drawing.Size(370, 26);
            this.txtProjType.TabIndex = 5;
            // 
            // lblProjType
            // 
            this.lblProjType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProjType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblProjType.AutoSize = true;
            this.lblProjType.Location = new System.Drawing.Point(20, 145);
            this.lblProjType.Name = "lblProjType";
            this.lblProjType.Size = new System.Drawing.Size(47, 20);
            this.lblProjType.TabIndex = 4;
            this.lblProjType.Text = "Type:";
            // 
            // txtProjField
            // 
            this.txtProjField.BackColor = System.Drawing.Color.White;
            this.txtProjField.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtProjField.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.txtProjField.Location = new System.Drawing.Point(190, 90);
            this.txtProjField.Name = "txtProjField";
            this.txtProjField.Size = new System.Drawing.Size(370, 26);
            this.txtProjField.TabIndex = 3;
            // 
            // lblProjField
            // 
            this.lblProjField.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProjField.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblProjField.AutoSize = true;
            this.lblProjField.Location = new System.Drawing.Point(20, 95);
            this.lblProjField.Name = "lblProjField";
            this.lblProjField.Size = new System.Drawing.Size(47, 20);
            this.lblProjField.TabIndex = 2;
            this.lblProjField.Text = "Field:";
            // 
            // txtProjName
            // 
            this.txtProjName.BackColor = System.Drawing.Color.White;
            this.txtProjName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtProjName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.txtProjName.Location = new System.Drawing.Point(190, 40);
            this.txtProjName.Name = "txtProjName";
            this.txtProjName.Size = new System.Drawing.Size(370, 26);
            this.txtProjName.TabIndex = 1;
            // 
            // lblProjName
            // 
            this.lblProjName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProjName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblProjName.AutoSize = true;
            this.lblProjName.Location = new System.Drawing.Point(20, 45);
            this.lblProjName.Name = "lblProjName";
            this.lblProjName.Size = new System.Drawing.Size(106, 20);
            this.lblProjName.TabIndex = 0;
            this.lblProjName.Text = "Project name:";
            // 
            // btnShowEvaluation
            // 
            this.btnShowEvaluation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnShowEvaluation.FlatAppearance.BorderSize = 0;
            this.btnShowEvaluation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowEvaluation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShowEvaluation.ForeColor = System.Drawing.Color.White;
            this.btnShowEvaluation.UseVisualStyleBackColor = false;
            this.btnShowEvaluation.Location = new System.Drawing.Point(640, 250);
            this.btnShowEvaluation.Name = "btnShowEvaluation";
            this.btnShowEvaluation.Size = new System.Drawing.Size(300, 36);
            this.btnShowEvaluation.TabIndex = 5;
            this.btnShowEvaluation.Text = "Show evaluation and feedback";
            this.btnShowEvaluation.Click += new System.EventHandler(this.btnShowEvaluation_Click);
            // 
            // lblEval1
            // 
            this.lblEval1.BackColor = System.Drawing.Color.White;
            this.lblEval1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEval1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblEval1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEval1.Location = new System.Drawing.Point(640, 295);
            this.lblEval1.Name = "lblEval1";
            this.lblEval1.Padding = new System.Windows.Forms.Padding(6);
            this.lblEval1.Size = new System.Drawing.Size(570, 110);
            this.lblEval1.TabIndex = 6;
            this.lblEval1.Visible = false;
            // 
            // lblEval2
            // 
            this.lblEval2.BackColor = System.Drawing.Color.White;
            this.lblEval2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEval2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblEval2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEval2.Location = new System.Drawing.Point(640, 411);
            this.lblEval2.Name = "lblEval2";
            this.lblEval2.Padding = new System.Windows.Forms.Padding(6);
            this.lblEval2.Size = new System.Drawing.Size(570, 110);
            this.lblEval2.TabIndex = 7;
            this.lblEval2.Visible = false;
            // 
            // lblEval3
            // 
            this.lblEval3.BackColor = System.Drawing.Color.White;
            this.lblEval3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEval3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblEval3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEval3.Location = new System.Drawing.Point(640, 527);
            this.lblEval3.Name = "lblEval3";
            this.lblEval3.Padding = new System.Windows.Forms.Padding(6);
            this.lblEval3.Size = new System.Drawing.Size(570, 110);
            this.lblEval3.TabIndex = 8;
            this.lblEval3.Visible = false;
            // 
            // gbLeader
            // 
            this.gbLeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbLeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.gbLeader.Controls.Add(this.btnRemoveMember);
            this.gbLeader.Controls.Add(this.txtRemoveMember);
            this.gbLeader.Controls.Add(this.lblRemoveMember);
            this.gbLeader.Controls.Add(this.btnAddMember);
            this.gbLeader.Controls.Add(this.txtAddMember);
            this.gbLeader.Controls.Add(this.lblAddMember);
            this.gbLeader.Controls.Add(this.lblNotes);
            this.gbLeader.Controls.Add(this.btnShowNotes);
            this.gbLeader.Location = new System.Drawing.Point(20, 650);
            this.gbLeader.Name = "gbLeader";
            this.gbLeader.Size = new System.Drawing.Size(1040, 200);
            this.gbLeader.TabIndex = 9;
            this.gbLeader.TabStop = false;
            this.gbLeader.Text = "Team leader tools";
            this.gbLeader.Visible = false;
            // 
            // btnRemoveMember
            // 
            this.btnRemoveMember.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnRemoveMember.FlatAppearance.BorderSize = 0;
            this.btnRemoveMember.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveMember.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemoveMember.ForeColor = System.Drawing.Color.White;
            this.btnRemoveMember.UseVisualStyleBackColor = false;
            this.btnRemoveMember.Location = new System.Drawing.Point(680, 146);
            this.btnRemoveMember.Name = "btnRemoveMember";
            this.btnRemoveMember.Size = new System.Drawing.Size(130, 34);
            this.btnRemoveMember.TabIndex = 7;
            this.btnRemoveMember.Text = "Remove member";
            this.btnRemoveMember.Click += new System.EventHandler(this.btnRemoveMember_Click);
            // 
            // txtRemoveMember
            // 
            this.txtRemoveMember.BackColor = System.Drawing.Color.White;
            this.txtRemoveMember.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRemoveMember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.txtRemoveMember.Location = new System.Drawing.Point(330, 150);
            this.txtRemoveMember.Name = "txtRemoveMember";
            this.txtRemoveMember.Size = new System.Drawing.Size(330, 26);
            this.txtRemoveMember.TabIndex = 6;
            // 
            // lblRemoveMember
            // 
            this.lblRemoveMember.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRemoveMember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblRemoveMember.AutoSize = true;
            this.lblRemoveMember.Location = new System.Drawing.Point(20, 156);
            this.lblRemoveMember.Name = "lblRemoveMember";
            this.lblRemoveMember.Size = new System.Drawing.Size(247, 20);
            this.lblRemoveMember.TabIndex = 5;
            this.lblRemoveMember.Text = "Remove member (name or email):";
            // 
            // btnAddMember
            // 
            this.btnAddMember.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnAddMember.FlatAppearance.BorderSize = 0;
            this.btnAddMember.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddMember.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddMember.ForeColor = System.Drawing.Color.White;
            this.btnAddMember.UseVisualStyleBackColor = false;
            this.btnAddMember.Location = new System.Drawing.Point(680, 98);
            this.btnAddMember.Name = "btnAddMember";
            this.btnAddMember.Size = new System.Drawing.Size(130, 34);
            this.btnAddMember.TabIndex = 4;
            this.btnAddMember.Text = "Add member";
            this.btnAddMember.Click += new System.EventHandler(this.btnAddMember_Click);
            // 
            // txtAddMember
            // 
            this.txtAddMember.BackColor = System.Drawing.Color.White;
            this.txtAddMember.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAddMember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.txtAddMember.Location = new System.Drawing.Point(330, 102);
            this.txtAddMember.Name = "txtAddMember";
            this.txtAddMember.Size = new System.Drawing.Size(330, 26);
            this.txtAddMember.TabIndex = 3;
            this.txtAddMember.TextChanged += new System.EventHandler(this.txtAddMember_TextChanged);
            // 
            // lblAddMember
            // 
            this.lblAddMember.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAddMember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblAddMember.AutoSize = true;
            this.lblAddMember.Location = new System.Drawing.Point(20, 108);
            this.lblAddMember.Name = "lblAddMember";
            this.lblAddMember.Size = new System.Drawing.Size(217, 20);
            this.lblAddMember.TabIndex = 2;
            this.lblAddMember.Text = "Add member (name or email):";
            // 
            // lblNotes
            // 
            this.lblNotes.BackColor = System.Drawing.Color.White;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNotes.Location = new System.Drawing.Point(220, 32);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Padding = new System.Windows.Forms.Padding(6);
            this.lblNotes.Size = new System.Drawing.Size(790, 52);
            this.lblNotes.TabIndex = 1;
            this.lblNotes.Visible = false;
            // 
            // btnShowNotes
            // 
            this.btnShowNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnShowNotes.FlatAppearance.BorderSize = 0;
            this.btnShowNotes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowNotes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShowNotes.ForeColor = System.Drawing.Color.White;
            this.btnShowNotes.UseVisualStyleBackColor = false;
            this.btnShowNotes.Location = new System.Drawing.Point(20, 40);
            this.btnShowNotes.Name = "btnShowNotes";
            this.btnShowNotes.Size = new System.Drawing.Size(180, 36);
            this.btnShowNotes.TabIndex = 0;
            this.btnShowNotes.Text = "Show notes";
            this.btnShowNotes.Click += new System.EventHandler(this.btnShowNotes_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(190)))), ((int)(((byte)(220)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Location = new System.Drawing.Point(1100, 815);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 32);
            this.btnBack.TabIndex = 10;
            this.btnBack.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // Team_panel
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "A.X.I.S | My Team";
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1230, 880);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.gbLeader);
            this.Controls.Add(this.lblEval3);
            this.Controls.Add(this.lblEval2);
            this.Controls.Add(this.lblEval1);
            this.Controls.Add(this.btnShowEvaluation);
            this.Controls.Add(this.gbProject);
            this.Controls.Add(this.lblSupervisor);
            this.Controls.Add(this.btnShowSupervisor);
            this.Controls.Add(this.dgvMembers);
            this.Controls.Add(this.lblTeamId);
            this.Name = "Team_panel";
            this.Load += new System.EventHandler(this.Team_panel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).EndInit();
            this.gbProject.ResumeLayout(false);
            this.gbProject.PerformLayout();
            this.gbLeader.ResumeLayout(false);
            this.gbLeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTeamId;
        private System.Windows.Forms.DataGridView dgvMembers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemEmail;
        private System.Windows.Forms.Button btnShowSupervisor;
        private System.Windows.Forms.Label lblSupervisor;
        private System.Windows.Forms.GroupBox gbProject;
        private System.Windows.Forms.Label lblProjName;
        private System.Windows.Forms.TextBox txtProjName;
        private System.Windows.Forms.Label lblProjField;
        private System.Windows.Forms.TextBox txtProjField;
        private System.Windows.Forms.Label lblProjType;
        private System.Windows.Forms.TextBox txtProjType;
        private System.Windows.Forms.Label lblProjDesc;
        private System.Windows.Forms.TextBox txtProjDesc;
        private System.Windows.Forms.Button btnEditProject;
        private System.Windows.Forms.Button btnShowEvaluation;
        private System.Windows.Forms.Label lblEval1;
        private System.Windows.Forms.Label lblEval2;
        private System.Windows.Forms.Label lblEval3;
        private System.Windows.Forms.GroupBox gbLeader;
        private System.Windows.Forms.Button btnShowNotes;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label lblAddMember;
        private System.Windows.Forms.TextBox txtAddMember;
        private System.Windows.Forms.Button btnAddMember;
        private System.Windows.Forms.Label lblRemoveMember;
        private System.Windows.Forms.TextBox txtRemoveMember;
        private System.Windows.Forms.Button btnRemoveMember;
        private System.Windows.Forms.Button btnBack;
    }
}
