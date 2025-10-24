<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Common.Interfaces" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="System" %>
<%@ Import Namespace="System.Collections" %>
<%@ Import Namespace="System.Collections.Generic" %>
<%@ Import Namespace="System.Reflection" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="System.Threading" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<DocumentAnnexFormViewModel>" %>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>

   <% Html.Grid(Model.PagedItems).Columns(column =>
        {
            column.For(p => p.Position.ToString()).Named("#").Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
            column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).CellCondition(x => !Model.Document.IsLocked).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
            column.For(p => Html.FileImageActionLink(p, "ViewAndEditDocument", "DocumentAnnexes", new { area = "Document", id = p.Id, itemId = Model.Document.Id }, new { target = "_blank" }, true)).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
            column.For(p => Html.EditViewLink(p.Name, "Show", "Edit", "DocumentAnnexes", new { Id = p.Id, itemId = Model.Document.Code, version = Model.Document.VersionLabel }, Model.Document.IsRecord ? false : !Model.Document.IsLocked) + " " + Html.ImageActionLink(Url.Content("~/Content/Images/downloadv.png"), "descarga", "GetFile", "File", new { area = "Network", id = p.Id, repository = p.RepositoryName })).Encode(false).HeaderAttributes(new Hash(id => "Name")).Named(Html.OrderbyLink<File>(Html.Resource("Core, Name"), x => x.Name));

            if (Model.Document.IsRecord)
            {
                column.For(p => Model.GetRecord(Html, Url, p, Model.Document.IsRecord)).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
            }
            column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).HeaderAttributes(new Hash(id => "DateCreated")).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
            column.For(p => p.AuthorName).HeaderAttributes(new Hash(id => "Autor")).Named(Html.OrderbyLink(Html.Resource("Document, Author"), "AuthorName"));
            column.For(p => p.NumberOfPages).HeaderAttributes(new Hash(id => "NumberOfPages")).Named(Html.OrderbyLink(Html.Resource("Document, NumberOfPages"), "NumberOfPages"));
            column.For(p => p.Size.ParseFileSize()).HeaderAttributes(new Hash(id => "Size")).Named(Html.OrderbyLink(Html.Resource("Core, Size"), "Size"));
            column.For(p => p.Description).HeaderAttributes(new Hash(id => "Description")).Named(Html.OrderbyLink(Html.Resource("Core, Description"), "Description"));
            if (GlobalSettings.Current.HasUserComments)
            {
                column.For(p => Html.Image(Url.Content("~/Content/Images/Workflow/CBOX/declaracion.png"), new { Title = "Escribir comentario", Class = "PopupCommentInListAnnex", Value = p.Id })).HeaderAttributes(new Hash(id => "Comments")).Named(Html.OrderbyLink<File>(Html.Resource("Core, Comments"), x => x.Name));
            }
            column.For(p => Html.OrderingButtons(p.Id.ToString(), p.Position, Model.Items.Count, Model.ListInfo.Page, Model.ListInfo.PageSize)).Encode(false).HeaderAttributes(new Hash(style => "width:15%"));


        })
    .Empty(string.Format("<p class='empty'style='text-align: center;font-size: 15px;opacity:0.2;padding-bottom: 2px;'>Seleccione / Arrastre el fichero! </p><script>$('p.empty').parent().css('background-color','#EBEBEB');</script>"))
    .Render();
%>
  <%=Html.Hidden("usingDocFree",false)%>
 
<script>
    changeUrl('Name')
    changeUrl('DateCreated')
    changeUrl('Autor')
    changeUrl('NumberOfPages')
    changeUrl('Size')
    changeUrl('Description')
    changeUrl('Comments')

    
    function changeUrl(id)
    {
     

        //Nombre
        var NameRef = $("#" + id + " a")[0].href;
        var pos1 = NameRef.lastIndexOf('/')
        var pos2 = NameRef.indexOf('?');
        var text = NameRef.substring(pos1, pos2);
        var url = NameRef.replace(text, "/new")

        var page = $(".pagination > strong").last().text();

        var pageValue = page.split('-')[0];
        var pageSizeValue = page.split('-')[1];

        if (url.includes('&itemId')) {
            $("#" + id + " a")[0].href = url
        } else {
            var code= $("#Code").val();
            $("#" + id + " a")[0].href = url + "&itemId=" + code 
        }
       
    }

</script>
