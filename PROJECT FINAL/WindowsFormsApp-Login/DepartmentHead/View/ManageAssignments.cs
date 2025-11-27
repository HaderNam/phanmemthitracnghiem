using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp_Login.DepartmentHead.Controller;

namespace WindowsFormsApp_Login.DepartmentHead.View
{
    public partial class ManageAssignments : UserControl
    {
        private int headId;
        private DepartmentHeadModify modify = new DepartmentHeadModify();

        public ManageAssignments(int headId)
        {
            InitializeComponent();
            this.headId = headId;
            LoadCombos();
            LoadGrid();
        }

        private void LoadCombos()
        {
            string department = modify.GetHeadDepartment(headId);
            // Teachers in department
            var teachers = modify.GetTeachersInDepartment(department);
            cboTeacher.DataSource = teachers;
            cboTeacher.DisplayMember = "Fullname";
            cboTeacher.ValueMember = "Id";

            // Subjects (schema không có cột department nên lấy toàn bộ)
            var stats = modify.GetSubjects();
            cboSubject.DataSource = stats;
            cboSubject.DisplayMember = "SubjectName";
            cboSubject.ValueMember = "SubjectId";
        }

        private void LoadGrid()
        {
            string department = modify.GetHeadDepartment(headId);
            dgvAssignments.DataSource = modify.GetSubjectAssignments(department);
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (cboTeacher.SelectedItem == null || cboSubject.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn giáo viên và môn học.");
                return;
            }

            // Lấy đối tượng mạnh kiểu để tránh InvalidCastException trên SelectedValue
            var selectedTeacher = cboTeacher.SelectedItem as TeacherInfo;
            var selectedSubject = cboSubject.SelectedItem as SubjectStatistics;
            if (selectedTeacher == null || selectedSubject == null)
            {
                MessageBox.Show("Không đọc được lựa chọn. Vui lòng thử lại.");
                return;
            }

            int teacherId = selectedTeacher.Id;
            int subjectId = selectedSubject.SubjectId;
            modify.AssignSubjectToTeacher(teacherId, subjectId, headId);
            LoadGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCombos();
            LoadGrid();
        }
    }
}
