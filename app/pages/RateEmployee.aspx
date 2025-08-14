<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="RateEmployee.aspx.cs" Inherits="Pages_RateEmployee"  Title="RateEmployee" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">RateEmployee</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div class="DataViewHeader">Rate Employee</div>
    <div id="view2" data-controller="EmployeeRating" data-view="grid1" data-roles="Administration"></div>
  </div>
</asp:Content>