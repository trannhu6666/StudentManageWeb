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
    public partial class CourseWForm : System.Web.UI.Page
    {
        private readonly CourseService _service = new CourseService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadData();
        }

        private void LoadData()
        {
            gvCourses.DataSource = _service.GetAllCourses();
            gvCourses.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Course c = new Course
            {
                CourseName = txtCourseName.Text,
                Credits = int.Parse(txtCredits.Text),
                DepartmentID = int.Parse(txtDepartmentID.Text),
                InstructorID = int.Parse(txtInstructorID.Text)
            };

            _service.AddCourse(c);
            LoadData();
        }

        protected void btnGet_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtCourseID.Text);
            var c = _service.GetCourseById(id);

            if (c != null)
            {
                txtCourseName.Text = c.CourseName;
                txtCredits.Text = c.Credits.ToString();
                txtDepartmentID.Text = c.DepartmentID.ToString();
                txtInstructorID.Text = c.InstructorID.ToString();
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            Course c = new Course
            {
                CourseID = int.Parse(txtCourseID.Text),
                CourseName = txtCourseName.Text,
                Credits = int.Parse(txtCredits.Text),
                DepartmentID = int.Parse(txtDepartmentID.Text),
                InstructorID = int.Parse(txtInstructorID.Text)
            };

            _service.UpdateCourse(c);
            LoadData();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtCourseID.Text);
            _service.DeleteCourse(id);
            LoadData();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("MainForm.aspx");
        }
    }
}