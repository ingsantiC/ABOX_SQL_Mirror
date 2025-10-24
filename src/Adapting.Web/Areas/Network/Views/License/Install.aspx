<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage" %>
<%@ Import Namespace="Adapting.Network.Controllers" %>
<asp:Content ID="ContentViewSetup" ContentPlaceHolderID="MainContent" runat="server">        
    <ul>
        <li><%= Html.ActionLink<LicenseController>(x => x.Reload(), "Recargar aplicación con datos de ejemplo")%></li>
    </ul>
</asp:Content>

