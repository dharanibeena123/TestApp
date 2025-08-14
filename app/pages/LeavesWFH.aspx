<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="LeavesWFH.aspx.cs" Inherits="Pages_LeavesWFH"  Title="LeavesWFH" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">LeavesWFH</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div data-activator="Tab|Leaves &amp; WFH">
      <div id="view1" data-controller="QTDashBoard" data-view="LeaveManagement" data-show-action-buttons="none"></div>
    </div>
  </div>
</asp:Content>