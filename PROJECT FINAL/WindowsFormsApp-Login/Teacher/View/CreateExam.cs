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
    public partial class CreateExam : UserControl
    {
        private int teacherId;
        private TeacherModify teacherModify;
        private int currentExamId = 0;
        private int maxQuestions = 0;
        private int currentQuestionCount = 0;
        private bool isExamSaved = false; // Trạng thái đề thi đã được lưu

        public CreateExam(int teacherId)
        {
            InitializeComponent();
            this.teacherId = teacherId;
            this.teacherModify = new TeacherModify();
            LoadSubjects();
        }

        private void LoadSubjects()
        {
            // Load danh sách môn học được phân công cho giáo viên
            var subjects = teacherModify.GetTeacherSubjects(teacherId);
            cmbSubject.Items.Clear();
            
            foreach (var subject in subjects)
            {
                cmbSubject.Items.Add(new { Id = subject.Id, Name = subject.Name });
            }
            
            cmbSubject.DisplayMember = "Name";
            cmbSubject.ValueMember = "Id";
            
            if (cmbSubject.Items.Count == 0)
            {
                MessageBox.Show("Bạn chưa được phân công môn học nào! Vui lòng liên hệ trưởng khoa.");
            }
        }

        private void btnCreateExam_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtExamName.Texts) || 
                string.IsNullOrWhiteSpace(txtTime.Texts) || 
                string.IsNullOrWhiteSpace(txtNumberQuestion.Texts) ||
                cmbSubject.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            try
            {
                string examName = txtExamName.Texts;
                int time = int.Parse(txtTime.Texts);
                int numberQuestion = int.Parse(txtNumberQuestion.Texts);
                int subjectId = ((dynamic)cmbSubject.SelectedItem).Id;

                // Tạo đề thi với status "Draft" (bản nháp)
                currentExamId = teacherModify.CreateExamDraft(examName, time, numberQuestion, teacherId, subjectId);
                maxQuestions = numberQuestion;
                currentQuestionCount = 0;
                isExamSaved = false;
                
                MessageBox.Show("Tạo đề thi thành công! Bây giờ bạn có thể thêm câu hỏi và lưu tạm thời.");
                groupBoxQuestions.Enabled = true;
                btnSaveDraft.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo đề thi: " + ex.Message);
            }
        }

        private void btnAddQuestion_Click(object sender, EventArgs e)
        {
            if (currentExamId == 0)
            {
                MessageBox.Show("Vui lòng tạo đề thi trước!");
                return;
            }

            if (maxQuestions > 0 && currentQuestionCount >= maxQuestions)
            {
                MessageBox.Show($"Bạn đã nhập đủ số lượng câu hỏi ({maxQuestions}). Không thể thêm thêm.");
                groupBoxQuestions.Enabled = false;
                return;
            }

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

                teacherModify.AddQuestion(currentExamId, question, answerA, answerB, answerC, answerD, correctAnswer);
                
                MessageBox.Show("Thêm câu hỏi thành công!");
                ClearQuestionForm();

                // Cập nhật đếm và khóa khi đủ số lượng
                if (maxQuestions > 0)
                {
                    currentQuestionCount++;
                    if (currentQuestionCount >= maxQuestions)
                    {
                        MessageBox.Show($"Đã đủ số lượng câu hỏi cho đề này ({maxQuestions}).");
                        groupBoxQuestions.Enabled = false;
                    }
                }
                
                // Kích hoạt nút hoàn thành đề khi có ít nhất 1 câu hỏi
                if (currentQuestionCount > 0)
                {
                    btnCompleteExam.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm câu hỏi: " + ex.Message);
            }
        }

        private void ClearQuestionForm()
        {
            txtQuestion.Texts = "";
            txtAnswerA.Texts = "";
            txtAnswerB.Texts = "";
            txtAnswerC.Texts = "";
            txtAnswerD.Texts = "";
            cmbCorrectAnswer.SelectedIndex = -1;
        }

        // Nút lưu tạm thời đề thi
        private void btnSaveDraft_Click(object sender, EventArgs e)
        {
            if (currentExamId == 0)
            {
                MessageBox.Show("Vui lòng tạo đề thi trước!");
                return;
            }

            try
            {
                // Cập nhật trạng thái đề thi thành "Draft"
                teacherModify.UpdateExamStatus(currentExamId, "Draft");
                isExamSaved = true;
                
                MessageBox.Show($"Đã lưu tạm thời đề thi! Hiện tại có {currentQuestionCount}/{maxQuestions} câu hỏi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu tạm thời: " + ex.Message);
            }
        }

        // Nút hoàn thành đề thi
        private void btnCompleteExam_Click(object sender, EventArgs e)
        {
            if (currentExamId == 0)
            {
                MessageBox.Show("Vui lòng tạo đề thi trước!");
                return;
            }

            if (currentQuestionCount < maxQuestions)
            {
                var result = MessageBox.Show($"Bạn chỉ có {currentQuestionCount}/{maxQuestions} câu hỏi. Bạn có muốn hoàn thành đề thi không?", 
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                    return;
            }

            try
            {
                // Cập nhật trạng thái đề thi thành "Pending" để chờ duyệt
                teacherModify.UpdateExamStatus(currentExamId, "Pending");
                isExamSaved = true;
                
                MessageBox.Show("Đã hoàn thành đề thi! Đề thi đang chờ trưởng khoa duyệt.");
                groupBoxQuestions.Enabled = false;
                btnSaveDraft.Enabled = false;
                btnCompleteExam.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hoàn thành đề thi: " + ex.Message);
            }
        }

        // Phương thức xáo trộn đáp án (giữ nguyên đáp án đúng)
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

        // Nút xáo trộn đáp án
        private void btnShuffleAnswers_Click(object sender, EventArgs e)
        {
            ShuffleAnswers();
        }
    }
}
