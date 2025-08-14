<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="GoalManagement.aspx.cs" Inherits="Pages_GoalManagement"  Title="GoalManagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">GoalManagement</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div class="DataViewHeader">Goal Management</div>
    <div id="view2" data-controller="Goal_ManagementAdmin" data-view="grid1" data-roles="Administration"></div>
  </div>
</asp:Content>