<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="db.aspx.cs" Inherits="Pages_db"  Title="db" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">db</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div data-activator="SideBarTask|Sections Details">
      <div id="view1" data-controller="SectionDB" data-view="Sections"></div>
    </div>
  </div>
</asp:Content>