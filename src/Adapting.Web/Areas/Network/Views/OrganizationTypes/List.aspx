<%@ Import Namespace="Adapting.Network.Web.Controllers"%>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax"%>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.OrganizationTypeListViewModel>" %>

<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">            	        
        <div id="Filtros">
        <%using (Html.BeginForm("List", "OrganizationTypes", FormMethod.Get))
          {%> 
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            
            <%} %>
        </div>                                      
                   <%using (Html.BeginForm("MultipleDelete", "OrganizationTypes", FormMethod.Post, new { id = "form" }))
                     { %>
                      <div id="ListContent"> 
                        <div class="Caccioneslistado">                                                       
                            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                            <div class="Caccionesindependientes">
                                  <%= Html.Button("newOrganizationType", Html.Resource("Core, NewEntity", Html.Resource("Core, OrganizationType").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                            </div>                           
                        </div>
                        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, OrganizationTypes"), true,Model.Filter.IsActive)%> 
             
                         <%
                          Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                              .Columns(column =>
                                           {
                                               column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                               column.For(p => p.IsProtected
                                                   ? Html.ActionLink(p.Name.SingleString, "Show", "OrganizationTypes", new { Id = p.Id }, null).ToHtmlString()
                                                   : Html.EditViewLink(p.Name.SingleString,"Show","Edit","OrganizationTypes",new{Area="Network", Id = p.Id})).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name"));
                                               column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                                               //column.For(p => Html.ActionLink(p.Children.Count().ToString(), "List", "OrganizationTypes", new { organizationType = p.Id}, null)).Named(Html.Resource("Core, NumEntity", Html.Resource("Core, Organizations")));
                                               column.For(
                                                   p =>
                                                   Html.ActionLink(
                                                       p.Schemas.Count > 0 ? p.Schemas.Count.ToString() : "0", "ListSchemas",
                                                       "OrganizationTypes", new {id = p.Id}, new {})).Named(
                                                   Html.OrderbyLink<OrganizationType>(Html.Resource("Core, NumEntity",Html.Resource("Core, Schemas")),
                                                    x => x.Schemas.ToString())).Encode(false);
                                               
                                               
                                               column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));

                                           })
                                           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>",Html.Resource("Core, NoEntityFound", Html.Resource("Core, OrganizationTypes").ToLower())))
                                           .Render();
                             %>   
                                          
                        <div class="Caccioneslistado">
                                <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                            <div class="Caccionesindependientes">
                                <%= Html.Button("newOrganizationType", Html.Resource("Core, NewEntity", Html.Resource("Core, OrganizationType").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                            </div>
                        </div> 
                        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, OrganizationTypes"),false,Model.Filter.IsActive)%>   
                    </div>
                  <%} %>
</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="OrganizationTypesActionsContent" runat="server">
        <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
