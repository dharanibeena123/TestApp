<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="EmployeeMaster.aspx.cs" Inherits="Pages_EmployeeMaster"  Title="Employee Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">Employee Master</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div id="view1" data-controller="Employee_Master" data-view="grid1"></div>
    <div id="view2" data-controller="UserRoles" data-view="grid1" data-filter-source="view1" data-filter-fields="EMPID"></div>
  </div>
</asp:Content>