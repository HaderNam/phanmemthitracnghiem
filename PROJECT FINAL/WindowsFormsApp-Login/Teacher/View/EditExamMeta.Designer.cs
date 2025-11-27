namespace WindowsFormsApp_Login.Teacher.View
{
    partial class EditExamMeta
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
            this.txtName = new System.Windows.Forms.TextBox();
            this.numTime = new System.Windows.Forms.NumericUpDown();
            this.numQuestions = new System.Windows.Forms.NumericUpDown();
            this.lblName = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblNumQ = new System.Windows.Forms.Label();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.numTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuestions)).BeginInit();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Montserrat", 10F);
            this.txtName.Location = new System.Drawing.Point(26, 44);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(340, 24);
            this.txtName.TabIndex = 0;
            // 
            // numTime
            // 
            this.numTime.Font = new System.Drawing.Font("Montserrat", 10F);
            this.numTime.Location = new System.Drawing.Point(26, 110);
            this.numTime.Maximum = new decimal(new int[] {300,0,0,0});
            this.numTime.Minimum = new decimal(new int[] {1,0,0,0});
            this.numTime.Name = "numTime";
            this.numTime.Size = new System.Drawing.Size(120, 24);
            this.numTime.TabIndex = 1;
            this.numTime.Value = new decimal(new int[] {10,0,0,0});
            // 
            // numQuestions
            // 
            this.numQuestions.Font = new System.Drawing.Font("Montserrat", 10F);
            this.numQuestions.Location = new System.Drawing.Point(182, 110);
            this.numQuestions.Maximum = new decimal(new int[] {200,0,0,0});
            this.numQuestions.Minimum = new decimal(new int[] {1,0,0,0});
            this.numQuestions.Name = "numQuestions";
            this.numQuestions.Size = new System.Drawing.Size(120, 24);
            this.numQuestions.TabIndex = 2;
            this.numQuestions.Value = new decimal(new int[] {10,0,0,0});
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Montserrat", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(23, 23);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(61, 18);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "Tên đề";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Montserrat", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTime.Location = new System.Drawing.Point(23, 89);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(72, 18);
            this.lblTime.TabIndex = 4;
            this.lblTime.Text = "Thời gian";
            // 
            // lblNumQ
            // 
            this.lblNumQ.AutoSize = true;
            this.lblNumQ.Font = new System.Drawing.Font("Montserrat", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblNumQ.Location = new System.Drawing.Point(179, 89);
            this.lblNumQ.Name = "lblNumQ";
            this.lblNumQ.Size = new System.Drawing.Size(57, 18);
            this.lblNumQ.TabIndex = 5;
            this.lblNumQ.Text = "Số câu";
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 10;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(0,177,89);
            this.btnSave.Font = new System.Drawing.Font("Montserrat", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(170, 160);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 32);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BorderRadius = 10;
            this.btnCancel.FillColor = System.Drawing.Color.SlateGray;
            this.btnCancel.Font = new System.Drawing.Font("Montserrat", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(276, 160);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 32);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // EditExamMeta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(392, 210);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblNumQ);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.numQuestions);
            this.Controls.Add(this.numTime);
            this.Controls.Add(this.txtName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditExamMeta";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cập nhật đề thi";
            ((System.ComponentModel.ISupportInitialize)(this.numTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuestions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.NumericUpDown numTime;
        private System.Windows.Forms.NumericUpDown numQuestions;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblNumQ;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
    }
}


