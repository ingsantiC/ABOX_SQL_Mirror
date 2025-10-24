<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ServiceFormViewModel>" %>
<%@ Import Namespace="Adapting.Document.Domain" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">  
    <%= Html.AddScript(
    
                Url.Content("~/Content/Javascript/PopupLib.js"),
                Url.Content("~/Content/Javascript/workflow-tooltip.js"))%>
</asp:Content>

<asp:Content ContentPlaceHolderID="LocationWrapper" ID="CaseFolderLocationContent" runat="server">
    <%--<div id="Ubicacion">
        <label><%= Html.Resource("Document, Location") %>: </label>
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent, false) %>
    </div>--%>

   
</asp:Content>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
<%= Html.AddScript("~/Content/Javascript/TabFunctions.js", Url.Content("~/Content/Javascript/EditFunctions.js"))%>
          
    <%= Html.CustomFieldTabs(Model.Item.EntityType, Model.Item, false) %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>  
    <div id="tabBasicData" class="tab-content" style="overflow:hidden">
        <table class="grid" id="grid1">
         <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, Code")%>:</td>
            <td class="tcolumna2"><strong><%= Model.Item.Code %></strong>
            <%=Html.IdentificationInformationExpander("additionalIdentificationInformation", Model.Item.Id)%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Archivo, ServiceType")%></td>
            <td>
                 <%=Html.ActionLink(Model.Item.EntityType.Name.ToString(),"Show","ServiceTypes",new {Id=Model.Item.EntityType.Code}, new {})%> 
                 
                   
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%= Html.Resource("Archivo, issue") %>:</td>
            <td class="tcolumna2"><%= Model.Item.Name %><%=(Model.Item.IsClosed ? Html.Image(Url.Content("~/Content/Images/closed.png"), "Cerrado") : MvcHtmlString.Empty)%></td>
        </tr>
        <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, State")%>:</td>
            <td class="tcolumna2"><%= Html.Resource("Workflow, " + Model.Item.WorkflowState).SanitizeWorkflow()%></td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Document, Author")%>:</td>
            <td class="tcolumna2"><%= Model.Item.Autor%></td>
        </tr> 
         
        <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, DateCreated") %>:</td>
            <td class="tcolumna2"><%= Model.Item.DateCreated.ToLocalTime()  %> </td>
        </tr>
         <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, DateModified") %>:</td>
            <td class="tcolumna2"><%= Model.Item.DateModified.ToLocalTime()  %> </td>
        </tr>
            <% if (false)
               { %>
         <tr>
            <td class="tcolumna1"><%= Html.Resource("Archivo, InfoDocumentsInService") %>:</td>
            <td class="tcolumna2"><%= string.Format("{0}/{1}/{2}/{3} ",
                                          Model.Item.CountDocumentosSolicitados(),
                                          Model.Item.CountDocumentosPrestados(),
                                          Model.Item.CountDocumentosCerrados(),
                                          Model.Item.CountDocumentosRechazados()) +
                                      Html.HelpTooltip("spcrDoc", 0, true, "spcrDoc", Html.Resource("Archivo, SPCR")) %>
            </td>
        </tr>
            <% } %>
         <tr>
            <td class="tcolumna1"><%= Html.Resource("Archivo, InfoContainersInService")%>:</td>
            <td class="tcolumna2"><%= string.Format("{0}/{1}/{2}/{3} ",
                                  Model.Item.CountContenedoresSolicitados(), 
                                  Model.Item.CountContenedoresPrestados(), 
                                  Model.Item.CountContenedoresCerrados(),
                                  Model.Item.CountContenedoresRechazados()) + 
                                  Html.HelpTooltip("spcrCont", 0, true, "spcrCont", Html.Resource("Archivo, SPCR"))%>
             </td>
        </tr>
        <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, Keywords")%>:</td>
                <td class="tcolumna2">
                    <%
                        foreach (var keyword in Model.Item.Keywords)
                        {%>
                            <%=Html.ActionLink(keyword.Word.ToString(Thread.CurrentThread.CurrentCulture.Name),"Show","Keywords",new {Id=keyword.Id}, new {})%>, 
                        <%} %>
                    
                </td>
        </tr>
    <%--     <tr>
            <td class="tcolumna1"><%=Html.Resource("Archivo, EntidadProductora")%>:</td>
            <td class="tcolumna2"><%= Model.Item.Organization%></td>
        </tr>  --%>
       <%-- <tr>
            <td class="tcolumna1"><%= Html.Resource("Archivo, Motivo")%>:</td>
            <td class="tcolumna2"><%= Model.Item.Motivo %></td>
        </tr>--%>
        
        </table>
        
            
        <%=Html.CustomFeaturedFields(Model.Item.EntityType, Model.Item, false)%>     
    </div>
     <%= Html.CustomFields(Model.Item.EntityType, Model.Item, false) %>     
    
    <% Html.RenderPartial("ViewActions", Model); %>
    
    <% // Formulario necesario para ejecutar acciones relacionadas como Copiar a, o Mover %>
    <%using (Html.BeginForm("View", "Services", FormMethod.Get, new { id = "form", name = "form" }))
       {%>
     <%= Html.Hidden("currentFolder", Model.Item.Id)%>
     <%= Html.Hidden("destinationFolder","") %>   
     <%=Html.Hidden("ids_check",Model.Item.Id)%>  
     <%=Html.Hidden("Code", Model.Item.Code)%>
     <%=Html.Hidden("serviceId", Model.Item.Code)%>
    <%}%>

    <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
    <div id="PopupLink" title="<%= Html.Resource("Document, LinkToCaseFolder") %>"></div>
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>