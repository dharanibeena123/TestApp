<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="InVoices.aspx.cs" Inherits="Pages_InVoices"  Title="InVoices" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">InVoices</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div class="DataViewHeader">Invoices</div>
    <div id="view1" data-controller="Invoices" data-view="Invoices" data-start-command-name="Edit"></div>
  </div>
</asp:Content>