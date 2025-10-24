<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.Contents.MasterListElementListViewModel>" %>

<%
    Html.Grid(Model.Items)
        .Columns(column =>
                     {
                         column.For(p => p.Position.ToString()).Named("#").Encode(false).HeaderAttributes(new Hash(style => "width:1%")); ;
                         column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                         column.For(p => Html.EditViewLink(p.Value.SingleString, "Show", "Edit", "MasterListElements", new { Id = p.Id })).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col"))
                            .Named(Html.Resource("Core, Name"));
                         column.For(p => p.Code).Named(Html.Resource("Core, Reference"));
                         column.For(p => p.IsInactive ?  Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Named(Html.Resource("Core, Hidden"));
                         column.For(p => Html.OrderingButtons(p.Id.ToString(), p.Position, Model.Items.Count(),0,0)).Encode(false).HeaderAttributes(new Hash(style => "width:15%"));
                     })
        .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, Fields").ToLower())))
                     .Render();
%>
