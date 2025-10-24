<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Core.Tasks"%>

<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<DocumentWorkflowFormViewModel>" %>

<%@ Import Namespace="Adapting.Common.Util" %>

<% if (Model.Item != null)
        { %>
     <table class="grid">
        <% if (!string.IsNullOrEmpty(Model.WorkflowName)){ %>
        <tr>
            <td class="tcolumna1" style="width: 100px;"><%= Html.Resource("Core, Name")%>:</td>
            <td class="tcolumna2">
            
            <% if (Model.Workflow != null && Model.Workflow.WorkflowFile != null)
                    { %>
                        <%=Html.ActionLink(Model.Workflow.WorkflowFile.Name, "Show", "Workflow", new { area = "Network", Id = Model.Workflow.Id }, new { })%>
            <% } else { %>
                <%= string.Empty %>
            
            <% } %>
            
            </td>
        </tr> 
        <%} %> 
        <% if (!string.IsNullOrEmpty(Model.Item.WorkflowState)){ %>          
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
 
      <br />
          
        <div id="Workflowestados">
          <% // Diagrama de estados %>                 
          <%= Html.StateBoxes(Url, Model.WorkflowLogs, Model.AvailableWorkflowActions, Model.Item.Folder.IsClosed, Model.Item.IsDraft) %>            
       </div>   
      <%} %>
      <% // Histórico de estados %>
      <%= Html.StateLogs(Model.WorkflowLogs) %>