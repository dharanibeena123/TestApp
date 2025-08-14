<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="ProjectManagementPage.aspx.cs" Inherits="Pages_ProjectManagementPage"  Title="Project Management Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">Project Management Page</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div id="view1" data-controller="Assign_Employees"></div>
  </div>
  <div data-flow="row" style="padding-top:8px">
    <div id="view2" data-controller="Task_Creation"></div>
  </div>
</asp:Content>