<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Core.Tasks"%>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ServiceWorkflowFormViewModel>" %>

<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
	<%= Html.AddScript(Url.Content("~/Content/Javascript/TabFunctions.js"),
            Url.Content("~/Content/Javascript/PopupLinkCaseFolderLib.js"),
            Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"),
            Url.Content("~/Content/Javascript/workflow-tooltip.js"))%>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="LocationWrapper" runat="server">           
        <%--<div id="Ubicacion">
            <label><%= Html.Resource("Document, Location") %>: </label>
            <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent, false)%>
        </div>--%>
      <%--  <% Html.RenderPartial("Document", "CaseFolderHeader", Model.Item); %>    --%>            
</asp:Content>

<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">

    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>

<div id="tabBasicData" class="tab-content">
 <%using (Html.BeginForm("View", "ServiceWorkflow", FormMethod.Get, new { id = "form", name = "form" }))
   {%> 
    <%=Html.Hidden("destinationFolder", "")%>
        <%=Html.Hidden("currentFolder", Model.Item.Id)%>
        <%=Html.Hidden("ids_check", Model.Item.Id)%>
        <%=Html.Hidden("Code", Model.Item.Code) %>
           
     <% if (Model.Item != null)
        { %>
     <table class="grid">
        <% if (!string.IsNullOrEmpty(Model.WorkflowName))
           { %>
        <tr>
            <td class="tcolumna1" style="width: 100px;"><%= Html.Resource("Core, Name")%>:</td>
            <td class="tcolumna2">
             <% if (Model.Workflow!= null && Model.Workflow.WorkflowFile != null)
                    { %>
                        <%=Html.ActionLink(Model.Workflow.WorkflowFile.Name, "Show", "Workflow", new { area = "Network", Id = Model.Workflow.Id }, new { })%>
            <% } else { %>
                <%= string.Empty %>
            
            <% } %>
            </td>
        </tr> 
        <%} %> 
        <% if (!string.IsNullOrEmpty(Model.Item.WorkflowState))
           { %>          
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, State")%>:</td>
            <td class="tcolumna2"><strong><%= Html.Resource("Workflow, " + Model.Item.WorkflowState).SanitizeWorkflow()%></strong> <%= Html.ParseDate(Model.Item.WorkflowStateDate.ToLocalTime())%></td>
        </tr> 
        <%} %> 
         <%var taskService = ServiceLocator.Current.GetInstance<ITaskService>();
             if (Model.Item.Id != Guid.Empty && taskService.FindAllTasksQO().Where(x => x.SourceId == Model.Item.Id).RowCount() > 0)
            {%>
         <tr>
            <td class="tcolumna1"><%=Html.Image("~/Content/Images/exportcsv.png")%></td>
            <td class="tcolumna2"><%=Html.ActionLink(Html.Resource("Core, ContentTaskReport"), "List", "Tasks", new { area = "Network", pageSize = 0, showAll = true, state = "AllStates", sourceId = Model.Item.Id.ToString(), orderBy = "DateCreated,true", format ="text/plain"}, new { })%></td>
        </tr>
         <%} %>
      </table> 
     <%} %>
      <br />
          
        <div id="Workflowestados">              
          <% // Diagrama de estados %>                 
          <%= Html.StateBoxes(Url, Model.WorkflowLogs, Model.AvailableWorkflowActions)%>            
       </div>   
         
      <% // Histórico de estados %>
      <%= Html.StateLogs(Model.WorkflowLogs)%>
      
      <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>   
      <div id="PopupLink" title="<%= Html.Resource("Document, LinkToCaseFolder") %>"></div>
               <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
</div>

<% Html.RenderPartial("ViewActions", Model); %>
<%} %>
</asp:Content>


<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
