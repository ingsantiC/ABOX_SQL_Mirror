<%@ Import Namespace="Adapting.Network.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.Models.RequestFormListViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>


<%
            Html.Grid(Model.QueryItems.List())
                .Columns(column =>
                             {
                                 
                                 column.For(p => (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || this.ViewContext.HttpContext.User.IsInRole(Role.Partner)) ? Html.CheckThis(p.Id).ToString() : string.Empty).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                 
                                 column.For(p => (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || this.ViewContext.HttpContext.User.IsInRole(Role.Partner)) ? Html.EditViewLink(p.Name, "Show", "Edit", "RequestForm", new { Id = p.Id })
                                                  : Html.ActionLink(p.Name, "Show", "RequestForm", new { Id = p.Id }, null).ToHtmlString()
                                                  ).Encode(false).Named(Html.Resource("Core, Name"));
                                 
                                 column.For(p => p.Code).Encode(false).Named(Html.Resource("Core, Code"));
                                 
                                 //column.For(p => Html.Resource("Core," + p.Entity)).Encode(false).Named(Html.Resource("Core, Entity"));

                                 

                           /*column.For(p => p.Hidden ? Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No")) : Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes"))).Encode(false).Named(Html.Resource("Document, Visible"));
                           column.For(p => p.Types.Count > 0 ? p.Types.Count + " (" + p.Name.SingleString.ConcatEntityNames(p.Types, 50) + ")" : Html.Resource("Core, None")).Encode(false).Named(Html.Resource("Core, EntityTypes"));
                           column.For(p => Html.OrderingButtons(p.Id.ToString(), "&entity="+p.Entity, p, Model.Items.Cast<ISortable>())).Encode(false).HeaderAttributes(new Hash(style => "width:15%"));*/

                       })
                        .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.S("NoRequestForm")))
                        .Render();
        %>