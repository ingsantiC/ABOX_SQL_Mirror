<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Web.Models.Tasks.TasksListViewModel>" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="DocumentFormat.OpenXml.Drawing.Diagrams" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Core.Tasks" %>

  <%= Html.Include().Scripts(new[] { "jquery.tablesorter.min.js" }).Render() %>
<%--<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery.tablesorter/2.31.3/js/jquery.tablesorter.min.js" integrity="sha512-qzgd5cYSZcosqpzpn7zF2ZId8f/8CHmFKZ8j7mU4OUXTNRd5g+ZHBPsgKEwoqxCtdQvExE5LprwwPAgoicguNg==" crossorigin="anonymous" referrerpolicy="no-referrer"></script>--%>
<script type="text/javascript">

    $(document).ready(function () {

        $(".thorder").hover(function () {
            $(".thorder").css("cursor", "pointer");
        });
        const observerOptions = { childList: true, subtree: true };
        let target = document.querySelector("#tablelist");
        let nodeObserver = new MutationObserver(myfunction);
        nodeObserver.observe(target, observerOptions);

        $(".thorder").click(function () {
            $(".deleteClass").removeClass("tablesorter-header");
            $(".deleteClass").removeClass("tablesorter-headerAsc");
            $(".deleteClass").removeClass("tablesorter-headerUnSorted");
        });
    });


    function myfunction() {
        $("#tablelist > .grid > .thorder").tablesorter();
        $(".deleteClass").removeClass("tablesorter-header");
        $(".deleteClass").removeClass("tablesorter-headerAsc");
        $(".deleteClass").removeClass("tablesorter-headerUnSorted");
    }



    function sortTable(n) {

        $("#tablelist > .grid").tablesorter();
    }



</script>


<div id="tablelist">
  
<%Html.Grid(Model.PagedItems)
                                   .Columns(column =>
                                   {
                                       if (Model.IsSelectable)
                                       {
                                           column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll() + Html.Label("countCheckTask", "(0)", new {id = "countCheckTask", style = "display:none"})).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                       }
                                       var listHidden = GlobalSettings.Current.ListMetadataHiddenForTask ?? string.Empty;;

                                       column.For(p =>
                                         Model.IsSupervisor ? (Model.OwnTasks.Contains(p)
                                                             ? (p.IsCompleted
                                                                 ? Html.Image("~/Content/Images/tasksOwn.png", "Tarea realizada")
                                                                 : Html.Image("~/Content/Images/tasks.png", "Tarea pendiente"))
                                                             : Html.Image("~/Content/Images/tasks_off.png", string.Format("Tarea supervisada: {0}", p.IsCompleted ? "Realizada" : "Pendiente")) )
                                                       : (p.IsCompleted
                                                                     ? Html.Image("~/Content/Images/tasksOwn.png", "Tarea realizada")
                                                                     : Html.Image("~/Content/Images/tasks.png", "Tarea pendiente"))).HeaderAttributes(new Hash(style => "width:3%", Class => "deleteClass")).Encode(false).Named("");
                                       if (TaskExtensions.IsShowColumn("Name", listHidden))column.For(p => Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "Tasks", new { Id = p.Id, showAll = Model.ShowAll, supervise = Model.Supervise, Area = "Network" }, Model.CanEdit)).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name")).HeaderAttributes(new Hash(Class => "deleteClass")).Encode(false); 
                                       column.For(p => Html.Image("~/Content/Images/help.png", new { Id = p.Id, Class = "tooltipstered" })).Attributes(new Func<object, object>[] { moredetails => "Core/Tasks/GetTaskRolesInfo" }).HeaderAttributes(new Hash(Class => "deleteClass")).Encode(false);
                                       if (TaskExtensions.IsShowColumn("UserCreator", listHidden))column.For(p => p.UserCreator).Named(Html.OrderbyLink(Html.Resource("Core, Author"), "UserCreator")).HeaderAttributes(new Hash(Class => "deleteClass")).Encode(false);
                                       if (TaskExtensions.IsShowColumn("Priority", listHidden))column.For(p => Html.Resource("Core, " + p.Priority + "Priority")).Named(Html.OrderbyLink(Html.Resource("Core, Priority"), "Priority")).HeaderAttributes(new Hash(Class => "deleteClass"));
                                       if (TaskExtensions.IsShowColumn("Category", listHidden))column.For(p => p.Category != null ? p.Category.Name.SingleString : string.Empty).Named(Html.OrderbyLink(Html.Resource("Core, Category"), "Category")).HeaderAttributes(new Hash(Class => "deleteClass"));
                                       if (TaskExtensions.IsShowColumn("State", listHidden))column.For(p => Html.DrawTaskStateWithSemaphore(p,true)).Named(Html.Resource("Core, State")).HeaderAttributes(new Hash(Class => "deleteClass"));
                                       if (TaskExtensions.IsShowColumn("Progress", listHidden))column.For(p => p.Progress).Named("%").HeaderAttributes(new Hash(Class => "tcolumnapeq deleteClass", scope => "col", style=> "width: 4%;")).Encode(false);
                                       if (TaskExtensions.IsShowColumn("DateCreated", listHidden))column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated")).HeaderAttributes(new Hash(Class => "deleteClass"));
                                       if (TaskExtensions.IsShowColumn("TaskExpirationDate", listHidden))column.For(p => Html.GetDateAndIconExpired(p,"dd/MM/yyyy H:mm")).Named(Html.OrderbyLink(Html.Resource("Core, TaskExpirationDate"), "ExpirationDate")).HeaderAttributes(new Hash(Class => "deleteClass"));
                                       if (TaskExtensions.IsShowColumn("SourceLink", listHidden))column.For(p => !p.SourceController.Equals("Documents") ? MvcHtmlString.Empty : Html.ImageActionLink("~/Content/Images/review.png", Html.Resource("Document, preview"), "ViewAndEditImage", "Documents","", new { id = p.SourceId, version = p.VersionLabel, area = "Document" },new {rel="external"})).HeaderAttributes(new Hash(Class => "deleteClass"));
                                       if (TaskExtensions.IsShowColumn("SourceName", listHidden))column.For(p => string.Format("<span>{0}</span>", Html.TaskVersionSourceLink(p, p.VersionLabel))).Encode(false).Named(Html.Resource("Core, Source")).HeaderAttributes(new Hash(style => "width:18%",Class => "deleteClass"));
                                       if (TaskExtensions.IsShowColumn("SourceDateCreate", listHidden))column.For(p=> p.SourceDateCreate != null ? p.SourceDateCreate.Value.ToLocalTime().ToString() : string.Empty).Named(Html.OrderbyLink(Html.Resource("Core, SourceDateCreate"), "SourceDateCreate")).HeaderAttributes(new Hash(Class => "deleteClass"));
                                       if (TaskExtensions.IsShowColumn("TaskEntityTypeSourceLink", listHidden))column.For(p => string.Format("<span>{0}</span>", Html.TaskEntityTypeSourceLink(p))).Encode(false).Named(Html.Resource("Core, SourceEntityType")).HeaderAttributes(new Hash(style => "width:18%",Class => "deleteClass"));
                                       if (TaskExtensions.IsShowColumn("SourceState", listHidden))column.For(p => Html.Resource("Workflow, " + p.SourceState).SanitizeWorkflow()).Named(Html.Resource("Core, SourceState")).CellCondition(p => !string.IsNullOrEmpty(p.SourceState)).HeaderAttributes(new Hash(Class => "deleteClass"));
                                       if (TaskExtensions.IsShowColumn("TaskSourceFolder", listHidden))column.For(p => Html.TaskSourceFolder(p)).Encode(false).Named(Html.Resource("Core, Folder")).HeaderAttributes(new Hash(Class => "deleteClass"));
                                       if (!string.IsNullOrEmpty(Model.ListMetadataForTask))
                                       {
                                           int count = 0;
                                           foreach (var Metadata in Model.ListMetadataForTask.Split(','))
                                           {
                                               if (!TaskExtensions.IsMetadataContact(Metadata))
                                               {
                                                   column.For(p => string.Format("<span class='order'>{0}</span>", Html.MetadataForTask(p, Metadata))).Encode(false).Named(string.Format("<span style='text-decoration:underline' class='thorder' onclick='sortTable("+count+")'>{0}</span>",Html.NameMetadataForTask(Metadata)));
                                               }
                                               else
                                               {
                                                   switch (count)
                                                   {
                                                       case 0:
                                                           column.For(p=> Html.MetadataContactForTask(p.ContactLinkTypes1,p.ContactLink1)).Attributes(Class => "order").Encode(false).Named(string.Format("<span> <a href='# style='text-decoration:underline' class='thorder' onclick='sortTable("+count+")'>{0}</a></span>",Html.NameMetadataForTask(Metadata)));
                                                           //column.For(p=> Html.MetadataContactForTask(p.ContactLinkTypes1,p.ContactLink1)).Attributes(Class => "order").Encode(false).Named(Html.OrderbyLink(Html.NameMetadataForTask(Metadata), "ContactLink1"));
                                                           break;
                                                       case 1:
                                                           column.For(p=> Html.MetadataContactForTask(p.ContactLinkTypes2,p.ContactLink2)).Attributes(Class => "order").Encode(false).Named(string.Format("<span> <a href='#' style='text-decoration:underline' class='thorder' onclick='sortTable("+count+")'>{0}</a></span>",Html.NameMetadataForTask(Metadata)));
                                                          // column.For(p=> Html.MetadataContactForTask(p.ContactLinkTypes2,p.ContactLink2)).Attributes(Class => "order").Encode(false).Named(Html.OrderbyLink(Html.NameMetadataForTask(Metadata), "ContactLink2"));
                                                           break;
                                                   }

                                               }
                                               count++;
                                           }
                                       }





                                   })
                                   .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoTasks")))
                                   .Render(); %>
</div>

 <%if (GlobalSettings.Current.ReportViewerForTask) {%> 
<div id="DuplicateTable" style="display:none">
  
<%Html.Grid(Model.PagedItems)
                                   .Columns(column =>
                                   {
                
                                       var listHidden = GlobalSettings.Current.ListMetadataHiddenForTask ?? string.Empty;

                                      
                                       if (TaskExtensions.IsShowColumn("SourceCode", listHidden))column.For(p => p.SourceCode).Attributes(Class => "tdhidden").Encode(false).Named(Html.Resource("Core, SourceCode")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                       if (TaskExtensions.IsShowColumn("SourceName", listHidden))column.For(p => string.Format("<span>{0}</span>", p.SourceName)).Attributes(Class => "tdhidden").Encode(false).Named(Html.Resource("Core, SourceName")).HeaderAttributes(new Hash(Class => "hiddenth",style => "width:18%"));
                                        if (TaskExtensions.IsShowColumn("SourceDateCreate", listHidden))column.For(p=> p.SourceDateCreate != null ? p.SourceDateCreate.Value.ToLocalTime().ToString() : string.Empty).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.Resource("Core, SourceDateCreate"), "SourceDateCreate")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                       if (TaskExtensions.IsShowColumn("Category", listHidden))column.For(p => p.Category != null ? p.Category.Name.SingleString : string.Empty).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.Resource("Core, Category"), "Category")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                       if (TaskExtensions.IsShowColumn("SourceState", listHidden))column.For(p => Html.Resource("Workflow, " + p.SourceState).SanitizeWorkflow()).Attributes(Class => "tdhidden").Named(Html.Resource("Core, SourceState")).CellCondition(p => !string.IsNullOrEmpty(p.SourceState)).HeaderAttributes(new Hash(Class => "hiddenth"));
                                       if (!string.IsNullOrEmpty(Model.ListMetadataForTask))
                                       {
                                           int count = 0;
                                           foreach (var Metadata in Model.ListMetadataForTask.Split(','))
                                           {
                                               if (!TaskExtensions.IsMetadataContact(Metadata))
                                               {
                                                   column.For(p => string.Format("<span>{0}</span>", Html.MetadataForTask(p, Metadata))).Attributes(Class => "tdhidden").Encode(false).Named(string.Format("<span style='text-decoration:underline' class='thorder hiddenth' onclick='sortTable("+count+")'>{0}</span>",Html.NameMetadataForTask(Metadata)));
                                               }
                                               else
                                               {
                                                   switch (count)
                                                   {
                                                       case 0:
                                                           column.For(p=> Html.MetadataContactForTask(p.ContactLinkTypes1,p.ContactLink1).Split('(').First()).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.NameMetadataForTask(Metadata))).HeaderAttributes(new Hash(Class => "hiddenth")).Encode(false);
                                                           column.For(p=> Html.MetadataContactForTask(p.ContactLinkTypes1,p.ContactLink1).Split('(').Last().Replace(")","")).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.NameMetadataForTask(Metadata))).HeaderAttributes(new Hash(Class => "hiddenth")).Encode(false);
                                                           break;
                                                       case 1:
                                                           column.For(p=> Html.MetadataContactForTask(p.ContactLinkTypes2,p.ContactLink2).Split('(').First()).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.NameMetadataForTask(Metadata))).HeaderAttributes(new Hash(Class => "hiddenth")).Encode(false);
                                                           column.For(p=> Html.MetadataContactForTask(p.ContactLinkTypes2,p.ContactLink2).Split('(').Last().Replace(")","")).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.NameMetadataForTask(Metadata))).HeaderAttributes(new Hash(Class => "hiddenth")).Encode(false);
                                                           break;
                                                   }

                                               }
                                               count++;
                                           }
                                       }
                                        if (TaskExtensions.IsShowColumn("TaskSourceFolder", listHidden))column.For(p => Html.TaskSourceFolder(p)).Attributes(Class => "tdhidden").Encode(false).Named(Html.Resource("Core, Folder")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                        if (TaskExtensions.IsShowColumn("Priority", listHidden))column.For(p => Html.Resource("Core, " + p.Priority + "Priority")).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.Resource("Core, Priority"), "Priority")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                        if (TaskExtensions.IsShowColumn("Name", listHidden))column.For(p => Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "Tasks", new { Id = p.Id, showAll = Model.ShowAll, supervise = Model.Supervise, Area = "Network" }, Model.CanEdit)).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name")).HeaderAttributes(new Hash(Class => "hiddenth")).Encode(false);  
                                        if (TaskExtensions.IsShowColumn("State", listHidden))column.For(p => Html.DrawTaskStateWithSemaphore(p,true)).Attributes(Class => "tdhidden").Named(Html.Resource("Core, State")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                        if (TaskExtensions.IsShowColumn("DateCreated", listHidden))column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                        if (TaskExtensions.IsShowColumn("UserCreator", listHidden))column.For(p => p.UserCreator).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.Resource("Core, Author"), "UserCreator")).HeaderAttributes(new Hash(Class => "hiddenth")).Encode(false);
                                        if (TaskExtensions.IsShowColumn("DateModified", listHidden))column.For(p => p.DateModified).Attributes(Class => "tdhidden", style=> "display: none;").Encode(false).Named(Html.Resource("Core, DateModified")).HeaderAttributes(new Hash(Class => "hiddenth", style=> "display: none;"));
                                        if (TaskExtensions.IsShowColumn("TaskExpirationDate", listHidden))column.For(p => Html.GetDateAndIconExpired(p,"dd/MM/yyyy H:mm")).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.Resource("Core, TaskExpirationDate"), "ExpirationDate")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                        if (TaskExtensions.IsShowColumn("AlarmDate", listHidden))column.For(p => p.AlarmDate).Attributes(Class => "tdhidden", style=> "display: none;").Encode(false).Named(Html.Resource("Core, AlarmDate")).HeaderAttributes(new Hash(Class => "hiddenth", style=> "display: none;"));
                                        if (TaskExtensions.IsShowColumn("Progress", listHidden))column.For(p => p.Progress).Named("%").Attributes(Class => "tdhidden").HeaderAttributes(new Hash(Class => "tcolumnapeq hiddenth", scope => "col", style=> "width: 4%;")).Encode(false);
                                        if (TaskExtensions.IsShowColumn("Description", listHidden))column.For(p => p.Description.SingleString).Attributes(Class => "tdhidden", style=> "display: none;").Encode(false).Named(Html.Resource("Core, Description")).HeaderAttributes(new Hash(Class => "hiddenth", style=> "display: none;"));
                                        if (TaskExtensions.IsShowColumn("UserArchive", listHidden))column.For(p => p.UserArchive).Attributes(Class => "tdhidden").Encode(false).Named(Html.Resource("Core, UserArchive")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                        if (TaskExtensions.IsShowColumn("TaskEntityTypeSourceLink", listHidden))column.For(p => string.Format("<span>{0}</span>", Html.TaskEntityTypeSourceLink(p))).Attributes(Class => "tdhidden").Encode(false).Named(Html.Resource("Core, SourceEntityType")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                        if (TaskExtensions.IsShowColumn("TransitionName", listHidden))column.For(p => p.TransitionName).Attributes(Class => "tdhidden").Encode(false).Named(Html.Resource("Core, TransitionName")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                        if (TaskExtensions.IsShowColumn("Link", listHidden))column.For(p => p.Link).Attributes(Class => "tdhidden").Encode(false).Named(Html.Resource("Core, Link")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                        if (TaskExtensions.IsShowColumn("IdTask", listHidden))column.For(p => p.Id).Attributes(Class => "tdhidden").Encode(false).Named(Html.Resource("Core, IdTask")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                        if (TaskExtensions.IsShowColumn("SelfArchivedState", listHidden))column.For(p => p.SelfArchivedState ==  TaskSelfArchive.Never ? Html.Resource("Workflow, Never") : p.SelfArchivedState == TaskSelfArchive.OnChangeState ?  Html.Resource("Workflow, OnChangeState") : Html.Resource("Workflow, OnSpecificState")  ).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.Resource("Core, SelfArchivedState"), "SelfArchivedState")).HeaderAttributes(new Hash(Class => "hiddenth")).Encode(false);

                                   })
                                   .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoTasks")))
                                   .Render(); %>
</div>
<%} %>