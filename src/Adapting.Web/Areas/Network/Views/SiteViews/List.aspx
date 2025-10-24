<%@ Import Namespace="Adapting.Core.Portal" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Portal.SiteViewViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
    <%using (Html.BeginForm("List", "SiteViews", FormMethod.Get))
      {%>
    <div id="Filtros">
        <% Html.RenderPartial("ListFilter", Model.Filter); %>
    </div>
    <%}%>
    <%using (Html.BeginForm("MultipleDelete", "SiteViews", FormMethod.Post, new { id = "form" }))
      {%>
    <div id="ListContent">
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                 <% if (HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner) || Model.IsNewSiteEnabled)
                           { %>                
                    <%=Html.Button("newSiteView", Html.Resource("Core, New") + " " + Html.Resource("Core, SiteView").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                <%} %>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, SiteViews"), true, false)%>
        <%
         Html.Grid(Model.SiteViewLists.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
            .Columns(column =>
                     {
                         column.For(p => !p.SiteView.IsProtected || (p.SiteView.IsProtected && (HttpContext.Current.User.IsInRole(Role.SuperUser)))
                             ? Html.CheckThis(p.SiteView.Id) : string.Empty).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                         column.For(p => !p.SiteView.IsProtected || (p.SiteView.IsProtected && (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || this.ViewContext.HttpContext.User.IsInRole(Role.Partner)))
                                               ? Html.EditViewLink(p.SiteView.Name, "Show", "Edit", "SiteViews", new { Id = p.SiteView.Id })
                                               : Html.ActionLink(p.SiteView.Name, "Show", "SiteViews", new { Id = p.SiteView.Id }, null).ToHtmlString()
                                               ).Encode(false).Named(Html.OrderbyLink<SiteView>(Html.Resource("Core, Name"), x => x.Name));
                         column.For(
                             p =>
                             Html.ActionLink(p.SiteView.Menus.Count.ToString(), "List", "Menus",
                                             new {area = "Network", siteView = p.SiteView.Id}, null)).Named(
                                                 Html.Resource("Core, NumEntity", " menús"));
                         column.For(p => p.SiteView.IsDefault ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.Resource("Core, DefaultSiteView") + Html.HelpTooltip("SiteViewNotificationsAlert"));
                         column.For(p => p.SiteView.Domain).Named(Html.Resource("Core, Domain"));
                         column.For(p => "").Action(p =>
        {%>
        <td>
            <a href="<%= p.SiteViewUrl%>" rel="external">
                <%= Html.Resource("Core, GoToSiteView")%></a>
        </td>
        <%});

                         })
                .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, SiteViews").ToLower())))
                .Render();
        %>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, SiteViews"), false, false)%>
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <% if (HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner) || Model.IsNewSiteEnabled)
                   { %>
                    <%=Html.Button("newSiteView", Html.Resource("Core, New") + " " + Html.Resource("Core, SiteView").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                <%} %>
            </div>
        </div>
    </div>
    <%}%>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="SiteViewActionsContent"
    runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
