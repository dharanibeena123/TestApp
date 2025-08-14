<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="EmployeeSpecific.aspx.cs" Inherits="Pages_EmployeeSpecific"  Title="EmployeeSpecific" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">EmployeeSpecific</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div class="DataViewHeader">Employee Specific</div>
    <div id="view1" data-controller="EmployeeSpecific" data-view="EmployeeView" data-start-command-name="Edit"></div>
  </div>
</asp:Content>