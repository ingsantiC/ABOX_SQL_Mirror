<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ContainerViewModel>" %>

<asp:Content ContentPlaceHolderID="ContentBody" ID="BodyContent" runat="server">
   
      <%=Html.AddScript(Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
            Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
            Url.Content("~/Content/JavaScript/ListFunctions.js"),
            Url.Content("~/Content/JavaScript/ContainersFunctions.js"),
            Url.Content("~/Content/JavaScript/PopupSelectContainerLib.js"),
            Url.Content("~/Content/JavaScript/BrowserContainerLib.js"))%>
            
                
    <div id="Ccontenidocontenidopopup">
        <script type="text/javascript">
            $(document).ready(function () {
                $(".check_all").live("click", function () {
                    var checked = $(this).attr("checked");
                    var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".item_check");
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
                $("#Popup<%=Model.Prefix%> #popupContent").load(url + " #popupContent", { popupMultiResult: true, relationsPopup: true, prefix: "<%=Model.Prefix%>", selectedDocument: $("#Id").val(), serviceId: $("#serviceId").val() });
                $('span').removeClass("selected");

                $(this).parent().addClass("selected");

                return false;
            });

            $(".row").live("click", function () {
                deletetarget(this);
            });

            $(".ajaxExplore").live("click", function () {
                var url = $(this).attr("href");
                $("#Popup<%=Model.Prefix %> #popupContent").load(url + " #popupContent", { popupMultiResult: true, relationsPopup: true, prefix: "<%=Model.Prefix%>", selectedDocument: $("#Id").val(), serviceId: $("#serviceId").val() });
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

            function resetselectedtargets() {

                $(".picker-target-list > .row").each(function () {
                    deletetarget(this);
                });

            }

            function addDocumentInContainerByCode() {
                var documentExactCode = $('#exactDocumentInContainerCode').val();
                $.ajax({
                    type: "POST",
                    url: AppConfig.baseUrl + "Archivo/Containers/GetSimpleDocumentInContainer",
                    data: "code=" + documentExactCode,
                    success: function (data) {
                        var chkId = '<%=Model.Prefix %>_' + data.id,
                            selectedsdiv,
                            chkIdSelector = $('#' + chkId);
                        if (data != "") {
                            if ($('#target-' + chkId).length == 0) {
                                chkIdSelector.attr("checked", true);
                                chkIdSelector.closest("tr").addClass("gridrow_selected");
                                selectedsdiv = $('#<%=Model.Prefix %>-picker-target-list');
                                selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + data.name + ' </span> ');
                            }

                        }
                    }
                });
            }
            
        </script>

        <div id="Cexplorador">
            <h2>
                <%=Html.Resource("Document, Browser") %></h2>
                <%= Html.Hidden("browserSpecialRenderActual", false) %>
            <%= Html.Hidden("browserHasCaseFolders",true)%>
            <%= Html.RenderContainerTree(string.Format("{0}popupbrowser", Model.Prefix), "container", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootContainers, c => ("<a href='" + Url.Action("Explore", "Containers", new { area = "Archivo", Id = c.Id }) + "'>" + c.Name + "</a>"), Model.SelectedPathContainer, Model.ExcludeContainers)%>
        </div>
        <div id="Ctextocontenido" class="explorador">
        
         <div style = "background-color:#E9F3F9; color:#2E6E9E; padding:5px; margin-bottom:5px;" class ="explorador">
         <p style="padding-bottom:0px; color:#2E6E9E;">Restricciones para prestar documentos: </p>
            <ul style="margin:12px;">
                <li>Que el documento no este prestado</li>        
                <li>Que el documento sea público</li>
                <li>Si el documento es privado la persona que solicita debe pertener a la organización</li>              
            </ul>
        </div>
            <div id="popupContent">
                <h2>
                    <%=Model.Item.Name %></h2>
                <div id="Busqueda">
                </div>
                <div id="Ubicacion">
                 <%=Html.SmartBrowserContainer("smartBrowser",Model.Item,false,true)%>
                </div>
                <div id="folderListContent">
                    <div id="Subcarpetas">
                         <h3>SubContenedores</h3>     
                         <%
    Html.Grid(Model.Childrens.AsPagination(Model.ContainerPageInfo.Page, Model.ContainerPageInfo.PageSize).Where(x => x.GetType() == typeof(Container) && x.IsArchived == false)).Columns(column =>
                         {

      
      column.For(p => Html.SubcontainerImageLink(p, true)).Attributes(new Func<object, object>[] { Class => "imagensubcarpeta" }).
                                   DoNotEncode();

      column.For(p => Html.SubcontainerInformationLink(p, true,"")).Attributes(new Func<object, object>[] { Class => "nombresubcarpeta" }).

                                   DoNotEncode();
                         })
           .RenderUsing(new SubContainerGridRenderer())
           .Empty("Sin contenedores")
           .Render();
    
%>
<%=Html.ExtendedPager(Model.Childrens.AsPagination(Model.ContainerPageInfo.Page, Model.ContainerPageInfo.PageSize),
                                        Html.Resource("Archivo, container"), false, false, "container")%>
                       </div>
                </div>
                <h3>
                    <%= Html.Resource("Document, Documents") %></h3>
                <div id="documentListContent">
                    <%
                  Html.Grid(Model.Documents.AsPagination(Model.DocumentPageInfo.Page, Model.DocumentPageInfo.PageSize))
                    .Columns(column =>
                             {
                                 column.For(p => Html.CheckThis(string.Format("{0}_", Model.Prefix) + p.Id)).DoNotEncode().HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                                 column.For(p => Html.FileImageActionLink(p.MainFile, "GetFile", "../Document/Documents", new { id = p.Id, repository = DocumentModule.DocumentRepository })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                                 column.For(p => string.Format("<span id=\"line-{2}_{0}\">{1}</span>", p.Id, p.Title.ToString(Thread.CurrentThread.CurrentCulture.Name), Model.Prefix)).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Named(Html.OrderbyLink<Document>(Html.Resource("Document, Title"), x => "title"));
                                 column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                                 column.For(p => p.EntityType).Named(Html.Resource("Core, EntityType"));
                                 column.For(p => (p.Folder.GetType().Name.Equals("Folder")) ? Html.Image("~/Content/Images/folder.gif") : Html.Image("~/Content/Images/file.gif")).HeaderAttributes(new Hash(style => "width:3%")).Encode(false).Named("");
                                 column.For(p => Html.EditViewLink(HttpUtility.HtmlDecode(p.Folder.Name), "Show", "Edit", "../Document/Folders", new { Id = p.Folder.Code })).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Archivo, FolderCaseFolder"), x => HttpUtility.HtmlDecode(x.Folder.Name)));
                                 column.For(p => Model.OrganizationName(p)).Named(Html.Resource("Archivo, EntidadProductora"));
                                 column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.Resource("Core, state"));
                                 column.For(p => p.DateModified).Named(Html.Resource("Core, date"));
                             })

                    .Empty(Html.Resource("Document, NoEntityFound", "Documentos"))
                    .Render();
                %>
                 <%=Html.ExtendedPager(Model.Documents.AsPagination(Model.DocumentPageInfo.Page), Html.Resource("Document, Documents"), false, false, "document")%>
      
                        </div>
            </div>
            <div style="display: none; width: 100%; text-align: center;" id="PopupajaxLoader">
                <br />
                <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" />
            </div>
            <h3>
                Seleccionados:</h3>
            <div id="Popupseleccionados">
                <div id="<%=Model.Prefix %>-picker-target-list" class="picker-target-list">
                </div>
            </div>
            <%--Buscador por código--%>
             <div style="margin-left: 5px;">
                <b style="border-left-width: 1px;"><%=Html.Resource("Core, ExactCode") %>: </b>
                <%=Html.TextBox("exactDocumentInContainerCode", "", new { style = "margin-left: 8px;" })%>
                <input type="submit" name="addExactCode" onclick="javaScript:addDocumentInContainerByCode()" value="<%=Html.Resource("Core, AddEntity",new object[]{""}) %>"/>               
                <input type="submit" name="Borrar" onclick="javaScript:resetselectedtargets()" value="<%=Html.Resource("Core, ClearSelectedElements") %>"/> 
            </div>
        </div>
    </div>
</asp:Content>
