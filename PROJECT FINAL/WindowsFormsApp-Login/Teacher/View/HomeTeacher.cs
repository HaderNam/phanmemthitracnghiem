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
using TeacherModel = WindowsFormsApp_Login.Teacher.Model.Teacher;
using WindowsFormsApp_Login;

namespace WindowsFormsApp_Login.Teacher.View
{
    public partial class HomeTeacher : Form
    {
        private int teacherId;
        private TeacherModify teacherModify;

        public HomeTeacher(int teacherId)
        {
            InitializeComponent();
            this.teacherId = teacherId;
            this.teacherModify = new TeacherModify();
            LoadTeacherInfo();
        }

        private void LoadTeacherInfo()
        {
            // Load thông tin giáo viên và hiển thị
            string query = $"SELECT * FROM Teachers WHERE Id_Teacher = {teacherId}";
            var teachers = teacherModify.Teachers(query);
            if (teachers.Count > 0)
            {
                var teacher = teachers[0];
                label9.Text = teacher.Fullname;
                label8.Text = teacher.Email;
            }
        }

        private void add_UC(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            panelContainer.Controls.Clear();
            panelContainer.Controls.Add(userControl);
            userControl.BringToFront();
        }

        private void btnCreateExam_Click(object sender, EventArgs e)
        {
            CreateExam createExam = new CreateExam(teacherId);
            add_UC(createExam);
        }

        private void btnManageExams_Click(object sender, EventArgs e)
        {
            ManageExams manageExams = new ManageExams(teacherId);
            add_UC(manageExams);
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            TeacherStatistics statistics = new TeacherStatistics(teacherId);
            add_UC(statistics);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.ShowDialog();
            this.Close();
        }
    }
}
