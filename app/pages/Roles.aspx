<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="Roles.aspx.cs" Inherits="Pages_Roles"  Title="Roles" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">Roles</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div id="view1" data-controller="Roles_Group" data-view="grid1"></div>
    <div id="view2" data-controller="Access_Menu" data-view="grid1" data-filter-source="view1" data-filter-fields="GroupID"></div>
  </div>
</asp:Content>