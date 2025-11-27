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
    public partial class ApproveExams : UserControl
    {
        private int headId;
        private DepartmentHeadModify modify = new DepartmentHeadModify();

        public ApproveExams(int headId)
        {
            InitializeComponent();
            this.headId = headId;
            LoadPending();
        }

        private void LoadPending()
        {
            var data = modify.GetPendingExams();
            dgvPending.DataSource = data;
        }

        private int? GetSelectedExamId()
        {
            if (dgvPending.CurrentRow == null) return null;
            var row = dgvPending.CurrentRow.DataBoundItem as PendingExamInfo;
            return row != null ? (int?)row.Id : null;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPending();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            var examId = GetSelectedExamId();
            if (examId == null)
            {
                MessageBox.Show("Vui lòng chọn một đề để duyệt.");
                return;
            }
            modify.ApproveExam(examId.Value, headId, "Approved", null);
            LoadPending();
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            var examId = GetSelectedExamId();
            if (examId == null)
            {
                MessageBox.Show("Vui lòng chọn một đề để từ chối.");
                return;
            }
            modify.ApproveExam(examId.Value, headId, "Rejected", null);
            LoadPending();
        }
    }
}
