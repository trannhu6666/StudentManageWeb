using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebUI
{
    public partial class MainForm : System.Web.UI.Page
    {
        protected void btnStudent_Click(object sender, EventArgs e)
        {
            Response.Redirect("StudentWForm.aspx");
        }

        protected void btnDepartment_Click(object sender, EventArgs e)
        {
            Response.Redirect("DepartmentWForm.aspx");
        }
        protected void btnInstructor_Click(object sender, EventArgs e)
        {
            Response.Redirect("InstructorWForm.aspx");
        }

        protected void btnCourse_Click(object sender, EventArgs e)
        {
            Response.Redirect("CourseWForm.aspx");
        }

    }
}