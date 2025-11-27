namespace WindowsFormsApp_Login.Teacher.View
{
    partial class CreateExam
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxExam = new System.Windows.Forms.GroupBox();
            this.btnCreateExam = new RJCodeAdvance.RJControls.RJButton();
            this.cmbSubject = new RJCodeAdvance.RJControls.RJComboBox();
            this.txtNumberQuestion = new RJCodeAdvance.RJControls.RJTextBox();
            this.txtTime = new RJCodeAdvance.RJControls.RJTextBox();
            this.txtExamName = new RJCodeAdvance.RJControls.RJTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCompleteExam = new RJCodeAdvance.RJControls.RJButton();
            this.groupBoxQuestions = new System.Windows.Forms.GroupBox();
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
            this.groupBoxExam.SuspendLayout();
            this.groupBoxQuestions.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxExam
            // 
            this.groupBoxExam.Controls.Add(this.btnCreateExam);
            this.groupBoxExam.Controls.Add(this.cmbSubject);
            this.groupBoxExam.Controls.Add(this.txtNumberQuestion);
            this.groupBoxExam.Controls.Add(this.txtTime);
            this.groupBoxExam.Controls.Add(this.txtExamName);
            this.groupBoxExam.Controls.Add(this.label4);
            this.groupBoxExam.Controls.Add(this.label3);
            this.groupBoxExam.Controls.Add(this.label2);
            this.groupBoxExam.Controls.Add(this.label1);
            this.groupBoxExam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxExam.Location = new System.Drawing.Point(20, 20);
            this.groupBoxExam.Name = "groupBoxExam";
            this.groupBoxExam.Size = new System.Drawing.Size(750, 200);
            this.groupBoxExam.TabIndex = 0;
            this.groupBoxExam.TabStop = false;
            this.groupBoxExam.Text = "Thông tin đề thi";
            // 
            // btnCreateExam
            // 
            this.btnCreateExam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnCreateExam.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnCreateExam.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnCreateExam.BorderRadius = 0;
            this.btnCreateExam.BorderSize = 0;
            this.btnCreateExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateExam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateExam.ForeColor = System.Drawing.Color.White;
            this.btnCreateExam.Location = new System.Drawing.Point(600, 150);
            this.btnCreateExam.Name = "btnCreateExam";
            this.btnCreateExam.Size = new System.Drawing.Size(120, 35);
            this.btnCreateExam.TabIndex = 8;
            this.btnCreateExam.Text = "Tạo đề thi";
            this.btnCreateExam.TextColor = System.Drawing.Color.White;
            this.btnCreateExam.UseVisualStyleBackColor = false;
            this.btnCreateExam.Click += new System.EventHandler(this.btnCreateExam_Click);
            // 
            // cmbSubject
            // 
            this.cmbSubject.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cmbSubject.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.cmbSubject.BorderSize = 1;
            this.cmbSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubject.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSubject.ForeColor = System.Drawing.Color.DimGray;
            this.cmbSubject.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.cmbSubject.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(228)))), ((int)(((byte)(245)))));
            this.cmbSubject.ListTextColor = System.Drawing.Color.DimGray;
            this.cmbSubject.Location = new System.Drawing.Point(150, 150);
            this.cmbSubject.MinimumSize = new System.Drawing.Size(200, 30);
            this.cmbSubject.Name = "cmbSubject";
            this.cmbSubject.Padding = new System.Windows.Forms.Padding(1);
            this.cmbSubject.Size = new System.Drawing.Size(200, 30);
            this.cmbSubject.TabIndex = 7;
            this.cmbSubject.Texts = "";
            // 
            // txtNumberQuestion
            // 
            this.txtNumberQuestion.BackColor = System.Drawing.SystemColors.Window;
            this.txtNumberQuestion.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtNumberQuestion.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtNumberQuestion.BorderRadius = 0;
            this.txtNumberQuestion.BorderSize = 2;
            this.txtNumberQuestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumberQuestion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtNumberQuestion.Location = new System.Drawing.Point(150, 110);
            this.txtNumberQuestion.Margin = new System.Windows.Forms.Padding(4);
            this.txtNumberQuestion.Multiline = false;
            this.txtNumberQuestion.Name = "txtNumberQuestion";
            this.txtNumberQuestion.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtNumberQuestion.PasswordChar = false;
            this.txtNumberQuestion.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtNumberQuestion.PlaceholderText = "";
            this.txtNumberQuestion.Size = new System.Drawing.Size(100, 32);
            this.txtNumberQuestion.TabIndex = 6;
            this.txtNumberQuestion.Texts = "";
            this.txtNumberQuestion.UnderlinedStyle = false;
            // 
            // txtTime
            // 
            this.txtTime.BackColor = System.Drawing.SystemColors.Window;
            this.txtTime.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtTime.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtTime.BorderRadius = 0;
            this.txtTime.BorderSize = 2;
            this.txtTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtTime.Location = new System.Drawing.Point(150, 70);
            this.txtTime.Margin = new System.Windows.Forms.Padding(4);
            this.txtTime.Multiline = false;
            this.txtTime.Name = "txtTime";
            this.txtTime.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtTime.PasswordChar = false;
            this.txtTime.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtTime.PlaceholderText = "";
            this.txtTime.Size = new System.Drawing.Size(100, 32);
            this.txtTime.TabIndex = 5;
            this.txtTime.Texts = "";
            this.txtTime.UnderlinedStyle = false;
            // 
            // txtExamName
            // 
            this.txtExamName.BackColor = System.Drawing.SystemColors.Window;
            this.txtExamName.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txtExamName.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtExamName.BorderRadius = 0;
            this.txtExamName.BorderSize = 2;
            this.txtExamName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExamName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtExamName.Location = new System.Drawing.Point(150, 30);
            this.txtExamName.Margin = new System.Windows.Forms.Padding(4);
            this.txtExamName.Multiline = false;
            this.txtExamName.Name = "txtExamName";
            this.txtExamName.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtExamName.PasswordChar = false;
            this.txtExamName.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtExamName.PlaceholderText = "";
            this.txtExamName.Size = new System.Drawing.Size(300, 32);
            this.txtExamName.TabIndex = 4;
            this.txtExamName.Texts = "";
            this.txtExamName.UnderlinedStyle = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 153);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "Môn học:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Số câu hỏi:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Thời gian (phút):";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tên đề thi:";
            // 
            // btnCompleteExam
            // 
            this.btnCompleteExam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnCompleteExam.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnCompleteExam.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnCompleteExam.BorderRadius = 0;
            this.btnCompleteExam.BorderSize = 0;
            this.btnCompleteExam.Enabled = false;
            this.btnCompleteExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompleteExam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCompleteExam.ForeColor = System.Drawing.Color.White;
            this.btnCompleteExam.Location = new System.Drawing.Point(600, 103);
            this.btnCompleteExam.Name = "btnCompleteExam";
            this.btnCompleteExam.Size = new System.Drawing.Size(120, 35);
            this.btnCompleteExam.TabIndex = 14;
            this.btnCompleteExam.Text = "Hoàn thành đề";
            this.btnCompleteExam.TextColor = System.Drawing.Color.White;
            this.btnCompleteExam.UseVisualStyleBackColor = false;
            this.btnCompleteExam.Click += new System.EventHandler(this.btnCompleteExam_Click);
            // 
            // groupBoxQuestions
            // 
            this.groupBoxQuestions.Controls.Add(this.btnCompleteExam);
            this.groupBoxQuestions.Controls.Add(this.btnSaveDraft);
            this.groupBoxQuestions.Controls.Add(this.btnAddQuestion);
            this.groupBoxQuestions.Controls.Add(this.cmbCorrectAnswer);
            this.groupBoxQuestions.Controls.Add(this.txtAnswerD);
            this.groupBoxQuestions.Controls.Add(this.txtAnswerC);
            this.groupBoxQuestions.Controls.Add(this.txtAnswerB);
            this.groupBoxQuestions.Controls.Add(this.txtAnswerA);
            this.groupBoxQuestions.Controls.Add(this.txtQuestion);
            this.groupBoxQuestions.Controls.Add(this.label10);
            this.groupBoxQuestions.Controls.Add(this.label9);
            this.groupBoxQuestions.Controls.Add(this.label8);
            this.groupBoxQuestions.Controls.Add(this.label7);
            this.groupBoxQuestions.Controls.Add(this.label6);
            this.groupBoxQuestions.Controls.Add(this.label5);
            this.groupBoxQuestions.Enabled = false;
            this.groupBoxQuestions.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxQuestions.Location = new System.Drawing.Point(20, 240);
            this.groupBoxQuestions.Name = "groupBoxQuestions";
            this.groupBoxQuestions.Size = new System.Drawing.Size(750, 300);
            this.groupBoxQuestions.TabIndex = 1;
            this.groupBoxQuestions.TabStop = false;
            this.groupBoxQuestions.Text = "Thêm câu hỏi";
            // 
            // btnSaveDraft
            // 
            this.btnSaveDraft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnSaveDraft.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnSaveDraft.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnSaveDraft.BorderRadius = 0;
            this.btnSaveDraft.BorderSize = 0;
            this.btnSaveDraft.Enabled = false;
            this.btnSaveDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveDraft.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveDraft.ForeColor = System.Drawing.Color.White;
            this.btnSaveDraft.Location = new System.Drawing.Point(600, 53);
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
            this.btnAddQuestion.Location = new System.Drawing.Point(600, 250);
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
            this.cmbCorrectAnswer.Location = new System.Drawing.Point(150, 250);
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
            this.txtAnswerD.Location = new System.Drawing.Point(150, 210);
            this.txtAnswerD.Margin = new System.Windows.Forms.Padding(4);
            this.txtAnswerD.Multiline = false;
            this.txtAnswerD.Name = "txtAnswerD";
            this.txtAnswerD.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtAnswerD.PasswordChar = false;
            this.txtAnswerD.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtAnswerD.PlaceholderText = "";
            this.txtAnswerD.Size = new System.Drawing.Size(424, 32);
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
            this.txtAnswerC.Location = new System.Drawing.Point(150, 170);
            this.txtAnswerC.Margin = new System.Windows.Forms.Padding(4);
            this.txtAnswerC.Multiline = false;
            this.txtAnswerC.Name = "txtAnswerC";
            this.txtAnswerC.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtAnswerC.PasswordChar = false;
            this.txtAnswerC.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtAnswerC.PlaceholderText = "";
            this.txtAnswerC.Size = new System.Drawing.Size(424, 32);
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
            this.txtAnswerB.Location = new System.Drawing.Point(150, 130);
            this.txtAnswerB.Margin = new System.Windows.Forms.Padding(4);
            this.txtAnswerB.Multiline = false;
            this.txtAnswerB.Name = "txtAnswerB";
            this.txtAnswerB.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtAnswerB.PasswordChar = false;
            this.txtAnswerB.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtAnswerB.PlaceholderText = "";
            this.txtAnswerB.Size = new System.Drawing.Size(424, 32);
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
            this.txtAnswerA.Location = new System.Drawing.Point(150, 90);
            this.txtAnswerA.Margin = new System.Windows.Forms.Padding(4);
            this.txtAnswerA.Multiline = false;
            this.txtAnswerA.Name = "txtAnswerA";
            this.txtAnswerA.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtAnswerA.PasswordChar = false;
            this.txtAnswerA.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtAnswerA.PlaceholderText = "";
            this.txtAnswerA.Size = new System.Drawing.Size(424, 32);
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
            this.txtQuestion.Location = new System.Drawing.Point(150, 50);
            this.txtQuestion.Margin = new System.Windows.Forms.Padding(4);
            this.txtQuestion.Multiline = true;
            this.txtQuestion.Name = "txtQuestion";
            this.txtQuestion.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtQuestion.PasswordChar = false;
            this.txtQuestion.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtQuestion.PlaceholderText = "";
            this.txtQuestion.Size = new System.Drawing.Size(424, 30);
            this.txtQuestion.TabIndex = 6;
            this.txtQuestion.Texts = "";
            this.txtQuestion.UnderlinedStyle = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(20, 253);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(94, 17);
            this.label10.TabIndex = 5;
            this.label10.Text = "Đáp án đúng:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(20, 213);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(72, 17);
            this.label9.TabIndex = 4;
            this.label9.Text = "Đáp án D:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(20, 173);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(71, 17);
            this.label8.TabIndex = 3;
            this.label8.Text = "Đáp án C:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(20, 133);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 17);
            this.label7.TabIndex = 2;
            this.label7.Text = "Đáp án B:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(20, 93);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 17);
            this.label6.TabIndex = 1;
            this.label6.Text = "Đáp án A:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(20, 53);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 17);
            this.label5.TabIndex = 0;
            this.label5.Text = "Câu hỏi:";
            // 
            // CreateExam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBoxQuestions);
            this.Controls.Add(this.groupBoxExam);
            this.Name = "CreateExam";
            this.Size = new System.Drawing.Size(800, 560);
            this.groupBoxExam.ResumeLayout(false);
            this.groupBoxExam.PerformLayout();
            this.groupBoxQuestions.ResumeLayout(false);
            this.groupBoxQuestions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxExam;
        private RJCodeAdvance.RJControls.RJButton btnCreateExam;
        private RJCodeAdvance.RJControls.RJComboBox cmbSubject;
        private RJCodeAdvance.RJControls.RJTextBox txtNumberQuestion;
        private RJCodeAdvance.RJControls.RJTextBox txtTime;
        private RJCodeAdvance.RJControls.RJTextBox txtExamName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxQuestions;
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
    }
}
