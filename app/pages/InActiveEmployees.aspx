<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="InActiveEmployees.aspx.cs" Inherits="Pages_InActiveEmployees"  Title="InActiveEmployees" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">InActiveEmployees</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div class="DataViewHeader">In Active Employees</div>
    <div id="view1" data-controller="Users" data-view="NotActiveEmployee"></div>
    <div id="view2" data-controller="UserRoles" data-view="grid1" data-filter-source="view1" data-filter-fields="UserID" data-show-action-bar="false" data-show-action-buttons="none" data-show-description="false" data-show-view-selector="false" data-show-details-in-list-mode="false" data-show-page-size="false" data-show-quick-find="false" data-show-search-bar="false"></div>
  </div>
</asp:Content>