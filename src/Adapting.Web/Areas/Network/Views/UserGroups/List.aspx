<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Models.Membership" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<UserGroupListViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
    <%using (Html.BeginForm("Search", "Search", FormMethod.Get))
      {%>
    <div id="Busqueda">
        <%=Html.Hidden("module", "Core")%>
        <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = "Network", entity = "UserGroup" });%>
    </div>
    <%}%>
    <%using (Html.BeginForm("List", "UserGroups", FormMethod.Get))
      {%>
    <div id="Filtros">
        <% Html.RenderPartial("ListFilter", Model.Filter); %>
    </div>
    <%}%>
    <%using (Html.BeginForm("MultipleDelete", "UserGroups", FormMethod.Post, new { id = "form" }))
      { %>
    <div id="ListContent">
        <div class="Caccioneslistado">
            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%= Html.Button("newUserGroup", Html.Resource("Core, NewEntity", Html.Resource("Core, UserGroup").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, UserGroups"), true, false)%>
        <%
            Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                             {
                                 column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                 column.For(p => Html.EditViewLink(p.Name, "Show", "Edit", "UserGroups", new { Id = p.Id })).Encode(false)
                                     .Named(Html.OrderbyLink<UserGroup>(Html.Resource("Core, Name"), x => x.Name));
                                 column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                                 column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                                 column.For(p=> Html.Resource("Core, NumEntity", Html.Resource("Core, Users")))
                                      .Action(p =>
                                               {%>
        <td>
            <a href="<%=Url.Action("List", "Users", new { filtered="true", userGroup=p.Id.ToString() }) %>">
                <%= p.GetNotHiddenUsers().Count()%></a>
        </td>
        <%});
                           })
                            .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, UserGroups").ToLower())))
                            .Render();
        %>
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%= Html.Button("newUserGroup", Html.Resource("Core, NewEntity", Html.Resource("Core, UserGroup").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, UserGroups"), false, false)%>
    </div>
    <%} %>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
