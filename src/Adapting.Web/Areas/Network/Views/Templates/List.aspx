<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<TemplateListViewModel>" %>

<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models.Template" %>
<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] { "ListFunctions.js" }).Join().Compress().Render()%>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%using (Html.BeginForm("List", "Templates", FormMethod.Get, new { Id = "formFilter" }))
      {%>
    <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
            <%if (Model.Filter.IsActive)
              {%>
            <%=Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button,"resetFilter();location.href='ResetFilter'")%>
            <%}%>
        </fieldset>
    </div>
    <%}%>
    <%using (Html.BeginForm("MultipleDelete", "Templates", FormMethod.Post, new { id = "form" }))
      { %>
    <div id="ListContent">
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%= Html.Button("newTemplate", Html.Resource("Core, NewF") + " " + Html.Resource("Document, Template").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New",new {type= ((TemplateFilter)Model.Filter).Type }) + "'")%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Templates"), true, false)%>
        <%
        Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
            .Columns(column =>
                         {
                             column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                             column.For(p => Html.EditViewLink(p.Name, "Show", "Edit", "Templates", new { Id = p.Id })).Encode(false)
                                .Named(Html.OrderbyLink(Html.Resource("Document, Template"), "Name"));
                             column.For(p => Html.Resource(p.Code)).Named(Html.OrderbyLink(Html.Resource("Core, Code"), "Code"));
                             column.For(p => Html.Resource(string.Format("Core, {0}", p.Entity))).Named(Html.OrderbyLink(Html.Resource("Core, Entity"), "Entity"));
                             column.For(p => Html.Resource(string.Format("Core, {0}", p.TemplateType))).Named(Html.OrderbyLink(Html.Resource("Core, Type"), "TemplateType"));
                             column.For(p => p.IsDefault ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.Resource("Core, IsDefault"));
                             column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                             column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                         })
                         .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, Templates").ToLower())))
                         .Render(); 
            
        %>
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%= Html.Button("newTemplate", Html.Resource("Core, NewF") + " " + Html.Resource("Document, Template").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New", new { type = ((TemplateFilter)Model.Filter).Type }) + "'")%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Templates"), false, false)%>
    </div>
    <%} %>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
