<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage" %>

<form action="" method="post">
    <%=Html.Resource("Core, User") %>: <%= Html.TextBox("usernamec","") %>
    <%=Html.Resource("Core, Password")%>: <%= Html.TextBox("passwordc","") %>
    <%=Html.SubmitButton("submit", "Entrar")%>
</form>
