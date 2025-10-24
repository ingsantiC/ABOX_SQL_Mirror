<%@ Page Title="" Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Portal.MenuComponentViewModel>"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
   <ul>     
    <% if (Model.Item != null && Model.Item.RootEntry != null) { %>
        <%= Html.LeftMenu(Model.Item.RootEntry) %>
    <% } %>
   </ul>