<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="ProjectManagement.aspx.cs" Inherits="Pages_ProjectManagement"  Title="ProjectManagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">ProjectManagement</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div class="DataViewHeader">Project Management</div>
    <div id="view1" data-controller="Project_Management" data-view="grid1" data-roles="Administration"></div>
    <div class="DataViewHeader">Project Management</div>
    <div id="view2" data-controller="ProjectView" data-view="grid1" data-roles="ProjectManagement"></div>
  </div>
</asp:Content>