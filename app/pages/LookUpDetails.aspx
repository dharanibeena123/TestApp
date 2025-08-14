<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="LookUpDetails.aspx.cs" Inherits="Pages_LookUpDetails"  Title="LookUpDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">LookUpDetails</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div class="DataViewHeader">Look Up Details</div>
    <div id="view1" data-controller="LookUpType" data-view="grid1"></div>
    <div id="view2" data-controller="LookUpValues" data-view="grid1" data-filter-source="view1" data-filter-fields="LookUpTypeId"></div>
  </div>
</asp:Content>