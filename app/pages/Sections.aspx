<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="Sections.aspx.cs" Inherits="Pages_Sections"  Title="Sections" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">Sections</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row" style="padding-top:8px">
    <div id="view3" data-controller="UserProfile" data-view="grid1" data-show-action-bar="false" data-show-action-buttons="none" data-show-description="false" data-show-view-selector="false" data-show-details-in-list-mode="false" data-show-page-size="false" data-show-quick-find="false" data-show-search-bar="false"></div>
  </div>
  <div data-flow="row">
    <div id="view1" data-controller="Sections" data-view="grid1" data-roles="Administration"></div>
    <div id="view2" data-controller="Sections" data-view="grid2" data-roles="Sections"></div>
  </div>
</asp:Content>