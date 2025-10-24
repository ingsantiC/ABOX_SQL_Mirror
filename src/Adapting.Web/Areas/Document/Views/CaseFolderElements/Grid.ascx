<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<CaseFolderElementListViewModel>" %>

<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>

<%
    Html.Grid(Model.Items).Columns(
        column =>
        {
            column.For(p => p.Position.ToString()).Named("#").Encode(false).HeaderAttributes(new Hash(style => "width:1%")); ;
            column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
            column.For(p => Html.EditViewLink(p.Name, "Show", "Edit", "CaseFolderElements", new { Id = p.Id })).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Named(Html.Resource("Core, Name"));
            column.For(p => p.Code).Named(Html.Resource("Core, Code"));
            column.For(p => p.Mandatory ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.Resource("Core, Compulsory"));
            column.For(p => p.GetCardinalityText).Named(Html.Resource("Core, Cardinality"));
            column.For(p => string.Format("{0} {1}",Html.ShowImage(p.DocumentType.Image, FileRepository.ImageTypeRepository, p.DocumentType.Name.SingleString, new Guid(DocumentType.DefaultDocTypeImageId)), Html.ActionLink(p.DocumentType.Name.SingleString, "Show", "DocumentTypes", new { id = p.DocumentType.Id}, null))).Encode(false).Named(Html.Resource("Document, DocumentType"));
            column.For(p => Html.OrderingButtons(p.Id.ToString(), p.Position, Model.Items.Count(),0 ,0)).Encode(false).HeaderAttributes(new Hash(style => "width:15%"));
        }
        ).Empty(string.Format("<span class=\"tdempty\" >{0}</span>",Html.Resource("Document, NoEntityFound", Html.Resource("Document, CaseFolderElements").ToLower())))
        .Render();                            
%>

