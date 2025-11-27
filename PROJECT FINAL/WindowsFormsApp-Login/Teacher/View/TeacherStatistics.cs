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
    public partial class TeacherStatistics : UserControl
    {
        private int teacherId;
        private TeacherModify teacherModify = new TeacherModify();

        public TeacherStatistics(int teacherId)
        {
            InitializeComponent();
            this.teacherId = teacherId;
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                // Lấy danh sách thí sinh đã thi các đề của giáo viên
                string query = $@"
                    SELECT u.fullname, u.email, h.Id_Exam, e.Name_Exam, h.Total_Point, h.Date_Time
                    FROM History_Test h
                    INNER JOIN Users u ON h.Id_User = u.Id_User
                    INNER JOIN list_exam e ON h.Id_Exam = e.Id_Exam
                    WHERE e.Teacher_id = {teacherId}
                    ORDER BY h.Date_Time DESC";

                var table = new System.Data.DataTable();
                using (var conn = Connection.GetSqlConnection())
                {
                    conn.Open();
                    using (var cmd = new System.Data.SqlClient.SqlCommand(query, conn))
                    using (var adapter = new System.Data.SqlClient.SqlDataAdapter(cmd))
                    {
                        adapter.Fill(table);
                    }
                    conn.Close();
                }

                dgvStudents.DataSource = table;
                lblCount.Text = $"Tổng thí sinh: {table.Rows.Count}";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi tải thống kê: " + ex.Message);
            }
        }
    }
}
