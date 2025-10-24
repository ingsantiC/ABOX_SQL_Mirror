<%@ Import Namespace="Adapting.Network.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="Adapting.Network.Models.Contents"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<SchemaListViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Common.Interfaces" %>

<script type="text/javascript">
    function tooltipsterReady(data, origin, continueTooltip) {
        $("#tooltipsterdiv").find('br').remove();
    }
</script>

<%
            Html.Grid(Model.Items)
                .Columns(column =>
                             {
                                 column.For(p => p.Position.ToString()).Named("#").Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                 column.For(p => !p.IsProtected || (p.IsProtected && (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || this.ViewContext.HttpContext.User.IsInRole(Role.Partner))) ? Html.CheckThis(p.Id).ToString() : string.Empty).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                 column.For(p => !p.IsProtected || (p.IsProtected && (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || this.ViewContext.HttpContext.User.IsInRole(Role.Partner)))
                                                  ? Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "Schemas", new { Id = p.Id, entity = Model.EntityName })
                                                  : Html.ActionLink(p.Name.SingleString, "Show", "Schemas", new { Id = p.Id, entity = Model.EntityName }, null).ToHtmlString()
                                                  ).Encode(false).Named(Html.Resource("Core, Name"));
                                 column.For(p => p.Code).Encode(false).Named(Html.Resource("Core, Code"));
                                 column.For(p => Html.Resource("Core," + p.Entity)).Encode(false).Named(Html.Resource("Core, Entity"));

                                 column.For(p=> Html.Resource("Core, NumEntity", Html.Resource("Core, Fields")))
                                     .Action(p =>
                                     {%>
        <td>
            <a href="<%= Url.Action("List", "Fields", new { schemaId = p.Id , entity=Model.EntityName }) %>">
                <%= p.Fields.Count %></a>
        </td>
        <%}).Named(Html.Resource("Core, Metadatas"));

                           column.For(p => p.Hidden ? Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No")) : Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes"))).Encode(false).Named(Html.Resource("Document, Visible"));
                           column.For(p => p.Types.Count > 0 ? "<a href='#' id='" + p.Id + "'>" + p.Types.Count + "</a>" : Html.Resource("Core, None")).Attributes(new Func<object, object>[] { moredetails => "Core/Schemas/GetEntityTypesInfo" }).Encode(false).Named(Html.Resource("Core, EntityTypes"));
                           column.For(p => Html.OrderingButtons(p.Id.ToString(), "&entity="+p.Entity, p, Model.Items.Cast<ISortable>())).Encode(false).HeaderAttributes(new Hash(style => "width:15%"));

                       })
                        .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.S("NoSchemas")))
                        .Render();
        %>