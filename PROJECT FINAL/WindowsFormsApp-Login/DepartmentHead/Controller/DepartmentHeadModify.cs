using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using DepartmentHeadModel = WindowsFormsApp_Login.DepartmentHead.Model.DepartmentHead;
using Microsoft.Extensions.Logging;

namespace WindowsFormsApp_Login.DepartmentHead.Controller
{
    class DepartmentHeadModify
    {
        public DepartmentHeadModify()
        {
        }

        SqlCommand sqlCommand;
        SqlDataReader dataReader;

        public List<DepartmentHeadModel> DepartmentHeads(string query)
        {
            List<DepartmentHeadModel> heads = new List<DepartmentHeadModel>();
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while (dataReader.Read())
                {
                    heads.Add(new DepartmentHeadModel(
                        dataReader.GetInt32(0), // Id_Head
                        dataReader.GetString(1), // username
                        dataReader.GetString(2), // password
                        dataReader.GetString(3), // fullname
                        dataReader.GetString(4), // email
                        dataReader.GetString(5), // phone_number
                        dataReader.GetString(6), // department
                        dataReader.GetDateTime(7), // created_date
                        dataReader.GetInt32(8) // status
                    ));
                }
                sqlConnection.Close();
            }
            return heads;
        }

        public void Command(string query)
        {
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                try
                {
                    sqlConnection.Open();
                    sqlCommand = new SqlCommand(query, sqlConnection);
                    sqlCommand.ExecuteNonQuery();
                }
                catch(Exception e)
                {
                    Console.WriteLine(e.Message);
                    throw;
                }
                
                sqlConnection.Close();
            }
        }

        // Lấy khoa của trưởng bộ môn
        public string GetHeadDepartment(int headId)
        {
            string department = null;
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                string query = $"SELECT department FROM Department_Heads WHERE Id_Head = {headId}";
                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        department = Convert.ToString(result);
                    }
                }
                sqlConnection.Close();
            }
            return department;
        }

        // Lấy danh sách đề thi chờ duyệt
        public List<PendingExamInfo> GetPendingExams(string department = null)
        {
            List<PendingExamInfo> exams = new List<PendingExamInfo>();
            string whereClause = department != null ? $"AND t.department = '{department}'" : "";
            
            string query = $@"
                SELECT 
                    e.Id_Exam,
                    e.Name_Exam,
                    e.Time,
                    e.number_Question,
                    e.created_date,
                    t.fullname as teacher_name,
                    t.department,
                    s.nameExam as subject_name,
                    COUNT(q.id_question) as question_count
                FROM list_exam e
                LEFT JOIN Teachers t ON e.teacher_id = t.Id_Teacher
                LEFT JOIN list_subject s ON e.id_subject = s.id
                LEFT JOIN Question q ON e.Id_Exam = q.Id_Exam
                WHERE e.status = 'Pending' {whereClause}
                GROUP BY e.Id_Exam, e.Name_Exam, e.Time, e.number_Question, e.created_date, t.fullname, t.department, s.nameExam
                ORDER BY e.created_date DESC";

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while (dataReader.Read())
                {
                    exams.Add(new PendingExamInfo
                    {
                        Id = dataReader.GetInt32(0),
                        NameExam = dataReader.GetString(1),
                        Time = dataReader.GetInt32(2),
                        NumberQuestion = dataReader.GetInt32(3),
                        CreatedDate = dataReader.GetDateTime(4),
                        TeacherName = dataReader.GetString(5),
                        Department = dataReader.GetString(6),
                        SubjectName = dataReader.GetString(7),
                        QuestionCount = dataReader.GetInt32(8)
                    });
                }
                sqlConnection.Close();
            }
            return exams;
        }

        // Duyệt đề thi
        public void ApproveExam(int examId, int headId, string status, string comments = null)
        {
            string query = $@"
                EXEC sp_ApproveExam {examId}, {headId}, '{status}', '{comments}'";
            Command(query);
        }

        // Lấy thống kê theo môn học
        public List<SubjectStatistics> GetSubjectStatistics(string department = null)
        {
            List<SubjectStatistics> stats = new List<SubjectStatistics>();
            string whereClause = department != null ? $"WHERE s.department LIKE N'%{department}%'" : "";
            
            string query = $@"
                SELECT 
                    s.id as subject_id,
                    s.nameExam as subject_name,
                    s.department,
                    COUNT(e.Id_Exam) as total_exams,
                    ISNULL(AVG(stats.average_score), 0) as avg_score_all_exams,
                    COUNT(DISTINCT e.teacher_id) as total_teachers
                FROM list_subject s
                LEFT JOIN list_exam e ON s.id = e.id_subject
                LEFT JOIN vw_Exam_Statistics stats ON e.Id_Exam = stats.exam_id
                {whereClause}
                GROUP BY s.id, s.nameExam, s.department
                ORDER BY s.nameExam";

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while (dataReader.Read())
                {
                    stats.Add(new SubjectStatistics
                    {
                        SubjectId = dataReader.GetInt32(0),
                        SubjectName = dataReader.GetString(1),
                        Department = dataReader.GetString(2),
                        TotalExams = dataReader.GetInt32(3),
                        AverageScore = dataReader.IsDBNull(4) ? 0: dataReader.GetDouble(4),
                        TotalTeachers = dataReader.GetInt32(5)
                    });
                }
                sqlConnection.Close();
            }
            return stats;
        }

        // Lấy tất cả môn học (không phụ thuộc cột department)
        public List<SubjectStatistics> GetSubjects()
        {
            List<SubjectStatistics> subjects = new List<SubjectStatistics>();
            string query = @"SELECT id, nameExam FROM list_subject ORDER BY nameExam";

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while (dataReader.Read())
                {
                    subjects.Add(new SubjectStatistics
                    {
                        SubjectId = dataReader.GetInt32(0),
                        SubjectName = dataReader.GetString(1),
                        Department = null,
                        TotalExams = 0,
                        AverageScore = 0,
                        TotalTeachers = 0
                    });
                }
                sqlConnection.Close();
            }
            return subjects;
        }

        // Lấy danh sách giáo viên trong khoa
        public List<TeacherInfo> GetTeachersInDepartment(string department)
        {
            List<TeacherInfo> teachers = new List<TeacherInfo>();
            string query = $@"
                SELECT 
                    t.Id_Teacher,
                    t.fullname,
                    t.email,
                    t.phone_number,
                    COUNT(e.Id_Exam) as total_exams,
                    COUNT(CASE WHEN e.status = 'Approved' THEN 1 END) as approved_exams
                FROM Teachers t
                LEFT JOIN list_exam e ON t.Id_Teacher = e.teacher_id
                WHERE t.department like N'%{department}%' AND t.status = 1
                GROUP BY t.Id_Teacher, t.fullname, t.email, t.phone_number
                ORDER BY t.fullname";

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while (dataReader.Read())
                {
                    teachers.Add(new TeacherInfo
                    {
                        Id = dataReader.GetInt32(0),
                        Fullname = dataReader.GetString(1),
                        Email = dataReader.GetString(2),
                        PhoneNumber = dataReader.GetString(3),
                        TotalExams = dataReader.GetInt32(4),
                        ApprovedExams = dataReader.GetInt32(5)
                    });
                }
                sqlConnection.Close();
            }
            return teachers;
        }

        // Phân công môn học cho giáo viên (sử dụng bảng Teacher_Subjects mới)
        public void AssignSubjectToTeacher(int teacherId, int subjectId, int headId, string notes = null)
        {
            string query = $@"
                EXEC sp_AssignSubjectToTeacher {teacherId}, {subjectId}, {headId}, '{notes ?? ""}'";
            Command(query);
        }

        // Hủy phân công môn học
        public void RemoveSubjectAssignment(int teacherId, int subjectId)
        {
            string query = $@"
                EXEC sp_RemoveSubjectFromTeacher {teacherId}, {subjectId}";
            Command(query);
        }

        // Lấy danh sách phân công môn học (sử dụng bảng Teacher_Subjects mới)
        public List<SubjectAssignment> GetSubjectAssignments(string department = null)
        {
            List<SubjectAssignment> assignments = new List<SubjectAssignment>();
            string whereClause = department != null ? $"AND t.department LIKE N'%{department}%'" : "";
            
            string query = $@"
                SELECT 
                    ts.Id,
                    t.fullname as teacher_name,
                    s.nameExam as subject_name,
                    h.fullname as assigned_by_name,
                    ts.assigned_date,
                    ts.status,
                    ts.notes
                FROM Teacher_Subjects ts
                LEFT JOIN Teachers t ON ts.teacher_id = t.Id_Teacher
                LEFT JOIN list_subject s ON ts.subject_id = s.id
                LEFT JOIN Department_Heads h ON ts.assigned_by = h.Id_Head
                WHERE ts.status = 1 {whereClause}
                ORDER BY ts.assigned_date DESC";

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while (dataReader.Read())
                {
                    assignments.Add(new SubjectAssignment
                    {
                        Id = dataReader.GetInt32(0),
                        TeacherName = dataReader.GetString(1),
                        SubjectName = dataReader.GetString(2),
                        AssignedByName = dataReader.GetString(3),
                        AssignedDate = dataReader.GetDateTime(4),
                        Status = dataReader.GetInt32(5),
                        Notes = dataReader.IsDBNull(6) ? "" : dataReader.GetString(6)
                    });
                }
                sqlConnection.Close();
            }
            return assignments;
        }

        // Lấy thống kê điểm trung bình theo đề thi của một môn
        public List<ExamStatistics> GetExamStatisticsBySubject(int subjectId)
        {
            List<ExamStatistics> exams = new List<ExamStatistics>();
            string query = $@"
                SELECT 
                    e.Id_Exam,
                    e.Name_Exam,
                    ISNULL(AVG(es.average_score), 0) AS avg_score
                FROM list_exam e
                LEFT JOIN vw_Exam_Statistics es ON e.Id_Exam = es.exam_id
                WHERE e.id_subject = {subjectId}
                GROUP BY e.Id_Exam, e.Name_Exam
                ORDER BY e.Name_Exam";

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while (dataReader.Read())
                {
                    exams.Add(new ExamStatistics
                    {
                        ExamId = dataReader.GetInt32(0),
                        ExamName = dataReader.GetString(1),
                        AverageScore = (double)Convert.ToDecimal(dataReader[2])
                    });
                }
                sqlConnection.Close();
            }
            return exams;
        }
    }

    public class PendingExamInfo
    {
        public int Id { get; set; }
        public string NameExam { get; set; }
        public int Time { get; set; }
        public int NumberQuestion { get; set; }
        public DateTime CreatedDate { get; set; }
        public string TeacherName { get; set; }
        public string Department { get; set; }
        public string SubjectName { get; set; }
        public int QuestionCount { get; set; }
    }

    public class SubjectStatistics
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string Department { get; set; }
        public int TotalExams { get; set; }
        public double AverageScore { get; set; }
        public int TotalTeachers { get; set; }
    }

    public class TeacherInfo
    {
        public int Id { get; set; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int TotalExams { get; set; }
        public int ApprovedExams { get; set; }
    }

    public class SubjectAssignment
    {
        public int Id { get; set; }
        public string TeacherName { get; set; }
        public string SubjectName { get; set; }
        public string AssignedByName { get; set; }
        public DateTime AssignedDate { get; set; }
        public int Status { get; set; }
        public string Notes { get; set; }
    }

    public class ExamStatistics
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public double AverageScore { get; set; }
    }
}
