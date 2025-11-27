namespace WindowsFormsApp_Login.DepartmentHead.View
{
    partial class DepartmentStatistics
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
            this.cboSubject = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvSubjects = new System.Windows.Forms.DataGridView();
            this.dgvExams = new System.Windows.Forms.DataGridView();
            this.btnExportSubjects = new System.Windows.Forms.Button();
            this.btnExportExams = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubjects)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExams)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(53, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thống kê khoa";
            // 
            // cboSubject
            // 
            this.cboSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubject.FormattingEnabled = true;
            this.cboSubject.Location = new System.Drawing.Point(130, 90);
            this.cboSubject.Name = "cboSubject";
            this.cboSubject.Size = new System.Drawing.Size(258, 21);
            this.cboSubject.TabIndex = 1;
            this.cboSubject.SelectedIndexChanged += new System.EventHandler(this.cboSubject_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(55, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Môn học:";
            // 
            // dgvSubjects
            // 
            this.dgvSubjects.AllowUserToAddRows = false;
            this.dgvSubjects.AllowUserToDeleteRows = false;
            this.dgvSubjects.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSubjects.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSubjects.Location = new System.Drawing.Point(58, 130);
            this.dgvSubjects.MultiSelect = false;
            this.dgvSubjects.Name = "dgvSubjects";
            this.dgvSubjects.ReadOnly = true;
            this.dgvSubjects.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSubjects.Size = new System.Drawing.Size(690, 160);
            this.dgvSubjects.TabIndex = 3;
            // 
            // dgvExams
            // 
            this.dgvExams.AllowUserToAddRows = false;
            this.dgvExams.AllowUserToDeleteRows = false;
            this.dgvExams.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvExams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExams.Location = new System.Drawing.Point(58, 310);
            this.dgvExams.MultiSelect = false;
            this.dgvExams.Name = "dgvExams";
            this.dgvExams.ReadOnly = true;
            this.dgvExams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExams.Size = new System.Drawing.Size(690, 145);
            this.dgvExams.TabIndex = 4;
            // 
            // btnExportSubjects
            // 
            this.btnExportSubjects.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportSubjects.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnExportSubjects.FlatAppearance.BorderSize = 0;
            this.btnExportSubjects.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportSubjects.ForeColor = System.Drawing.Color.White;
            this.btnExportSubjects.Location = new System.Drawing.Point(628, 74);
            this.btnExportSubjects.Name = "btnExportSubjects";
            this.btnExportSubjects.Size = new System.Drawing.Size(120, 37);
            this.btnExportSubjects.TabIndex = 5;
            this.btnExportSubjects.Text = "Xuất Excel (Môn)";
            this.btnExportSubjects.UseVisualStyleBackColor = false;
            this.btnExportSubjects.Click += new System.EventHandler(this.btnExportSubjects_Click);
            // 
            // btnExportExams
            // 
            this.btnExportExams.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportExams.BackColor = System.Drawing.Color.SeaGreen;
            this.btnExportExams.FlatAppearance.BorderSize = 0;
            this.btnExportExams.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExams.ForeColor = System.Drawing.Color.White;
            this.btnExportExams.Location = new System.Drawing.Point(628, 464);
            this.btnExportExams.Name = "btnExportExams";
            this.btnExportExams.Size = new System.Drawing.Size(120, 24);
            this.btnExportExams.TabIndex = 6;
            this.btnExportExams.Text = "Xuất Excel (Đề)";
            this.btnExportExams.UseVisualStyleBackColor = false;
            this.btnExportExams.Click += new System.EventHandler(this.btnExportExams_Click);
            // 
            // DepartmentStatistics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnExportExams);
            this.Controls.Add(this.btnExportSubjects);
            this.Controls.Add(this.dgvExams);
            this.Controls.Add(this.dgvSubjects);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cboSubject);
            this.Controls.Add(this.label1);
            this.Name = "DepartmentStatistics";
            this.Size = new System.Drawing.Size(800, 520);
            this.Load += new System.EventHandler(this.DepartmentStatistics_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubjects)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExams)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboSubject;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvSubjects;
        private System.Windows.Forms.DataGridView dgvExams;
        private System.Windows.Forms.Button btnExportSubjects;
        private System.Windows.Forms.Button btnExportExams;
    }
}
