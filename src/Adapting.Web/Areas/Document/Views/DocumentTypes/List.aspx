<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentTypeListViewModel>" %>

<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Utils" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentWrapper" runat="server">

<%= Html.AddScript(Url.Content("~/Content/Javascript/jquery-ui-treeview.js"),
                   Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
                       Url.Content("~/Content/Javascript/ListFunctions.js"),
                   Url.Content("~/Content/JavaScript/BrowserDocumentTypeLib.js"))%>

    <div id="Ccontenidocontenido3columnas">
        <div id="Cexplorador">
                <h2>
                    <%= Html.Resource("Document, Browser")%>
                    <span style="display: block; width: 100%; text-align: right;"><%= Html.ActionLink(Html.Resource("Document, AllTypes"), "List", "DocumentTypes", new { parentId = "null" }, null)%></span>
                </h2>

                <%= Html.DocumentTypeRenderTree("browser", "tipodoc", "filetree treeview-famfamfam", "DocumentTypes", "List", GlobalSettings.Current.ExplorerMaxLevelEntityType, Model.RootParents, c => c.Name.SingleString, ((DocumentTypeFilter)Model.Filter).SelectedParentsDocumentTypes)%>

            </div>
        
        <div id="Ctextocontenido" class="explorador">
             <% Html.RenderPartial("ListTitle", Model.Filter); %>
            		        
            <div id="Filtros">
                <%using (Html.BeginForm("List", "DocumentTypes", FormMethod.Get))
                  {%> 
                    <% Html.RenderPartial("ListFilter", Model.Filter); %>
                    <%} %>
                </div>
                    
            <h3><%=Html.Resource("Document, Subtypes") %></h3>
            
            <%using (Html.BeginForm("MultipleDelete", "DocumentTypes", FormMethod.Post, new { id = "form" }))
            { %>
            <div id="ListContent">
                <div class="Caccioneslistado">
                    <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.PagedItems.TotalItems, "Caccionesmultiples")%>
                    <div class="Caccionesindependientes">
                        <% if (HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner) || Model.IsNewDocumentTypeEnabled)
                           { %>
                            <%= Html.Button("newDocumentType", Html.Resource("Core, New") + " " + Html.Resource("Document, SubType").ToLower(), HtmlButtonType.Button, string.Format("location.href=\"{0}\"", Url.Action("New", "DocumentTypes", new { parentId = ((DocumentTypeFilter)Model.Filter).Parent == null ? "" : ((DocumentTypeFilter)Model.Filter).Parent.Id.ToString() })))%>
                        <%} %>
                    </div>
                </div>
                
                <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Document, DocumentTypes"), true, false)%> 
                          
                <%
                    Html.Grid(Model.PagedItems)
                        .Columns(column =>
                                     {
                                         column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                                         
                                         column.For((p => !p.IsProtected || (p.IsProtected && (this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || this.ViewContext.HttpContext.User.IsInRole(Role.Partner)))
                                                   ? Html.EditViewLink(p.Name.SingleString, "Show", "Edit", "DocumentTypes", new { Id = p.Id }, new { Id = p.Id }) + (Html.ImageActionLink(Url.Content("~/Content/Images/folder_info.gif"), p.Name.SingleString, "Show", "DocumentTypes", new { Id = p.Code }))
                                                   : Html.ActionLink(p.Name.SingleString, "List", "DocumentTypes", new { parentId = p.Id, }, null).ToHtmlString() + (Html.ImageActionLink(Url.Content("~/Content/Images/folder_info.gif"), p.Name.SingleString, "Show", "DocumentTypes", new { Id = p.Code }))
                                                   )).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Named(Html.OrderbyLink(Html.Resource("Document, Title"), "Name"));
                                         
                                         // Muestra icono si el documento esta bloqueado
                                         column.For(p => Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsLocked).Encode(false);
                                         // Muestra icono si el tipo esta protegido
                                         column.For(p => Html.Image(Url.Content("~/Content/Images/protected.png"),Html.Resource("Core, protected"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsProtected).Encode(false);
                                         if (DocumentSettings.Current.HasRecords)
                                         {
                                             // Muestra icono si el tipo acepta records
                                             column.For(p => Html.Image(Url.Content("~/Content/Images/record.png"), Html.Resource("Document, record"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.Record).Encode(false);
                                         }
                                         if (DocumentSettings.Current.HasVersions)
                                         {
                                             // Muestra icocno si los documentos del tipo son versionables
                                             column.For(p => Html.Image(Url.Content("~/Content/Images/version.png"), Html.Resource("Document, versionable"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.Versionable).Encode(false);
                                         }
                                         column.For(p => Html.EntityTypeImage(p).ToString()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                                         column.For(p => p.Code).Named(Html.OrderbyLink(Html.Resource("Core, Code"), "Code"));
                                         column.For(p => ToolsTrdVersion.GetVersionLabel(p.VersionId)).Named(Html.OrderbyLink(Html.Resource("Document, VersionLabel"), "Version"));

                                         column.For(P=>"Esquemas propios").Action(
                                       p =>
                                           {%>
                                              <td>
                                                <a href="<%=Url.Action( "ListSchemas", "DocumentTypes", new {id = p.Id}) %>"><%= p.Schemas.Count%></a>
                                              </td>
                                         <%}).Named(Html.Resource("Core,Schemas"));
                                             column.For(p => Html.ActionLink(p.Children.Count.ToString(),"List", "DocumentTypes", new {parentId = p.Id.ToString()},null)).Named(Html.Resource("Document, Subtypes"));
                                         column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                                     })
                                     .Empty("<span class=\"tdempty\">" + Html.Resource("Document, NoEntityFound", Html.Resource("Document, DocumentTypes").ToLower()) + ". " + Html.ActionLink("Crear un nuevo tipo documental.", "New", "DocumentTypes", new { parentId = ((DocumentTypeFilter)Model.Filter).Parent==null ? "" : ((DocumentTypeFilter)Model.Filter).Parent.Id.ToString() }, "") + "</span>")
                        .Render();
                        %>
            
            
                <div class="Caccioneslistado">

                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.PagedItems.TotalItems, "Caccionesmultiples")%>

                    <div class="Caccionesindependientes">
                        <% if (HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner) || Model.IsNewDocumentTypeEnabled)
                           { %>
                               
                        <%= Html.Button("newDocumentType",
                                        Html.Resource("Core, New") + " " + Html.Resource("Document, SubType").ToLower(),
                                        HtmlButtonType.Button,
                                                                    string.Format("location.href=\"{0}\"", Url.Action("New", "DocumentTypes", new { parentId = ((DocumentTypeFilter)Model.Filter).Parent == null ? "" : ((DocumentTypeFilter)Model.Filter).Parent.Id.ToString() })))%>
                        <% } %>
                    </div>
                </div>
                <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Document, DocumentTypes"), false, false)%>   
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