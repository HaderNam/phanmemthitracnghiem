using System;
using System.Windows.Forms;
using WindowsFormsApp_Login.Teacher.Controller;

namespace WindowsFormsApp_Login.Teacher.View
{
    public partial class EditExamMeta : Form
    {
        private readonly int examId;
        private readonly TeacherModify teacherModify = new TeacherModify();

        public EditExamMeta(int examId, string nameExam, int time, int numberQuestion)
        {
            InitializeComponent();
            this.examId = examId;
            txtName.Text = nameExam;
            numTime.Value = time > 0 ? time : 10;
            numQuestions.Value = numberQuestion > 0 ? numberQuestion : 10;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            int time = (int)numTime.Value;
            int numQ = (int)numQuestions.Value;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Vui lòng nhập tên đề.");
                return;
            }

            try
            {
                teacherModify.UpdateExamFields(examId, name, time, numQ);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật đề thi: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}


