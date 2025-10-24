<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<VersionListViewModel>" %>
<%@ Import Namespace="Adapting.Common.Util" %>
 <%
                    Html.Grid(Model.Versions.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                        .Columns(column =>
                                     {
                                         column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));                                         
                                         column.For(p => Html.FileImageActionLink(p.MainFile, "GetFile", "File", new { area = "Network", id = p.MainFile.Id, repository = DocumentModule.DocumentRepository}).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).CellCondition(p => !p.IsDraft).Named("");
                                         column.For(p => DocumentSettings.Current.OldVersionsAreAvailable || p.IsActiveVersion ? Html.EditViewLink(p.Title.SingleString, "Show", "Edit", "Documents", new { Id = p.Code, Version = p.VersionLabel }) : p.Title.SingleString).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Named(Html.OrderbyLink<Document>(Html.Resource("Document, Title"), x => x.VersionLabel));
                                         // Icono para indicar la versión activa
                                         column.For(p => Html.Image(Url.Content("~/Content/Images/ok.png"), "Última versión pública")).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsActiveVersion).Encode(false);
                                         // Muestra icono si el documento es un record
                                         column.For(p => Html.Image(Url.Content("~/Content/Images/record.png"), "Record")).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsRecord).Encode(false);
                                         // Muestra icono si el documento esta bloqueado
                                         column.For(p => Html.Image(Url.Content("~/Content/Images/doclocked.png"), p.LockedBy.ToLower() != this.ViewContext.HttpContext.User.Identity.Name.ToLower() ? string.Format("Documento bloqueado por el usuario {0}", p.LockedBy) : "Usted esta bloqueando este documento")).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsLocked).Encode(false);
                                         // Muestra icono si la versión esta archivada
                                         column.For(p => Html.Image(Url.Content("~/Content/Images/archive.png"), "El documento esta archivado")).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsArchived).Encode(false);
                                         column.For(p => p.VersionLabel).Named(Html.OrderbyLink<Document>(Html.Resource("Document, Version"), x => x.VersionLabel));
                                         column.For(p => p.Code).Named(Html.OrderbyLink<Document>(Html.Resource("Core, Code"), x => x.Code));
                                         if (DocumentSettings.Current.HasDocumentWorkflow)
                                         {
                                             column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.OrderbyLink<Document>(Html.Resource("Core, State"), x => x.WorkflowState, "document"));
                                         }                                         
                                         column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                                         column.For(p => p.VersionDetail).Named(Html.Resource("Core, Description"));
                                     })
                                     .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("Document, Versions").ToLower())))
                                     .Render();
           %>

