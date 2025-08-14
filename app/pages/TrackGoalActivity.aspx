<%@ Page Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeFile="TrackGoalActivity.aspx.cs" Inherits="Pages_TrackGoalActivity"  Title="Track Goal Activity" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContentPlaceHolder" runat="Server">Track Goal Activity</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="PageContentPlaceHolder" runat="Server">
  <div data-flow="row">
    <div data-activator="Tab|Learning">
      <div id="view1" data-controller="Learning"></div>
    </div>
    <div data-activator="Tab|Day-To-Day Activity">
      <div id="view2" data-controller="Learning"></div>
    </div>
  </div>
</asp:Content>