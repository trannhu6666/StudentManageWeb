<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CourseWForm.aspx.cs" Inherits="WebUI.CourseWForm" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Course Management</title>
</head>
<body>
<form id="form1" runat="server">
<div>

<h2>Course Management</h2>

ID:
<asp:TextBox ID="txtCourseID" runat="server"></asp:TextBox><br /><br />

Name:
<asp:TextBox ID="txtCourseName" runat="server"></asp:TextBox><br /><br />

Credits:
<asp:TextBox ID="txtCredits" runat="server"></asp:TextBox><br /><br />

Department ID:
<asp:TextBox ID="txtDepartmentID" runat="server"></asp:TextBox><br /><br />

Instructor ID:
<asp:TextBox ID="txtInstructorID" runat="server"></asp:TextBox><br /><br />

<asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click" /><br /><br />
<asp:Button ID="btnGet" runat="server" Text="Get" OnClick="btnGet_Click" /><br /><br />
<asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" /><br /><br />
<asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" /><br />
    <asp:GridView ID="gvCourses" runat="server">
    </asp:GridView>
    <br />

<br />
<asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />

</div>
</form>
</body>
</html>