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
    public partial class DepartmentWForm : System.Web.UI.Page
    {
        private readonly DepartmentService _service = new DepartmentService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadData();
        }

        private void LoadData()
        {
            gvDepartments.DataSource = _service.GetAllDepartments();
            gvDepartments.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Department d = new Department
            {
                DepartmentName = txtDepartmentName.Text
            };

            _service.AddDepartment(d);
            LoadData();
        }

        protected void btnGet_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtDepartmentID.Text);
            var d = _service.GetDepartmentById(id);

            if (d != null)
                txtDepartmentName.Text = d.DepartmentName;
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            Department d = new Department
            {
                DepartmentID = int.Parse(txtDepartmentID.Text),
                DepartmentName = txtDepartmentName.Text
            };

            _service.UpdateDepartment(d);
            LoadData();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtDepartmentID.Text);
            _service.DeleteDepartment(id);
            LoadData();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("MainForm.aspx");
        }
    }
}