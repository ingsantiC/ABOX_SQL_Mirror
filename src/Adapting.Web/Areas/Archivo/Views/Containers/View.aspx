
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ContainerFormViewModel>" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/PopupLib.js"),
            Url.Content("~/Content/JavaScript/PopupSelectContainerLib.js"),
            Url.Content("~/Content/JavaScript/BrowserContainerLib.js"), 
            Url.Content("~/Content/JavaScript/ContainersFunctions.js"),
            Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
            Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
            Url.Content("~/Content/Javascript/PopupLinkContainerLib.js"),
            Url.Content("~/Content/Javascript/TabFunctions.js"), 
            Url.Content("~/Content/Javascript/EditFunctions.js"))%>



 

</asp:Content>
<asp:Content ContentPlaceHolderID="LocationWrapper" ID="FolderLocationContent" runat="server">
     <style> 
        #myProgress {
            width: 130px;
            background-color: #dfdfdff0;
            float: left;
            margin: 0 5px 0 0;
            border: 0.4px solid white;
        }

        #myBar {
          width: 0%;
          height: 15px;
          background-color: #64FF37;
          text-align: center;
          color: black;
         
        }
        #date{
            font-size:13px !important;
            margin: 0 5px 10px 6px !important;
            border: 2px solid;
        }


</style>
   <script type="text/javascript">
       $(document).ready(function () {
           var a = $('#Cmenu1>div[class=Cacciones]:has([id=Cacciones-acciones])').find('a[href*="/Containers/CreateLabel"]');
           a.click(function (e) {
               e.preventDefault();
               $("#popupLabelOptions").dialog("open");
               document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
           });
           var id = "<%= Model.Item.Id %>"
           CreateBarContainer(id,false);
           $("#refresh > img").click(function () {
               CreateBarContainer(id,true);
           });
       });
       function CreateBarContainer(id,recicle) {

           var metraje = "<%= (((Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType).LinearMeters) %>"
           $.ajax({
               type: "POST",
               url: AppConfig.baseUrl + "Archivo/Containers/ContainerbyTrayCount",
               data: { id: id, recicle: recicle },
               dataType: "Json",
               success: function (result) {
                   if (metraje.toLowerCase() == "true") {
                       $("#Deletebox > .tcolumna2 ").remove();
                       $("#myBar").remove();
                       $("#myProgress").html("<div id='myBar'></div>");
                       $("#Deletebox").append(result);
                   }
                   else {
                       $("#borrar > .tcolumna2 ").remove();
                       $("#myBar").remove();
                       $("#myProgress").html("<div id='myBar'></div>");
                       $("#borrar").append(result);
                   }

               }
           });
       }
       function disponibility(id, ocupationML, CapacityML) {
           ocupationML = parseFloat(ocupationML);
           CapacityML = parseFloat(CapacityML);
           var elem = document.getElementById(id);
           var porcentaje = (ocupationML * 100) / CapacityML;
           var width = porcentaje;
           var recorrido = parseInt(width);
           if (porcentaje == 100) {
               document.getElementById(id).innerHTML = "100%";
               $(id).css("background-color", "#FF0000");
               $(id).css("color", "white");
               $(id).css("width", "100%");
           }
           else {
               elem.style.width = width + "%";
               if (width <= 70) {
                   $(id).css("background-color", "#64FF37");
                   document.getElementById("myBar").innerHTML = recorrido + "%";
                   $(id).css("color", "black");
               }
               else if (width > 70 && width < 100) {
                   $(id).css("background-color", "#FFF064");
                   document.getElementById("myBar").innerHTML = recorrido + "%";
                   $(id).css("color", "black");
               }
               else if (width >= 100) {
                   $(id).css("background-color", "#FF0000");
                   document.getElementById("myBar").innerHTML = "100%";
                   $(id).css("color", "white");
                   $(id).css("width", "100%");
               }
           }
       }
   </script>
   
    <div id="Ubicacion">
        <%--<%= Html.SmartBrowser("smartBrowser", Model.Item, false) %>--%>
    </div>
    <% Html.RenderPartial("Archivo", "ContainerHeader", Model.Item); %>
</asp:Content>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <%=Html.CustomFieldTabs(Model.Item.EntityType, Model.Item, false) %>
    <%=Html.Tabs(Model.RigthTabsActions,"tabs1") %>
           <%-- Add--%>
  <%-- Generar etiquetas--%>
       <%= Html.DrawPopupLabelOptions("popupLabelOptions", 
        "(function(firstPosition,elementsAmount,printers){ "+
            "var action='"+Url.Action("CreateLabel", "CustomTags", new { area = "Network", Id = Model.Item.Code, entity = "container"})+"';"+
            "if(action.indexOf(\"?\")!=-1){"+
                    "action+=\"&firstPosition=\"+firstPosition+\"&elementsAmount=\"+elementsAmount+\"&printers=\"+printers" +
            "}else{"+
                    "action+=\"?firstPosition=\"+firstPosition+\"&elementsAmount=\"+elementsAmount+\"&printers=\"+printers" +
            "}"+
            "window.location.href = action;"+
             "$('#popupLabelOptions').dialog('close');" +
            "return true;"+
        "})",
         "function(){$('#popupLabelOptions').dialog('close');}", true, true)%>

    <%--<%= Html.DrawPopupLabelOptions("popupLabelMetadataOptions", "javaScript:fCreateLabelForMetadata();",
                      "function(){$('#popupLabelMetadataOptions').dialog('close');}", true, true)%>--%>
    <%= Html.Hidden("orgId") %>
    <%= Html.Hidden("code", Model.Item.Code) %>
 <%--EndAdd--%>    
 
  
    <div id="dialog" title="Basic dialog"></div>     
    <div id="tabBasicData" class="tab-content" style="overflow: hidden">
        <table class="grid" id="grid1">
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Archivo, ContainerType")%>:
                </td>
                <td>
                    <%=Html.ShowImageByEntity(Model.Item.EntityType.Id.ToString(), Adapting.Archivo.Domain.ContainerType.SmallFilledContainerImage, FileRepository.ImageTypeRepository, Adapting.Archivo.Domain.ContainerType.DefaultSmallFilledContainerImageSource, string.Empty, string.Empty)%>
                    <%=Html.ActionLink(Model.Item.EntityType.Name.ToString(),
                                       "../../Archivo/ContainerTypes/Show/" + Model.Item.EntityType.Code)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Name")%>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Name%>
                </td>
            </tr>
            <% if (!string.IsNullOrEmpty(Model.Item.Code))
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Code")%>:
                </td>
                <td class="tcolumna2">
                    <%=Html.GetCode(Model.Item)%>
                    <%=Html.IdentificationInformationExpander("additionalIdentificationInformation", Model.Item.Id)%>
                </td>
            </tr>
            <% } %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, Parent")%>:
                </td>
                <td class="tcolumna2">
                    <% if (Model.Item.Parent == null)
                       {%>
                    <%=Html.Resource("Core, None")%>
                    <%
                       }
                       else
                       {%>
                    <%=Html.ShowImageByEntity(Model.Item.Parent.EntityType.Id.ToString(), Adapting.Archivo.Domain.ContainerType.SmallFilledContainerImage, FileRepository.ImageTypeRepository, Adapting.Archivo.Domain.ContainerType.DefaultSmallFilledContainerImageSource, string.Empty, string.Empty)%>
                   <%-- <%=Html.ActionLink(Model.Item.Parent.Name, "../../Archivo/Containers/Explore/" + Model.Item.Parent.Code)%>--%>
                    <%=Html.DrawContainerInheritance((Model.Item != null) ? Model.Item.Parent : null, "Containers")%>
                    <% }%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, SignaturaTopografica")%>:
                </td>
                <td class="tcolumna2">
                    <% if (Model.Item.Parent == null)
                       {%>
                        <%=Html.Resource("Core, None")%>
                    <%
                       }
                       else
                       {%>
                       <%--<%=Model.Item.SignaturaTopografica%>--%>
                        <%=Html.ActionLink(Model.Item.Parent.Name, "Explore", "Containers", new { Id = Model.Item.Parent.Code }, new{})%>
                    <% }%>
                </td>
            </tr>
            <% if (Model.Item.Organizations != null)
               {
            %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Organization")%>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Organizations.Name%>
                </td>
            </tr>
            <% }
            %>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, DateCreated") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.DateCreated.ToLocalTime()  %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, DateModified") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.DateModified.ToLocalTime()  %>
                </td>
            </tr>
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner))
               {%>
            <% } %>
            <%--<tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, RutaContainer") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.DrawContainerInheritance((Model.Item != null) ? Model.Item.Parent : null, "Containers")%>
                </td>
            </tr>--%>
             <%if (((Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType).LinearMeters)
              {%>
                <tr id="Deletebox">
                    <td class="tcolumna1">
                        <%=Html.Resource("Archivo, CapacityContainers")%>
                    </td>

                        <td class="tcolumna2">
                        <%= Model.Item.OcupationML + "/"+ Model.Item.CapacityML + " M/L"%>
                        (Disponibles
                          
                        <%= Model.Item.AvailableML + " M/L"%>)
                        <%= Model.Item.RegistrationDate %>
                    </td>
              </tr>
                 <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Archivo, AvailabilityProgress")%>
                    </td>
                    <td id="disponibility" class="tcolumna2">
                        <div id="myProgress">
                            <div id="myBar"></div>
                        </div>
                        <div>
                            <div id="refresh"> 
                                <%=Html.Image(Url.Content("~/Content/Images/ResendReview.png"), Html.Resource("Refresh"))%>
                            </div>
                        </div>
                    </td>

              </tr>
             <% } else if (!((Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType).LinearMeters && ((Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType).Name.SingleString.ToLower()!="caja") { %>
                         
            <%if(Model.Item.EntityType.Name.SingleString.ToLower().Contains("raíz")){ %>

             <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, ContenedoresAlmacenados")%>
                </td>
                <td class="tcolumna2">
                    <%= Model.OcupationElem + "/"+ Model.CapacityElem %>
                </td>
               </tr>


            <% } else{%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, ContenedoresAlmacenados")%>
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.OcupationElem + "/"+ Model.Item.CapacityElem %>
                    (Disponibles
                    <% =Model.Item.AvailableElem%>)
                </td>
               </tr>

            <% }%>
            

            <tr id="borrar">
                    <td class="tcolumna1">
                        <%=Html.Resource("Archivo, CapacityContainers")%>
                    </td>
          
                    <td class="tcolumna2">
                        <%= Model.OcupationML + "/"+ Model.CapacityML + " M/L"%>
                        (Disponibles
                        <%= Model.AvailableML + " M/L"%>)
                        <%= Model.Item.RegistrationDate %>
                    </td>
              </tr>

                 <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Archivo, AvailabilityProgress")%>
                    </td>
                    <td id="disponibility" class="tcolumna2">
                        <div id="myProgress">
                            <div id="myBar"></div>
                        </div>
                        <div>
                            <div id="refresh"> 
                                <%=Html.Image(Url.Content("~/Content/Images/ResendReview.png"), Html.Resource("Refresh"))%>
                            </div>
                        </div>
                       
                    </td>

              </tr>

            </tr>

             <% }else { %>
                <tr id="borrar">
                    <td class="tcolumna1">
                        <%=Html.Resource("Archivo, CapacityContainers")%>
                    </td>
                        <td class="tcolumna2">
                        <%= Model.Item.OcupationML + "/"+ Model.Item.CapacityML + " M/L"%>
                        (Disponibles
                          
                        <%= Model.Item.AvailableML + " M/L"%>)
                        <%= Model.Item.RegistrationDate %>
                    </td>
              </tr>
            <td class="tcolumna1">
                        <%=Html.Resource("Archivo, AvailabilityProgress")%>
                    </td>
                    <td id="disponibility" class="tcolumna2">
                        <div id="myProgress">
                            <div id="myBar"></div>
                        </div>
                        <div>
                            <div id="refresh"> 
                                <%=Html.Image(Url.Content("~/Content/Images/ResendReview.png"), Html.Resource("Refresh"))%>
                            </div>
                        </div>
                       
                    </td>
              </tr>
           <% } %>
            <%if (((Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType).AllowsDocuments)
              {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, FoliosAlmacenados")%>
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.PorcetajeUso + "/" + ((Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType).CapacityDocument%>
                    (Disponibles
                    <%= ((Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType).CapacityDocument - Model.Item.PorcetajeUso%>)
                </td>
            </tr>
            <% } else { %>


             <% } %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Description") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Description%>
                </td>
            </tr>
        </table>
    </div>
    <%= Html.CustomFields(Model.Item.EntityType, Model.Item, false) %>
    <div id="PopupLink" title="<%= Html.Resource("Archivo, LinkToContainer") %>">
    </div>
    <% Html.RenderPartial("ViewActions", Model); %>
    <br />
    <% // Formulario necesario para ejecutar acciones relacionadas como Copiar a, o Mover %>
    <%using (Html.BeginForm("Show", "Containers", FormMethod.Get, new { id = "form", name = "form" }))
      {%>
    <%= Html.Hidden("currentContainer", Model.Item.Code)%>
    <%= Html.Hidden("destinationContainer","") %>
     <%=Html.Hidden("CodeBorrow")%>
    <%=Html.Hidden("ids_check",Model.Item.Id)%>
    <%=Html.Hidden("Code",Model.Item.Code) %>
    <%}%>
    <%-- titulo de los popup que se ejecutan en esta vista --%>
    <div id="PopupBorrowSingleSelection" title="Seleccione un servicio"></div>
    <div id="PopupContainerSelection" title="Seleccione un contenedor">
    </div>
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">

   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>