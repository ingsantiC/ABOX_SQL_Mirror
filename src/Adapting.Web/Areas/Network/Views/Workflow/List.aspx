<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Models.Workflow.WorkflowListViewModel>" %>

<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Common.Providers" %>

<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
    <script type="text/javascript">
        function tooltipsterReady(data, origin, continueTooltip) {
            $("#tooltipsterdiv").find('br').remove();
        }
    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <%using (Html.BeginForm("List", "Workflow", FormMethod.Get))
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



 <%using (Html.BeginForm("List", "Workflows", FormMethod.Post, new { id = "form", name = "form" }))
      {%>
    <div id="ListContent">
        <div class="Caccioneslistado">
            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                    <% if (Model.IsNewWorkflowEnabled)
                       { %>
                        <%= Html.Button("newWorkflow", Html.Resource("Core, NewEntity", Html.Resource("Document, Workflow").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                    <%} %>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Workflows"), true, false)%>
        <%
            Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                             {
                                 column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll("ListContent")).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                 column.For(p => p.WorkflowFile != null ? Html.FileImageActionLink(p.WorkflowFile, "GetFile", "File", new { id = p.WorkflowFile.Id, repository = Adapting.Network.NetworkModule.WorkflowRepository }).ToString() : string.Empty).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                                 column.For(p => !p.IsProtected || (p.IsProtected && (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || this.ViewContext.HttpContext.User.IsInRole(Role.Partner)))
                                                  ? Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "Workflow", new { Id = p.Code })
                                                  : Html.ActionLink(p.Name.SingleString, "Show", "Workflow", new { Id = p.Code }, null).ToHtmlString()
                                                  ).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name"));
                                 column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                                 column.For(p => Html.Resource(string.Format("{0},{1}",EntityRegistry.GetModuleName(KnowTypes.WorkflowTypes,p.EntityName),p.EntityName))).Named(Html.OrderbyLink(Html.Resource("Workflow, Entity"),"EntityName"));
                                 column.For(p => p.IsAvailable ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.OrderbyLink(Html.Resource("Workflow, Available"), "Enabled"));
                                 column.For(p => p.IsFrozen ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.OrderbyLink(Html.Resource("Workflow, Frozen"), "Frozen"));
                                 column.For(p => p.EntityTypes.Count > 0 ? "<a href='#' id='" + p.Id + "'>" + p.EntityTypes.Count + "</a>" : Html.Resource("Core, None")).Attributes(new Func<object, object>[] { moredetails => "Core/Workflow/GetEntityTypesInfo" }).Encode(false).Named(Html.Resource("Core, LinkedTypes") + Html.HelpTooltip("WorkflowEntityTypesHelp", 0));
                                 column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                             })
                             .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, Workflows").ToLower())))
                             .Render();
        %>
        <div class="Caccioneslistado">
            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <% if (Model.IsNewWorkflowEnabled)
                       { %>
                        <%= Html.Button("newWorkflow", Html.Resource("Core, NewEntity", Html.Resource("Document, Workflow").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                    <%} %>         
            </div>
        </div>
        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Workflows"), false, false)%>
    </div>
    <%}%>
</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
        <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>