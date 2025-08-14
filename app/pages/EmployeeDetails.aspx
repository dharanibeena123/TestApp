<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="EmployeeDetails.aspx.cs" Inherits="Pages_EmployeeDetails"  Title="Employee Details" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">Employee Details</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div id="view1" data-controller="Users" data-view="ActiveEmployees"></div>
    <div id="view2" data-controller="UserRoles" data-view="grid1" data-filter-source="view1" data-filter-fields="UserID"></div>
  </div>
</asp:Content>