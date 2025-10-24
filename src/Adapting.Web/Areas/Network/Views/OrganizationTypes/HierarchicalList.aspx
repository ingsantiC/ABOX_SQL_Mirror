<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>
<%@ Import Namespace="Adapting.Network.Web.Controllers"%>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.OrganizationTypeListViewModel>" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Network.Controllers" %>

<asp:Content ContentPlaceHolderID="ContentWrapper" ID="OrganizationTypeListContent" runat="server">

 <%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "ListFunctions.js"}).Join().Compress().Render()%>
        
        <div id="Ccontenidocontenido3columnas">
                <div id="Cexplorador">
                    <h2>
                        <%= Html.Resource("Document, Browser")%>
                        <span style="display: block; width: 100%; text-align: right;"><%= Html.ActionLink(Html.Resource("Document, AllTypes"), "List", "OrganizationTypes", new { all = true, parentId = "null" }, new { })%></span>
                    </h2>
                    <%= Html.RenderTree<EntityTypeBase, Guid>("browser", "tipodoc", "filetree treeview-famfamfam", "OrganizationTypes", "List", GlobalSettings.Current.ExplorerMaxLevel, Model.RootParents, c => c.Name.SingleString)%>
                </div>
        
               <div id="Ctextocontenido" class="explorador">
                    <% Html.RenderPartial("ListTitle", Model.Filter); %>
                    	        
                    <div id="Filtros">
                    <%using (Html.BeginForm("List", "OrganizationTypes", FormMethod.Get))
                      {%> 
                        <% Html.RenderPartial("ListFilter", Model.Filter); %>
                        <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
                        
                        <%} %>
                    </div>               
                    <h3><%=Html.Resource("Document, Subtypes") %></h3>
               
                   <%using (Html.BeginForm("MultipleDelete", "OrganizationTypes", FormMethod.Post, new { id = "form" }))
                     { %>
                      <div id="ListContent"> 
                        <div class="Caccioneslistado">                              
                            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                            <div class="Caccionesindependientes">
                                  <% Html.RenderPartial("NewTypeAction", Model.Filter); %>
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
                                                   : Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "OrganizationTypes", new { Area = "Network", Id = p.Id })).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name"));
                                               column.For(p => p.Code).Named(Html.Resource("Core, Code"));                                      
                                               column.For(p=> Html.Resource("Core, NumEntity", Html.Resource("Core, Organizations")))
                                                     .Action(p =>
                                                                 {%>
                                                                  <td>
                                                                    <a href="<%=Url.Action("List","Organizations", new {searchOrganizationType=p.Id.ToString()}) %>"><%=p.Organizations.Count%></a>
                                                                  </td>  
                                                                <%});
                                               column.For(
                                                   p =>
                                                   Html.ActionLink(
                                                       p.Schemas.Count > 0 ? p.Schemas.Count.ToString() : "0", "ListSchemas",
                                                       "OrganizationTypes", new {id = p.Id}, new {})).Named(
                                                   Html.OrderbyLink<OrganizationType>(Html.Resource("Core, NumEntity",Html.Resource("Core, Schemas")),
                                                    x => x.Schemas.ToString())).Encode(false);
                                               
                                               column.For(
                                                   p =>
                                                   p.Parent != null
                                                       ? Html.ActionLink(p.Parent.Name.SingleString, "Show","OrganizationTypes",new{area="Network",id=p.Parent.Id}).ToString() : Html.Resource("Core, None")).Named(
                                                   Html.Resource("Core, Parent")).Encode(false);
                                               column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));

                                           })
                                           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>",Html.Resource("Core, NoEntityFound", Html.Resource("Core, OrganizationTypes").ToLower())))
                                           .Render();
                             %>   
                                          
                        <div class="Caccioneslistado">

                                <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>

                            <div class="Caccionesindependientes">
                                <% Html.RenderPartial("NewTypeAction", Model.Filter); %>
                            </div>
                        </div> 
                        <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, OrganizationTypes"),false,Model.Filter.IsActive)%>   
                    </div>
                  <%} %>
            </div>
        </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="MenuPlaceHolder" ID="MenuWrapper" runat="server">
    <div id="Cmenu1">
       <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
    </div><!-- fin #Cmenu1 --> 
</asp:Content> 