<%@ Import Namespace="Adapting.Network.Models.Membership" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<RoleListViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="System.Net" %>

<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">   
        <%= Html.AddScript( Url.Content("~/Content/Javascript/ListFunctions.js")) %>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
   
   <%using (Html.BeginForm("Search", "Search", FormMethod.Get))
      {%>
    <div id="Busqueda">
         <%=Html.Hidden("module", "Core")%>
         <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = "Network", entity = "Role" });%>    </div>
    <%}%>
    <%using (Html.BeginForm("List", "Roles", FormMethod.Get))
      {%>
    <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, "")%>
            <% if (Model.Filter.IsActive)
              { %>
                    <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='{0}'", Url.Action("ResetFilter", new { paseSize = Model.ListInfo.PageSize})))%>
             <%} %>
        </fieldset>
    </div>
    <%}%>
    <%using (Html.BeginForm("MultipleDelete", "Roles", FormMethod.Post, new { id = "form" }))
      { %>
    <div id="ListContent">
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%= Html.Button("newRole", Html.Resource("Core, NewEntity", Html.Resource("Core, Role").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Roles"), true, false)%>
        <%
            Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                             {
                                 column.For(p => p.IsProtected ? string.Empty : Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                 column.For(p => p.IsProtected && !User.IsInRole(Role.Partner) && !User.IsInRole(Role.SuperUser) ? Html.ActionLink(p.Name, "Show", "Roles", new { Id = p.Code }, null).ToHtmlString() : Html.EditViewLink(p.Name, "Show", "Edit", "Roles", new { Id = p.Code })).Encode(false).Named(Html.OrderbyLink<Role>(Html.Resource("Core, Name"), x => x.Name));
                                 column.For(p => p.Code).Named(Html.OrderbyLink(Html.Resource("Core, Code"), "Code"));                                 
                                 column.For(
                                     p =>
                                     Html.ActionLink(p.GetNotHiddenUsers().Count().ToString(), "List", "Users",
                                                     new {filtered = "true", role = p.Code, state="all"}, null)).Named(
                                     Html.Resource("Core, NumEntity", Html.Resource("Core, Users"))).Encode(false).CellCondition(
                                     x => x.Code != Role.Registered && x.Code != Role.All);
                                 if(GlobalSettings.Current.HasUserTypes)
                                 {
                                     column.For(p => p.UserTypes).Named(Html.Resource("Core, Type"));
                                 }
                         })
                         .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, Roles").ToLower())))
                         .Render(); 
            
        %>
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%= Html.Button("newRole", Html.Resource("Core, NewEntity", Html.Resource("Core, Role").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Roles"), false, false)%>
    </div>
    <%} %>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
