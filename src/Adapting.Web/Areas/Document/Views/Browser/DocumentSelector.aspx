<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.BrowserViewModel>" %>
<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="ScriptSetup" runat="server">
    <%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "BrowserFolderLib.js" }).Join().Compress().Render()%>
     <script type="text/javascript">
         $(document).ready(function () {

             //Esta funcion se encuentra en SelectPopup.Master
             MoreFolderDetailAjax();

             //Función que se ejecuta cuando se marca/desmarca un check
             $(".item_check").live("click", function () {

                 var checked = $(this).attr("checked");
                 var chkId = $(this).attr("value");

                 var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list");

                 if (checked) {
                     selectedsdiv.empty();

                     $(".item_check").attr("checked", false);
                     $(this).attr("checked", true);

                     selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + $("#line-" + chkId).text() + ' </span> ');

                 }
                 else {
                     selectedsdiv.find("#target-" + chkId).remove();
                 }
             });

             $(".ajaxExplore").live("click", function () {

                 var url = $(this).attr("href");
                 url = url.replace('/CaseFolders/Contents/', '/Browser/Explore/');

                 var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                 var popupContent;

                 if (popupContents.length > 0) {
                     popupContent = popupContents[0];
                 }
                 else {
                     popupContent = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");
                 }

                 $(popupContent).load(url + " #popupContent", { popupMultiResult: "true", selectedDocument: $("#Id").val() }, function() {
                     //Esta funcion se encuentra en SelectPopup.Master
                     MoreFolderDetailAjax();
                     if(typeof  smartBrowserDocumentToBrowser === 'function'){ smartBrowserDocumentToBrowser()};
                 });
                 
                 return false;
             });


             $("#<%=Model.Prefix%>popupbrowser a").live("click", function () {
                 var url = $(this).attr("href");

                 var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                 var popupContent;

                 if (popupContents.length > 0) {
                     popupContent = popupContents[0];
                 }
                 else {
                     popupContent = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");
                 }

                 $(popupContent).load(url + " #popupContent", { popupMultiResult: true, selectedDocument: $("#Id").val(), prefix: "<%=Model.Prefix%>" }, function() {
                     //Esta funcion se encuentra en SelectPopup.Master
                     MoreFolderDetailAjax();
                 });

                 return false;
             });

             $(".row").click(function () {
                 deletetarget(this);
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

         $('.picker-target-list').click(
             function () {
                  resetselectedtargets();
             }
         );

         function resetselectedtargets() {
             $(".picker-target-list > .row").each(function () {
                 deletetarget(this);
             });
         }

         //Función para borrar un item seleccionado
         function deletetarget(p) {
             var thisId = $(p).attr("Id");
             var Id = thisId.substring(7, thisId.length);
             $(p).parents("#Ccontenidocontenidopopup").find("#" + Id).attr("checked", false);
             $(p).parents("#Ccontenidocontenidopopup").find("#check_all").attr('checked', false);
             $(p).remove();
         }

         function addDocumentByCode() {
             var documentExactCode = $('#exactDocumentCode').val();
             $.ajax({
                 type: "POST",
                 url: AppConfig.baseUrl + "Document/Documents/GetSimpleDocument",
                 data: "code=" + documentExactCode,
                 success: function (data) {
                     var chkId = '<%=Model.Prefix %>_' + data.id,
                            selectedsdiv,
                            chkIdSelector = $('#' + chkId),
                            elementsContainer;
                     if (data != "") {
                         if ($('#target-' + chkId).length == 0) {
                             selectedsdiv = $('#<%=Model.Prefix %>-picker-target-list'); 
                             selectedsdiv.empty();
                             elementsContainer = chkIdSelector.parents("#popupContent");
                             elementsContainer.find(".item_check").attr("checked", false);
                             chkIdSelector.attr("checked", true);
                             //chkIdSelector.closest("tr").addClass("gridrow_selected");      
                             selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + data.name + ' </span> ');
                         }

                     }
                 }
             });
         }
          
        </script>
</asp:Content>


<asp:Content ContentPlaceHolderID="ContentBody" ID="BodyContent" runat="server">
    <div id="Ccontenidocontenidopopup">
       <div id="Cexplorador">
            <h2><%=Html.Resource("Document, Browser") %></h2>
            <%= Html.Hidden("browserSpecialRenderActual", false) %>
            <%= Html.Hidden("browserHasCaseFolders",false)%>
            <%= Html.RenderFolderTree(string.Format("{0}popupbrowser", Model.Prefix), "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.Roots, c => ("<a href='" + Url.Action("Explore", "Browser", new { area = "Document", Id = c.Code }) + "'>" + c.Name + "</a>"))%>
        </div>
        <div id="Ctextocontenido" class="explorador">
            <div id="popupContent">
                <h2>
                    <%=Model.Item.Name %></h2>
                <div id="Busqueda">
                </div>
                <div id="Ubicacion">
                    <%=Html.SmartBrowser("smartBrowser", Model.Item, false,true) %>
                </div>
                
                                <div id="folderListContent">
                    <div id="Subcarpetas">
                        <h3>
                            <%=Html.Resource("Document, SubFolders")%></h3>
                        <%
                            Html.Grid(Model.SubFoldersPaged)
                                .Columns(column =>
                                             {

                                                 column.For(p => Html.SubfolderImageLink(p, true,true,new {prefix=Model.Prefix})).
                                                     Attributes(new Func<object, object>[] { Class => "imagensubcarpeta" }).
                                                     Encode(false);
                                                 column.For(
                                                     p => Html.SubfolderInformationLink(p, true,Model.Prefix)).
                                                     Attributes(new Func<object, object>[] { Class => "nombresubcarpeta", Moredetails => "Document/Documents/GetMinFolderInfo" }).
                                                     Encode(false);
                                                 /*column.For(
                                                      p => Html.FolderAndCaseFolderInformation(p)).
                                                      Attributes(new Func<object, object>[] { Class => "contenidosubcarpeta" }).
                                                      Encode(false);*/

                                             })
                                .RenderUsing(new SubFolderGridRenderer())
                                .Empty(Html.Resource("Document, NoEntityFound", Html.Resource("Document, Folders").ToLower()))
                                .Render();
                        %>
                        <%=Html.ExtendedPager(Model.SubFoldersPaged, Html.Resource("Document, Folders"), false, Model.Filter.FolderFilter.IsActive, true, "folder")%>
                    </div>
                </div>
                                
                <h3>
                    <%= Html.Resource("Document, Documents") %></h3>
                <div id="documentListContent">
                    <%
                        Html.Grid(Model.DocumentsPaged).Columns(column =>
                          {
                              column.For(p => Html.CheckThis(string.Format("{0}_{1}", Model.Prefix, p.Id))).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                              column.For(p => Html.FileImageActionLink(p.MainFile, "GetFile", "Documents", new { id = p.Id, repository = DocumentModule.DocumentRepository, area="Document" })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                              column.For(p => string.Format("<span id=\"line-{2}_{0}\">{1}</span>", p.Id, p.Title.ToString(Thread.CurrentThread.CurrentCulture.Name), Model.Prefix)).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Named(Html.OrderbyLink<Document>(Html.Resource("Document, Title"), x => "title"));
                              column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                              column.For(p => p.EntityType.Name.SingleString).Named(Html.Resource("Document, DocumentType"));
                              if (DocumentSettings.Current.HasVersions)
                              {
                                  column.For(p => p.VersionLabel).Named(Html.Resource("Document, Version"));
                              }
                              if (DocumentSettings.Current.HasDocumentWorkflow)
                              {
                                  column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.Resource("Core, State"));
                              }
                              column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.Resource("Core, DateModified"));
                          })
                      .Empty("<span class=\"tdempty\"> No se han encontrado documentos en esta ubicación </span>")
                      .Render();
                    %>
                    
                   <%=Html.ExtendedPager(Model.DocumentsPaged, Html.Resource("Document, Documents"), false, Model.Filter.DocumentFilter.IsActive, true, "document")%>

                </div>
            </div>
            <div style="display: none; width: 100%; text-align: center;" id="PopupajaxLoader">
                <br />
                <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" />
            </div>
            <h3>
                Seleccionados:</h3>
            <div id="Popupseleccionados">
                <div id="<%=Model.Prefix%>-picker-target-list" class="picker-target-list" style="min-height: 50px;
                    min-width: 100px;">
                </div>
            </div>
            <div style="margin-left: 5px;">
                <b style="border-left-width: 1px;"><%=Html.Resource("Core, ExactCode") %>: </b>
                <%=Html.TextBox("exactDocumentCode", "", new { style = "margin-left: 8px;" })%>
                <input type="submit" name="addExactCode" onclick="javaScript:addDocumentByCode()" value="<%=Html.Resource("Core, AddEntity",new object[]{""}) %>"/>               
                <input type="submit" name="Borrar" onclick="javaScript:resetselectedtargets()" value="<%=Html.Resource("Core, ClearSelectedElements") %>"/> 
            </div>
        </div>
    </div>
    <%=Html.Hidden("browserHasCaseFolders", true)%>
</asp:Content>
