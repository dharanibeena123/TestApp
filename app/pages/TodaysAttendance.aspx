<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="TodaysAttendance.aspx.cs" Inherits="Pages_TodaysAttendance"  Title="TodaysAttendance" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">TodaysAttendance</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div data-activator="Tab|WFH">
      <div id="view1" data-controller="Work_Status" data-view="On_WFH" data-show-action-bar="false" data-show-description="false" data-show-view-selector="false" data-show-details-in-list-mode="false" data-show-page-size="false" data-show-quick-find="false" data-show-search-bar="false"></div>
    </div>
    <div data-activator="Tab|Leave">
      <div id="view2" data-controller="Work_Status" data-view="On_Leave"></div>
    </div>
    <div data-activator="Tab|Office">
      <div id="view3" data-controller="Work_Status" data-view="In_Office"></div>
    </div>
  </div>
</asp:Content>