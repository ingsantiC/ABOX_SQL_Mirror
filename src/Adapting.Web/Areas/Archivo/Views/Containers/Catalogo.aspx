<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ContainerViewModel>" %>

<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<asp:Content ID="BrowserHeader" ContentPlaceHolderID="masterHead" runat="server">
    <%=Html.AddScript(Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
            Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
            Url.Content("~/Content/JavaScript/ListFunctions.js"),
            Url.Content("~/Content/JavaScript/ContainersFunctions.js"),
            Url.Content("~/Content/JavaScript/PopupSelectContainerLib.js"),
            Url.Content("~/Content/JavaScript/TabFunctions.js"),
            Url.Content("~/Content/JavaScript/BrowserContainerLib.js"),
            Url.Content("~/Content/JavaScript/CheckAllBrowser.js"))%>
    <%-- <%=Html.Include().Scripts(new[] { "adapting.common.js", 
                                    "adapting.common.listutils.js" }).Join().Compress().Render()%>--%>
</asp:Content>
<asp:Content ID="BrowserContent" ContentPlaceHolderID="ContentWrapper" runat="server">
    <script type="text/javascript">

        function ChangeContainer() {
            $('#PopupContainerSelection').dialog("open");
        }
        function resetFilter() {
            window.location.href = '<%=Url.Action("ResetFilterCatalogo", "Containers", new{ itemId = Model.Item.Id, searchIn = "containers", actionToReturn = "Explore"}) %>';
            return false;
        }
    </script>
    <div id="Ccontenidocontenido2columnas">
        <div id="Cexplorador">
            <h2>
                <%=Html.Resource("Document, Browser") %></h2>
            <%= Html.RenderContainerTree("browser", "container", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootContainers, c => ("<a href='" + Url.Action("Explore", "Containers", new { area = "Archivo", Id = c.Code }) + "'>" + c.Name + "</a>"), Model.SelectedPathContainer, Model.ExcludeContainers)%>
            <%--<%= Html.RenderContainerTree("browser", "container", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootContainers, c => ("<a href='" + Url.Action("Explore", "Containers", new { area = "Archivo", Id = c.Code }) + "'>" + c.Name + "</a>"), Model.SelectedPathContainer, Model.ExcludeContainers)%>--%>
        </div>
        <div id="Ctextocontenido" class="explorador">
            <% using (Html.BeginForm("Search", "Search", new { area = "Network" }, FormMethod.Get))
               {%>
            <div id="Busqueda">
                <%=Html.Hidden("entities", "Container")%>
                <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = "Archivo", AvailableEntities = "Container" });%>
            </div>
            <script type="text/javascript">
                var defaultText = '<%= Html.Resource("Core, Search")+"..." %>';
                $('#query').focus(function () { if ($(this).val() == defaultText) $(this).val(''); });
            </script>
            <% }%>
            <div id="Ubicacion">
                <%=Html.SmartBrowserContainer("smartBrowser",Model.Item,false)%>
            </div>
            <h2>
                <%=Html.ActionLink(Model.Item.Name, "Show", "Containers", new{ Id = Model.Item.Code },new{}) %>
                <% if (Model.Item.Parent != null)
                   { %>
                (<%=Html.ActionLink(Html.Resource("Core, Edit").ToLower(), "Edit", "Containers", new { Id = Model.Item.Code}, new { })%>)
                <%} %>
                <%=Html.ImageActionLink(Url.Content("~/Content/Images/folder_info_big.png"), Html.Resource("Document, FolderInfo"), "Show", "Containers", new { Id = Model.Item.Code })%>
                <a href="<%=Url.Action("ListCaseFolders","Containers", new { Id =Model.Item.Code }) %>" style="margin-left: 0.5em;">
                    <span style="margin: 0 !important; font-size: .8em;"><%=Html.Image("~/Content/Images/mycasefolders_logo.png", Html.Resource("Core, CaseFolders"),new { style="width: 24px; height:20px" }) %>(<%=Model.TotalCaseFolders %>)</span>
                </a>
            </h2>
            <%using (Html.BeginForm("Explore", "Containers", new { Id = Model.Item.Code }, FormMethod.Get))
              {%>
            <div id="Filtros">
                <%= Html.Partial("CatalogFilter", Model.Filter) %>
            </div>
            <%} %>
            <%using (Html.BeginForm("MultipleDelete", "Containers", FormMethod.Post, new { id = "form" }))
              { %>
            <%=Html.Hidden("currentContainer", Model.Item.Code)%>
            <div id="familyListContent" class="ListContent">
                <%var containerType = (Adapting.Archivo.Domain.ContainerType)(Model.Item.EntityType);
                  if (containerType.AllowsDocuments)
                  {%>
                <% Html.RenderPartial("Containers", "SubcontainerListContent", Model);

                     }
                     else
                     {%>
                <% Html.RenderPartial("Containers", "SubcontainersList", Model); %>
                <%} 
                %>
                <%=Html.Hidden("destinationContainer")%>
                <%-- campo oculto que se utiliza desde el popup de seleccion de servicio --%>
                <%=Html.Hidden("CodeBorrow")%>
                <%
              } %>
                </div>
            </div>
        </div>
        </div>
        <%-- titulo de los popup que se ejecutan en esta vista --%>
        <div id="PopupBorrowSingleSelection" title="Seleccione un servicio">
        </div>
        <div id="PopupContainerSelection" title="Seleccione un contenedor">
        </div>
        <div id="PopupContainerDocsSelection" title="Seleccione un contenedor">
        </div>
        <div id="PopupFolderCopySelection" title="Seleccione una carpeta">
        </div>
</asp:Content>
