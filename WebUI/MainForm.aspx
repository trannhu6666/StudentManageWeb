<%@ Page Title="Student Page" Language="C#" AutoEventWireup="true" CodeBehind="MainForm.aspx.cs" Inherits="WebUI.MainForm" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Main Page</title>
</head>
<body>
<form id="form1" runat="server">
<div>

    <h2>School System</h2>

    <asp:Button ID="btnStudent"
        runat="server"
        Text="View Students"
        OnClick="btnStudent_Click" />
    <br /><br />

    <asp:Button ID="btnDepartment"
        runat="server"
        Text="View Departments"
        OnClick="btnDepartment_Click" />
    <br /><br />

    <asp:Button ID="btnInstructor"
    runat="server"
    Text="View Instuctors"
    OnClick="btnInstructor_Click" />
    <br /><br />

    <asp:Button ID="btnCourse"
    runat="server"
    Text="View Courses"
    OnClick="btnCourse_Click" />

</div>
    <hr />
<div style="text-align:center; margin-top:20px;">
    Developed by T.T.N.N</div>
</form>
</body>
</html>