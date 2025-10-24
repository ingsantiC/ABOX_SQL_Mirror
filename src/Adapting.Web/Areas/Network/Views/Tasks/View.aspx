<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Web.Models.Tasks.TaskFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Tasks" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>




<asp:Content ID="ContentRoleHead" ContentPlaceHolderID="Head" runat="server">    
    <%= Html.AddScript(Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"))%>
    <script type="text/javascript">
        var redirect = ""
        function ExecuteActionTaskForm(action) {
            if ($('#form').length == 0) {
                $('#tabBasicData').append("<form id='form' action='#'><input id='auditValue' name='auditValue' type='hidden' value=''></form>");
            }
            if (action.includes("CancelTask")) {
                if (confirm('<%=Html.Resource("Core, NotificationToCancelTask")%>')) {
                    $('#form').attr("action", action);
                    $('#PopupMotiveAction').dialog("open");
                }                
            } else {
                SubmitFormAction(action);
            }
        }

        function SubmitFormAction(action) {
            $('#form').attr("action", action);
            $('#form').submit();
        }

        function AddObservation(urlRedi) {
            redirect = urlRedi;
            $('#PopupAddObservation2').dialog("open");
        }

        $(document).ready(function () {

            function LoadPopup() {

                $("#PopupAddObservation2").load(
                    AppConfig.baseUrl + "Core/Tasks/PopupAddObservation",
                    {
                        id: "<%=Model.Item.Id%>",
                        ActionToRedirect: redirect
                    }
                );
            }            

            $("#PopupAddObservation2").dialog({
                bgiframe: true,
                modal: true,
                open: LoadPopup,
                autoOpen: false,
                height: 250,
                width: 300,
                buttons: {
                    Cancelar: function () {
                        $(this).dialog('close');
                    },
                    Continuar: function () {
                        if ($("#observation").val().length < 1) {
                            alert("Debe ser una observacion correcta");
                            return false;
                        }
                        else if ($("#observation").val()[0] == " " && $("#observation").val().length == 1) {

                            alert("Debe ser una observacion correcta");
                            return false;
                        }

                        $('#form').submit();
                    }
                }
            });

        });

    </script>
</asp:Content>
    
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">                
    <%= Html.Hidden("taskId", Model.Item.Id) %>
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="selected"><%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>    
    
    <div id="tabBasicData" class="tab-content">
    
    <table class="grid">
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Name") %>:</td>
            <td class="tcolumna2"><%= Model.Item.Name.SingleString %> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%></td>
        </tr>
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Category") %>:</td>
            <td class="tcolumna2"><%= Model.Item.Category != null ? Model.Item.Category.Name.SingleString : Html.Resource("Core, CategoryNotAsigned") %></td>
        </tr>  
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Priority") %>:</td>
            <td class="tcolumna2"><%= Html.Resource(string.Format("Core, {0}Priority", Model.Item.Priority)) %></td>
        </tr>
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, TaskExpirationDate")%>:</td>
            <td class="tcolumna2"><div><div style="display:inline-block"><%= Html.GetDateAndIconExpired(Model.Item,"dd/MM/yyyy H:mm:ss") %>
           &nbsp; &nbsp;
                    </div>
                <div style="display: inline-block; width: 60px;">
                <%= Html.DrawTaskStateWithSemaphore(Model.Item,false)%>
                    </div>
                </div>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, AlarmDate") %>:</td>
            <td class="tcolumna2"><%=Html.GetDateAndIconAlarm(Model.Item,"dd/MM/yyyy H:mm:ss") %>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Document, Source") %>:</td>
            <td class="tcolumna2"><%=Html.TaskVersionSourceLink(Model.Item, Model.Item.VersionLabel)%></td>
        </tr>
        
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, AssignedTo") %>:</td>
            <td class="tcolumna2">
                <ul>
                     <% foreach (var role in Model.Item.Roles){
                            switch (role.RoleType.Name.ToLower())
                            {
                                case "role":
                                     %><li> <%= role.Name%> (<%= Html.ActionLink(role.Code, "Show", "Roles", new {Id = role.Id, Area = "Network"},new{})%>)</li><%
                                    break;
                                case "user":
                                 %><li> <%= role.Name%> (<%= Html.ActionLink(role.Users[0].Name, "Show", "Users", new {Id = role.Users[0].Id, Area = "Network"},new{})%>)</li><%
                                    break;
                                case "organization":
                                 %><li> <%= role.Name%> (<%= Html.ActionLink(role.Organizations[0].Code, "Show", "Organizations", new {Id = role.Organizations[0].Id, Area = "Network"},new{})%>)</li><%
                                    break;
                            }
                             %>
                        
                    <% } %>
                </ul>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, SupervisorTo") %>:</td>
            <td class="tcolumna2">
                <ul>
                     <% foreach (var role in Model.UsersSupervisor){
                            %>
                                 <li> <%= role.LastName + ", "+role.FirstName%> (<%= Html.ActionLink(role.Name, "Show", "Users", new {Id = role.Id, Area = "Network"},new{})%>)</li>

                    <% } %>
                </ul>
            </td>
        </tr>

        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, DateCreated")%>:</td>
            <td class="tcolumna2">
                <%=Html.ParseDate(Model.Item.DateCreated.ToLocalTime())%>
                <% if (Model.WorkflowSource != null && Model.WorkflowSource.Name != null)
                    { %>
                        <%=string.Format(", <strong>{0}</strong>: {1}",Html.Resource("Core, Workflow"),Html.ActionLink(Model.WorkflowSource.Name.SingleString, "Show", "Workflow", new { area = "Network", Id = Model.WorkflowSource.Id }, new { }))%>
                    <% }%>
                    <% if (Model.UserCreate != null)
                    { %>
                        <%=string.Format(", <strong>{0}</strong>: {1} ({2})", Html.Resource("Core, Author"), Html.ActionLink(Model.UserCreate.FullName, "Show", "Users", new { area = "Network", Id = Model.UserCreate.Id },null),Html.Label(Model.UserCreate.Name))%>
                    <% }%>
            </td>
        </tr>
        <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, Keywords")%>:</td>
                <td class="tcolumna2">
                    <%
                        foreach (var keyword in Model.Item.Keywords)
                        {%>
                            <%=Html.ActionLink(keyword.Word.ToString(),"Show","Keywords",new {Id=keyword.Id, Area = "Document"}, new {})%>, 
                        <%} %>
                    
                </td>
            </tr>     
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Resolved") %>:</td>
            <td class="tcolumna2">
                <%= Model.Item.IsCompleted ? Html.Resource("Core, Yes") : Html.Resource("Core, No") %>
                <%= Model.Item.IsCompleted && Model.Item.CompletedTime.HasValue ? string.Format("  ({0})", Html.ParseDate(Model.Item.CompletedTime.Value.ToLocalTime())) : string.Empty%>
                <%=(Model.UserComplete!=null)?string.Format(" {0}", Html.ActionLink(Model.UserComplete.FullName, "Show", "Users", new { Id = Model.UserComplete.UserName }, null)):string.Empty%> 
            </td>
        </tr> 
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Workflow, Archived") %>:</td>
            <td class="tcolumna2">
                <%= Model.Item.IsArchived ? Html.Resource("Core, Yes") : Html.Resource("Core, No") %>
                <%= Model.Item.IsArchived && Model.Item.ArchivedTime.HasValue ? string.Format("  ({0})", Html.ParseDate(Model.Item.ArchivedTime.Value.ToLocalTime())) : string.Empty%>
                <%=(Model.UserArchive!=null)?string.Format(" {0}", Html.ActionLink(Model.UserArchive.FullName, "Show", "Users", new { Id = Model.UserArchive.UserName }, null)):string.Empty%> 
            </td>
        </tr>  
        <% if (!string.IsNullOrEmpty(Model.Item.SourceCode) && !Model.Item.IsArchived)
           { %>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Workflow, SelfArchivedState")%>:</td>
            <td class="tcolumna2">                
                <%= Model.Item.SelfArchivedState == TaskSelfArchive.Never 
                ? Html.Resource("Workflow, Never") 
                : Model.Item.SelfArchivedState == TaskSelfArchive.OnChangeState || string.IsNullOrEmpty(Model.Item.SelfArchivedState) ? Html.Resource("Workflow, OnChangeState") : string.Format("{0}... {1}", Html.Resource("Workflow, OnSpecificState"), Html.Resource("Workflow, " + Model.Item.SelfArchivedState)) %>
            </td>
        </tr> 
        <%} %>
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, TaskProgress") %>:</td>
            <td class="tcolumna2">
                <%=Model.Item.Progress %>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Observations") %>:</td>
            <td class="tcolumna2"><%= HttpUtility.HtmlDecode(Model.Item.Description.SingleString) %></td>
        </tr>
         <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, AudiTask") %>:</td>
            <td class="tcolumna2"><%= HttpUtility.HtmlDecode(Model.Item.AudiTask) %></td>
        </tr>
        <% if (!string.IsNullOrEmpty(Model.Item.Link)){%>
        <tr>
            <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Link") %>:</td>
            <td class="tcolumna2">
                <a href="<%= Model.Item.Link %>" rel="external"><%= Model.Item.Link %></a>
            </td>
        </tr>
        <%}%>
    </table> 
       </div> <!-- Fin #tabBasicData -->

    <div id="PopupAddObservation2" title="<%= Html.Resource("Core, Observations") %>"></div>

    <div id="PopupMotiveAction" title="<%= Html.Resource("Core, MotiveAction") %>"></div>
        
        <% Html.RenderPartial("ViewActions", Model); %>
        
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
     
     <% if(Model.Item.WorkflowId != null && Model.Item.WorkflowId != Guid.Empty)
         {%>
         <%=Html.DrawRelatedActionBox(Model.ContentLinksRelatedActions)%>
       <%}%>
         
</asp:Content>

