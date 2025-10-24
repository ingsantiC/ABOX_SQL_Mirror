<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Workflow" %>
<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ServiceFormViewModel>" %>
<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ContentPlaceHolderID="LocationWrapper" ID="CaseFolderLocationContent" runat="server">
   <%-- <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Folder , false) %>
    </div>--%>
    
 <%--   <% Html.RenderPartial("Document", "CaseFolderHeader", Model.Item); %>--%>
</asp:Content>
<asp:Content ContentPlaceHolderID="Head" ID="Header" runat="server">
    <%= Html.Include().Scripts(new[] { "ui.datepicker-es.js", "EditFunctions.js", "TabFunctions.js", "PopupLib.js" }).Join().Compress().Render()%>    
</asp:Content>
<asp:Content ID="OtroEditContent" ContentPlaceHolderID="MainContent" runat="server">
   <%    
   using (Html.BeginForm("Save", "Services", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
   {
    %>
    <%= Html.HiddenFor(x => x.Id) %>   
    
   <%= Html.CustomFieldTabs(Model.Item.EntityType, Model.Item, true) %>
    <% if (!Model.IsNew()) {%>
        <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>  
    <%} %>
    
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
             <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:</td>
                <td class="tcolumna2">           
                    
                        <strong><%= Model.Item.Code %></strong>
                        <%= Html.Hidden("code", Model.Item.Code) %>     
                        <%=Html.ValidationMessage("code")%>
                </td>
            </tr> 
            <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Label(Model.Item, "serviceType", Html.Resource("Archivo,ServiceType")) %>:</td>
                <td>                 
                  
                 <%=Html.ActionLink(Model.Item.EntityType.Name.ToString(),"Show","ServiceTypes",new {Id=Model.Item.EntityType.Id}, new {})%> 
                 <%=Html.Hidden("serviceType",Model.Item.EntityType.Id) %> 
                 
                </td>
            </tr>
            
            <tr>
                    <td class="tcolumna1"><%= Html.Label(Model.Item, "Author", Html.Resource("Document, Author")) %>: </td>
                    <td class="tcolumna2">
                        <%= Model.Item.Autor %>   
                        <%= Html.Hidden("autor", Model.Item.Autor) %>                     
                    </td>
            </tr>

      <%--  <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, DateCreated") %>:</td>
            <td class="tcolumna2"><%= Model.Item.DateCreated.ToLocalTime()  %> </td>
        </tr>
         <tr>
            <td class="tcolumna1"><%= Html.Resource("Core, DateModified") %>:</td>
            <td class="tcolumna2"><%= Model.Item.DateModified.ToLocalTime()  %> </td>
        </tr>--%>
          <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Core, State") %>:
                    </td>       
               
          <% if (Model.IsNew() && Model.InitialStates.Count() > 0)
               { %>
                
                    <td>
                        <% if (Model.InitialStates.Count() == 1)
                            {%>
                                <%= Model.InitialStates.ToList()[0].Text %>
                                <%= Html.Hidden("state", Model.InitialStates.ToList()[0].Value)%>
                            <%}else
                            {%>
                                <%=Html.DropDownList("state", Model.InitialStates)%> 
                            <%}%>
                    </td>
              
                <%}else{ %>
               
                <td>
                        <%=Html.Resource("Workflow, " + Model.Item.WorkflowState).SanitizeWorkflow()%>
                        <%= Html.Hidden("state", Model.Item.WorkflowState)%>

                    </td>
                    <%} %>
             </tr>
             <%if (!Model.IsNew())
               {
                   if (false)
                   { %>
                 <tr>
                    <td class="tcolumna1"><%= Html.Resource("Archivo, InfoDocumentsInService") %>:</td>
                    <td class="tcolumna2"><%= string.Format("{0}/{1}/{2}/{3} ",
                                                  Model.Item.GetDocumentosSolicitados().Count,
                                                  Model.Item.GetDocumentosPrestados().Count,
                                                  Model.Item.GetDocumentosCerrados().Count,
                                                  Model.Item.GetDocumentosRechazados().Count) +
                                              Html.HelpTooltip("spcrDoc", 0, true, "spcrDoc", Html.Resource("Archivo, SPCR")) %>
                    </td>
                </tr>
                <% } %>
                 <tr>
                    <td class="tcolumna1"><%=Html.Resource("Archivo, InfoContainersInService")%>:</td>
                    <td class="tcolumna2"><%=string.Format("{0}/{1}/{2}/{3} ",
                                             Model.Item.GetContenedoresSolicitados().Count,
                                             Model.Item.GetContenedoresPrestados().Count,
                                             Model.Item.GetContenedoresCerrados().Count,
                                             Model.Item.GetContenedoresRechazados().Count) +
                               Html.HelpTooltip("spcrCont", 0, true, "spcrCont", Html.Resource("Archivo, SPCR"))%>
                     </td>
                </tr>
            <%}%>
             <tr>
                    <td class="tcolumna1">
                        <%= Html.Label(Model.Item, "Keywords", Html.Resource("Document, Keywords")) %>:
                    </td>
                    <td class="tcolumna2">                                             
                        <%= Html.ModalPopup<Keyword, Guid>("keywords", Url.Action("ShowKeywordsPopup", "../Document/Keywords"), Html.Resource("Document, Keywords"), Model.Item.Keywords)%>
                        <%= Html.ValidationMessage("keywords") %>
                    </td>
                </tr>    
          <tr>
                <td class="tcolumna1" ><%=Html.Label(Model.Item, "issue", Html.Resource("Archivo, issue"))%>*:</td>
                <td class="tcolumna2" >           
                    <%=Html.TextArea("issue", Model.Item.Name, new { style = "width: 502px" })%>                  
                    <%=Html.ValidationMessage("issue")%>    
                </td>
            </tr>
           
               <%--<tr>
                    <td class="tcolumna1"><%=Html.Resource("Archivo, EntidadProductora")%>:</td>
                    <td class="tcolumna2"><%= Model.Item.Organization%></td>
                </tr>    --%>
          
            <%--<tr> 
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Motivo", Html.Resource("Archivo, Motivo")) %>:</td>
                <td class="tcolumna2">           
                    <%=Html.TextArea("motivo", Model.Item.Motivo ?? "", new {cols=100, rows=10})%>
                    <%=Html.ValidationMessage("motivo")%>
                </td>
            </tr>--%> 
            
        </table>        
    </div>
     <%= Html.CustomFields(Model.Item.EntityType, Model.Item, true)%>
     
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect") %>
        <%= Html.Hidden("selectedTab", Model.SelectedTab)%>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List", "Services")))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"))%>        
     <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "Services")%>
    </div>    

<%} %>
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>