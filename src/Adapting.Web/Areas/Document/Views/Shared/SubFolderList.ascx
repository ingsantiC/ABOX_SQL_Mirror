<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.Models.BrowserViewModelBase>" %>
<%@ Import Namespace="Adapting.Document" %>
<%
    Html.Grid(Model.SubFoldersPaged)
        .Columns(column =>
                     {
                         column.For(p => "<span class='notdraggablezone'>" + Html.CheckThis(p.Id) + "</span>").Attributes(new Func<object, object>[] { Class => "checksubcarpeta" })
                             .Encode(false);

                         column.For(p => Html.SubfolderImageLink(p)).
                             Attributes(x => new Dictionary<string, object> { { "Class", "imagensubcarpeta original-box-draganddrop" }, { "dzone", "dropzoneJsFoldersIcons" }, { "folderId", x.Item.Id } });

                         column.For(
                             p => Html.SubfolderInformationLink(p)).
                             Attributes(new Func<object, object>[] { Class => "nombresubcarpeta", Moredetails => "true" }).
                             Encode(false);
                         //column.For(
                              //p => Html.CaseFolderInformation(p)). /*string.Format("({0} docs.)", p.GetChildCount<Document>(true))).*/
                              //Attributes(new Func<object, object>[] { Class => "contenidosubcarpeta" }).
                              //Encode(false);

                     })
        .RenderUsing(new SubFolderGridRenderer())
        .Empty(Html.Resource("Document, NoEntityFound", string.Format("{0}/{1}", Html.Resource("Document, Folders").ToLower(), DocumentSettings.Current.HasCaseFolders ? Html.Resource("Document, CaseFolders").ToLower() : string.Empty))).Render();
%>
