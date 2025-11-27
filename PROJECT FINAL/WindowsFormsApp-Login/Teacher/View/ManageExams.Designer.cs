namespace WindowsFormsApp_Login.Teacher.View
{
    partial class ManageExams
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.dgvExams = new Bunifu.Framework.UI.BunifuCustomDataGrid();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnCompleteExam = new Guna.UI2.WinForms.Guna2Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelActions = new System.Windows.Forms.Panel();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNumQ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAttempts = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtName = new System.Windows.Forms.TextBox();
            this.numTime = new System.Windows.Forms.NumericUpDown();
            this.numQuestions = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExams)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuestions)).BeginInit();
            this.panelContent.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Montserrat", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(6, 20, 39);
            this.label1.Location = new System.Drawing.Point(40, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(224, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Quản lý đề thi";
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Font = new System.Drawing.Font("Montserrat", 10F);
            this.txtSearch.Location = new System.Drawing.Point(10, 8);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(160, 23);
            this.txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSearch.BorderRadius = 10;
            this.btnSearch.FillColor = System.Drawing.Color.FromArgb(2,117,248);
            this.btnSearch.Font = new System.Drawing.Font("Montserrat", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Image = global::WindowsFormsApp_Login.Properties.Resources.search_alt_regular_241;
            this.btnSearch.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSearch.Location = new System.Drawing.Point(180, 6);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 34);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "  Tìm";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnUpdate.BorderRadius = 10;
            this.btnUpdate.FillColor = System.Drawing.Color.FromArgb(0, 177, 89);
            this.btnUpdate.Font = new System.Drawing.Font("Montserrat", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(10, 50);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(110, 34);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Text = "Cập nhật";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDelete.BorderRadius = 10;
            this.btnDelete.FillColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDelete.Font = new System.Drawing.Font("Montserrat", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Image = global::WindowsFormsApp_Login.Properties.Resources.trash_solid_24;
            this.btnDelete.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDelete.Location = new System.Drawing.Point(126, 50);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 34);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "  Xóa";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnCompleteExam
            // 
            this.btnCompleteExam.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCompleteExam.BorderRadius = 10;
            this.btnCompleteExam.FillColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnCompleteExam.Font = new System.Drawing.Font("Montserrat", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCompleteExam.ForeColor = System.Drawing.Color.White;
            this.btnCompleteExam.Image = null;
            this.btnCompleteExam.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCompleteExam.Location = new System.Drawing.Point(222, 50);
            this.btnCompleteExam.Name = "btnCompleteExam";
            this.btnCompleteExam.Size = new System.Drawing.Size(130, 34);
            this.btnCompleteExam.TabIndex = 6;
            this.btnCompleteExam.Text = "  Hoàn thành đề";
            this.btnCompleteExam.Click += new System.EventHandler(this.btnCompleteExam_Click);

            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelContent.Controls.Add(this.dgvExams);
            this.panelContent.Controls.Add(this.panelHeader);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(45, 20, 45, 20);
            this.panelContent.Size = new System.Drawing.Size(800, 520);
            this.panelContent.TabIndex = 10;

            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.panelActions);
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(45, 20);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.panelHeader.Size = new System.Drawing.Size(710, 106);
            this.panelHeader.TabIndex = 11;

            // 
            // panelActions
            // 
            this.panelActions.Controls.Add(this.txtSearch);
            this.panelActions.Controls.Add(this.btnSearch);
            this.panelActions.Controls.Add(this.txtName);
            this.panelActions.Controls.Add(this.numTime);
            this.panelActions.Controls.Add(this.numQuestions);
            this.panelActions.Controls.Add(this.btnUpdate);
            this.panelActions.Controls.Add(this.btnDelete);
            this.panelActions.Controls.Add(this.btnCompleteExam);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelActions.Location = new System.Drawing.Point(250, 0);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new System.Drawing.Size(520, 76);
            this.panelActions.TabIndex = 12;
            // 
            // dgvExams
            // 
            this.dgvExams.AllowUserToAddRows = false;
            this.dgvExams.AllowUserToDeleteRows = false;
            this.dgvExams.AllowUserToResizeRows = false;
            this.dgvExams.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvExams.BackgroundColor = System.Drawing.Color.White;
            this.dgvExams.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvExams.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvExams.ColumnHeadersHeight = 40;
            this.dgvExams.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvExams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExams.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colName,
            this.colSubject,
            this.colTime,
            this.colNumQ,
            this.colStatus,
            this.colCreated,
            this.colAttempts,
            this.colAvg});
            this.dgvExams.DoubleBuffered = true;
            this.dgvExams.EnableHeadersVisualStyles = false;
            this.dgvExams.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvExams.HeaderBgColor = System.Drawing.Color.FromArgb(6, 20, 39);
            this.dgvExams.HeaderForeColor = System.Drawing.Color.White;
            this.dgvExams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvExams.Location = new System.Drawing.Point(45, 84);
            this.dgvExams.MultiSelect = false;
            this.dgvExams.Name = "dgvExams";
            this.dgvExams.ReadOnly = true;
            this.dgvExams.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvExams.RowHeadersVisible = false;
            this.dgvExams.RowTemplate.Height = 36;
            this.dgvExams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExams.Size = new System.Drawing.Size(710, 416);
            this.dgvExams.TabIndex = 1;
            this.dgvExams.AlternatingRowsDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { BackColor = System.Drawing.Color.FromArgb(248, 249, 250) };
            this.dgvExams.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Font = new System.Drawing.Font("Montserrat", 9F), SelectionBackColor = System.Drawing.Color.FromArgb(227, 242, 253), SelectionForeColor = System.Drawing.Color.Black };
            // 
            // colId
            // 
            this.colId.DataPropertyName = "Id";
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Width = 60;
            // 
            // colName
            // 
            this.colName.DataPropertyName = "NameExam";
            this.colName.HeaderText = "Tên đề";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.Width = 150;
            // 
            // colSubject
            // 
            this.colSubject.DataPropertyName = "SubjectName";
            this.colSubject.HeaderText = "Môn học";
            this.colSubject.Name = "colSubject";
            this.colSubject.ReadOnly = true;
            this.colSubject.Width = 120;
            // 
            // colTime
            // 
            this.colTime.DataPropertyName = "Time";
            this.colTime.HeaderText = "Thời gian";
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            this.colTime.Width = 90;
            // 
            // colNumQ
            // 
            this.colNumQ.DataPropertyName = "NumberQuestion";
            this.colNumQ.HeaderText = "Số câu";
            this.colNumQ.Name = "colNumQ";
            this.colNumQ.ReadOnly = true;
            this.colNumQ.Width = 80;
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "Status";
            this.colStatus.HeaderText = "Trạng thái";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Width = 90;
            // 
            // colCreated
            // 
            this.colCreated.DataPropertyName = "CreatedDate";
            this.colCreated.HeaderText = "Ngày tạo";
            this.colCreated.Name = "colCreated";
            this.colCreated.ReadOnly = true;
            this.colCreated.Width = 120;
            // 
            // colAttempts
            // 
            this.colAttempts.DataPropertyName = "TotalAttempts";
            this.colAttempts.HeaderText = "Lượt thi";
            this.colAttempts.Name = "colAttempts";
            this.colAttempts.ReadOnly = true;
            this.colAttempts.Width = 80;
            // 
            // colAvg
            // 
            this.colAvg.DataPropertyName = "AverageScore";
            this.colAvg.HeaderText = "Điểm TB";
            this.colAvg.Name = "colAvg";
            this.colAvg.ReadOnly = true;
            this.colAvg.Width = 80;

            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Montserrat", 9F);
            this.txtName.Location = new System.Drawing.Point(10, 52);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(200, 22);
            this.txtName.TabIndex = 6;
            this.txtName.Visible = false;
            // placeholder not supported on older WinForms; leaving empty
            // 
            // numTime
            // 
            this.numTime.Font = new System.Drawing.Font("Montserrat", 9F);
            this.numTime.Location = new System.Drawing.Point(216, 52);
            this.numTime.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.numTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTime.Name = "numTime";
            this.numTime.Size = new System.Drawing.Size(70, 22);
            this.numTime.TabIndex = 7;
            this.numTime.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numTime.Visible = false;
            // 
            // numQuestions
            // 
            this.numQuestions.Font = new System.Drawing.Font("Montserrat", 9F);
            this.numQuestions.Location = new System.Drawing.Point(292, 52);
            this.numQuestions.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numQuestions.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuestions.Name = "numQuestions";
            this.numQuestions.Size = new System.Drawing.Size(70, 22);
            this.numQuestions.TabIndex = 8;
            this.numQuestions.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numQuestions.Visible = false;
            // 
            // ManageExams
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelContent);
            this.Name = "ManageExams";
            this.Size = new System.Drawing.Size(800, 520);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExams)).EndInit();
            this.panelContent.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelActions.ResumeLayout(false);
            this.panelActions.PerformLayout();
            this.ResumeLayout(false);
            
        }

        private System.Windows.Forms.Label label1;
        private Bunifu.Framework.UI.BunifuCustomDataGrid dgvExams;
        private System.Windows.Forms.TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2Button btnSearch;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnCompleteExam;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.NumericUpDown numTime;
        private System.Windows.Forms.NumericUpDown numQuestions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumQ;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreated;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttempts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvg;
    }
}
