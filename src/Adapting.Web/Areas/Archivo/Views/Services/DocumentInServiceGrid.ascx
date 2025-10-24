<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Archivo.Models.ServiceFormViewModel>" %>
<%
    Html.Grid(Model.Item.ServiceDocumentStates)
                .Columns(column =>
                             {
                                 column.For(p => Html.CheckThis(p.Document.Id)).Named(Html.CheckAll()).DoNotEncode().HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                                 column.For(p => Html.FileImageActionLink((p.Document).MainFile, "GetFile", "../Document/Documents", new { id = p.Document.Code, repository = DocumentModule.DocumentRepository })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                                 column.For(p => Html.EditViewLink(HttpUtility.HtmlDecode((p.Document).Title.ToString()), "Show", "Edit", "../Document/Documents", new { Id = p.Document.Id, version = (p.Document).VersionLabel })).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Core, Title"), x => HttpUtility.HtmlDecode(x.Title.ToString())));
                                 column.For(p => p.Document.Code).Named(Html.Resource("Core, Code"));
                                 // Muestra icono si el expediente esta archivado          
                                 column.For(p => Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsArchived).Encode(false);

                                 // Muestra icono si el expediente esta cerrado          
                                 column.For(p => Html.Image(Url.Content("~/Content/Images/closed.png"), Html.Resource("Document, closed"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsClosed).Encode(false);

                                 column.For(p => (p.Document).EntityType).Named(Html.Resource("Core, EntityType"));
                                 column.For(p => ((p.Document).Folder.EntityType.Entity.Equals("Folder")) ? Html.Image("~/Content/Images/folder.gif") : Html.Image("~/Content/Images/file.gif")).HeaderAttributes(new Hash(style => "width:3%")).Encode(false).Named("");
                                 column.For(p => Html.EditViewLink(HttpUtility.HtmlDecode((p.Document).Folder.Name), "Show", "Edit", (p.Document.Folder as CaseFolder!=null)?"../Document/CaseFolders":"../Document/Folders", new { Id = (p.Document).Folder.Code })).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Archivo, FolderCaseFolder"), x => HttpUtility.HtmlDecode(x.Folder.Name)));
                                 column.For(p => Model.OrganizationName((p.Document))).Named(Html.Resource("Archivo, EntidadProductora"));
                                 column.For(p => Html.Resource("Workflow, " + (p.Document).WorkflowState).SanitizeWorkflow()).Named(Html.Resource("Core, state"));
                                 column.For(p => p.DateCreated).Named(Html.Resource("Core, date"));
                                 column.For(p => p.State).Named(Html.Resource("Core, State"));
                          
                       })
                       .Empty(Html.Resource("Document, NoEntityFound", "Documentos"))
                        .Render();
        %>