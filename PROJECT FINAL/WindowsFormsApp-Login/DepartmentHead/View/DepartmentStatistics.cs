using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp_Login.DepartmentHead.View
{
    public partial class DepartmentStatistics : UserControl
    {
        private int headId;
        private Controller.DepartmentHeadModify headModify;

        public DepartmentStatistics(int headId)
        {
            InitializeComponent();
            this.headId = headId;
            this.headModify = new Controller.DepartmentHeadModify();
        }

        private void DepartmentStatistics_Load(object sender, EventArgs e)
        {
            LoadSubjectStatistics();
            LoadSubjectsToFilter();
        }

        private void LoadSubjectStatistics()
        {
            string department = headModify.GetHeadDepartment(headId);
            var stats = headModify.GetSubjectStatistics(department);
            dgvSubjects.DataSource = stats.Select(s => new
            {
                MaMon = s.SubjectId,
                MonHoc = s.SubjectName,
                Khoa = s.Department,
                SoDeThi = s.TotalExams,
                DiemTrungBinhTatCaDe = Math.Round(s.AverageScore, 2),
                SoGiaoVien = s.TotalTeachers
            }).ToList();
        }

        private void LoadSubjectsToFilter()
        {
            var subjects = headModify.GetSubjects();
            cboSubject.DisplayMember = "SubjectName";
            cboSubject.ValueMember = "SubjectId";
            cboSubject.DataSource = subjects;
            if (subjects.Count > 0)
            {
                cboSubject.SelectedIndex = 0;
            }
        }

        private void cboSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSubject.SelectedValue == null) return;
            int subjectId;
            if (!int.TryParse(cboSubject.SelectedValue.ToString(), out subjectId)) return;
            var exams = headModify.GetExamStatisticsBySubject(subjectId);
            dgvExams.DataSource = exams.Select(ex => new
            {
                MaDe = ex.ExamId,
                TenDe = ex.ExamName,
                DiemTrungBinh = Math.Round(ex.AverageScore, 2)
            }).ToList();
        }

        private void btnExportSubjects_Click(object sender, EventArgs e)
        {
            ExportGridToCsv(dgvSubjects, "ThongKeMonHoc.csv");
        }

        private void btnExportExams_Click(object sender, EventArgs e)
        {
            string suffix = string.Empty;
            if (cboSubject.SelectedItem != null)
            {
                var nameProp = cboSubject.GetItemText(cboSubject.SelectedItem);
                if (!string.IsNullOrWhiteSpace(nameProp))
                {
                    suffix = "_" + SanitizeFileName(nameProp);
                }
            }
            ExportGridToCsv(dgvExams, $"ThongKeDeThi{suffix}.csv");
        }

        private void ExportGridToCsv(DataGridView grid, string suggestedFileName)
        {
            if (grid.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.FileName = suggestedFileName;
                if (sfd.ShowDialog() != DialogResult.OK) return;

                var lines = new List<string>();

                // Header
                var headers = new List<string>();
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (col.Visible)
                    {
                        headers.Add(EscapeCsv(col.HeaderText));
                    }
                }
                lines.Add(string.Join(",", headers));

                // Rows
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow) continue;
                    var cells = new List<string>();
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (!cell.OwningColumn.Visible) continue;
                        var value = cell.Value != null ? cell.Value.ToString() : string.Empty;
                        cells.Add(EscapeCsv(value));
                    }
                    lines.Add(string.Join(",", cells));
                }

                System.IO.File.WriteAllLines(sfd.FileName, lines, Encoding.UTF8);
                MessageBox.Show("Xuất file CSV thành công. Bạn có thể mở bằng Excel.");
            }
        }

        private string EscapeCsv(string input)
        {
            if (input == null) return string.Empty;
            bool mustQuote = input.Contains(",") || input.Contains("\"") || input.Contains("\n") || input.Contains("\r");
            string output = input.Replace("\"", "\"\"");
            return mustQuote ? "\"" + output + "\"" : output;
        }

        private string SanitizeFileName(string name)
        {
            var invalid = System.IO.Path.GetInvalidFileNameChars();
            var builder = new StringBuilder();
            foreach (var ch in name)
            {
                builder.Append(invalid.Contains(ch) ? '_' : ch);
            }
            return builder.ToString();
        }
    }
}
