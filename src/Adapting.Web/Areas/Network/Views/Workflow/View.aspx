<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Core.Workflow" %>
<%@ Import Namespace="Adapting.Network" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Controllers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Models.Workflow.WorkflowFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Common.Providers" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>


<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">       

    <style type="text/css">
        #PopupBpmn {
            padding: 0; /* quita padding extra */
            overflow: hidden; /* evita scroll doble */
        }

        #PopupBpmn iframe {
            width: 100%;
            height: 100%;
            border: none;
            display: block;
        }
    </style>


        <script type="text/javascript">
            // Abrir al hacer click en el botón
            
           
            $(document).ready(function () {
                $("#openBtn").click(function () {
                    event.preventDefault();
                    $("#PopupBpmn").dialog("open");
                    $("#PopupBpmn").dialog({
                        autoOpen: true,
                        modal: true,
                        bgiframe: true,
                        width: $(window).width() - 50,   // casi todo el ancho
                        height: $(window).height() - 50, // casi todo el alto
                        draggable: true,
                        resizable: true,       
                        buttons: {
                            "Cerrar": function () {
                                $(this).dialog("close");
                            }
                        }
                       
                    });
                });
                $("#Caccionesficha").prepend($("#validateXml"));

                $(".wf_img").each(function (index) {
                    var ref = $(this).attr("src");
                    $(this).wrap("<a href='" + ref + "'></a>");
                });
            });

            function ValidateXml(path) {
                $.ajax({
                    url: AppConfig.baseUrl + "Core/Workflow/ValidateXml",
                    type: 'post',
                    dataType: "json",
                    data: 'path=' + path,
                    success: function(data) {
                        $("#message").remove();
                        $("#Cencabezadocontenido").prepend(data);
                    }
                });
            }

            function tooltipsterReady(data, origin, continueTooltip) {
                $("#tooltipsterdiv").find('br').remove();
            }

        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  
    <div class="tabs">
    <%=Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%=Html.Tabs(Model.RigthTabsActions, "tabs1")%> 
    </div>    
    
    <div id="tabBasicData" class="tab-content">

     <%Html.Hidden("selectedTab", Model.SelectedTab);%>
    <table class="grid">
        <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, Code")%>:</td>
            <td class="tcolumna2"><strong><%= Model.Item.Code %></strong> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%></td>
        </tr>
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Name") %>:</td>
            <td class="tcolumna2"><%= Model.Item.Name.SingleString %></td>
        </tr> 
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, DateCreated")%>:</td>
            <td class="tcolumna2"><%= Model.Item.DateCreated.ToLocalTime()%></td>
        </tr> 
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, DateModified") %>:</td>
            <td class="tcolumna2"><%= Model.Item.DateModified.ToLocalTime()%></td>
        </tr> 
        <tr>
            <td class="tcolumna1"><%= Html.Resource("Workflow, Entity")%></td>
            <td class="tcolumna2">
                <%= Html.Resource(string.Format("{0},{1}", EntityRegistry.GetModuleName(KnowTypes.WorkflowTypes, Model.Item.EntityName), Model.Item.EntityName))%>
            </td>
        </tr> 
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Workflow, Available") %>:</td>
            <td class="tcolumna2">
                <%= Model.Item.IsAvailable ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>&nbsp;
                <%=Html.HelpTooltip("WorkflowAvailableHelp", 0)%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Workflow, Frozen") %>:</td>
            <td class="tcolumna2">
                <%= Model.Item.IsFrozen ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>&nbsp;
                <%=Html.HelpTooltip("WorkflowFrozenHelp", 0)%>
            </td>
        </tr>
        <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner)) {%>
             <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, protected") %>:</td>
                <td class="tcolumna2"><%= Model.Item.IsProtected ? Html.Resource("Core, yes") : Html.Resource("Core, no") %></td>
             </tr>
        <% } %>
        <tr>
            <td class="tcolumna1">Tipos asociados:</td>
            <% if (Model.Item.EntityTypes.Count > 0)
               {%>
                    <td class="tcolumna2" moredetails="Core/Workflow/GetEntityTypesInfo">
                    <a id="<%=Model.Item.Id%>" href="#"><%=Model.Item.EntityTypes.Count%></a>
             <%}
               else
               { %>
                    <td class="tcolumna2"> (<%= Html.Resource("Core, None") %>)
            <% } %>
              <%=Html.HelpTooltip("WorkflowEntityTypesHelp", 0)%>
            </td>
        </tr>                      
        <% if (!string.IsNullOrEmpty(Model.StatesInfo)){ %>
        <tr>
            <td class="tcolumna1"><%= Html.Resource("Workflow, States") %></td>
            <td><%= Model.StatesInfo %></td>
        </tr>
        <%} %> 
        <% if (!string.IsNullOrEmpty(Model.TransitionsInfo)){ %>
        <tr>
            <td class="tcolumna1"><%= Html.Resource("Workflow, Transitions") %></td>
            <td><%= Model.TransitionsInfo %></td>
        </tr>
        <%} %> 
        <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, ConfigurationFile") %></td>
            <td class="tcolumna2">
                <%        
                if (Model.Item.WorkflowFile != null)
                {%>
                <span id="workflowXmlFile">
                    <%= Html.FileImageActionLink(Model.Item.WorkflowFile, "GetFile", "File", new { id = Model.Item.WorkflowFile.Id, repository = Adapting.Network.NetworkModule.WorkflowRepository })%>
                    <%= Html.ActionLink<FileController>(x => x.GetFile(Model.Item.WorkflowFile.Id.ToString(), Adapting.Network.NetworkModule.WorkflowRepository), Model.Item.WorkflowFile.Name)%>            
                    <% if (Model.HaveBpmnFile)
                       { %>      -     
                    <%= Html.ActionLink("Descargar BPMN", "GetBpmn", new {id = Model.Item.Id}) %>  -  
                         <a href="https://bpmn.io/" target="_blank"><%=Html.Resource("Ver Online BPMN")%></a> - 
                    <%= Html.ActionLink("Editar BPMN", "#", null, new { id = "openBtn" }) %>
                    <%--<button id="openBtn">Ver Online BPMN </button>--%>
                     <!-- Modal -->
                        <div id="PopupBpmn" style="display:none;">
                         <iframe src="https://demo.bpmn.io/" id="iframeWeb"></iframe>        
                        </div>
                     
                    <% } %>
                </span>              
                <%} %>                       
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Label(Model.Item, "Image", Html.Resource("Core, Image"))%>:</td>
            <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, Workflow.ImageSuffix, NetworkModule.WorkflowImagesRepository, string.Empty, string.Empty, "class='wf_img', width='800' height='300'", false)%>
            </td>
        </tr>        
    </table>    
</div> <!-- Fin #tabBasicData --> 

    <% Html.RenderPartial("ViewActions", Model); %>
    
    <%if (Model.Item.WorkflowFile != null)
      {%>
        <%=Html.Button("validateXML", "Validar Xml", HtmlButtonType.Button,
                                            string.Format("onclick=ValidateXml('{0}');", Model.Item.WorkflowFile.Path),
                                            new {id = "validateXml"})%>    
        <%
      }%>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
    <%if (Model.Item.ExternalReport != null) { %>
      <%= Html.DrawExternalReportBox(Model.Item.ExternalReport, Model.Item.Id.ToString()) %>
    <%}%>
</asp:Content>
