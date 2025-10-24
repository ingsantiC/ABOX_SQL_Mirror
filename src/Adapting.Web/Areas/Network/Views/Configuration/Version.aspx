<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.VersionViewModel>" %>

<asp:Content ID="ContentUserHead" ContentPlaceHolderID="Head" runat="server">
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Información del sistema:</h2>
    <table class="grid">
        <tr><th>Servidor:</th><td><%= Model.MachineName %></td></tr>
        <tr><th>Sistema:</th><td><%= Model.OSVersion %></td></tr>
        <tr><th>Procesadores:</th><td><%= Model.Processors %></td></tr>
        <tr><th>Versión .NET:</th><td><%= Model.NetVersion %></td></tr>
        <tr><th>Versión ASP.NET:</th><td><%= Model.NetVersion %></td></tr>
    </table>
    <h2>Información de la aplicación:</h2>
    <table class="grid">
        <thead><th>Módulo</th><th>Ensamblado</th><th>Versión</th></thead>
        <% foreach (var m in Model.Modules) { %>
        <tr><th><%= m.Key %></th><td><%= m.Value.GetName().Name %></td><td><%= m.Value.GetName().Version %></td></tr>
        <% } %>
    </table>
</asp:Content>