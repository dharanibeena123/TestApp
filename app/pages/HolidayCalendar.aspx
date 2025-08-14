<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="HolidayCalendar.aspx.cs" Inherits="Pages_HolidayCalendar"  Title="HolidayCalendar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">HolidayCalendar</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div class="DataViewHeader">Holiday Calendar</div>
    <div id="view1" data-controller="HOLIDAY_INFORMATION" data-view="grid1"></div>
  </div>
</asp:Content>