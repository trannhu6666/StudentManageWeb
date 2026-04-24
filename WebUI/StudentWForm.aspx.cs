using BLL;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebUI
{
    public partial class StudentWForm : System.Web.UI.Page
    {
        private readonly StudentService _service = new StudentService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadData();
        }

        private void LoadData()
        {
            gvStudents.DataSource = _service.GetAllStudents();
            gvStudents.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Student s = new Student
            {
                StudentName = txtStudentName.Text,
                DateOfBirth = DateTime.Parse(txtDOB.Text),
                City = txtCity.Text,
                Age = byte.Parse(txtAge.Text),
                YearOfEnroll = int.Parse(txtYear.Text),
                Major = txtMajor.Text,
                GPA = double.Parse(txtGPA.Text)
            };

            _service.AddStudent(s);
            LoadData();
        }

        protected void btnGet_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtStudentID.Text);
            var s = _service.GetStudentById(id);

            if (s != null)
            {
                txtStudentName.Text = s.StudentName;
                txtDOB.Text = s.DateOfBirth.ToString("yyyy-MM-dd");
                txtCity.Text = s.City;
                txtAge.Text = s.Age.ToString();
                txtYear.Text = s.YearOfEnroll.ToString();
                txtMajor.Text = s.Major;
                txtGPA.Text = s.GPA.ToString();
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            Student s = new Student
            {
                StudentID = int.Parse(txtStudentID.Text),
                StudentName = txtStudentName.Text,
                DateOfBirth = DateTime.Parse(txtDOB.Text),
                City = txtCity.Text,
                Age = byte.Parse(txtAge.Text),
                YearOfEnroll = int.Parse(txtYear.Text),
                Major = txtMajor.Text,
                GPA = double.Parse(txtGPA.Text)
            };

            _service.UpdateStudent(s);
            LoadData();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtStudentID.Text);
            _service.DeleteStudent(id);
            LoadData();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("MainForm.aspx");
        }
    }
}