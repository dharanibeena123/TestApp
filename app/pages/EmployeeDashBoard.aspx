<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="EmployeeDashBoard.aspx.cs" Inherits="Pages_EmployeeDashBoard"  Title="Employee Dash Board" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">Employee Dash Board</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div id="view1" data-controller="Assign_Employees"></div>
  </div>
</asp:Content>