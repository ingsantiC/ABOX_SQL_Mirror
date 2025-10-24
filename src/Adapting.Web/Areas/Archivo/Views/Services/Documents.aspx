<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ServiceFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">	
   <%= Html.Include().Scripts(new[] { "ListFunctions.js", "jquery-ui-treeview.js", "jquery.treeview.async.js", "ListFunctions.js", "PopupLib.js", "PopupLinkLib.js", "PopupSelectFolderLib.js", "workflow-tooltip.js" }).Join().Compress().Render()%>    
</asp:Content>




<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">   
    
    <script type="text/javascript">

        $(document).ready(function () {

            $("#PopupDocumentMultipleSelection").dialog({
                bgiframe: true,
                modal: true,
                open: LoadDocumentMultipleSelector,
                autoOpen: false,
                height: 600,
                width: 900,
                buttons: {
                    Cancel: function () {
                        $(this).dialog('close');
                    },
                    Ok: function () {
                        var obj = $("#PopupDocumentMultipleSelection .row");
                        var id;
                        var ids = "";
                        jQuery.each(obj, function (i, val) {
                            id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                            ids += id + ",";
                        });

                        $("#bidirectional").val($("#hBidirectional").val());
                        $("#targetDocument").val(ids);

                        $('#form').submit();
                    }
                }
            });
        });


        function SelectDocument(action) {
            $("#form").attr("action", action);
            $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
            $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
            $('#PopupDocumentMultipleSelection').dialog("open");
        }

        function LoadDocumentMultipleSelector() {
            $("#PopupDocumentMultipleSelection").load(AppConfig.baseUrl + "Archivo/Browser/Explore", { prefix: "DocumentMultipleSelection", popupMultiResult: true, relationsPopup: true, selectedDocument: $("#Id").val() });
        }    
    </script>
    
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    
    
    <div id="tabBasicData" class="tab-content">
    
    <%using (Html.BeginForm("MultipleDelete", "DocumentRelations", FormMethod.Post, new { id = "form", name = "form" }))
     {%>  
          <%= Html.Hidden("itemId", Model.Item.Code) %>
          <%= Html.Hidden ("version", Model.Item.IsActiveVersion ? string.Empty: Model.Item.VersionLabel) %>
          <%= Html.Hidden("Id", Model.Item.Id) %>
          <%= Html.Hidden("Code", Model.Item.Code)%>
          <%= Html.Hidden("destinationFolder","") %>
          <%= Html.Hidden("currentFolder", Model.Item.Folder.Id)%>
          <%= Html.Hidden("ids_check", Model.Item.Id)%>
          <%= Html.Hidden("targetDocument")%>
          <%= Html.Hidden("bidirectional")%>          
          <%= Html.Hidden("accept", Html.Resource("Core, Accept")) %>
          <%= Html.Hidden("cancel", Html.Resource("Core, Cancel")) %>
          <%= Html.AntiForgeryToken() %>
          <%= Html.ValidationMessage("targetDocument")%>
          <div id="ListContent">
          <div class="listadoentabs">     
                <div class="Caccioneslistado">
                    
                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                    
                    <div class="Caccionesindependientes">
                      <%=Html.Button("newRelation",
                                           Html.Resource("Core, NewF") + " " + Html.Resource("Document, relation").ToLower(),
                                                                     HtmlButtonType.Button, string.Format("SelectDocument('{0}')",Url.Action("Save","DocumentRelations")))%>
                    </div>
                </div> 
                
                <%Html.RenderPartial("DocumentRelationsGrid", Model); %>
                
                <div class="Caccioneslistado">

                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>

                    <div class="Caccionesindependientes">
                      <%=Html.Button("newDocument",
                                           Html.Resource("Core, NewF") + " " + Html.Resource("Document, relation").ToLower(),
                                                                     HtmlButtonType.Button, string.Format("SelectDocument('{0}')",Url.Action("Save","DocumentRelations")))%>
                    </div>
                </div> 
                <% if (Model.Items.Count() > 0)
                   { %>                
                    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Relations"), false, false)%>  
                <% } %>
            </div>
        </div>
    <%}%>
    </div> <!-- tab-content -->
    
    <%= Html.ActionLink(Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower()), Model.Item.Parent.GetType()==typeof(CaseFolder)?"CaseFolderExplore": "Explore", "Browser", new { Id = Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty }, new { })%>

    <div id="PopupDocumentMultipleSelection" title="Seleccione los documentos a relacionar"></div>
    <div id="PopupLink" title="<%= Html.Resource("Document, LinkToDocument") %>"></div>
    <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>   
</asp:Content>