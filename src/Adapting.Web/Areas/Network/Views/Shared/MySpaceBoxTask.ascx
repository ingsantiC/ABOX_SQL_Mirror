<%@ Import Namespace="Adapting.Core.Tasks" %>
<%@ Import Namespace="Adapting.Core.Web.Models.Tasks" %>
<%@ Import Namespace="Adapting.Network.Models.Search" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network"%>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<HomeDocumentViewModel>" %>
<script>
    $(document).ready(function () {
        $(".Cintroduccionseccion").css({"width":"15%"});
    });
    
</script>
<h2><%= Html.Resource("Core, MyTasks") %></h2>

<div class="Cintroduccionlistado">
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%= Html.ImageActionLink(Html.Theming().Image("mycalendar_logo.png"), Html.Resource("Core, MySchedule"), "Schedule", "Tasks", Html.Resource("Core, MySchedule") , new {area = "Network"}, new { })%>
        </div>
        <div class="datosseccion">
            <div class="nombreseccion">
                <%=Html.ActionLink(Html.Resource("Core, MySchedule"), "Schedule", "Tasks", new {area = "Network"}, new { })%>
            </div>
        </div>
    </div>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%= Html.ImageActionLink(Html.Theming().Image("mypendingtaskshome_logo.png"), Html.Resource("Core, MyTasks"), "Index", "HomeDocument", Html.Resource("Core, MyTasks"), new { selectedTask = (int)MySpaceTaskSelector.MyTaskPending }, new { Class = "miespaciotasklink" })%>
        </div>
        <div class="datosseccion">
            <div class="nombreseccion">
                <%=Html.ActionLink(Html.Resource("Core, MyTasks"), "Index", "HomeDocument", new { selectedTask = (int)MySpaceTaskSelector.MyTaskPending }, new { Class = "miespaciotasklink" })%>
                (<%=Model.UserTaskPendingCount%>)
            </div>
        </div>
    </div>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%= Html.ImageActionLink(Html.Theming().Image("myperformedtasks_logo.png"), Html.Resource("Core, MyCreatedTasks"), "Index", "HomeDocument", Html.Resource("Core, MyCreatedTasks"), new { selectedTask = (int)MySpaceTaskSelector.MyTaskCreate }, new { Class = "miespaciotasklink" })%>
        </div>
        <div class="datosseccion">
            <div class="nombreseccion">
                <%=Html.ActionLink(Html.Resource("Core, MyCreatedTasks"),"Index","HomeDocument",new {selectedTask = (int)MySpaceTaskSelector.MyTaskCreate }, new {Class="miespaciotasklink"}) %>
                (<%=Model.UserTaskCreateCount%>)
            </div>
        </div>
    </div>
    <%if(Model.IsTaskManager)
      {%>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
            <%= Html.ImageActionLink(Html.Theming().Image("mysupervisedtasks_logo.png"),
                                                   Html.Resource("Core, SuperviseTasks"), "Index", "HomeDocument",
                                                   Html.Resource("Core, SuperviseTasks"),
                                                   new {selectedTask = (int) MySpaceTaskSelector.MyTaskSupervise},
                                                   new {Class = "miespaciotasklink"}) %>
        </div>
        <div class="datosseccion">
            <div class="nombreseccion">
                <%= Html.ActionLink(Html.Resource("Core, SuperviseTasks"), "Index", "HomeDocument",
                                              new {selectedTask = (int) MySpaceTaskSelector.MyTaskSupervise},
                                              new {Class = "miespaciotasklink"}) %>
                (<%= Model.UserTasksSuperviseCount %>)
            </div>
        </div>
    </div>
    <% } %>
    <%if (!string.IsNullOrEmpty(this.ViewContext.HttpContext.User.Identity.Name) && ((UserIdentity)this.ViewContext.HttpContext.User.Identity).Photo.HasValue)
                     {%>
    <div class="Cintroduccionseccion">
        <div class="imagenseccion">
             <%=Html.ShowImage(((UserIdentity)this.ViewContext.HttpContext.User.Identity).Photo.Value, NetworkModule.UserPhotoRepository, this.ViewContext.HttpContext.User.Identity.Name)%>    
        </div>
        <div class="datosseccion">
            <div class="nombreseccion">
                <%= Html.ActionLink(Html.Resource("Core, Personalinformation"),"Edit","Account",new { area = "Network", Id = Model.UserInfo }, null) %></li>
            </div>
        </div>
    </div>
    <%} %>
</div>

<div id="miespaciotasklist">
    <%
        switch (Model.SelectedTask)
        {
            case MySpaceTaskSelector.MyTaskCreate: %>
                <h3>
                    <%=Html.Resource("Core, MyCreatedTasks")%></h3>
                <div class="vermasacciones">
                   <%= Html.ActionLink(string.Format("{0}", Html.Resource("Core, MyCreatedTasks")), "List", "Tasks", new { area = "Network",  showAll=true, author = this.ViewContext.HttpContext.User.Identity.Name }, new { Class = "vermas"  })%>
                </div>
                <div id="taskCreateListContent">
                    <% Html.RenderPartial("~/Areas/Network/Views/Shared/TaskGrid.aspx", new TasksListViewModel { PagedItems = Model.UserTasksCreatePaged, ListInfo = Model.TaskCreateListInfo, IsSelectable = false });%>
                    <%=Html.ExtendedPager(Model.UserTasksCreatePaged, Html.Resource("Core, MyCreatedTasks"), true, false,"taskCreate")%>
                </div>
                <%break;
             case MySpaceTaskSelector.MyTaskPending:%>
                    <h3>
                    <%=Html.Resource("Core, MyTasks")%></h3>
                <div class="vermasacciones">
                    <%= Html.ActionLink(string.Format("{0}", Html.Resource("Core, MyTasks")), "List", "Tasks", new {area = "Network",  state = TaskState.PendingNotArchived}, new {  Class = "vermas" })%>
                </div>
                <div id="taskPendingListContent">
                    <% Html.RenderPartial("~/Areas/Network/Views/Shared/TaskGrid.aspx", new TasksListViewModel { PagedItems = Model.UserTasksPendingPaged, ListInfo = Model.TaskPendingListInfo, IsSelectable = false });%>
                    <%=Html.ExtendedPager(Model.UserTasksPendingPaged, Html.Resource("Core, MyTasks"), true, false,"taskPending")%>
                </div>
                <%break;
                  
                  case MySpaceTaskSelector.MyTaskSupervise:%>
                    <h3>
                    <%=Html.Resource("Core, SuperviseTasks")%></h3>
                <div class="vermasacciones">
                    <%= Html.ActionLink(string.Format("{0}", Html.Resource("Core, SuperviseTasks")), "List", "Tasks", new { area = "Network", supervise = "true" }, new {  Class = "vermas" })%>
                </div>
                <div id="taskSuperviceListContent">
                    <% Html.RenderPartial("~/Areas/Network/Views/Shared/TaskGrid.aspx", new TasksListViewModel { PagedItems = Model.UserTasksSupervisePaged, ListInfo = Model.TaskSuperviseListInfo, IsSelectable = false });%>
                    <%=Html.ExtendedPager(Model.UserTasksSupervisePaged, Html.Resource("Core, MyTasks"), true, false,"taskSupervice")%>
                </div>
                <%break;
            } %>
</div>
