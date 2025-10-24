<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<MultipleTransitionModel<Adapting.Archivo.Domain.Service,Guid>>" %>
<div id="ListContent">
    <%
        if (Model.Items != null)
        {%>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Archivo, Services"),true, false)%>
    <div class="Caccioneslistado">
        <div class="Caccionesmultiples">
            <%=Html.Button("RunSelectedTransitions", Html.Resource("Workflow, RunSelectedTransitions"), HtmlButtonType.Button, "javascript:ExecuteTransitions('true');")%>
          <%=Html.Button("RunAllTransitions", Html.Resource("Workflow, RunAllTransitions"), HtmlButtonType.Button, "javascript:ExecuteTransitions('false');")%>
        </div>
        <div class="Caccionesindependientes">
        </div>
    </div>
    <%
        Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
           .Columns(column =>
                    {
                        column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                        column.For(p => Html.EditViewLink(p.Name, "Show", (!p.IsClosed && !p.IsArchived) ? "Edit" : "Show", "Services",
                                                                 new { Id = p.Code })).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"),
                                                                 "Name"));
                        column.For(p => p.EntityType.Name.SingleString).Named(Html.Resource("Core, Type"));
                        column.For(p => Html.Resource("Workflow, " + p.WorkflowState)).Named(Html.Resource("Core, State"));
                        column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));                        
                    })
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Archivo, Services").ToLower())))
           .Render();
    %>
    <div class="Caccioneslistado">
        <div class="Caccionesmultiples">
            <%=Html.Button("RunSelectedTransitions", Html.Resource("Workflow, RunSelectedTransitions"), HtmlButtonType.Button, "javascript:ExecuteTransitions('true');")%>
          <%=Html.Button("RunAllTransitions", Html.Resource("Workflow, RunAllTransitions"), HtmlButtonType.Button, "javascript:ExecuteTransitions('false');")%>
        </div>
        <div class="Caccionesindependientes">
        </div>
    </div>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Archivo, Services"), false, false)%>
    <%  } %>
</div>
<br />
