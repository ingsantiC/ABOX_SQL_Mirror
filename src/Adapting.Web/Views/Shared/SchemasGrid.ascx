<%@ Import Namespace="Adapting.Network.Web.Models.Contents"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax"%>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<SchemaViewModel>" %>
<%
    
    Html.Grid(Model.Schemas.OrderBy(x=>x.Position).ToList().AsPagination(Model.ListInfo.Page,Model.ListInfo.PageSize))
        .Columns(column =>
                     {
                         column.For(p => p.Position.ToString()).Named("#").Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq")); ;
                         column.For(p => Model.OwnSchemas.Contains(p) ? Html.CheckThis(p.Id).ToString(): string.Empty).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));                                         
                         column.For(p => Html.ActionLink(p.Name.SingleString, "Show", "Schemas", new { id = p.Id, area="Network"}, null)).Encode(false).Named(Html.Resource("Core, Schema"));
                         column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                         column.For(p => p.Position).Named(Html.Resource("Core, Order"));
                         column.For(p=> Html.Resource("Core, NumEntity", Html.Resource("Core, Fields")))
                                             .Action(p =>
                                                  {%>
            <td>
                <a href="<%= Url.Action("List", "Fields", new { schemaId = p.Id, entity=Model.EntityName, area="Network"}) %>">
                    <%= p.Fields.Count %></a>
            </td>
            <%}).Named(Html.Resource("Core, NumFields"));
                         
                     })
        
        .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", "No existen esquemas para este tipo"))
                     .Render();
%>
<%=Html.ExtendedPager(Model.Schemas.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Schemas"), false, false)%>
