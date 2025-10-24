<%@ Import Namespace="Adapting.Network.Controllers"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Web.Models.Tasks.TaskFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Core.Tasks" %>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Core.Contents" %>


<asp:Content ID="ContentRoleHead" ContentPlaceHolderID="Head" runat="server">    
    <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"), 
    Url.Content("~/Content/Javascript/PopupLib.js"), 
    Url.Content("~/Content/Javascript/ListFunctions.js"),
    Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"))%>
    
    <script type="text/javascript">
        var redirectP = ""
        $(document).ready(function () {
            

            $('#showMoreLink').on("click", function () {
                $("#hidden").toggle();
            })


            // Ocultamos la opción de auto-archivado, si está ya archivada o no está asociada a un contenido
            if ($("#isArchived").is(':checked') || $("#sourceCode").val() == "") {
                $("#trSelfArchivedState").hide();
            }

            $("#isArchived").click(function () {
                if ($("#sourceCode").val() != "") {
                    $("#trSelfArchivedState").toggle();
                }
            });


            if ($('input[name=selfArchivedOption]:checked').val() != "[Never]" && $('input[name=selfArchivedOption]:checked').val() != "[OnChangeState]") {
                $("#tbSelfArchivedState").show();
            }

            validateSelfArchivedState('<%=Model.Item.Category != null ? Model.Item.Category.Id.ToString() : string.Empty%>');
            $("#category").change(function () {
                validateSelfArchivedState($(this).children("option:selected").val());
            });

            function LoadPopup() {

                $("#PopupAddObservation2").load(
                    AppConfig.baseUrl + "Core/Tasks/PopupAddObservation",
                    {
                        id: "<%=Model.Item.Id%>",
                        ActionToRedirect: redirectP
                    }
                );
            }            

            $("#PopupAddObservation2").dialog({
                bgiframe: true,
                modal: true,
                open: LoadPopup,
                autoOpen: false,
                height: 250,
                width: 300
            });});

        function AddObservation(urlRedi) {
            redirectP = urlRedi;
            $('#PopupAddObservation2').dialog("open");
        }

        function redirect(saveAndContinue) {            

            var url = '<%=ViewContext.RequestContext.HttpContext.Request.Url.AbsoluteUri%>';
            
            var protocol = url.split('/')[0];
            var host = url.split('/')[2];
            var path = url.split('/')[3];

            var siteViewMode = '<%=GlobalSettings.Current.SiteViewMode%>';
            
            switch ('<%=Model.ComeFrom%>') {

                case "document":

                    if (siteViewMode.toLowerCase() == "domain") {
                        var docPath = "/Document/Documents/Show/";
                    }
                    else {
                        var docPath = "/" + path + "/Document/Documents/Show/";
                    }

                    var completeDocPath = protocol + "//" + host + docPath + '<%=Model.Item.SourceId%>';                    
                    if (!saveAndContinue) $("#actionToRedirect").val(completeDocPath);
                    
                    $("#form").submit();
                    break;

                case "caseFolder":

                    if (siteViewMode.toLowerCase() == "domain") {
                        var csPath = "/Document/CaseFolders/Show/";
                    }
                    else {
                        var csPath = "/" + path + "/Document/CaseFolders/Show/";
                    }

                    var completeCsPath = protocol + "//" + host + csPath + '<%=Model.Item.SourceId%>';
                    if (!saveAndContinue) $("#actionToRedirect").val(completeCsPath);
                    $("#form").submit();
                    break;

                default:
                    if (!saveAndContinue) saveCloseMethod('<%=Model.IsNew() || this.User.Identity.Name == Model.Item.UserCreator ? Url.Action("List",new { showAll= "True", author = this.User.Identity.Name }) : Url.Action("List")%>');
                    $("#form").submit();
                    break;
            }
        }

        function validate(saveAndContinue) {
            var SourceCode = "<%=Model.Item.SourceCode%>";
            if (SourceCode && $("#hUsers").val().split(",").length > 50) {
                if (!confirm("<%=Html.Resource("Messages, UserLimitExceededForATask")%>")) return false;
            }
            var oldAction = $("#form").attr("action");
            $.ajax({
               type: "POST",
               url: oldAction.replace(/SaveNew$/, "ValidateTask").replace(/Save$/, "ValidateTask").replace(/SaveException$/, "ValidateTask"),
               data: $("#form").serialize(), // serializes the form's elements.
               success: function(data)
               {
                   if (data && data.error == true) {
                       var r = confirm(data.reason);
                       if (r) redirect(saveAndContinue);
                   } else {
                       redirect(saveAndContinue);
                   }
               }
            });
        }

        function validateSelfArchivedState(idCategory) {
            var idDefault = '<%=Model.Categories.FirstOrDefault(x=>x.Code.ToLower() == "default") != null ?  Model.Categories.FirstOrDefault(x=>x.Code.ToLower() == "default").Id.ToString() : string.Empty%>';
            if ('<%=Model.Item.SelfArchivedState%>' == '') {
                $("[name=selfArchivedOption]").removeAttr('checked');
                if ('<%=Model.IsNew()%>' == 'True' || idCategory == idDefault) {
                    $("#selfArchivedOption[value='[Never]']").attr("checked", "checked");
                } else {
                    $("#selfArchivedOption[value='[OnChangeState]']").attr("checked", "checked");
                }
            }            
        }

        function ExecuteActionTaskForm(action) {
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

    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<%  var exception = this.RouteData.Values["Exception"]; var AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
    using (Html.BeginForm(exception != null && exception.ToString() == "true" ? "SaveException" : Model.IsNew() ? "SaveNew" : "Save", ViewContext.RouteData.GetRequiredString("controller"), FormMethod.Post , new {id="form"} ))
    {%>
    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Hidden("sourceController", Model.Item.SourceController) %>
    <%= Html.Hidden("sourceArea", Model.Item.SourceArea) %>
    <%= Html.Hidden("sourceId", Model.Item.SourceId) %>
    <%= Html.Hidden("sourceCode", Model.Item.SourceCode) %>
    <%= Html.Hidden("workflowId", Model.Item.WorkflowId) %>
    <%= Html.Hidden("showAll", Model.ShowAll) %>
    <%= Html.Hidden("versionLabel", Model.Item.VersionLabel) %>
    <%= Html.Hidden("auditValue") %>


<div style="display:none;">
                            <%if (!Model.IsNew() && !Model.IsSupervisorOrIsCurrentTaskCreator)
{%>
    <%=Html.Hidden("category", Model.Item.Category != null ? Model.Item.Category.Id.ToString() : string.Empty) %>
    <%if (!(exception != null && exception.ToString() == "true"))
                                  { %>
    <%
    Html.RenderAction("CreateLocalizationPopup", "Dialogs",
                      new
                      {
                          area = "Network",
                          labelName = "name",
                          value = Model.Item.Name ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""),
                          cultures = GlobalSettings.Current.AvailableCultures,
                          hideOtherCultures = false
                      });%>

                          <%=Html.Hidden("priority", Model.Item.Priority) %>
                          <%=Html.Hidden("expirationDate", (Model.Item.ExpirationDate != null) ? Model.Item.ExpirationDate.Value.ToLocalTime() : Model.Item.ExpirationDate)%>
<%
        }
}%>
</div>

    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="selected"><%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>
    
    <div id="tabBasicData" class="tab-content">    
        <table class="grid" >
                    <%if (Model.IsNew() ||  Model.IsSupervisorOrIsCurrentTaskCreator || (exception != null && exception.ToString() == "true"))
{%>
            <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Label(Model.Item, "Name.SingleString", Html.Resource("Core, Name"))%> *:</td>
                <td class="tcolumna2">
                    <%
    Html.RenderAction("CreateLocalizationPopup", "Dialogs",
                      new
                          {
                              area = "Network",
                              labelName = "name",
                              value = Model.Item.Name ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""),
                              cultures = GlobalSettings.Current.AvailableCultures,
                              hideOtherCultures = false
                          });%>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>

            <%if (Model.Categories.Count > 0 && (Model.IsNew() ||  Model.IsSupervisorOrIsCurrentTaskCreator))
            {%>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Label(Model.Categories, "Name", Html.Resource("News, Categories"))%>
                    </td>
                    <td class="tcolumna2">                     
                            <%=Html.DropDownList("category",new SelectList(Model.Categories,"Id","Name.SingleString",Model.Item.Category != null ? Model.Item.Category.Id.ToString(): Model.IsNew() && Model.Categories.FirstOrDefault(x=>x.Code.ToLower() == "default") != null ?  Model.Categories.FirstOrDefault(x=>x.Code.ToLower() == "default").Id.ToString() : string.Empty),"Seleccione una categoría") %>
                            <br />
                        <%=Html.ValidationMessage("category")%>
                    </td>
                </tr>
            <%}else{%>
            <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Core, Category")%>:
                    </td>
                    <td class="tcolumna2">                     
                        <%=Model.Item.Category != null ? Model.Item.Category.Name.SingleString : Html.Resource("Core, CategoryNotAsigned") %>
                    </td>
                </tr>
            <%} %>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Priority", Html.Resource("Core, Priority")) %>:</td>
                <td class="tcolumna2">                   
                   <%= Html.DropDownList("priority", Model.Priorities, Model.Item.Priority) %>                   
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "ExpirationDate", Html.Resource("Core, TaskExpirationDate"))%>:</td>
                <td class="tcolumna2">
                    <%=Html.DateTimePicker("expirationDate", (Model.Item.ExpirationDate != null) ? Model.Item.ExpirationDate.Value.ToLocalTime() : Model.Item.ExpirationDate)%>
                    &nbsp;(<a href="#" onclick="$('#expirationDate').val('');$('#alarmDate').val('');"><%= Html.Resource("Core, Delete") %></a>)
                    <%=Html.ValidationMessage("expirationDate")%>
                </td>
            </tr>
<%}%>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "AlarmDate", Html.Resource("Core, AlarmDate")) %>:</td>
                <td class="tcolumna2">
                    <%=Html.DateTimePicker("alarmDate", (Model.Item.AlarmDate != null) ? Model.Item.AlarmDate.Value.ToLocalTime() : Model.Item.AlarmDate)%>
                    <%=Html.ValidationMessage("alarmDate")%>
                </td>
            </tr>
            
                <tr>
                    <td class="tcolumna1" style="width:100px;"><%=Html.Label(Model.Item, "SourceCode", Html.Resource("Core, Source"))%>:</td>
                    <td class="tcolumna2"><%= string.IsNullOrEmpty(Model.Item.SourceCode) ? string.Empty : Html.TaskVersionSourceLink(Model.Item, Model.Item.VersionLabel)%></td>
              </tr>
 
               <tr <%=((Model.IsNew() || Model.IsSupervisorOrIsCurrentTaskCreator || (exception != null && exception.ToString() == "true"))?"":"style='display:none;'")%>>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Roles", Html.Resource("Core, AssignedTo"))%>
                </td>
                <td class="tcolumna2">
                <%if (!Model.HideRoles)
                    {%>
                    <span>
                        <%=Html.Resource("Core, Users")%>: 
                        <%=Html.ModalPopup<User, Guid>("hUsers", Url.Action("ShowPopupUsers", "Users", null),
                                                            Html.Resource("Core, users"),
                                                            Model.Users != null
                                                                ? Model.Users.Where(x => !x.Hidden)
                                                                : new List<User>(), DialogTypeResult.Label)%>
                     <a href="#1" id="showMoreLink">Ver mas opciones...</a>
                     </span>
                    <div id="hidden" style="display:none">
                        <%if (!Model.HideUsers)
                          {%>
                          <span>
                               <%=Html.Resource("Core, Roles")%>: 
                               <%=Html.ModalPopup<Role, Guid>("roles", Url.Action("ShowPopupRoles", "Roles", null),
                                                          Html.Resource("Core, roles"),
                                                          Model.Item.Roles != null
                                                              ? Model.Item.Roles.Where(x => !x.Hidden)
                                                                : new List<Role>())%>
                          </span>
                          <br />
                         <%}%>                       
                     <%}%>                       
                     <%if (!Model.HideOrganizations)
                        {%>                  
                        <span>
                            <%=Html.Resource("Core, Organizations")%>: 
                            <%=Html.ModalPopup<Organization, Guid>("hOrganizations",Url.Action("ShowPopupOrganizations", "Organizations"),
                                                                      Html.Resource("Core, organizations"),
                                                                    Model.Organizations ?? new List<Organization>())%>
                        </span>
                    </div>    
                 <%}%>  
                <%=Html.ValidationMessage("roles")%>
                </td>
            </tr>
            <!------------------------------------------------------------------------------------------------------------------------->
            <tr <%=((Model.IsNew() || Model.IsSupervisorOrIsCurrentTaskCreator || (exception != null && exception.ToString() == "true"))?"":"style='display:none;'")%>>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "SUser", Html.Resource("Core, SupervisorTo"))%>
                </td>
                <td class="tcolumna2">
                <%              
                if (!Model.HideUsers)
                {%>
                    <%=Html.Resource("Core, Users")%>: 
                    <%=Html.ModalPopup<User, Guid>("hUsersp", Url.Action("ShowPopupUsers", "Users", new {LabelName = "hUsersp"}),
                                                        Html.Resource("Core, users"),
                                                        Model.UsersSupervisor != null
                                                            ? Model.UsersSupervisor.Where(x => !x.Hidden)
                                                            : new List<User>(), DialogTypeResult.Label)%>
                   
                <%}%>       
                </td>
            </tr>
             <!------------------------------------------------------------------------------------------------------------------------->
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Keywords", Html.Resource("Document, Keywords")) %>
                </td>
                <td class="tcolumna2">                                             
                        <%= Html.ModalPopup<KeywordNetwork, Guid>("keywords", Url.Action("ShowKeywordsPopup", "KeywordsNetwork", new { entityTypeCode = Model.Item.VersionLabel}), Html.Resource("Document, Keywords"), Model.Item.Keywords != null ? Model.Item.Keywords : new List<KeywordNetwork>(), DialogTypeResult.Label)%>
                        <%= Html.ValidationMessage("KeywordsNetwork") %>
                    </td>
                <%--<td class="tcolumna2">                                             
                        <%= Html.ModalPopup<Keyword, Guid>("keywords", Url.Action("ShowKeywordsPopup", "Keywords", new { entityTypeCode = Model.Item.EntityType.Code}), Html.Resource("Document, Keywords"), Model.Item.Keywords)%>
                        <%= Html.ValidationMessage("keywords") %>
                    </td>--%>
            </tr>
            <%
    if (!Model.IsNew())
    {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "IsCompleted", Html.Resource("Core, Resolved"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("IsCompleted", Model.Item.IsCompleted)%>                    
                    <%=Model.Item.IsCompleted && Model.Item.CompletedTime.HasValue
                              ? string.Format(" ({0})", Model.Item.CompletedTime.Value.ToLocalTime())
                              : string.Empty%>
                    <%=Html.ValidationMessage("IsCompleted")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Progress", Html.Resource("Core, TaskProgress"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.DropDownList("progress", Model.ProgressValues)%>
                </td>
            </tr>
             <tr <%=((Model.IsSupervisorOrIsCurrentTaskCreator || (exception != null && exception.ToString() == "true"))?"":"style='display:none;'")%>>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "IsArchived", Html.Resource("Workflow, Archived"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("isArchived", Model.Item.IsArchived)%> 
                    <%=Model.Item.IsArchived && Model.Item.ArchivedTime.HasValue
                          ? string.Format(" ({0})", Model.Item.ArchivedTime.Value.ToLocalTime())
                          : string.Empty%>
                    <%=Html.ValidationMessage("isArchived")%>
                </td>
            </tr>

            <%
    }%>

            <tr  id="trSelfArchivedState" <%=((Model.IsNew() || Model.IsSupervisorOrIsCurrentTaskCreator || (exception != null && exception.ToString() == "true"))?"":"style='display:none;'")%>>
                <td class="tcolumna1">
                    <%=Html.Resource("Workflow, SelfArchivedState")%>:
                </td>
                <td class="tcolumna2">                
                    <%=Html.RadioButton("selfArchivedOption", TaskSelfArchive.Never,
                                       Model.Item.SelfArchivedState == TaskSelfArchive.Never)%> <%=Html.Resource("Workflow, Never")%> <br />
                    <%=Html.RadioButton("selfArchivedOption", TaskSelfArchive.OnChangeState,
                                       Model.Item.SelfArchivedState == TaskSelfArchive.OnChangeState ||
                                       string.IsNullOrEmpty(Model.Item.SelfArchivedState))%> <%=Html.Resource("Workflow, OnChangeState")%> <br />
                    <%=Html.RadioButton("selfArchivedOption", TaskSelfArchive.OnSpecificState,
                                       !string.IsNullOrEmpty(Model.Item.SelfArchivedState) &&
                                       Model.Item.SelfArchivedState != TaskSelfArchive.Never &&
                                       Model.Item.SelfArchivedState != TaskSelfArchive.OnChangeState,
                                       new {id = "ckSelfArchivedState"})%> <%=Html.Resource("Workflow, OnSpecificState")%>... 
                   <%
    if (Model.SelectListStates != null)
    {%>
                    <span id="tbSelfArchivedState">
                        <%=Html.DropDownList("selfArchivedStates", Model.SelectListStates)%>
                        <%
        //= Html.TextBox("selfArchivedStates", Model.Item.SelfArchivedState != TaskSelfArchive.Never && Model.Item.SelfArchivedState != TaskSelfArchive.OnChangeState ? Model.Item.SelfArchivedState : string.Empty) %>
                        <% //= Html.HelpTooltip("OnSpecificStateHelp", 0)%>
                        <%=Html.ValidationMessage("selfArchivedStates")%>
                    </span>
                    <%
    }%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Description", Html.Resource("Core, observations")) %>:</td>
                <td class="tcolumna2">
                    <label id="readOnlyDescription2"><%=Model.Item.Description != null ? HttpUtility.HtmlDecode(Model.Item.Description.ToString()) : string.Empty%></label><br />
                    <%=Html.Hidden("readOnlyDescription", Model.Item.Description != null ? Model.Item.Description.ToString() : string.Empty)%>
                    <%=Html.TextArea("description", string.Empty, new{cols=80})%>
                    <%=Html.ValidationMessage("description")%><br />
                                            <%if (Model.IsSupervisorOrIsCurrentTaskCreator)
{%>
                    <a href="#" onclick="$('#readOnlyDescription').val('');$('#readOnlyDescription2').remove();">Borrar observaciones</a>
                    <%
}%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Link", Html.Resource("Core, Link"))%>
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("Link", Model.Item.Link, new { size = "85", maxlength = "254", style = "margin: 0px"} ) %>
                    <%=Html.ValidationMessage("Link")%>
                </td>
            </tr>
            
        </table> 
    </div>        
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <p style="padding-right: 40px;<%=(AuthorizationService.CheckAccess(this.User, new[] { "Task_Notify" }) ? "display: inline-block;" : "display:none;")%>">
            <strong><%=Html.Resource("Core, Notify")%></strong> 
            <input id="NotifyRecipients" name="NotifyRecipients" type="checkbox" value="true" <%=Model.IsNew() && AuthorizationService.CheckAccess(this.User, new[] { "Task_Notify" }) ? "checked" : ""%>>
        </p>        
        <p style="<%=Model.IsNew() ? "display: inline-block;" : "display:none;"%>">            
            <strong><%=Html.Resource("Core, MultipleTasks")%></strong> 
            <input id="MultipleTasks" name="MultipleTasks" type="checkbox" value="true" <%=Model.IsNew() ? "checked" : ""%>>
            <%= Html.HelpTooltip(Html.Resource("Core,MultipleTasksHelp"), 0, false,"helpFieldHelp2",Html.Resource("Core,MultipleTasksHelp"))%>
        </p>
          <p style="<%=Model.IsNew() ? "display: inline-block;" : "display:none;"%>">            
            <strong><%=Html.Resource("Core, assignPermission")%></strong> 
            <input id="assignPermission" name="assignPermission" type="checkbox" value="true" <%=Model.IsNew() ? "checked" : ""%>>
            <%= Html.HelpTooltip(Html.Resource("Core,assignPermissionHelp"), 0, false,"helpFieldHelp2",Html.Resource("Core,assignPermissionHelp"))%>
        </p>
        <br />
        <%= Html.Hidden("actionToRedirect", "") %>
        <!--%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:test();saveCloseMethod(\'{0}\');", Url.Action("List")))%-->
        <%= Html.SubmitButton("saveCloseButton", Html.Resource("Core, Save"), new { onclick = "javaScript:validate(); return false;" })%>
        <%
            if (AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Task_Edit" })) {%>                
                <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"), new { onclick = "javaScript:validate(true); return false;" }) %>
           <% } %>    
	    
        <%if (!Model.IsNew())
            { %>
        <%= Html.ActionLink(Html.Resource("Core,ViewTask"), "Show", new { id = Model.Item.Id }) %>
        <%} %>

        <%= Html.ActionLink<TasksController>(x => x.List(null),Html.Resource("Core,Cancel")) %>
    </div>    
        
<%} %>
    <div id="PopupUsers" title="Users"></div>
    <div id="PopupMotiveAction" title="<%= Html.Resource("Core, MotiveAction") %>"></div>
    <div id="PopupAddObservation2" title="<%= Html.Resource("Core, Observations") %>"></div>
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
     
     <% if(Model.Item.WorkflowId != null && Model.Item.WorkflowId != Guid.Empty)
         {%>
         <%=Html.DrawRelatedActionBox(Model.ContentLinksRelatedActions)%>
       <%}%>
         
</asp:Content>