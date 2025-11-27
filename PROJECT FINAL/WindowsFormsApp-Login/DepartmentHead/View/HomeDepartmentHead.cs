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
using DepartmentHeadModel = WindowsFormsApp_Login.DepartmentHead.Model.DepartmentHead;
using WindowsFormsApp_Login;

namespace WindowsFormsApp_Login.DepartmentHead.View
{
    public partial class HomeDepartmentHead : Form
    {
        private int headId;
        private DepartmentHeadModify headModify;

        public HomeDepartmentHead(int headId)
        {
            InitializeComponent();
            this.headId = headId;
            this.headModify = new DepartmentHeadModify();
            LoadHeadInfo();
        }

        private void LoadHeadInfo()
        {
            // Load thông tin trưởng khoa và hiển thị
            string query = $"SELECT * FROM Department_Heads WHERE Id_Head = {headId}";
            var heads = headModify.DepartmentHeads(query);
            if (heads.Count > 0)
            {
                var head = heads[0];
                label9.Text = head.Fullname;
                label8.Text = head.Email;
            }
        }

        private void add_UC(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            panelContainer.Controls.Clear();
            panelContainer.Controls.Add(userControl);
            userControl.BringToFront();
        }

        private void btnApproveExams_Click(object sender, EventArgs e)
        {
            ApproveExams approveExams = new ApproveExams(headId);
            add_UC(approveExams);
        }

        private void btnManageAssignments_Click(object sender, EventArgs e)
        {
            ManageAssignments manageAssignments = new ManageAssignments(headId);
            add_UC(manageAssignments);
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            DepartmentStatistics statistics = new DepartmentStatistics(headId);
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
