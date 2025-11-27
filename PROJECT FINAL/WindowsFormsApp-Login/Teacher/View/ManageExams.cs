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
using WindowsFormsApp_Login.Teacher.View;

namespace WindowsFormsApp_Login.Teacher.View
{
    public partial class ManageExams : UserControl
    {
        private int teacherId;
        private TeacherModify teacherModify = new TeacherModify();
        private List<ExamInfo> allExams = new List<ExamInfo>();

        public ManageExams(int teacherId)
        {
            InitializeComponent();
            this.teacherId = teacherId;
            LoadExams();

            // Double-click mở form chỉnh sửa câu hỏi tương tự Admin
            dgvExams.CellMouseDoubleClick += DgvExams_CellMouseDoubleClick;
        }

        private void LoadExams()
        {
            try
            {
                allExams = teacherModify.GetTeacherExams(teacherId);
                dgvExams.AutoGenerateColumns = false;
                dgvExams.DataSource = allExams;
                dgvExams.ClearSelection();
                txtName.Text = string.Empty;
                numTime.Value = 10;
                numQuestions.Value = 10;

                if (allExams.Count == 0)
                {
                    // Gợi ý người dùng nếu chưa có đề nào
                    // Không dùng MessageBox để tránh phiền, UI trống thể hiện rõ
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đề thi: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, System.EventArgs e)
        {
            string keyword = txtSearch.Text?.Trim() ?? string.Empty;
            var filtered = string.IsNullOrEmpty(keyword)
                ? allExams
                : allExams.Where(x => (x.NameExam ?? "").IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0
                                    || (x.SubjectName ?? "").IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            dgvExams.DataSource = filtered;
        }

        private void btnDelete_Click(object sender, System.EventArgs e)
        {
            if (dgvExams.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một đề để xóa.");
                return;
            }
            var exam = dgvExams.CurrentRow.DataBoundItem as ExamInfo;
            if (exam == null) return;

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa đề '{exam.NameExam}'?\nMọi câu hỏi thuộc đề sẽ bị xóa.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                teacherModify.DeleteExamCascade(exam.Id);
                LoadExams();
                MessageBox.Show("Đã xóa đề thi.");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi xóa đề thi: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, System.EventArgs e)
        {
            if (dgvExams.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một đề để cập nhật.");
                return;
            }
            var exam = dgvExams.CurrentRow.DataBoundItem as ExamInfo;
            if (exam == null) return;

            try
            {
                // Nếu đề thi có trạng thái "Draft", mở form thêm câu hỏi
                if (exam.Status == "Draft")
                {
                    var questions = teacherModify.GetExamQuestions(exam.Id);
                    using (var dialog = new AddQuestionToDraft(exam.Id, teacherId, questions.Count, exam.NumberQuestion))
                    {
                        if (dialog.ShowDialog() == DialogResult.OK)
                        {
                            LoadExams();
                        }
                    }
                }
                else
                {
                    // Nếu đề thi đã hoàn thành, mở form cập nhật thông tin
                    using (var dialog = new WindowsFormsApp_Login.Teacher.View.EditExamMeta(exam.Id, exam.NameExam, exam.Time, exam.NumberQuestion))
                    {
                        if (dialog.ShowDialog() == DialogResult.OK)
                        {
                            LoadExams();
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi mở form cập nhật: " + ex.Message);
            }
        }

        protected override void OnLoad(System.EventArgs e)
        {
            base.OnLoad(e);
            dgvExams.SelectionChanged += DgvExams_SelectionChanged;
        }

        private void DgvExams_SelectionChanged(object sender, System.EventArgs e)
        {
            if (dgvExams.CurrentRow == null) return;
            var exam = dgvExams.CurrentRow.DataBoundItem as ExamInfo;
            if (exam == null) return;
            txtName.Text = exam.NameExam;
            numTime.Value = exam.Time > 0 ? exam.Time : 10;
            numQuestions.Value = exam.NumberQuestion > 0 ? exam.NumberQuestion : 10;
        }

        private void DgvExams_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var exam = dgvExams.Rows[e.RowIndex].DataBoundItem as ExamInfo;
            if (exam == null) return;
            try
            {
                // Tương thích với màn Admin: mở EditQuestion nếu có
                var adminEditType = Type.GetType("WindowsFormsApp_Login.Admin.View.EditQuestion, WindowsFormsApp-Login");
                if (adminEditType != null)
                {
                    // tham số: (id_ex, nameExam, numberExam, soCau)
                    // ta không có Exam_number; truyền 1 mặc định
                    using (Form editForm = (Form)Activator.CreateInstance(adminEditType, exam.Id, exam.NameExam, 1, exam.NumberQuestion))
                    {
                        editForm.ShowDialog();
                    }
                }
            }
            catch { }
        }

        private void btnCompleteExam_Click(object sender, EventArgs e)
        {
            if (dgvExams.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một đề thi để hoàn thành.");
                return;
            }

            var exam = dgvExams.CurrentRow.DataBoundItem as ExamInfo;
            if (exam == null) return;

            // Chỉ cho phép hoàn thành đề thi có trạng thái "Draft"
            if (exam.Status != "Draft")
            {
                MessageBox.Show($"Không thể hoàn thành đề thi này! Trạng thái hiện tại: {exam.Status}\n\nChỉ có thể hoàn thành đề thi đang ở trạng thái 'Draft'.");
                return;
            }

            // Kiểm tra xem đề thi có câu hỏi chưa
            try
            {
                var questions = teacherModify.GetExamQuestions(exam.Id);
                if (questions.Count == 0)
                {
                    MessageBox.Show("Không thể hoàn thành đề thi! Đề thi chưa có câu hỏi nào.");
                    return;
                }

                var confirm = MessageBox.Show($"Bạn có chắc muốn hoàn thành đề thi '{exam.NameExam}'?\n\nSau khi hoàn thành, đề thi sẽ được gửi lên trưởng khoa để duyệt.\nBạn sẽ không thể chỉnh sửa đề thi sau khi hoàn thành.", 
                    "Xác nhận hoàn thành đề thi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (confirm != DialogResult.Yes) return;

                // Cập nhật trạng thái đề thi thành "Pending"
                teacherModify.UpdateExamStatus(exam.Id, "Pending");
                
                MessageBox.Show("Đã hoàn thành đề thi! Đề thi đã được gửi lên trưởng khoa để duyệt.", 
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Tải lại danh sách đề thi
                LoadExams();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hoàn thành đề thi: " + ex.Message);
            }
        }
    }
}
