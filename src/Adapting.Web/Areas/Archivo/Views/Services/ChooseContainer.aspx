<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ServiceFormViewModel>" %>

<asp:Content ID="Content2" ContentPlaceHolderID="Head" runat="server">	
   <%= Html.Include().Scripts(new[] {   "ListFunctions.js", 
                                        "jquery-ui-treeview.js", 
                                        "jquery.treeview.async.js", 
                                        "ListFunctions.js", 
                                        "PopupLib.js", 
                                        "PopupLinkLib.js", 
                                        "workflow-tooltip.js", 
                                        "TabFunctions.js"    }).Join().Compress().Render()%>    
</asp:Content>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">   
    
        <script type="text/javascript">

            $(document).ready(function () {

                $("#PopupContainerMultipleSelection").dialog({
                    bgiframe: true,
                    modal: true,
                    open: LoadContainerMultipleSelector,
                    autoOpen: false,
                    height: 600,
                    width: 900,
                    buttons: {
                        Ok: function () {
                            var obj = $("#PopupContainerMultipleSelection .row");
                            var id;
                            var ids = "";
                            jQuery.each(obj, function (i, val) {

                                id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                                ids += id + ",";
                            });

                            $("#bidirectional").val($("#hBidirectional").val());
                            $("#targetCaseFolder").val(ids);
                            $("#contsSeleccionados").val(ids);
                            $('#form').submit();
                        },
                        Cancel: function () {
                            $(this).dialog('close');
                        }
                    }
                });
            });


            function SelectContainer(action) {
                $("#form").attr("action", action);
                $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
                $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
                $('#PopupContainerMultipleSelection').dialog("open");

            }

            function LoadContainerMultipleSelector() {
               
                $("#PopupContainerMultipleSelection").load(AppConfig.baseUrl + "Archivo/Containers/Explore",
                 { prefix: "ContainerMultipleSelection",
                     popupContainerMultiResult: true, 
                     relationsPopup: true,
                     selectedContainer: $("#id").val(), serviceId: $("#serviceId").val() 
                  });
            } 
           
    </script>
    
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    
    
    <div id="Div1" class="tab-content">
   
    
      <%using (Html.BeginForm("MultipleDelete", "Services", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
     {%> 

          <%= Html.Hidden("serviceId", Model.Code)%>
          <%= Html.Hidden("destinationFolder","") %>
          <%= Html.Hidden("contsSeleccionados")%>
          <%= Html.Hidden("bidirectional")%>          
          <%= Html.Hidden("accept", Html.Resource("Core, Accept")) %>
          <%= Html.Hidden("cancel", Html.Resource("Core, Cancel")) %>
          <%= Html.AntiForgeryToken() %>
          <%= Html.ValidationMessage("contsSeleccionados")%>
          <div id="ListContent">
          <div class="listadoentabs">     
                <div class="Caccioneslistado">
                    
                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Item.ServiceContainerStatesQO.Count(), "Caccionesmultiples")%>
                    
                    <div class="Caccionesindependientes">
                      <% if (!Model.Item.IsArchived && !Model.Item.IsClosed)
{%>
                      <%=Html.Button("AsociarConts", Html.Resource("Archivo, AsociarConts"),
                                   HtmlButtonType.Button,
                                   string.Format("SelectContainer('{0}')",
                                                     Url.Action("IncluirContenedoresAlServicio", "Services",
                                                            new {id = Model.Item.Id})))%>
                    <% } %>
                    </div>
                </div> 
                
                <%Html.RenderPartial("ContainersInServiceGrid", Model); %>
                
                <div class="Caccioneslistado">
                    
                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Item.ServiceContainerStatesQO.Count(), "Caccionesmultiples")%>
                    
                    <div class="Caccionesindependientes">
                      <% if (!Model.Item.IsArchived && !Model.Item.IsClosed)
{%>
                      <%=Html.Button("AsociarConts", Html.Resource("Archivo, AsociarConts"),
                                   HtmlButtonType.Button,
                                   string.Format("SelectContainer('{0}')",
                                                     Url.Action("IncluirContenedoresAlServicio", "Services",
                                                            new {serviceId = Model.Item.Id})))%>
                    <% } %>
                    </div>
                </div> 
               
            </div>

               <div class="listadoentabs">
                
                
                <%Html.RenderPartial("CasefoldersInServiceGrid", Model); %>
                
            </div>
        </div>
    <%}%>
    </div> <!-- tab-content -->
    <%= Html.ActionLink(Html.Resource("Core, Cancel"),"List", "Services", new { }, new { })%>
    
    
    <div id="PopupContainerMultipleSelection" title="Seleccione los contenedores a relacionar"></div>

   
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>   
</asp:Content>