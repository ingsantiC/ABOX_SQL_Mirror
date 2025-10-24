<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ServiceFormViewModel>" %>

<asp:Content ID="Content2" ContentPlaceHolderID="Head" runat="server">	
   <%= Html.Include().Scripts(new[] { "ListFunctions.js", "jquery-ui-treeview.js", "jquery.treeview.async.js", "ListFunctions.js", "PopupLib.js", "PopupLinkLib.js", "workflow-tooltip.js", "TabFunctions.js" }).Join().Compress().Render()%>    
</asp:Content>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">   
    
    <script type="text/javascript">

    $(document).ready(function () {

        $("#PopupDocsFromContainersMultSelection").dialog({
            bgiframe: true,
            modal: true,
            open: LoadDocumentFromContainersMultipleSelector,
            autoOpen: false,
            height: 673,
            width: 1133,
            buttons: {
                Cancel: function () {
                    $(this).dialog('close');
                },
                Ok: function () {
                    var obj = $("#PopupDocsFromContainersMultSelection .row");
                    var id;
                    var ids = "";
                    jQuery.each(obj, function (i, val) {
                        id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                        ids += id + ",";
                    });

                    $("#bidirectional").val($("#hBidirectional").val());
                    $("#docsSeleccionados").val(ids);
                    $('#form').submit();
                }
            }
        });
    });


    function SelectDocument(action) {
        $("#form").attr("action", action);
        $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
        $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
        $('#PopupDocsFromContainersMultSelection').dialog("open");
    }

    function LoadDocumentFromContainersMultipleSelector() {
        $("#PopupDocsFromContainersMultSelection").load(AppConfig.baseUrl + "Archivo/Containers/Explore", { prefix: "DocsFromContainersMultSelection", popupMultiResult: true, relationsPopup: true, selectedDocument: $("#Id").val(), serviceId: $("#serviceId").val() });
    }    
    </script>
    
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    
    
    <div id="Div1" class="tab-content">
   
    
      <%using (Html.BeginForm("MultipleDelete", "Services", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
     {%> 

 
           <%= Html.Hidden("serviceId", Model.Code)%>
         <%-- <%= Html.Hidden("id",Model.Id) %>--%>
          <%= Html.Hidden("destinationFolder","") %>
          <%= Html.Hidden("docsSeleccionados")%>
          <%= Html.Hidden("bidirectional")%>          
          <%= Html.Hidden("accept", Html.Resource("Core, Accept")) %>
          <%= Html.Hidden("cancel", Html.Resource("Core, Cancel")) %>
          <%= Html.AntiForgeryToken() %>
          <%= Html.ValidationMessage("docsSeleccionados")%>
          <div id="ListContent">
          <div class="listadoentabs">     
                <div class="Caccioneslistado">
                    
                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Item.ServiceDocumentStates.Count(), "Caccionesmultiples")%>
                    
                    <div class="Caccionesindependientes">
                      <% if (!Model.Item.IsArchived && !Model.Item.IsClosed)
{%>
                      <%=Html.Button("AsociarDocs", Html.Resource("Archivo, AsociarDocs"),
                                   HtmlButtonType.Button,
                                   string.Format("SelectDocument('{0}')",
                                                 Url.Action("IncluirDocsAlServicio", "Services",
                                                            new {serviceId = Model.Item.Id})))%>
                    <% } %>
                    </div>
                </div> 
                
                <%Html.RenderPartial("DocumentInServiceGrid", Model); %>
                
                <div class="Caccioneslistado">

                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Item.ServiceDocumentStates.Count(), "Caccionesmultiples")%>

                    <div class="Caccionesindependientes">
                    <% if (!Model.Item.IsArchived && !Model.Item.IsClosed)
{%>
                      <%=Html.Button("AsociarDocs", Html.Resource("Archivo, AsociarDocs"),
                                   HtmlButtonType.Button,
                                   string.Format("SelectDocument('{0}')",
                                                 Url.Action("IncluirDocsAlServicio", "Services",
                                                            new {serviceId = Model.Item.Id})))%>
                    <% } %>      </div>
                </div> 
               
            </div>
        </div>
    <%}%>
    </div> <!-- tab-content -->
    
    
    <div id="PopupDocsFromContainersMultSelection" title="Seleccione los documentos a relacionar"></div>

   
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>   
</asp:Content>