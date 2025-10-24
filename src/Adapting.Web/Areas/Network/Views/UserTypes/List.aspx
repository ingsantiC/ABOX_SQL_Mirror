<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.UserTypeListViewModel>" %>

<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">            	        
        <div id="Filtros">
        <%using (Html.BeginForm("List", "UserTypes", FormMethod.Get))
          {%> 
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn, Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            
            <%} %>
        </div>
                   <%using (Html.BeginForm("MultipleDelete", "UserTypes", FormMethod.Post, new { id = "form" }))
                     { %>
                      <div id="ListContent"> 
                        <div class="Caccioneslistado">                                                       
                            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                            <div class="Caccionesindependientes">
                            <%if (Model.CanNewUserType)
{%>
                                  <%=Html.Button("newUserType",
                                  Html.Resource("Core, NewEntity", Html.Resource("Core, UserType").ToLower()),
                                  HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                                  <%
}%>
                            </div>                           
                        </div>
                        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, UserTypes"), true, Model.Filter.IsActive)%> 
             
                        <%
                          Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                              .Columns(column =>
                                           {
                                               column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                               column.For(p => !p.IsProtected || (p.IsProtected && (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || this.ViewContext.HttpContext.User.IsInRole(Role.Partner))) 
                                                   ? Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "UserTypes", new {Id = p.Id}) 
                                                   : Html.ActionLink(p.Name.SingleString, "Show", "UserTypes", new { Id = p.Id}, null).ToHtmlString()
                                                   ).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"),"Name"));
                                               column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                                               column.For(p => p.IsPassive ? Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No")) : Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes"))).Encode(false).Named(Html.Resource("Core, Active"));
                                               column.For(p=>Html.Resource("Core, Users"))
                                                     .Action(p =>
                                                                 {%>
                                                                  <td>
                                                                    <a href="<%=Url.Action("List","Users", new { userType = p.Id.ToString() }) %>"><%= p.Users.Where(x => x.Enabled).Count() %></a>
                                                                  </td>  
                                                                <%}).Named(Html.Resource("Core, Users"));
                                               column.For(p => Html.ActionLink(p.Schemas.Count > 0 ? p.Schemas.Count.ToString() : "0", "ListSchemas", "UserTypes", new {id = p.Id}, new {})).Named(Html.OrderbyLink<OrganizationType>(Html.Resource("Core, NumEntity",Html.Resource("Core, Schemas")), x => x.Schemas.ToString())).Encode(false);                                               
                                               column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));

                                           })
                                           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>",Html.Resource("Core, NoEntityFound", Html.Resource("Core, UserTypes").ToLower())))
                                           .Render();
                             %>
                                          
                        <div class="Caccioneslistado">
                                <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                            <div class="Caccionesindependientes">
                                                        <%if (Model.CanNewUserType)
{%>
                                <%=Html.Button("newUserType",
                                  Html.Resource("Core, NewEntity", Html.Resource("Core, UserType").ToLower()),
                                  HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                                <%
}%>
                            </div>
                        </div> 
                        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, UserTypes"),false,Model.Filter.IsActive)%>   
                    </div>
                  <%} %>
</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
        <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>