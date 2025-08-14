<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="HolidaysCalendar.aspx.cs" Inherits="Pages_HolidaysCalendar"  Title="Holidays Calendar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">Holidays Calendar</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div id="view1" data-controller="Holiday_Calendar"></div>
  </div>
</asp:Content>