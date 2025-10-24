<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.Portal.MenuListViewModel>" %>
<%@ Import Namespace="Adapting.Common.Interfaces" %>
<%
    Html.Grid(Model.Items)
        .Columns(column =>
                     {
                         column.For(p => p.Position.ToString()).Named("#").Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq")); ;
                         column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                         column.For(p => Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "Menus", new { Id = p.Id })).Encode(false).Named(Html.Resource("Core, Name"));
                         column.For(p => p.SiteView.Name).Named(Html.Resource("Core, SiteView"));
                         column.For(p => Html.ActionLink(p.RootEntry != null ? p.RootEntry.ChildEntries.Count.ToString() : "0", "Show", "Menus", new { Id = p.Id }, new { })).Encode(false).Named(Html.Resource("Core, Entries"));
                         //column.For(p => p.Hidden ? Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No")) : Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes"))).Encode(false).Named(Html.Resource("Document, Visible"));
                         column.For(p => Html.Resource(string.Format("Core, {0}Module", p.ModuleName))).Named(Html.S("Module"));
                         column.For(p => Html.OrderingButtons(p.Id.ToString(), p, Model.Items.Cast<ISortable>())).Encode(false).HeaderAttributes(new Hash(style => "width:15%"));
                     })
                     .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, Menus").ToLower())))
                     .Render();
%>
