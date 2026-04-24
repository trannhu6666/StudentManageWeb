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
    public partial class InstructorWForm : System.Web.UI.Page
    {
        private readonly InstructorService _service = new InstructorService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadData();
        }

        private void LoadData()
        {
            gvInstructors.DataSource = _service.GetAllInstructors();
            gvInstructors.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Instructor ins = new Instructor
            {
                InstructorName = txtInstructorName.Text,
                DepartmentID = int.Parse(txtDepartmentID.Text)
            };

            _service.AddInstructor(ins);
            LoadData();
        }

        protected void btnGet_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtInstructorID.Text);
            var ins = _service.GetInstructorById(id);

            if (ins != null)
            {
                txtInstructorName.Text = ins.InstructorName;
                txtDepartmentID.Text = ins.DepartmentID.ToString();
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            Instructor ins = new Instructor
            {
                InstructorID = int.Parse(txtInstructorID.Text),
                InstructorName = txtInstructorName.Text,
                DepartmentID = int.Parse(txtDepartmentID.Text)
            };

            _service.UpdateInstructor(ins);
            LoadData();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtInstructorID.Text);
            _service.DeleteInstructor(id);
            LoadData();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("MainForm.aspx");
        }
    }
}