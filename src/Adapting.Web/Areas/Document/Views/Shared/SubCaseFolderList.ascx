<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.Models.BrowserViewModelBase>" %>
<%@ Import Namespace="Adapting.Document" %>
<%
    Html.Grid(Model.SubCaseFoldersPaged)
        .Columns(column =>
                     {
                        column.For(p => Html.ActionLink(p.Name, "Contents", "CaseFolders", new { Id = p.Code }, null).ToHtmlString()).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name"));
                        // Muestra icono si el expediente esta completo
                        column.For(p => Html.Image(Url.Content("~/Content/Images/casefolder_completed.png"), Html.Resource("Document, completed"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsCompletedWithService(true)).Encode(false);
                        // Muestra icono si el expediente esta archivado          
                        column.For(p => Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsArchived).Encode(false);
                        column.For(p => Html.Image(Url.Content(string.Format("~/Content/Images/closed{0}.png", (p.IsRecord) ? "Certified" : "")), Html.Resource("Document, closed"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsClosed).Encode(false);                             
                        column.For(p => p.Code).Named(Html.OrderbyLink<CaseFolder>(Html.Resource("Core, Code"), x => x.Code));
                        column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.Resource("Core, State"));
                        column.For(p => Html.DrawFolderImageByType(p, CaseFolderType.SmallEmptyCaseFolderImage, CaseFolderType.DefaultSmallEmptyFolderImageSource, CaseFolderType.SmallFilledCaseFolderImage, CaseFolderType.DefaultSmallFilledFolderImageSource, "Contents", "CaseFolders", new { Id = p.Code }))
                                                         .Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));                               
                        column.For(p => p.EntityType.Name.SingleString).Named(Html.Resource("Document, CaseFolderType"));
                        column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                    })
        .Empty(Html.Resource("Document, NoEntityFound", string.Format("{0}/{1}", Html.Resource("Document, Folders").ToLower(), DocumentSettings.Current.HasCaseFolders ? Html.Resource("Document, CaseFolders").ToLower():string.Empty)))
        .Render();
%>

