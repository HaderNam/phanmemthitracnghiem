using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using TeacherModel = WindowsFormsApp_Login.Teacher.Model.Teacher;

namespace WindowsFormsApp_Login.Teacher.Controller
{
    class TeacherModify
    {
        public TeacherModify()
        {
        }

        SqlCommand sqlCommand;
        SqlDataReader dataReader;

        public List<TeacherModel> Teachers(string query)
        {
            List<TeacherModel> teachers = new List<TeacherModel>();
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while (dataReader.Read())
                {
                    teachers.Add(new TeacherModel(
                        dataReader.GetInt32(0), // Id_Teacher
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
            return teachers;
        }

        public void Command(string query)
        {
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();
            }
        }

        // Lấy danh sách đề thi của giáo viên
        public List<ExamInfo> GetTeacherExams(int teacherId)
        {
            List<ExamInfo> exams = new List<ExamInfo>();
            string query = $@"
                SELECT 
                    e.Id_Exam,
                    e.Name_Exam,
                    ISNULL(e.Exam_number, 0) as Exam_number,
                    e.Time,
                    e.number_Question,
                    e.status,
                    e.created_date,
                    s.nameExam as subject_name,
                    COUNT(h.Id) as total_attempts,
                    CAST(ISNULL(AVG(CAST(h.Total_Point AS FLOAT)), 0) AS FLOAT) as average_score
                FROM list_exam e
                LEFT JOIN list_subject s ON e.id_subject = s.id
                LEFT JOIN History_Test h ON e.Id_Exam = h.Id_Exam
                WHERE e.Teacher_id = {teacherId}
                GROUP BY e.Id_Exam, e.Name_Exam, e.Exam_number, e.Time, e.number_Question, e.status, e.created_date, s.nameExam
                ORDER BY e.created_date DESC";

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while (dataReader.Read())
                {
                    exams.Add(new ExamInfo
                    {
                        Id = dataReader.GetInt32(0),
                        NameExam = dataReader.GetString(1),
                        ExamNumber = dataReader.GetInt32(2),
                        Time = dataReader.GetInt32(3),
                        NumberQuestion = dataReader.GetInt32(4),
                        Status = dataReader.GetString(5),
                        CreatedDate = dataReader.GetDateTime(6),
                        SubjectName = dataReader.GetString(7),
                        TotalAttempts = Convert.ToInt32(dataReader[8]),
                        AverageScore = Convert.ToDouble(dataReader[9])
                    });
                }
                sqlConnection.Close();
            }
            return exams;
        }

        // Thống kê số lượng sinh viên thi
        public ExamStatistics GetExamStatistics(int examId)
        {
            ExamStatistics stats = new ExamStatistics();
            string query = $@"
                SELECT 
                    COUNT(*) as total_attempts,
                    CAST(ISNULL(AVG(CAST(Total_Point AS FLOAT)), 0) AS FLOAT) as average_score,
                    CAST(ISNULL(MAX(CAST(Total_Point AS FLOAT)), 0) AS FLOAT) as highest_score,
                    CAST(ISNULL(MIN(CAST(Total_Point AS FLOAT)), 0) AS FLOAT) as lowest_score
                FROM History_Test 
                WHERE Id_Exam = {examId}";

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                if (dataReader.Read())
                {
                    stats.TotalAttempts = Convert.ToInt32(dataReader[0]);
                    stats.AverageScore = Convert.ToDouble(dataReader[1]);
                    stats.HighestScore = Convert.ToDouble(dataReader[2]);
                    stats.LowestScore = Convert.ToDouble(dataReader[3]);
                }
                sqlConnection.Close();
            }
            return stats;
        }

        // Tạo đề thi mới
        public int CreateExam(string nameExam, int time, int numberQuestion, int teacherId, int subjectId)
        {
            string query = $@"
                DECLARE @nextNumber INT = (
                    SELECT ISNULL(MAX(Exam_number), 0) + 1
                    FROM list_exam 
                    WHERE id_subject = {subjectId}
                );
                INSERT INTO list_exam (Name_Exam, Exam_number, Time, number_Question, teacher_id, id_subject, status, created_date)
                VALUES ('{nameExam}', @nextNumber, {time}, {numberQuestion}, {teacherId}, {subjectId}, 'Pending', GETDATE());
                SELECT SCOPE_IDENTITY();";

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                int examId = Convert.ToInt32(sqlCommand.ExecuteScalar());
                sqlConnection.Close();
                return examId;
            }
        }

        // Tạo đề thi bản nháp (Draft) - kiểm tra quyền trước
        public int CreateExamDraft(string nameExam, int time, int numberQuestion, int teacherId, int subjectId)
        {
            // Kiểm tra quyền tạo đề thi cho môn học này
            if (!CheckTeacherSubjectPermission(teacherId, subjectId))
            {
                throw new UnauthorizedAccessException("Bạn không có quyền tạo đề thi cho môn học này!");
            }

            string query = $@"
                DECLARE @nextNumber INT = (
                    SELECT ISNULL(MAX(Exam_number), 0) + 1
                    FROM list_exam 
                    WHERE id_subject = {subjectId}
                );
                INSERT INTO list_exam (Name_Exam, Exam_number, Time, number_Question, teacher_id, id_subject, status, created_date)
                VALUES ('{nameExam}', @nextNumber, {time}, {numberQuestion}, {teacherId}, {subjectId}, 'Draft', GETDATE());
                SELECT SCOPE_IDENTITY();";

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                int examId = Convert.ToInt32(sqlCommand.ExecuteScalar());
                sqlConnection.Close();
                return examId;
            }
        }

        // Kiểm tra quyền tạo đề thi cho môn học
        public bool CheckTeacherSubjectPermission(int teacherId, int subjectId)
        {
            string query = $"EXEC sp_CheckTeacherSubjectPermission {teacherId}, {subjectId}";
            
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                int hasPermission = Convert.ToInt32(sqlCommand.ExecuteScalar());
                sqlConnection.Close();
                return hasPermission > 0;
            }
        }

        // Lấy danh sách môn học được phân công cho giáo viên
        public List<SubjectInfo> GetTeacherSubjects(int teacherId)
        {
            List<SubjectInfo> subjects = new List<SubjectInfo>();
            string query = $"EXEC sp_GetTeacherSubjects {teacherId}";

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while (dataReader.Read())
                {
                    subjects.Add(new SubjectInfo
                    {
                        Id = dataReader.GetInt32(0),
                        Name = dataReader.GetString(1),
                        Department = dataReader.GetString(2),
                        AssignedDate = dataReader.GetDateTime(3),
                        Notes = dataReader.IsDBNull(4) ? "" : dataReader.GetString(4)
                    });
                }
                sqlConnection.Close();
            }
            return subjects;
        }

        // Thêm câu hỏi vào đề thi
        public void AddQuestion(int examId, string question, string answerA, string answerB, string answerC, string answerD, int correctAnswer)
        {
            string query = $@"
                INSERT INTO Question (Id_Exam, question, AnswerA, AnswerB, AnswerC, AnswerD, Correct_Answer, Status)
                VALUES ({examId}, '{question}', '{answerA}', '{answerB}', '{answerC}', '{answerD}', {correctAnswer}, 0)";

            Command(query);
        }

        // Cập nhật câu hỏi
        public void UpdateQuestion(int questionId, string question, string answerA, string answerB, string answerC, string answerD, int correctAnswer)
        {
            string query = $@"
                UPDATE Question 
                SET question = '{question}', 
                    AnswerA = '{answerA}', 
                    AnswerB = '{answerB}', 
                    AnswerC = '{answerC}', 
                    AnswerD = '{answerD}', 
                    Correct_Answer = {correctAnswer}
                WHERE id_question = {questionId}";

            Command(query);
        }

        // Xóa câu hỏi
        public void DeleteQuestion(int questionId)
        {
            string query = $"DELETE FROM Question WHERE id_question = {questionId}";
            Command(query);
        }

        // Xóa đề thi và toàn bộ câu hỏi liên quan
        public void DeleteExamCascade(int examId)
        {
            string query = $@"
                DELETE FROM Question WHERE Id_Exam = {examId};
                DELETE FROM list_exam WHERE Id_Exam = {examId};";
            Command(query);
        }

        // Lấy danh sách câu hỏi của đề thi
        public List<QuestionInfo> GetExamQuestions(int examId)
        {
            List<QuestionInfo> questions = new List<QuestionInfo>();
            string query = $@"
                SELECT id_question, question, AnswerA, AnswerB, AnswerC, AnswerD, Correct_Answer, Status
                FROM Question 
                WHERE Id_Exam = {examId}
                ORDER BY id_question";

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while (dataReader.Read())
                {
                    questions.Add(new QuestionInfo
                    {
                        Id = dataReader.GetInt32(0),
                        Question = dataReader.GetString(1),
                        AnswerA = dataReader.GetString(2),
                        AnswerB = dataReader.GetString(3),
                        AnswerC = dataReader.GetString(4),
                        AnswerD = dataReader.GetString(5),
                        CorrectAnswer = dataReader.GetInt32(6),
                        Status = dataReader.GetInt32(7)
                    });
                }
                sqlConnection.Close();
            }
            return questions;
        }

        public void UpdateExamStatus(int examId, string status)
        {
            string query = $"UPDATE list_exam SET status = '{status}' WHERE Id_Exam = {examId}";
            Command(query);
        }

        public void UpdateExamFields(int examId, string nameExam, int time, int numberQuestion)
        {
            string query = $@"UPDATE list_exam 
                               SET Name_Exam = '{nameExam}',
                                   Time = {time},
                                   number_Question = {numberQuestion}
                               WHERE Id_Exam = {examId}";
            Command(query);
        }
    }

    public class ExamInfo
    {
        public int Id { get; set; }
        public string NameExam { get; set; }
        public int ExamNumber { get; set; }
        public int Time { get; set; }
        public int NumberQuestion { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string SubjectName { get; set; }
        public int TotalAttempts { get; set; }
        public double AverageScore { get; set; }
    }

    public class ExamStatistics
    {
        public int TotalAttempts { get; set; }
        public double AverageScore { get; set; }
        public double HighestScore { get; set; }
        public double LowestScore { get; set; }
    }

    public class QuestionInfo
    {
        public int Id { get; set; }
        public string Question { get; set; }
        public string AnswerA { get; set; }
        public string AnswerB { get; set; }
        public string AnswerC { get; set; }
        public string AnswerD { get; set; }
        public int CorrectAnswer { get; set; }
        public int Status { get; set; }
    }

    public class SubjectInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public DateTime AssignedDate { get; set; }
        public string Notes { get; set; }
    }
}
