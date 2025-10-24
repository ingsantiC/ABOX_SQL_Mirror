<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Web.Models.BaseViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <p>Los índices se han reconstruido:</p>
    <ul>
    <% foreach(var result in ViewData["result"] as IDictionary<Type, int>) { %>
        <li><%= result.Key.Name %> - <%= result.Value %></li>
    <% } %>
    </ul>
    <br />
    <p>Tiempo total: <%= ViewData["totalTime"] %> seg.</p>
</asp:Content>
