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
    public partial class SubjectAssignment : Form
    {
        private int headId;
        private DepartmentHeadModify headModify;
        private string department;

        public SubjectAssignment(int headId)
        {
            InitializeComponent();
            this.headId = headId;
            this.headModify = new DepartmentHeadModify();
            this.department = headModify.GetHeadDepartment(headId);
            LoadData();
        }

        private void LoadData()
        {
            LoadTeachers();
            LoadSubjects();
            LoadAssignments();
        }

        private void LoadTeachers()
        {
            var teachers = headModify.GetTeachersInDepartment(department);
            cmbTeacher.Items.Clear();
            
            foreach (var teacher in teachers)
            {
                cmbTeacher.Items.Add(new { Id = teacher.Id, Name = teacher.Fullname });
            }
            
            cmbTeacher.DisplayMember = "Name";
            cmbTeacher.ValueMember = "Id";
        }

        private void LoadSubjects()
        {
            var subjects = headModify.GetSubjects();
            cmbSubject.Items.Clear();
            
            foreach (var subject in subjects)
            {
                cmbSubject.Items.Add(new { Id = subject.SubjectId, Name = subject.SubjectName });
            }
            
            cmbSubject.DisplayMember = "Name";
            cmbSubject.ValueMember = "Id";
        }

        private void LoadAssignments()
        {
            var assignments = headModify.GetSubjectAssignments(department);
            dgvAssignments.DataSource = assignments;
            
            if (dgvAssignments.Columns.Count > 0)
            {
                dgvAssignments.Columns[0].Visible = false; // Ẩn cột ID
                dgvAssignments.Columns[1].HeaderText = "Giáo viên";
                dgvAssignments.Columns[2].HeaderText = "Môn học";
                dgvAssignments.Columns[3].HeaderText = "Phân công bởi";
                dgvAssignments.Columns[4].HeaderText = "Ngày phân công";
                dgvAssignments.Columns[5].HeaderText = "Trạng thái";
                dgvAssignments.Columns[6].HeaderText = "Ghi chú";
            }
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (cmbTeacher.SelectedItem == null || cmbSubject.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn giáo viên và môn học!");
                return;
            }

            try
            {
                int teacherId = ((dynamic)cmbTeacher.SelectedItem).Id;
                int subjectId = ((dynamic)cmbSubject.SelectedItem).Id;
                string notes = txtNotes.Text;

                headModify.AssignSubjectToTeacher(teacherId, subjectId, headId, notes);
                
                MessageBox.Show("Phân công môn học thành công!");
                LoadAssignments();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi phân công: " + ex.Message);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvAssignments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phân công cần hủy!");
                return;
            }

            var result = MessageBox.Show("Bạn có chắc chắn muốn hủy phân công này?", 
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                try
                {
                    // Lấy thông tin từ dòng được chọn
                    string teacherName = dgvAssignments.SelectedRows[0].Cells[1].Value.ToString();
                    string subjectName = dgvAssignments.SelectedRows[0].Cells[2].Value.ToString();
                    
                    // Tìm teacherId và subjectId từ tên
                    int teacherId = GetTeacherIdByName(teacherName);
                    int subjectId = GetSubjectIdByName(subjectName);
                    
                    if (teacherId > 0 && subjectId > 0)
                    {
                        headModify.RemoveSubjectAssignment(teacherId, subjectId);
                        MessageBox.Show("Hủy phân công thành công!");
                        LoadAssignments();
                    }
                    else
                    {
                        MessageBox.Show("Không thể tìm thấy thông tin giáo viên hoặc môn học!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi hủy phân công: " + ex.Message);
                }
            }
        }

        private int GetTeacherIdByName(string teacherName)
        {
            var teachers = headModify.GetTeachersInDepartment(department);
            var teacher = teachers.FirstOrDefault(t => t.Fullname == teacherName);
            return teacher?.Id ?? 0;
        }

        private int GetSubjectIdByName(string subjectName)
        {
            var subjects = headModify.GetSubjects();
            var subject = subjects.FirstOrDefault(s => s.SubjectName == subjectName);
            return subject?.SubjectId ?? 0;
        }

        private void ClearForm()
        {
            cmbTeacher.SelectedIndex = -1;
            cmbSubject.SelectedIndex = -1;
            txtNotes.Text = "";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
