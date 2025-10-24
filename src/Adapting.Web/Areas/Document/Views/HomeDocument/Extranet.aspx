<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Network"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/UserHome.Master" AutoEventWireup="true"
    Inherits="System.Web.Mvc.ViewPage<HomeDocumentViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="UserHeader" runat="server">
    <%=Html.AddScript(Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
            Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
            Url.Content("~/Content/JavaScript/ListFunctions.js"),            
            Url.Content("~/Content/JavaScript/PopupLib.js"),
            Url.Content("~/Content/JavaScript/EditFunctions.js"),
            Url.Content("~/Content/JavaScript/SwfUploadFunctions.js"),
            Url.Content("~/Content/JavaScript/BrowserFolderLib.js"))%>

    <script type="text/javascript">
        $(document).ready(function() {
            $(function() {

                $("#ajaxLoader").ajaxStart(function() {
                    $(this).show();
                });
                $("#ajaxLoader").ajaxStop(function() {
                    $(this).hide();
                });
            });

            $(".miespaciolink").live("click", function () {
                $("#miespaciolist").load($(this).attr("href") + " #miespaciolist");
                return false;
            });
        });
    </script>
    
    <style type="text/css">
        .miespacio {
           height:auto;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyHomeDocument" runat="server">
    <div id="cuerpo">
        <div id="Cmenu">
            <div id="Cselector">
                <% Html.RenderAction("ShowLeftMenu", "MenuComponent", new { area = "" }); %>
            </div>
            <% if (GlobalSettings.Current.ShowMySpace && Request.IsAuthenticated && !HttpContext.Current.User.IsInRole(Role.Passive))
               {%> 
            <div id="Cpersonal">
                <% Html.RenderAction("UserMenu", "HomeDocument", new { area = "" }); %>
            </div>
            <%} %>
        </div>
        <div id="Ccontenido">
            <div id="Cencabezadocontenido">
                <%= Html.MessageBox(TempData) %>
                <span class="Cencabezadocontenidoico" style="background-image: url(<%=Html.Theming().Image("home_logo.png") %>">
                </span>
                <div id="Crastrodemigas">
                    Inicio</div>
                <h1>
                    Bienvenido al Gestor Documental</h1>
            </div>
            <%= Html.Hidden("browserHasCaseFolders",false)%>
            <div id="Ccontenidocontenido2columnas">
                <div id="Ccolumnacontenidohome">
                    <% if (!Model.HideBrowser) {%>
                    <div id="Cexplorador">
                        <h2><%=Html.Resource("Document, Root") %></h2>
                         <%= Html.RenderFolderTree("browser", "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.Roots, c => ("<a href='" + Url.Action("Explore", "Browser", new { area = "Document", Id = c.Code }) + "'>" + c.Name + "</a>"), Model.SelectedPathFolders, Model.ExcludeFolders)%>    
                    </div>
                    <%} %>

                    <%if (Model.HasPermissionNewDocument)
                    { %>
                    <div id="Cnuevodocumento">
                        <%using (Html.BeginForm("QuickSave", "Documents", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
                          {  %>
                            <%Html.RenderPartial("Document","QuickNewBox",Model.DocumentFormViewModel); %>
                        <%} %>
                    </div>
                    <%} %>
                    
                </div>
                <div id="Ctextocontenido" class="Ctextocontenidohome">
                     <!--<%if (!string.IsNullOrEmpty(this.ViewContext.HttpContext.User.Identity.Name) && ((UserIdentity)this.ViewContext.HttpContext.User.Identity).Photo.HasValue)
                     {%>
                         <div id="Cfotohome">
                            <%=Html.ShowImage(((UserIdentity)this.ViewContext.HttpContext.User.Identity).Photo.Value, NetworkModule.UserPhotoRepository, this.ViewContext.HttpContext.User.Identity.Name)%>
                        </div>
                     <%} %>
                         -->
                     <% if (Request.IsAuthenticated) {%> 
                    <div class="destacadodocument miespacio">
                        <% Html.RenderPartial("Document", "MySpaceBox", Model); %>
                    </div>
                    <%} %>

                    <br />
                    <div class="destacadodocument">
                       <div class="vermasacciones">
                              <%= Html.ActionLink(Html.Resource("Core, SeeAll"),"List", "Articles",new {area="News", OrderBy="DateCreated,true"}, new {Class="vermas"}) %>
                       </div>
                            <h2>Últimas noticias</h2>
                            <br />
                            
                            <div id="ListContent">
                                <% // Html.RenderAction("LastArticles", "Articles", new { area = "News" }); %>
                            </div>
                    </div>
                </div>
            </div>
        </div>
        <!-- fin #Ccontenido -->
        <!-- fin #Cmenu1 -->
    </div>
    <!-- fin #cuerpo -->
</asp:Content>

