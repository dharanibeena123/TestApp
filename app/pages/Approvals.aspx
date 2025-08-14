<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="Approvals.aspx.cs" Inherits="Pages_Approvals"  Title="Approvals" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">Approvals</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div class="DataViewHeader">Approvals</div>
    <div id="view1" data-controller="GoalAssigneTo" data-view="grid1"></div>
  </div>
</asp:Content>