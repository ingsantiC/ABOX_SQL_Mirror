<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Web.Models.BaseViewModel>" %>

<asp:Content ID="ContentViewConfiguration" ContentPlaceHolderID="MainContent" runat="server">

    
    <%  string[] _urlData = Request.Path.ToString().Split('/');
    string view = _urlData[_urlData.Length-2];
    var _url = "#";
    if (view=="Edit"||view=="Show")
    {
        _urlData[_urlData.Length - 2] = "List";
        _url = string.Join("/",_urlData.Take(_urlData.Length - 1));
    }else if (view=="Explore")
    {
        _url = string.Join("/",_urlData.Take(_urlData.Length - 1));
    }       
    %>
    <script>if ('<%=_url%>' == '#') { $("#goList").hide()}</script>
    <a id="goList" href="<%=_url%>">Ir al listado actual</a><br />
    <%= Html.ActionLink("Ir a explorador", "Explore", "Browser", new { area = "Document"}, null) %><br />
    <%= Html.ActionLink(Html.Resource("Core, ChangeUser"), "Logout", "Login", new { area = "Network"}, null) %><br />
    <a href="javascript:history.go(-1)">Volver atrás</a>    
</asp:Content>
