<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Utils" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentTypeFormViewModel>" %>

<asp:Content ID="FolderLocationContent" ContentPlaceHolderID="LocationWrapper" runat="server">
     <% if (!Model.IsNew() && Model.Item.Parent != null)
        {%>
        <div id="Ubicacion">
            <label>
                Ubicación:</label>
            <%=Html.SmartBrowser("smartBrowser", Model.Item.Parent, false)%>
        </div>
    <%}%>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <script type="text/javascript" language="javascript">
         controller = "Document/DocumentTypes";         
    </script>

    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),                    
                    Url.Content("~/Content/Javascript/PopupLib.js"),
                    Url.Content("~/Content/Javascript/PopupSchemas.js"))%>


    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <div id="" class="tab-content">
        <%
            Html.Grid(Model.Versions)
                .Columns(column =>
                {
                    column.For(p =>  p.Name.SingleString).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Named(Html.Resource("Document, Title"));

                    column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                     column.For(p => !p.Inactive ? Html.Image(Url.Content("~/Content/Images/ok.png"), "Última versión pública").ToHtmlString() :
                         ToolsTrdVersion.HasBeenActivated(p.VersionId) ? 
                         Html.Image(Url.Content("~/Content/Images/archive.png"), "La version ya fue activada").ToHtmlString() :
                         "").HeaderAttributes(Class => "tcolumnapeq", scope => "col").Encode(false);
                    column.For(p => ToolsTrdVersion.GetVersionLabel(p.VersionId)).Named(Html.Resource("Document, VersionLabel"));
                    column.For(p => ToolsTrdVersion.GetActivationDate(p.VersionId)).Named(Html.Resource("Core, ActivationDate"));
                }).Render();
      %>
    </div>
    <% Html.RenderPartial("ViewEntitySuperiorActions", Model); %>
    <div id="PopupSchemas" title="<%= Html.Resource("Core, SelectSchemas") %>">
    </div>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
