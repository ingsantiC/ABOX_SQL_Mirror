<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.CaseFolderBrowserViewModel>" %>

<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ContentPlaceHolderID="ContentBody" ID="BodyContent" runat="server">

    <%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "BrowserFolderLib.js" }).Join().Compress().Render()%>
                    
    <div id="Ccontenidocontenidopopup">
        <script type="text/javascript">
            $(document).ready(function () {

                //Esta funcion se encuentra en SelectPopup.Master
                MoreFolderDetailAjax();
                
                $(".check_all").live("click", function () {
                    var checked = $(this).attr("checked");

                    var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list");
                    if (checked) {
                        selectedsdiv.empty();
                    }

                    jQuery.each($("#popupListContent .item_check"), function (i, val) {
                        if (checked) {
                            $(val).attr("checked", true);
                            selectedsdiv.append('<span class="row" id="target-' + $(val).attr("value") + '" >' + $("#line-" + $(val).attr("value")).text() + ' </span> ');
                        }
                        else {
                            $(val).attr("checked", false);
                            selectedsdiv.empty();
                        }
                    });
                });



                $(".item_check").live("click", function () {

                    var checked = $(this).attr("checked");
                    var chkId = $(this).attr("value");

                    var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list");

                    if (checked) {
                        $(this).attr("checked", true);
                        selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + $("#line-" + chkId).text() + ' </span> ');
                    }
                    else {
                        selectedsdiv.find("#target-" + chkId).remove();
                    }

                });

                // Utilizo un campo oculto ya que como no hay post no puedo recoger el valor del checkbox por javascript
                $("#direction").click(function () {
                    if ($("#hBidirectional").val() == "true") {
                        $("#hBidirectional").val("false");
                    } else {
                        $("#hBidirectional").val("true");
                    }
                });

                $(function () {
                    $("#PopupajaxLoader").ajaxStart(function () {
                        $(this).show();
                    });
                    $("#PopupajaxLoader").ajaxStop(function () {
                        $(this).hide();
                    });
                });

            });

            $("#<%=Model.Prefix%>popupbrowser a").live("click", function () {
                var url = $(this).attr("href");
                $("#Popup<%=Model.Prefix%> #popupContent").load(url + " #popupContent", { popupMultiResult: true, relationsPopup: true, prefix: "<%=Model.Prefix%>", selectedDocument: $("#Id").val() });
                $('span').removeClass("selected");
              
                
                $(this).parent().addClass("selected");

                return false;
            });

            $(".row").live("click",function() {
                deletetarget(this);
            });

            $(".ajaxExplore").live("click", function() {
                var url = $(this).attr("href");
                $("#Popup<%=Model.Prefix %> #popupContent").load(url + " #popupContent", { popupMultiResult: true, relationsPopup: true, prefix: "<%=Model.Prefix%>", selectedDocument: $("#Id").val() }, function() {
                    //Esta funcion se encuentra en SelectPopup.Master
                    MoreFolderDetailAjax();
                });
                return false;
            });

            //Función para borrar un item seleccionado
            function deletetarget(p) {
                var thisId = $(p).attr("Id");
                var Id = thisId.substring(7, thisId.length);
                $(p).parents("#Ccontenidocontenidopopup").find("#" + Id).attr("checked", false);
                $(p).parents("#Ccontenidocontenidopopup").find("#check_all").attr('checked', false);
                $(p).remove();
            }
   
        </script>

        <div id="Cexplorador">
            <h2><%=Html.Resource("Document, Browser") %></h2>
            <%= Html.Hidden("browserSpecialRenderActual", false) %>
            <%= Html.RenderFolderTree(string.Format("{0}popupbrowser", Model.Prefix), "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.Roots, c => ("<a href='" + Url.Action("Explore", "Browser", new { area = "Document", Id = (c).Code }) + "'>" + c.Name + "</a>"))%>
        </div>
        <div id="Ctextocontenido" class="explorador">
            <div id="popupContent">
                <%=Html.Hidden("folderSelected",Model.Item.Id) %>
                <h2>
                    <%=Model.Item.Name %></h2>
                <div id="Busqueda">
                </div>
                <div id="Ubicacion">
                </div>
                <div id="folderListContent">
                    <div id="Subcarpetas">
                        <h3>
                            <%=Html.Resource("Document, SubFolders")%></h3>
                        <%
                            Html.Grid(Model.SubFoldersPaged.AsPagination(Model.SubFoldersListInfo.Page, Model.SubFoldersListInfo.PageSize))
                                .Columns(column =>
                                             {

                                                 column.For(p => Html.SubfolderImageLink(p, true)).
                                                     Attributes(new Func<object, object>[] { Class => "imagensubcarpeta" }).
                                                     Encode(false);
                                                 column.For(
                                                     p => Html.SubfolderInformationLink(p, true)).
                                                     Attributes(new Func<object, object>[] { Class => "nombresubcarpeta", Moredetails => "Document/Documents/GetMinFolderInfo" }).
                                                     Encode(false);
                                                 /*column.For(p => Html.FolderAndCaseFolderInformation(p))
                                                     .Attributes(new Func<object, object>[] { Class => "contenidosubcarpeta" })
                                                     .Encode(false);*/
                                             })
                                .RenderUsing(new SubFolderGridRenderer())
                                .Empty(Html.Resource("Document, NoEntityFound", Html.Resource("Document, Folders").ToLower()))
                                .Render();
                        %>
                        <%=Html.ExtendedPager(Model.SubFoldersPaged.AsPagination(Model.SubFoldersListInfo.Page, Model.SubFoldersListInfo.PageSize), Html.Resource("Document, Folders"), false, Model.Filter.IsActive, true, "folder")%>
                    </div>
                </div>
                <h3>
                    <%= Html.Resource("Document, Documents") %></h3>
                <div id="documentListContent">
                    <%=Html.ExtendedPager(Model.GridItems.AsPagination(Model.DocumentsListInfo.Page, Model.DocumentsListInfo.PageSize), Html.Resource("Document, Documents"), true, false, true, "document")%>
                <%
                    Html.Grid(Model.GridItems.AsPagination(Model.DocumentsListInfo.Page, Model.DocumentsListInfo.PageSize)).Columns(column =>
                                                                        {
                                                                            column.For(
                                                                                p =>
                                                                                p.isExpectedDocument
                                                                                    ? p.Holder.IsFilled
                                                                                            ? Html.CheckThis(string.Format("{0}_",Model.Prefix) + p.Holder.Document.Id)
                                                                                            : string.Format("<img alt=\"{0}\" src=\"{1}\" title=\"{0}\" />", Html.Resource("Workflow, Pending"), Url.Content("~/Content/Images/empty_expecteddocument.png"))
                                                                                    : Html.CheckThis(string.Format("{0}_{1}", Model.Prefix, p.Document.Id)))
                                                                                .Named(Html.CheckAll()).Encode(false).
                                                                                HeaderAttributes(
                                                                                new Hash(Class => "tcolumnapeq", scope => "col"));

                                                                            column.For(
                                                                                p =>
                                                                                p.isExpectedDocument
                                                                                    ? p.Holder.IsFilled && p.Holder.Document.MainFile != null
                                                                                            ? Html.FileImageActionLink(p.Holder.Document.MainFile, "GetFile", "Documents", new { id = p.Holder.Document.Id, repository = Adapting.Document.DocumentModule.DocumentRepository, area = "Document" }).ToString()
                                                                                            : string.Empty
                                                                                    : p.Document.MainFile != null
                                                                                            ? Html.FileImageActionLink(p.Document.MainFile, "GetFile", "Documents", new { id = p.Document.Id, repository = Adapting.Document.DocumentModule.DocumentRepository, area = "Document" }).ToString()
                                                                                            : string.Empty
                                                                                ).HeaderAttributes(
                                                                                new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);

                                                                            column.For(
                                                                                p =>
                                                                                p.isExpectedDocument
                                                                                    ?
                                                                                        p.Holder.IsFilled
                                                                                            ? string.Format("<span class=\"nombrehueco\">{0}:</span>{1}",
                                                                                              p.Holder.CaseFolderElement.Name,
                                                                                              string.Format("<span id=\"line-{2}_{0}\">{1}</span>", p.Holder.Document.Id, p.Holder.Document.Title.ToString(Thread.CurrentThread.CurrentCulture.Name), Model.Prefix))
                                                                                            : string.Format("<span class=\"nombrehueco\">{0}: <strong>{1}</strong></span>{2}",
                                                                                                  p.Holder.CaseFolderElement.Name,
                                                                                                  Html.Resource("Workflow, Pending"),
                                                                                                  Model.Item.IsClosed
                                                                                                  ? MvcHtmlString.Empty
                                                                                                  : MvcHtmlString.Create(string.Format("(<a href=\"#\" onclick=\"javaScript:SelectDocument('{1}')\">Mover desde...</a>)&nbsp;(<a href=\"#\" onclick=\"javaScript:SelectDocument('{2}')\">Copiar desde...</a>)<br />({0})",
                                                                                                        Html.ActionLink("Nuevo Documento", "New_Step1", "Documents", new { documentType = p.Holder.CaseFolderElement.DocumentType.Id, folder = Model.Item.Id, holder = p.Holder.Id }, new { }),
                                                                                                        Url.Action("MoveToLinkHolder", "Documents", new { Holder = p.Holder.Id }),
                                                                                                        Url.Action("CopyToLinkHolder", "Documents", new { Holder = p.Holder.Id }))))
                                                                                    : string.Format("<span id=\"line-{2}_{0}\">{1}</span>", p.Document.Id, p.Document.Title.ToString(Thread.CurrentThread.CurrentCulture.Name), Model.Prefix)                                                                                ).Named(Html.OrderbyLink<Document>(Html.Resource("Core, Document"), x => x.Title.ToString())).Encode(false)
                                                                                .HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col"));
                                                                            
                                                                            column.For(p => p.isExpectedDocument ?
                                                                                                p.Holder.IsFilled ?
                                                                                                    p.Holder.Document.Code
                                                                                                : string.Empty
                                                                                            : string.Empty
                                                                                        ).Named(Html.Resource("Core, Code"));

                                                                            // Muestra icono si el documento esta bloqueado
                                                                            column.For(p => Html.Image(Url.Content("~/Content/Images/doclocked.png"), p.Document.LockedBy.ToLower() != this.ViewContext.HttpContext.User.Identity.Name.ToLower() ? string.Format("Documento bloqueado por el usuario {0}", p.Document.LockedBy) : "Usted esta bloqueando este documento")).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => (!x.isExpectedDocument || x.Holder.IsFilled) && x.Document.IsLocked).Encode(false);

                                                                            // Muestra icono si el documento esta archivado          
                                                                            column.For(p => Html.Image(Url.Content("~/Content/Images/archive.png"), "El documento esta archivado")).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => (!x.isExpectedDocument || x.Holder.IsFilled) && x.Document.IsArchived).Encode(false);

                                                                            column.For(p =>
                                                                                       p.isExpectedDocument
                                                                                          ? p.Holder.IsFilled 
                                                                                            ? p.Document.EntityType.Name.SingleString 
                                                                                            : p.Holder.CaseFolderElement.DocumentType.Name.ToString()
                                                                                          : p.Document.EntityType.Name.ToString()
                                                                                ).Named(Html.OrderbyLink<Document>(Html.Resource("Core, Type"), x => x.EntityType.ToString()))
                                                                                .HeaderAttributes(new Hash(scope => "col"))
                                                                                .Encode(false);

                                                                            column.For(p =>
                                                                                       p.isExpectedDocument
                                                                                           ?
                                                                                               p.Holder.CaseFolderElement.Mandatory
                                                                                                   ? Html.Resource("Core, Yes")
                                                                                                   : Html.Resource("Core,No")
                                                                                           : "").Named(Html.Resource("Core, Compulsory"))
                                                                                .HeaderAttributes(new Hash(scope => "col"))
                                                                                .Encode(false);


                                                                            column.For(p =>
                                                                                       p.isExpectedDocument
                                                                                           ?
                                                                                               p.Holder.IsFilled
                                                                                                   ? Html.Resource("Workflow, " + p.Document.WorkflowState).SanitizeWorkflow()
                                                                                                   : ""
                                                                                           :
                                                                                              Html.Resource("Workflow, " + p.Document.WorkflowState).SanitizeWorkflow()
                                                                                ).Named(Html.Resource("Core, State"))
                                                                                .HeaderAttributes(new Hash(scope => "col"))
                                                                                .Encode(false);

                                                                            if (DocumentSettings.Current.HasVersions)
                                                                            {
                                                                                column.For(p => p.Document.IsRecord ? Html.Image(Url.Content("~/Content/Images/record.png"), Html.Resource("Document, Record")).ToString() : p.Document.VersionLabel).Encode(false).Named(Html.Resource("Document, Version")).CellCondition(x => !x.isExpectedDocument || x.Holder.IsFilled).Encode(false);
                                                                            }

                                                                            column.For(p =>
                                                                                       p.isExpectedDocument
                                                                                           ?
                                                                                               p.Holder.IsFilled
                                                                                                   ? Html.ParseDate(p.Document.DateCreated.ToLocalTime())
                                                                                                   : ""
                                                                                           :
                                                                                               Html.ParseDate(p.Document.DateCreated.ToLocalTime())
                                                                                ).Named(Html.Resource("Core, DateCreated"))
                                                                                .HeaderAttributes(new Hash(scope => "col"))
                                                                                .Encode(false);
                                                                        })
                        .RenderUsing(new ExpectedDocumentGridRenderer())
                        .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFound", Html.Resource("Core, Document").ToLower())))
                        .Render();
              
                %>
                
                <%=Html.ExtendedPager(Model.GridItems.AsPagination(Model.DocumentsListInfo.Page, Model.DocumentsListInfo.PageSize), Html.Resource("Document, Documents"),false, false, true, "document")%>

                </div>
            </div>
            <div style="display: none; width: 100%; text-align: center;" id="PopupajaxLoader">
                <br />
                <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" />
            </div>
            <h3>
                Seleccionados:</h3>
            <div id="Popupseleccionados">
                <div id="<%=Model.Prefix%>-picker-target-list" class="picker-target-list">
                </div>
            </div>
            <%
                if (Model.RelationsPopup)
                {%>
            <label for="direction">
                <%= Html.CheckBox("direction", false) %>
                <b>
                    <%=Html.Resource("Document, Bidirectional") %>.</b></label>
            <%= Html.Hidden("hBidirectional", "false") %>
            <%}
            %>
        </div>
    </div>
</asp:Content>