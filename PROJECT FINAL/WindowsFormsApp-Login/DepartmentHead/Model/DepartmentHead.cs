using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp_Login.DepartmentHead.Model
{
    public class DepartmentHead
    {
        private int id_Head;
        private string username;
        private string password;
        private string fullname;
        private string email;
        private string phone_number;
        private string department;
        private DateTime created_date;
        private int status;

        public DepartmentHead()
        {
        }

        public DepartmentHead(string username, string password, string fullname, string email, string phone_number, string department)
        {
            this.username = username;
            this.password = password;
            this.fullname = fullname;
            this.email = email;
            this.phone_number = phone_number;
            this.department = department;
        }

        public DepartmentHead(int id_Head, string username, string password, string fullname, string email, string phone_number, string department, DateTime created_date, int status)
        {
            this.id_Head = id_Head;
            this.username = username;
            this.password = password;
            this.fullname = fullname;
            this.email = email;
            this.phone_number = phone_number;
            this.department = department;
            this.created_date = created_date;
            this.status = status;
        }

        public int Id_Head { get => id_Head; set => id_Head = value; }
        public string Username { get => username; set => username = value; }
        public string Password { get => password; set => password = value; }
        public string Fullname { get => fullname; set => fullname = value; }
        public string Email { get => email; set => email = value; }
        public string Phone_number { get => phone_number; set => phone_number = value; }
        public string Department { get => department; set => department = value; }
        public DateTime Created_date { get => created_date; set => created_date = value; }
        public int Status { get => status; set => status = value; }
    }
}
