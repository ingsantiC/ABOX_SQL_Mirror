<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.MasterListListViewModel>" %>

<%@ Import Namespace="Adapting.Core.Metadata" %>

<%@ Import Namespace="Adapting.Core.Membership" %>

<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
   <%= Html.AddScript( Url.Content("~/Content/Javascript/ListFunctions.js")) %>

   <%using (Html.BeginForm("List", "MasterLists", FormMethod.Get))
      {%>
    <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, "")%>
            <% if (Model.Filter.IsActive)
              { %>
                    <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "resetFilter();location.href='ResetFilter'")%>
             <%} %>
        </fieldset>
    </div>
    <%}%>
    <%using (Html.BeginForm("MultipleDelete", "MasterLists", FormMethod.Post, new { id = "form" }))
      { %>
    <div id="ListContent">
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%= Html.Button("newMasterList", Html.Resource("Core, NewF") + " " + Html.Resource("Core, MasterList").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, MasterLists"), true, false)%>
        <%
            Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                             {
                                 column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                 column.For(p => p.Code).Named(Html.OrderbyLink<MasterList>(Html.Resource("Core, Code"), x => x.Code));
                                 column.For(p => !p.IsProtected || (p.IsProtected && (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || this.ViewContext.HttpContext.User.IsInRole(Role.Partner))) ? Html.EditViewLink(p.Name, "Show", "Edit", "MasterLists", new { Id = p.Id }) : Html.ActionLink(p.Name, "Show", "MasterLists", new { Id = p.Id }, null).ToHtmlString()).Encode(false).Named(Html.OrderbyLink<MasterList>(Html.Resource("Core, Name"), x => x.Name));                                 
                                 column.For(p=> Html.Resource("Core, NumEntity", Html.Resource("Core, Elements"))).Named(Html.Resource("Core, Elements"))
                                     .Action(p =>
                                     {%>
                                    <td>
                                        <a href="<%= Url.Action("List", "MasterListElements", new { masterListId = p.Id }) %>">
                                            <%= p.ListElements.Count %></a>
                                    </td>
                                    <%});
                                 column.For(p => p.IsProtected ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.Resource("Core, Protected"));
                         })
                         .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, MasterLists").ToLower())))
                         .Render(); 
            
        %>
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%= Html.Button("newMasterList", Html.Resource("Core, NewF") + " " + Html.Resource("Core, MasterList").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, MasterLists"), false, false)%>
    </div>
    <%} %>
</asp:Content>


<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
