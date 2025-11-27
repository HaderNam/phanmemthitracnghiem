namespace WindowsFormsApp_Login.Teacher.View
{
    partial class AddQuestionToDraft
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
            this.groupBoxQuestion = new System.Windows.Forms.GroupBox();
            this.btnCompleteExam = new RJCodeAdvance.RJControls.RJButton();
            this.btnSaveDraft = new RJCodeAdvance.RJControls.RJButton();
            this.btnAddQuestion = new RJCodeAdvance.RJControls.RJButton();
            this.cmbCorrectAnswer = new RJCodeAdvance.RJControls.RJComboBox();
            this.txtAnswerD = new RJCodeAdvance.RJControls.RJTextBox();
            this.txtAnswerC = new RJCodeAdvance.RJControls.RJTextBox();
            this.txtAnswerB = new RJCodeAdvance.RJControls.RJTextBox();
            this.txtAnswerA = new RJCodeAdvance.RJControls.RJTextBox();
            this.txtQuestion = new RJCodeAdvance.RJControls.RJTextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblQuestionCounter = new System.Windows.Forms.Label();
            this.groupBoxQuestion.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxQuestion
            // 
            this.groupBoxQuestion.Controls.Add(this.btnCompleteExam);
            this.groupBoxQuestion.Controls.Add(this.btnSaveDraft);
            this.groupBoxQuestion.Controls.Add(this.btnAddQuestion);
            this.groupBoxQuestion.Controls.Add(this.cmbCorrectAnswer);
            this.groupBoxQuestion.Controls.Add(this.txtAnswerD);
            this.groupBoxQuestion.Controls.Add(this.txtAnswerC);
            this.groupBoxQuestion.Controls.Add(this.txtAnswerB);
            this.groupBoxQuestion.Controls.Add(this.txtAnswerA);
            this.groupBoxQuestion.Controls.Add(this.txtQuestion);
            this.groupBoxQuestion.Controls.Add(this.label10);
            this.groupBoxQuestion.Controls.Add(this.label9);
            this.groupBoxQuestion.Controls.Add(this.label8);
            this.groupBoxQuestion.Controls.Add(this.label7);
            this.groupBoxQuestion.Controls.Add(this.label6);
            this.groupBoxQuestion.Controls.Add(this.label5);
            this.groupBoxQuestion.Controls.Add(this.lblQuestionCounter);
            this.groupBoxQuestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxQuestion.Location = new System.Drawing.Point(20, 20);
            this.groupBoxQuestion.Name = "groupBoxQuestion";
            this.groupBoxQuestion.Size = new System.Drawing.Size(750, 400);
            this.groupBoxQuestion.TabIndex = 0;
            this.groupBoxQuestion.TabStop = false;
            this.groupBoxQuestion.Text = "Thêm câu hỏi mới";
            // 
            // btnCompleteExam
            // 
            this.btnCompleteExam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnCompleteExam.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnCompleteExam.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnCompleteExam.BorderRadius = 0;
            this.btnCompleteExam.BorderSize = 0;
            this.btnCompleteExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompleteExam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCompleteExam.ForeColor = System.Drawing.Color.White;
            this.btnCompleteExam.Location = new System.Drawing.Point(530, 350);
            this.btnCompleteExam.Name = "btnCompleteExam";
            this.btnCompleteExam.Size = new System.Drawing.Size(120, 35);
            this.btnCompleteExam.TabIndex = 14;
            this.btnCompleteExam.Text = "Hoàn thành đề";
            this.btnCompleteExam.TextColor = System.Drawing.Color.White;
            this.btnCompleteExam.UseVisualStyleBackColor = false;
            this.btnCompleteExam.Click += new System.EventHandler(this.btnCompleteExam_Click);
            // 
            // btnSaveDraft
            // 
            this.btnSaveDraft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnSaveDraft.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnSaveDraft.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnSaveDraft.BorderRadius = 0;
            this.btnSaveDraft.BorderSize = 0;
            this.btnSaveDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveDraft.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveDraft.ForeColor = System.Drawing.Color.White;
            this.btnSaveDraft.Location = new System.Drawing.Point(323, 350);
            this.btnSaveDraft.Name = "btnSaveDraft";
            this.btnSaveDraft.Size = new System.Drawing.Size(120, 35);
            this.btnSaveDraft.TabIndex = 13;
            this.btnSaveDraft.Text = "Lưu tạm thời";
            this.btnSaveDraft.TextColor = System.Drawing.Color.White;
            this.btnSaveDraft.UseVisualStyleBackColor = false;
            this.btnSaveDraft.Click += new System.EventHandler(this.btnSaveDraft_Click);
            // 
            // btnAddQuestion
            // 
            this.btnAddQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnAddQuestion.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnAddQuestion.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnAddQuestion.BorderRadius = 0;
            this.btnAddQuestion.BorderSize = 0;
            this.btnAddQuestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddQuestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddQuestion.ForeColor = System.Drawing.Color.White;
            this.btnAddQuestion.Location = new System.Drawing.Point(139, 350);
            this.btnAddQuestion.Name = "btnAddQuestion";
            this.btnAddQuestion.Size = new System.Drawing.Size(120, 35);
            this.btnAddQuestion.TabIndex = 12;
            this.btnAddQuestion.Text = "Thêm câu hỏi";
            this.btnAddQuestion.TextColor = System.Drawing.Color.White;
            this.btnAddQuestion.UseVisualStyleBackColor = false;
            this.btnAddQuestion.Click += new System.EventHandler(this.btnAddQuestion_Click);
            // 
            // cmbCorrectAnswer
            // 
            this.cmbCorrectAnswer.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cmbCorrectAnswer.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.cmbCorrectAnswer.BorderSize = 1;
            this.cmbCorrectAnswer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCorrectAnswer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCorrectAnswer.ForeColor = System.Drawing.Color.DimGray;
            this.cmbCorrectAnswer.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.cmbCorrectAnswer.Items.AddRange(new object[] {
            "A",
            "B",
            "C",
            "D"});
            this.cmbCorrectAnswer.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(228)))), ((int)(((byte)(245)))));
            this.cmbCorrectAnswer.ListTextColor = System.Drawing.Color.DimGray;
            this.cmbCorrectAnswer.Location = new System.Drawing.Point(150, 300);
            this.cmbCorrectAnswer.MinimumSize = new System.Drawing.Size(200, 30);
            this.cmbCorrectAnswer.Name = "cmbCorrectAnswer";
            this.cmbCorrectAnswer.Padding = new System.Windows.Forms.Padding(1);
            this.cmbCorrectAnswer.Size = new System.Drawing.Size(200, 30);
            this.cmbCorrectAnswer.TabIndex = 11;
            this.cmbCorrectAnswer.Texts = "";
            // 
            // txtAnswerD
            // 
            this.txtAnswerD.BackColor = System.Drawing.SystemColors.Window;
            this.txtAnswerD.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtAnswerD.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtAnswerD.BorderRadius = 0;
            this.txtAnswerD.BorderSize = 2;
            this.txtAnswerD.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAnswerD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtAnswerD.Location = new System.Drawing.Point(150, 260);
            this.txtAnswerD.Margin = new System.Windows.Forms.Padding(4);
            this.txtAnswerD.Multiline = false;
            this.txtAnswerD.Name = "txtAnswerD";
            this.txtAnswerD.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtAnswerD.PasswordChar = false;
            this.txtAnswerD.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtAnswerD.PlaceholderText = "";
            this.txtAnswerD.Size = new System.Drawing.Size(500, 32);
            this.txtAnswerD.TabIndex = 10;
            this.txtAnswerD.Texts = "";
            this.txtAnswerD.UnderlinedStyle = false;
            // 
            // txtAnswerC
            // 
            this.txtAnswerC.BackColor = System.Drawing.SystemColors.Window;
            this.txtAnswerC.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtAnswerC.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtAnswerC.BorderRadius = 0;
            this.txtAnswerC.BorderSize = 2;
            this.txtAnswerC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAnswerC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtAnswerC.Location = new System.Drawing.Point(150, 220);
            this.txtAnswerC.Margin = new System.Windows.Forms.Padding(4);
            this.txtAnswerC.Multiline = false;
            this.txtAnswerC.Name = "txtAnswerC";
            this.txtAnswerC.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtAnswerC.PasswordChar = false;
            this.txtAnswerC.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtAnswerC.PlaceholderText = "";
            this.txtAnswerC.Size = new System.Drawing.Size(500, 32);
            this.txtAnswerC.TabIndex = 9;
            this.txtAnswerC.Texts = "";
            this.txtAnswerC.UnderlinedStyle = false;
            // 
            // txtAnswerB
            // 
            this.txtAnswerB.BackColor = System.Drawing.SystemColors.Window;
            this.txtAnswerB.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtAnswerB.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtAnswerB.BorderRadius = 0;
            this.txtAnswerB.BorderSize = 2;
            this.txtAnswerB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAnswerB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtAnswerB.Location = new System.Drawing.Point(150, 180);
            this.txtAnswerB.Margin = new System.Windows.Forms.Padding(4);
            this.txtAnswerB.Multiline = false;
            this.txtAnswerB.Name = "txtAnswerB";
            this.txtAnswerB.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtAnswerB.PasswordChar = false;
            this.txtAnswerB.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtAnswerB.PlaceholderText = "";
            this.txtAnswerB.Size = new System.Drawing.Size(500, 32);
            this.txtAnswerB.TabIndex = 8;
            this.txtAnswerB.Texts = "";
            this.txtAnswerB.UnderlinedStyle = false;
            // 
            // txtAnswerA
            // 
            this.txtAnswerA.BackColor = System.Drawing.SystemColors.Window;
            this.txtAnswerA.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtAnswerA.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtAnswerA.BorderRadius = 0;
            this.txtAnswerA.BorderSize = 2;
            this.txtAnswerA.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAnswerA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtAnswerA.Location = new System.Drawing.Point(150, 140);
            this.txtAnswerA.Margin = new System.Windows.Forms.Padding(4);
            this.txtAnswerA.Multiline = false;
            this.txtAnswerA.Name = "txtAnswerA";
            this.txtAnswerA.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtAnswerA.PasswordChar = false;
            this.txtAnswerA.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtAnswerA.PlaceholderText = "";
            this.txtAnswerA.Size = new System.Drawing.Size(500, 32);
            this.txtAnswerA.TabIndex = 7;
            this.txtAnswerA.Texts = "";
            this.txtAnswerA.UnderlinedStyle = false;
            // 
            // txtQuestion
            // 
            this.txtQuestion.BackColor = System.Drawing.SystemColors.Window;
            this.txtQuestion.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtQuestion.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtQuestion.BorderRadius = 0;
            this.txtQuestion.BorderSize = 2;
            this.txtQuestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuestion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtQuestion.Location = new System.Drawing.Point(150, 100);
            this.txtQuestion.Margin = new System.Windows.Forms.Padding(4);
            this.txtQuestion.Multiline = true;
            this.txtQuestion.Name = "txtQuestion";
            this.txtQuestion.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtQuestion.PasswordChar = false;
            this.txtQuestion.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtQuestion.PlaceholderText = "";
            this.txtQuestion.Size = new System.Drawing.Size(500, 30);
            this.txtQuestion.TabIndex = 6;
            this.txtQuestion.Texts = "";
            this.txtQuestion.UnderlinedStyle = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(20, 303);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(94, 17);
            this.label10.TabIndex = 5;
            this.label10.Text = "Đáp án đúng:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(20, 263);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(72, 17);
            this.label9.TabIndex = 4;
            this.label9.Text = "Đáp án D:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(20, 223);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(71, 17);
            this.label8.TabIndex = 3;
            this.label8.Text = "Đáp án C:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(20, 183);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 17);
            this.label7.TabIndex = 2;
            this.label7.Text = "Đáp án B:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(20, 143);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 17);
            this.label6.TabIndex = 1;
            this.label6.Text = "Đáp án A:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(20, 103);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 17);
            this.label5.TabIndex = 0;
            this.label5.Text = "Câu hỏi:";
            // 
            // lblQuestionCounter
            // 
            this.lblQuestionCounter.AutoSize = true;
            this.lblQuestionCounter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionCounter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblQuestionCounter.Location = new System.Drawing.Point(20, 30);
            this.lblQuestionCounter.Name = "lblQuestionCounter";
            this.lblQuestionCounter.Size = new System.Drawing.Size(110, 20);
            this.lblQuestionCounter.TabIndex = 16;
            this.lblQuestionCounter.Text = "Câu hỏi 1/30";
            // 
            // AddQuestionToDraft
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBoxQuestion);
            this.Name = "AddQuestionToDraft";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm câu hỏi vào đề thi";
            this.groupBoxQuestion.ResumeLayout(false);
            this.groupBoxQuestion.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.GroupBox groupBoxQuestion;
        private RJCodeAdvance.RJControls.RJButton btnAddQuestion;
        private RJCodeAdvance.RJControls.RJComboBox cmbCorrectAnswer;
        private RJCodeAdvance.RJControls.RJTextBox txtAnswerD;
        private RJCodeAdvance.RJControls.RJTextBox txtAnswerC;
        private RJCodeAdvance.RJControls.RJTextBox txtAnswerB;
        private RJCodeAdvance.RJControls.RJTextBox txtAnswerA;
        private RJCodeAdvance.RJControls.RJTextBox txtQuestion;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private RJCodeAdvance.RJControls.RJButton btnSaveDraft;
        private RJCodeAdvance.RJControls.RJButton btnCompleteExam;
        private System.Windows.Forms.Label lblQuestionCounter;
    }
}
