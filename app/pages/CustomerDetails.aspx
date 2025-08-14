<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="CustomerDetails.aspx.cs" Inherits="Pages_CustomerDetails"  Title="CustomerDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">CustomerDetails</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div class="DataViewHeader">Customer Details</div>
    <div id="view1" data-controller="CustomerDetails" data-view="grid1"></div>
  </div>
</asp:Content>