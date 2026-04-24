<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentWForm.aspx.cs" Inherits="WebUI.StudentWForm" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Student Management</title>
</head>
<body>
<form id="form1" runat="server">
<div>

<h2>Student Management</h2>

ID:
<asp:TextBox ID="txtStudentID" runat="server"></asp:TextBox><br /><br />

Name:
<asp:TextBox ID="txtStudentName" runat="server"></asp:TextBox><br /><br />

Date Of Birth:
<asp:TextBox ID="txtDOB" runat="server" TextMode="Date"></asp:TextBox><br /><br />

City:
<asp:TextBox ID="txtCity" runat="server"></asp:TextBox><br /><br />

Age:
<asp:TextBox ID="txtAge" runat="server"></asp:TextBox><br /><br />

Year Of Enroll:
<asp:TextBox ID="txtYear" runat="server"></asp:TextBox><br /><br />

Major:
<asp:TextBox ID="txtMajor" runat="server"></asp:TextBox><br /><br />

GPA:
<asp:TextBox ID="txtGPA" runat="server"></asp:TextBox><br /><br />

<asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click" /><br /><br />
<asp:Button ID="btnGet" runat="server" Text="Get" OnClick="btnGet_Click" /><br /><br />
<asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" /><br /><br />
<asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" /><br /><br />

<asp:GridView ID="gvStudents" runat="server" AutoGenerateColumns="true" Width="1319px"></asp:GridView>

<br />
<asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />

</div>
    <div style="text-align:center; margin-top:20px;">
    Developed by T.T.N.N</div>
</form>
</body>
</html>