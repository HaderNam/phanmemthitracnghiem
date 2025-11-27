using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp_Login.Teacher.Controller;

namespace WindowsFormsApp_Login.Teacher.View
{
    public partial class AddQuestionToDraft : Form
    {
        private int examId;
        private int teacherId;
        private TeacherModify teacherModify;
        private int currentQuestionCount = 0;
        private int maxQuestions = 0;

        public AddQuestionToDraft(int examId, int teacherId, int currentCount, int maxCount)
        {
            InitializeComponent();
            this.examId = examId;
            this.teacherId = teacherId;
            this.currentQuestionCount = currentCount;
            this.maxQuestions = maxCount;
            this.teacherModify = new TeacherModify();
            
            UpdateQuestionCounter();
        }

        private void UpdateQuestionCounter()
        {
            lblQuestionCounter.Text = $"Câu hỏi {currentQuestionCount + 1}/{maxQuestions}";
        }

        private void btnAddQuestion_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtQuestion.Texts) ||
                string.IsNullOrWhiteSpace(txtAnswerA.Texts) ||
                string.IsNullOrWhiteSpace(txtAnswerB.Texts) ||
                string.IsNullOrWhiteSpace(txtAnswerC.Texts) ||
                string.IsNullOrWhiteSpace(txtAnswerD.Texts) ||
                cmbCorrectAnswer.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin câu hỏi!");
                return;
            }

            try
            {
                string question = txtQuestion.Texts;
                string answerA = txtAnswerA.Texts;
                string answerB = txtAnswerB.Texts;
                string answerC = txtAnswerC.Texts;
                string answerD = txtAnswerD.Texts;
                int correctAnswer = cmbCorrectAnswer.SelectedIndex + 1;

                teacherModify.AddQuestion(examId, question, answerA, answerB, answerC, answerD, correctAnswer);
                
                currentQuestionCount++;
                UpdateQuestionCounter();
                
                MessageBox.Show("Thêm câu hỏi thành công!");
                ClearForm();

                // Kiểm tra xem đã đủ câu hỏi chưa
                if (currentQuestionCount >= maxQuestions)
                {
                    var result = MessageBox.Show($"Đã đủ số lượng câu hỏi cho đề này ({maxQuestions}). Bạn có muốn đóng form không?", 
                        "Hoàn thành", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm câu hỏi: " + ex.Message);
            }
        }

        private void ClearForm()
        {
            txtQuestion.Texts = "";
            txtAnswerA.Texts = "";
            txtAnswerB.Texts = "";
            txtAnswerC.Texts = "";
            txtAnswerD.Texts = "";
            cmbCorrectAnswer.SelectedIndex = -1;
        }

        private void btnSaveDraft_Click(object sender, EventArgs e)
        {
            try
            {
                teacherModify.UpdateExamStatus(examId, "Draft");
                MessageBox.Show("Đã lưu tạm thời đề thi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu tạm thời: " + ex.Message);
            }
        }

        private void btnCompleteExam_Click(object sender, EventArgs e)
        {
            if (currentQuestionCount < maxQuestions)
            {
                var result = MessageBox.Show($"Bạn chỉ có {currentQuestionCount}/{maxQuestions} câu hỏi. Bạn có muốn hoàn thành đề thi không?", 
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                    return;
            }

            try
            {
                teacherModify.UpdateExamStatus(examId, "Pending");
                MessageBox.Show("Đã hoàn thành đề thi! Đề thi đang chờ trưởng khoa duyệt.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hoàn thành đề thi: " + ex.Message);
            }
        }

        private void ShuffleAnswers()
        {
            if (string.IsNullOrWhiteSpace(txtAnswerA.Texts) || 
                string.IsNullOrWhiteSpace(txtAnswerB.Texts) ||
                string.IsNullOrWhiteSpace(txtAnswerC.Texts) || 
                string.IsNullOrWhiteSpace(txtAnswerD.Texts))
                return;

            // Lưu đáp án đúng
            int correctIndex = cmbCorrectAnswer.SelectedIndex;
            string correctAnswer = "";
            switch (correctIndex)
            {
                case 0: correctAnswer = txtAnswerA.Texts; break;
                case 1: correctAnswer = txtAnswerB.Texts; break;
                case 2: correctAnswer = txtAnswerC.Texts; break;
                case 3: correctAnswer = txtAnswerD.Texts; break;
            }

            // Tạo danh sách đáp án
            List<string> answers = new List<string>
            {
                txtAnswerA.Texts,
                txtAnswerB.Texts,
                txtAnswerC.Texts,
                txtAnswerD.Texts
            };

            // Xáo trộn danh sách
            Random random = new Random();
            for (int i = answers.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                string temp = answers[i];
                answers[i] = answers[j];
                answers[j] = temp;
            }

            // Cập nhật lại các đáp án
            txtAnswerA.Texts = answers[0];
            txtAnswerB.Texts = answers[1];
            txtAnswerC.Texts = answers[2];
            txtAnswerD.Texts = answers[3];

            // Tìm lại vị trí đáp án đúng
            for (int i = 0; i < answers.Count; i++)
            {
                if (answers[i] == correctAnswer)
                {
                    cmbCorrectAnswer.SelectedIndex = i;
                    break;
                }
            }
        }

        private void btnShuffleAnswers_Click(object sender, EventArgs e)
        {
            ShuffleAnswers();
        }
    }
}
