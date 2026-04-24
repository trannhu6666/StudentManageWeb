<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InstructorWForm.aspx.cs" Inherits="WebUI.InstructorWForm" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Instructor List</title>
</head>
<body>
<form id="form1" runat="server">
<div>

    <h2>Instructor Management</h2>

ID:
<asp:TextBox ID="txtInstructorID" runat="server"></asp:TextBox><br /><br />

Name:
<asp:TextBox ID="txtInstructorName" runat="server"></asp:TextBox><br /><br />

Department ID:
<asp:TextBox ID="txtDepartmentID" runat="server"></asp:TextBox><br /><br />

<asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click" /><br /><br />
<asp:Button ID="btnGet" runat="server" Text="Get" OnClick="btnGet_Click" /><br /><br />
<asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" /><br /><br />
<asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" /><br /><br />

<asp:GridView ID="gvInstructors" runat="server" AutoGenerateColumns="true" Width="1312px"></asp:GridView>

<br />
<asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />

</div>
    <div style="text-align:center; margin-top:20px;">
    Developed by T.T.N.N</div>
</form>
</body>
</html>