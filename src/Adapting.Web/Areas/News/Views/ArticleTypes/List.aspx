<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleTypeListViewModel>" %>

<%@ Import Namespace="Adapting.News.Domain" %>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>

<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">            	        
        <div id="Filtros">
        <%using (Html.BeginForm("List", "ArticleTypes", FormMethod.Get))
          {%> 
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            
            <%} %>
        </div>
                   <%using (Html.BeginForm("MultipleDelete", "ArticleTypes", FormMethod.Post, new { id = "form" }))
                     { %>
                      <div id="ListContent"> 
                        <div class="Caccioneslistado">                                                       
                            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                            <div class="Caccionesindependientes">
                            <%if (Model.CanNewArticleType)
{%>
                                  <%=Html.Button("newArticleType",
                                  Html.Resource("Core, NewEntity", Html.Resource("News, ArticleType").ToLower()),
                                  HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                                  <%
}%>
                            </div>                           
                        </div>
                        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, ArticleTypes"), true,Model.Filter.IsActive)%> 
             
                        <%
                          Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                              .Columns(column =>
                                           {
                                               column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                               column.For(p => !p.IsProtected || (p.IsProtected && (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || this.ViewContext.HttpContext.User.IsInRole(Role.Partner))) 
                                                   ? Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "ArticleTypes", new {Id = p.Id})
                                                   : Html.ActionLink(p.Name.SingleString, "Show", "ArticleTypes", new { Id = p.Id }, null).ToHtmlString()
                                                   ).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"),"Name"));
                                               column.For(p => Html.ActionLink(p.Schemas.Count > 0 ? p.Schemas.Count.ToString() : "0", "ListSchemas", "ArticleTypes", new {id = p.Id}, new {})).Named(Html.OrderbyLink<ArticleType>(Html.Resource("Core, NumEntity",Html.Resource("Core, Schemas")), x => x.Schemas.ToString())).Encode(false);                                               
                                               column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));

                                           })
                                           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>",Html.Resource("Core, NoEntityFound", Html.Resource("News, ArticleTypes").ToLower())))
                                           .Render();
                             %>   
                                          
                        <div class="Caccioneslistado">
                                <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                            <div class="Caccionesindependientes">
                                                        <%if (Model.CanNewArticleType)
{%>
                                <%= Html.Button("newArticleType", Html.Resource("Core, NewEntity", Html.Resource("News, ArticleType").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                                <%
}%>
                            </div>
                        </div> 
                        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, ArticleTypes"),false,Model.Filter.IsActive)%>   
                    </div>
                  <%} %>
</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
        <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
