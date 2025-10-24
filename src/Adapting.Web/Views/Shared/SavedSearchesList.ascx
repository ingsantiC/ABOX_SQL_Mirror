<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<SavedSearchListViewModel>" %>

<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Models.Search"%>
<%@ Import Namespace="Adapting.Network.Helpers" %>

<%
     Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
               .Columns(column =>
                            {
                                if (Model.IsSelectable)
                                {
                                    column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                }
                                column.For(p => (SearchExtensions.CanEditSavedSearch(p))
                                    ? Html.EditViewLink(string.IsNullOrEmpty(p.Name) ? Html.Resource("Core, EmptyName") : p.Name, "Show", "Edit", "SavedSearches", new { Id = p.Id, area = "Network" })
                                    : Html.ActionLink(string.IsNullOrEmpty(p.Name) ? Html.Resource("Core, EmptyName") : p.Name, "Show", "SavedSearches", new { Id = p.Id, area = "Network"}, null).ToHtmlString()).Encode(false).Named(Html.OrderbyLink<Adapting.Core.Search.SavedSearch>(Html.Resource("Core, Name"), x => x.Name)).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col"));

                                column.For(p => string.IsNullOrEmpty(p.Code) ? Html.Resource("Core, EmptyCode") : p.Code).Named(Html.OrderbyLink(Html.Resource("Core, Code"), "Code"));
                                
                                       
                                column.For(p => Html.Resource("Core, " + p.EntityName)).Named(Html.Resource("Core, Entity")).HeaderAttributes(new Hash(Class => "tcolumnamed"));
                                column.For(p => (p.SavedSearchCategory != null) ? p.SavedSearchCategory.Name.ToString() : "").Named(Html.Resource("Core, Category")).HeaderAttributes(new Hash(Class => "tcolumnamed"));
                                /*column.For(p => p).Action(p =>
                                                                    {*/
                                                                        %>
                                                                            <!--<td>
                                                                            
                                                                                <%/*
                                                                                    var values = Model.CriteriaTableRouteValues(p);
                                                                                    values.Add("area", "Network");
                                                                                    Html.RenderAction("GetQuery", "Search",values);*/ %>
                                                                            </td>-->
                                                                        <%/*
                                                                        
                                                                    });*/
                                column.For(p => p.User.UserName).Named(Html.Resource("Core, UserName"));
                                column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                                column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
             column.For(p=>
                                        Html.ImageActionLink(Url.Content("~/Content/Images/search.png"), Html.Resource("Core, GotoEntity", Html.Resource("Core, SearchResults")), "Apply", "SavedSearches", new { p.Id, hideEditSearch=true, area = "Network" })).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                         })
                         .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, SavedSearches").ToLower())))
                         .Render(); 
        %>
