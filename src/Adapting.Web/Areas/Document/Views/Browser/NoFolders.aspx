
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.BrowserViewModel>" %>

<asp:Content ID="ContentViewConfiguration" ContentPlaceHolderID="MainContent" runat="server">

    <%= Html.ActionLink(Html.Resource("Core, AddEntity", Html.Resource("Document, Folder")), "New", "Folders")%><br />
       
</asp:Content>