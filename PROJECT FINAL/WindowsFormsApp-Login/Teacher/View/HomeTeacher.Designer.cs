namespace WindowsFormsApp_Login.Teacher.View
{
    partial class HomeTeacher
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnStatistics = new Guna.UI2.WinForms.Guna2Button();
            this.btnManageExams = new Guna.UI2.WinForms.Guna2Button();
            this.btnCreateExam = new Guna.UI2.WinForms.Guna2Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.rjCircularBox1 = new CustomBox.RJControls.RJCircularBox();
            this.dangXuat_btn = new RJCodeAdvance.RJControls.RJButton();
            this.panelContainer = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rjCircularBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(20)))), ((int)(((byte)(39)))));
            this.panel1.Controls.Add(this.btnStatistics);
            this.panel1.Controls.Add(this.btnManageExams);
            this.panel1.Controls.Add(this.btnCreateExam);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.rjCircularBox1);
            this.panel1.Controls.Add(this.dangXuat_btn);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(264, 642);
            this.panel1.TabIndex = 64;
            // 
            // btnStatistics
            // 
            this.btnStatistics.BorderRadius = 22;
            this.btnStatistics.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnStatistics.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(248)))));
            this.btnStatistics.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnStatistics.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnStatistics.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnStatistics.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnStatistics.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(20)))), ((int)(((byte)(39)))));
            this.btnStatistics.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatistics.ForeColor = System.Drawing.Color.White;
            this.btnStatistics.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(248)))));
            this.btnStatistics.Image = global::WindowsFormsApp_Login.Properties.Resources.stats_regular_24;
            this.btnStatistics.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnStatistics.Location = new System.Drawing.Point(10, 298);
            this.btnStatistics.Name = "btnStatistics";
            this.btnStatistics.Size = new System.Drawing.Size(243, 45);
            this.btnStatistics.TabIndex = 10;
            this.btnStatistics.Text = "Thống kê";
            this.btnStatistics.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnStatistics.Click += new System.EventHandler(this.btnStatistics_Click);
            // 
            // btnManageExams
            // 
            this.btnManageExams.BorderRadius = 22;
            this.btnManageExams.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnManageExams.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(248)))));
            this.btnManageExams.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnManageExams.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnManageExams.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnManageExams.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnManageExams.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(20)))), ((int)(((byte)(39)))));
            this.btnManageExams.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageExams.ForeColor = System.Drawing.Color.White;
            this.btnManageExams.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(248)))));
            this.btnManageExams.Image = global::WindowsFormsApp_Login.Properties.Resources.book_reader_regular_24;
            this.btnManageExams.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnManageExams.Location = new System.Drawing.Point(10, 247);
            this.btnManageExams.Name = "btnManageExams";
            this.btnManageExams.Size = new System.Drawing.Size(243, 45);
            this.btnManageExams.TabIndex = 9;
            this.btnManageExams.Text = "Quản lý đề thi";
            this.btnManageExams.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnManageExams.Click += new System.EventHandler(this.btnManageExams_Click);
            // 
            // btnCreateExam
            // 
            this.btnCreateExam.BorderRadius = 22;
            this.btnCreateExam.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnCreateExam.Checked = true;
            this.btnCreateExam.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(248)))));
            this.btnCreateExam.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCreateExam.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCreateExam.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCreateExam.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCreateExam.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(20)))), ((int)(((byte)(39)))));
            this.btnCreateExam.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateExam.ForeColor = System.Drawing.Color.White;
            this.btnCreateExam.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(248)))));
            //this.btnCreateExam.Image = global::WindowsFormsApp_Login.Properties.Resources.add_circle_regular_24;
            this.btnManageExams.Image = global::WindowsFormsApp_Login.Properties.Resources.book_reader_regular_24;
            this.btnCreateExam.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCreateExam.Location = new System.Drawing.Point(10, 196);
            this.btnCreateExam.Name = "btnCreateExam";
            this.btnCreateExam.Size = new System.Drawing.Size(243, 45);
            this.btnCreateExam.TabIndex = 0;
            this.btnCreateExam.Text = "Tạo đề thi";
            this.btnCreateExam.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCreateExam.Click += new System.EventHandler(this.btnCreateExam_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Montserrat", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(105, 56);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(126, 16);
            this.label8.TabIndex = 7;
            this.label8.Text = "teacher@gmail.com";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(104, 35);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 21);
            this.label9.TabIndex = 6;
            this.label9.Text = "Giáo viên";
            // 
            // rjCircularBox1
            // 
            this.rjCircularBox1.BorderCapStyle = System.Drawing.Drawing2D.DashCap.Flat;
            this.rjCircularBox1.BorderColor = System.Drawing.Color.RoyalBlue;
            this.rjCircularBox1.BorderColor2 = System.Drawing.Color.HotPink;
            this.rjCircularBox1.BorderLineStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            this.rjCircularBox1.BorderSize = 2;
            this.rjCircularBox1.GradientAngle = 50F;
            this.rjCircularBox1.Image = global::WindowsFormsApp_Login.Properties.Resources.tải_xuống;
            this.rjCircularBox1.Location = new System.Drawing.Point(22, 21);
            this.rjCircularBox1.Name = "rjCircularBox1";
            this.rjCircularBox1.Size = new System.Drawing.Size(66, 66);
            this.rjCircularBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.rjCircularBox1.TabIndex = 5;
            this.rjCircularBox1.TabStop = false;
            // 
            // dangXuat_btn
            // 
            this.dangXuat_btn.BackColor = System.Drawing.Color.Black;
            this.dangXuat_btn.BackgroundColor = System.Drawing.Color.Black;
            this.dangXuat_btn.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.dangXuat_btn.BorderRadius = 22;
            this.dangXuat_btn.BorderSize = 0;
            this.dangXuat_btn.FlatAppearance.BorderSize = 0;
            this.dangXuat_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dangXuat_btn.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dangXuat_btn.ForeColor = System.Drawing.SystemColors.Highlight;
            this.dangXuat_btn.Image = global::WindowsFormsApp_Login.Properties.Resources.log_out_circle_regular_24;
            this.dangXuat_btn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dangXuat_btn.Location = new System.Drawing.Point(10, 584);
            this.dangXuat_btn.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dangXuat_btn.Name = "dangXuat_btn";
            this.dangXuat_btn.Size = new System.Drawing.Size(243, 46);
            this.dangXuat_btn.TabIndex = 4;
            this.dangXuat_btn.Text = "Đăng xuất";
            this.dangXuat_btn.TextColor = System.Drawing.SystemColors.Highlight;
            this.dangXuat_btn.UseVisualStyleBackColor = false;
            this.dangXuat_btn.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // panelContainer
            // 
            this.panelContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContainer.Location = new System.Drawing.Point(264, 0);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(800, 642);
            this.panelContainer.TabIndex = 65;
            // 
            // HomeTeacher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1064, 642);
            this.Controls.Add(this.panelContainer);
            this.Controls.Add(this.panel1);
            this.Name = "HomeTeacher";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trang chủ Giáo viên";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rjCircularBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private CustomBox.RJControls.RJCircularBox rjCircularBox1;
        private RJCodeAdvance.RJControls.RJButton dangXuat_btn;
        private System.Windows.Forms.Panel panelContainer;
        private Guna.UI2.WinForms.Guna2Button btnCreateExam;
        private Guna.UI2.WinForms.Guna2Button btnStatistics;
        private Guna.UI2.WinForms.Guna2Button btnManageExams;
    }
}