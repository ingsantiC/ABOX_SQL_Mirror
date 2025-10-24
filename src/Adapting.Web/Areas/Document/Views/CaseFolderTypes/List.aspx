<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<CaseFolderTypeListViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document.Utils" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentWrapper" runat="server">

<%= Html.AddScript(Url.Content("~/Content/Javascript/jquery-ui-treeview.js"),
                   Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
                   Url.Content("~/Content/Javascript/ListFunctions.js"),
                   Url.Content("~/Content/JavaScript/BrowserCaseFolderTypeLib.js"))%>

    <div id="Ccontenidocontenido3columnas">
        <div id="Cexplorador">
                <h2>
                    <%= Html.Resource("Document, Browser")%>
                    <span style="display: block; width: 100%; text-align: right;"><%= Html.ActionLink(Html.Resource("Document, AllSeries"), "List", "CaseFolderTypes", new { parentId = "null" }, null)%></span>
                </h2>
            
                <%= Html.CaseFolderTypeRenderTree("browser", "tipodoc", "filetree treeview-famfamfam", 
                    "CaseFolderTypes", "List", GlobalSettings.Current.ExplorerMaxLevelEntityType, Model.RootParents, c => c.Name.SingleString, ((CaseFolderTypeFilter)Model.Filter).SelectedParentsCaseFolderTypes)%>

            </div>
        
        <div id="Ctextocontenido" class="explorador">
             <% Html.RenderPartial("ListTitle", Model.Filter); %>
            		        
            <div id="Filtros">
                <%using (Html.BeginForm("List", "CaseFolderTypes", FormMethod.Get))
                  {%> 
                    <% Html.RenderPartial("ListFilter", Model.Filter); %>
                    <%} %>
                </div>
                    
            <h3><%=Html.Resource("Document, Subseries")%></h3>
            
            <%using (Html.BeginForm("MultipleDelete", "CaseFolderTypes", FormMethod.Post, new { id = "form" }))
            { %>
            <div id="ListContent">
                <div class="Caccioneslistado">
                    <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                    <div class="Caccionesindependientes">
                                 <% if (Model.IsNewCaseFolderTypeEnabled)
                                    {%>
                        <%= Html.Button("newCaseFolderType", Html.Resource("Core, NewF") + " " + Html.Resource("Document, SubSerie").ToLower(), HtmlButtonType.Button, string.Format("location.href=\"{0}\"", Url.Action("New", "CaseFolderTypes", new { parentId = ((CaseFolderTypeFilter)Model.Filter).Parent == null ? "" : ((CaseFolderTypeFilter)Model.Filter).Parent.Id.ToString() })))%>
                        <%} %>
                    </div>
                </div>
                
                <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, CaseFolderTypes"), true, false)%> 
                          
                <%
                    Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                        .Columns(column =>
                                     {
                                         column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                                         
                                         column.For((p => !p.IsProtected || (p.IsProtected && (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || this.ViewContext.HttpContext.User.IsInRole(Role.Partner)))
                                                   ? Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "CaseFolderTypes", new { Id = p.Code }, new { Id = p.Code }) + (Html.ImageActionLink(Url.Content("~/Content/Images/folder_info.gif"), p.Name.SingleString, "Show", "CaseFolderTypes", new { Id = p.Code }))
                                                   : Html.ActionLink(p.Name.SingleString, "List", "CaseFolderTypes", new { Id = p.Code }, null).ToHtmlString() + (Html.ImageActionLink(Url.Content("~/Content/Images/folder_info.gif"), p.Name.SingleString, "Show", "CaseFolderTypes", new { Id = p.Code })))
                                                   ).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Named(Html.OrderbyLink(Html.Resource("Document, Title"), "Name"));
                                         
                                         // Muestra icono si el documento esta bloqueado
                                         column.For(p => Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsLocked).Encode(false);
                                        // Muestra icono si el tipo esta protegido
                                         column.For(p => Html.Image(Url.Content("~/Content/Images/protected.png"),Html.Resource("Core, protected"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsProtected).Encode(false);
                                         column.For(p => Html.ShowImageByEntity(p.Id.ToString(), CaseFolderType.SmallEmptyCaseFolderImage, FileRepository.ImageTypeRepository, CaseFolderType.DefaultSmallEmptyFolderImageSource, string.Empty, string.Empty)).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                                         column.For(p => p.Code).Named(Html.OrderbyLink(Html.Resource("Core, Code"), "Code"));
                                         column.For(p => ToolsTrdVersion.GetVersionLabel(p.VersionId)).Named(Html.OrderbyLink(Html.Resource("Document, VersionLabel"), "Version"));

                                         column.For(P=>"Esquemas propios").Action(
                                       p =>
                                           {%>
                                              <td>
                                                <a href="<%=Url.Action( "ListSchemas", "CaseFolderTypes", new {id = p.Id}) %>"><%= p.Schemas.Count%></a>
                                              </td>
                                         <%}).Named(Html.Resource("Core,Schemas"));
                                         column.For(p => Html.ActionLink(p.Children.Count.ToString(),"List", "CaseFolderTypes", new {parentId = p.Id.ToString()},null)).Named(Html.Resource("Document, Subseries"));
                                         column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                                     })
                                     .Empty("<span class=\"tdempty\">" + Html.Resource("Document, NoEntityFound", Html.Resource("Document, CaseFolderTypes").ToLower()) + ". " + Html.ActionLink(Html.Resource("Document, CreateNewCaseFolderType"), "New", "CaseFolderTypes", new { parentId = ((CaseFolderTypeFilter)Model.Filter).Parent == null ? "" : ((CaseFolderTypeFilter)Model.Filter).Parent.Id.ToString() }, "") + "</span>")
                        .Render();
                        %>    
            
            
                <div class="Caccioneslistado">

                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>

                    <div class="Caccionesindependientes">
                    <% if (Model.IsNewCaseFolderTypeEnabled)
                       {%>
                        <%= Html.Button("newcaseFolderType",
                                        Html.Resource("Core, NewF") + " " + Html.Resource("Document, SubSerie").ToLower(),
                                        HtmlButtonType.Button, string.Format("location.href=\"{0}\"", Url.Action("New", "CaseFolderTypes", new { parentId = ((CaseFolderTypeFilter)Model.Filter).Parent == null ? "" : ((CaseFolderTypeFilter)Model.Filter).Parent.Id.ToString() })))%>
                                        <%} %>
                    </div>
                </div>
                <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, CaseFolderTypes"), false, false)%>   
            </div>
            <%}%> 
        </div>
    </div> 
</asp:Content>
<asp:Content ContentPlaceHolderID="MenuPlaceHolder" ID="MenuWrapper" runat="server">
    <div id="Cmenu1">
       <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
    </div><!-- fin #Cmenu1 --> 
</asp:Content> 
