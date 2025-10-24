<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Network" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="System.Web.Mvc.Ajax" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/UserHome.Master" AutoEventWireup="true"
    Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.HomeDocumentViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Import Namespace="Adapting.Core.Tasks" %>

<asp:Content ContentPlaceHolderID="UserHeader" runat="server">

    <%=Html.AddScript(Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
            Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
            Url.Content("~/Content/JavaScript/ListFunctions.js"),
            Url.Content("~/Content/JavaScript/PopupLib.js"),
            Url.Content("~/Content/JavaScript/EditFunctions.js"),
            Url.Content("~/Content/JavaScript/SwfUploadFunctions.js"),
            Url.Content("~/Content/JavaScript/jquery.unobtrusive-ajax.min.js"),
            Url.Content("~/Content/JavaScript/BrowserFolderLib.js"))%>

    <script type="text/javascript">

        $(document).ready(function () {        
            $(".miespaciolink").live("click", function () {
                $("#miespaciolist").load($(this).attr("href") + " #miespaciolist");
                return false;
            });
            
            $(".miespaciotasklink").live("click", function () {
                $("#miespaciotasklist").load($(this).attr("href") + " #miespaciotasklist");
                return false;
            });
        });

        function AjaxSingleRequest(itemSelected) {
            $("#ajax-indicator").show();
            $.ajax({
                url: AppConfig.baseUrl + "Document/HomeDocument/LoadItemSelected", 
                data: "selected=" + itemSelected,
                method: 'POST',
                cache: false,
                success: function (result) {
                    $("#ajax-indicator").hide()
                    $("#ContentTable").html(result);
                },
                error: function (error) {
                    console.log(error)
                }
              
            })
        } // Funcion para cada peticion de item individual
        function AjaxMultipleRequest(calculate = true, itemSelected = 0) {
            $("#ajax-indicator").show();
            $.ajax({
                url: AppConfig.baseUrl + "Document/HomeDocument/Index?selected=" + itemSelected,
                data: "calculate=" + calculate,
                method: 'POST',
                cache: false,
                success: function (result) {
                    $("#ajax-indicator").hide()
                    let ArrayElement = Array.from($("a[id=MySpaceLink]"));
                    ArrayElement.map((e) => { $(e).attr("class", "showAll") }); //Cambiamos las clases del elemento
                    $("#ContentTable").html(result); // Pintamos en el div la vista devuelta
                },
                error: function (error) {
                    console.log(error);
                }
            });
        } // Funcion para cada peticion de item individual cuando ya se calculo todo

        function AjaxRequest(type, e, ev) {
            ev.preventDefault();
            $this = $(e);
            let conditionalClass = $this.attr("class");

            if (conditionalClass == "showOne") {
                AjaxSingleRequest(type);
                return
            }

            if (conditionalClass == "showAll") {
                AjaxMultipleRequest(true, type);
                return
            }

            AjaxMultipleRequest();
            return false
        }
    </script>

</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="BodyHomeDocument" runat="server">
    <% var menutype = "dropdownsf";
   if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["menuType"]) && ConfigurationManager.AppSettings["menuType"].ToLower() == "basic")
   {
       menutype = "basic";
   }%>
    <div id="cuerpo">
        <div id="Cmenu">
            <%=Html.Hidden("browserHasCaseFolders", false)%>
            <% if (menutype == "basic")
                    { %>
                        <div id="Cselector">
                        <% if (Request.IsAuthenticated)
                            { %>
                                <% Html.RenderAction("ShowLeftMenu", "MenuComponent", new { area = "Network" }); %>
                            <% 
                            } %> 
                        </div>
                    <% } %>
            <% if (GlobalSettings.Current.ShowMySpace && Request.IsAuthenticated && !HttpContext.Current.User.IsInRole(Role.Passive))
               {%> 
                <div id="Cpersonal">
                    <% Html.RenderAction("UserMenu", "HomeDocument", new { area = "Document"}); %>
                </div>
            <%} %>
        </div>
        <div id="Ccontenido">
            <div id="Cencabezadocontenido">
                <%= Html.MessageBox(TempData) %>
                <span class="Cencabezadocontenidoico" style="background-image: url(<%=Html.Theming().Image("home_logo.png") %>)">
                </span>
                <div id="Crastrodemigas">Inicio</div>
            </div>
            <div id="Ccontenidocontenido2columnas">
                <div id="Ccolumnacontenidohome">
                     <% if (!Model.HideBrowser) {%>        
                    <div id="Cexplorador">
                        <h2><%=Html.Resource("Document, Root") %></h2>
                            <%= Html.RenderFolderTree("browser", "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.Roots, c => ("<a href='" + Url.Action("Explore", "Browser", new { area = "Document", Id = c.Code }) + "'>" +  Html.Encode(c.Name) + "</a>"), Model.SelectedPathFolders, Model.ExcludeFolders)%>
                    </div>
                    <%} %>

                    <%if (Model.HasPermissionNewDocument)
                    { %>
                    <div id="Cexplorador">
                        <%using (Html.BeginForm("QuickSave", "Documents", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
                          {  %>
                                <%Html.RenderPartial("Document","QuickNewBox",Model.DocumentFormViewModel); %>
                        <%} %>
                    </div>
                  <%} %>
                </div>
                <div id="Ctextocontenido" class="Ctextocontenidohome">
                    <!-- Buscador -->
                    <div id="Busqueda">
                        <% using (Html.BeginForm("Search", "Search", new { area = "Network" }, FormMethod.Get, new { Id = "form", Name = "form" }))
                        { %>
                            <%//= Html.DropDownList("entity", new SelectList(Model.KnownEntities, "Key", "Value"))%>
                            <%=Html.HelpTooltip("searchhelpsimple") %>
                            <%= Html.TextBox("query", ViewData["query"] ?? Html.Resource("Core, Search") + "...", new { Class = "control_input" })%>
                            <%= Html.DropDownList("entitySelected", new SelectList(new Dictionary<string, string>() { {"Folder", "Carpetas"} , {"Document","Documentos"} , {"Casefolder", "Expedientes"}},"key","value", Model.DefaultSearch), Html.Resource("Core, SelectEntityInSearch"))%>
                            <%= Html.Hidden("module", "Document")%>
                            <%= Html.Hidden("entities","") %>
                            <%= Html.SubmitButton("search", Html.Resource("Core, Search"))%>
                            <span id="vermasbusqueda">
                                <%=Html.ActionLink(Html.Resource("Core, GotoEntity", Html.Resource("Core, AdvancedSearch")), "AdvancedSearch", "Search", new { area = "Network",  module = "Document", entity = "document" }, new { Class = "vermas searchLink" })%>
                            </span>
                        <% } %>
                        <script type="text/javascript">
                            var defaultText = '<%= Html.Resource("Core, Search")+"..." %>';
                            $('#query').focus(function () { if ($(this).val() == defaultText) $(this).val('');
                            });
                        </script>
                    </div>
                    <!-- FIN Buscador -->
                    <!--
                        <%if (!string.IsNullOrEmpty(this.ViewContext.HttpContext.User.Identity.Name) && ((UserIdentity)this.ViewContext.HttpContext.User.Identity).Photo.HasValue)
                     {%>
                         <div id="Cfotohome">
                            <%= Html.Image(((UserIdentity)this.ViewContext.HttpContext.User.Identity).Photo.Value, NetworkModule.UserPhotoRepository).Titled(this.ViewContext.HttpContext.User.Identity.Name).MaxDimensions(50).Render()%>
                        </div>
                     <%} %>
                    -->
                     
                     <% if (Request.IsAuthenticated) {%> 
                            <div class="destacadodocument miespacioTask">
                                <% Html.RenderPartial("~/Areas/Network/Views/Shared/MySpaceBoxTask.ascx", Model); %>
                            </div>
                            <br />
                            <div class="destacadodocument miespacio">
                                <div style="display:flex">
                                    <h2><%= Html.Resource("Document, MySpace") %> </h2>
                                    <div style="display: flex; margin: 0px 5px"> 
                                        <a href="#" onclick="AjaxRequest(0, this, event)">(Calcular)</a>
                                    </div>
                                </div>

                                <div class="Cintroduccionlistado">
                           
                                    <div class="Cintroduccionseccion">
                                        <div class="imagenseccion">
                                            <a href="#" onclick="AjaxRequest(<%= (int)MySpaceSelector.MyNovelties %>, this, event)">
                                                <img alt="<%= Html.Resource("Document, MyNovelties") %>" src="<%= Html.Theming().Image("mylastnewsfolder_logo.png") %>" />
                                            </a>
                                        </div> <!-- Icono -->

                                        <div class="datosseccion">
                                            <div class="nombreseccion">
                                                <a href="#" id="MySpaceLink" class="showOne" onclick="AjaxRequest(<%=(int)MySpaceSelector.MyNovelties %>, this, event)"><%= string.Format("{0} (<30 dias)", Html.Resource("Document, MyNovelties")) %></a>
                                                <span id="UserDocumentNoveltiesPaged"></span>
                                            </div>
                                        </div><!-- Novedades -->

                                        <div class="datosseccion">
                                            <div class="nombreseccion">
                                                <a href="#" id="MySpaceLink" class="showOne" onclick="AjaxRequest(<%=(int)MySpaceSelector.MyNoveltiesIn %>, this, event)"><%= Html.Resource("Document, MyNoveltiesIn") %></a>
                                                <span id="UserDocumentNoveltiesPagedIn"></span>
                                            </div>
                                        </div><!-- Entradas -->

                                        <div class="datosseccion">
                                            <div class="nombreseccion">
                                                <a href="#" id="MySpaceLink" class="showOne" onclick="AjaxRequest(<%=(int)MySpaceSelector.MyNoveltiesOut %>, this, event)"><%= Html.Resource("Document, MyNoveltiesOut") %></a>
                                                <span id="UserDocumentNoveltiesPagedOut"></span>
                                            </div>
                                        </div><!-- Salidas -->

                                        <div class="datosseccion">
                                            <div class="nombreseccion">
                                                <a href="#" id="MySpaceLink" class="showOne" onclick="AjaxRequest(<%=(int)MySpaceSelector.MyNoveltiesNormal %>, this, event)"><%= Html.Resource("Document, MyNoveltiesNormal") %></a>
                                                <span id="UserDocumentNoveltiesPagedNormal"></span>
                                            </div>
                                        </div><!-- Internos -->
                                    </div> <!-- Mis novedades -->
                                    
                                    <div class="Cintroduccionseccion">
                                        <div class="imagenseccion">
                                            <a href="#" onclick="AjaxRequest(<%= (int)MySpaceSelector.MyDocuments %>, this, event)">
                                                <img alt="<%= Html.Resource("Document, MyDocuments") %>" src="<%= Html.Theming().Image("mydrafts_logo.png") %>" />
                                            </a>
                                        </div><!-- Icono -->

                                        <div class="datosseccion">
                                            <div class="nombreseccion">
                                                <a href="#" id="MySpaceLink" class="showOne" onclick="AjaxRequest(<%=(int)MySpaceSelector.MyDocuments %>, this, event)"><%= Html.Resource("Document, MyDocuments") %></a>
                                                <span id="UserDocumentsPaged"></span>
                                            </div>
                                        </div> <!-- Mis documentos -->

                                        <div class="datosseccion">
                                            <div class="nombreseccion">
                                                <a href="#" id="MySpaceLink" class="showOne" onclick="AjaxRequest(<%=(int)MySpaceSelector.MyDocumentsIn %>, this, event)"><%= Html.Resource("Document, MyDocumentsIn") %></a>
                                                <span id="UserDocumentsPagedIn"></span>
                                            </div>
                                        </div> <!-- Entradas -->

                                        <div class="datosseccion">
                                            <div class="nombreseccion">
                                                <a href="#" id="MySpaceLink" class="showOne" onclick="AjaxRequest(<%=(int)MySpaceSelector.MyDocumentsOut %>, this, event)"><%= Html.Resource("Document, MyDocumentsOut") %></a>
                                                <span id="UserDocumentsPagedOut"></span>
                                            </div>
                                        </div><!-- Salidas -->

                                        <div class="datosseccion">
                                            <div class="nombreseccion">
                                                <a href="#" id="MySpaceLink" class="showOne" onclick="AjaxRequest(<%=(int)MySpaceSelector.MyDocumentsNormal %>, this, event)"><%= Html.Resource("Document, MyDocumentsNormal") %></a>
                                                <span id="UserDocumentsPagedNormal"></span>
                                            </div>
                                        </div> <!-- Internos -->
                                    </div> <!-- Mis documentos -->
    
                                    <div class="Cintroduccionseccion">
                                        <div class="imagenseccion">
                                            <a href="#" onclick="AjaxRequest(<%= (int)MySpaceSelector.MyCaseFolders %>, this, event)">
                                               <img alt="<%= Html.Resource("Document, MyCaseFolders") %>" src="<%= Html.Theming().Image("mycasefolders_logo.png") %>" />
                                            </a>
                                        </div> <!-- Icono -->

                                        <div class="datosseccion">
                                            <div class="nombreseccion">
                                                <a href="#" id="MySpaceLink" class="showOne" onclick="AjaxRequest(<%=(int)MySpaceSelector.MyCaseFolders %>, this, event)"><%= Html.Resource("Document, MyCaseFolders") %></a>
                                                <span id="UserCaseFoldersPaged"></span>
                                            </div>
                                        </div> <!-- Mis expedientes -->

                                        <div class="datosseccion">
                                            <div class="nombreseccion">
                                                <a href="#" id="MySpaceLink" class="showOne" onclick="AjaxRequest(<%=(int)MySpaceSelector.MyLastCaseFolders %>, this, event)"><%= Html.Resource("Document, MyLastCaseFolders") %></a>
                                                <span id="UserCaseFoldersLastPaged"></span>
                                            </div>
                                        </div> <!-- Mis ultimos expedientes -->
                                    </div> <!-- Mis expedientes -->
    
                                    <div class="Cintroduccionseccion">
                                        <div class="imagenseccion">
                                            <a href="#" onclick="AjaxRequest(<%= (int)MySpaceSelector.MySearches %>, this, event)">
                                               <img alt="<%= Html.Resource("Document, MyCaseFolders") %>" src="<%= Html.Theming().Image("mysearch_logo.png") %>" />
                                            </a>
                                        </div> <!-- Icono -->
                                        <div class="datosseccion">
                                            <div class="nombreseccion">              
                                                <a href="#" id="MySpaceLink" class="showOne" onclick="AjaxRequest(<%=(int)MySpaceSelector.MySearches %>, this, event)"><%= Html.Resource("Document, MySearches") %></a>
                                                <span id="UserSearchs"></span>
                                            </div>
                                        </div> <!-- Mis busquedas -->
                                    </div> <!-- Mis busquedas -->
                                </div>
                                <div id="ContentTable">
                                    <% Html.RenderPartial("Document", "MySpaceBox", Model); %>
                                </div>
                            </div>
                     <% }%>
                </div>

            </div>
        </div>
        <!-- fin #Ccontenido -->
        <!-- fin #Cmenu1 -->
    </div>
    <!-- fin #cuerpo -->
    <div style="display: none;" id="ajax-indicator">
        <span>Cargando...</span>
    </div>
</asp:Content>
