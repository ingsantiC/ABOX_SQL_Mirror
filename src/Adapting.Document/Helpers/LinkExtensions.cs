namespace Adapting.Document.Helpers
{
    using System.Web;
    using Core.Web.Extensions;
    using System;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using System.Web.Routing;
    using Core.Contents;
    using Core.Metadata;
    using Core.Web.Helpers;
    using Domain;
    using Microsoft.Web.Mvc;

    public static class LinkExtensions
    {
        public static MvcHtmlString FolderLink(this HtmlHelper helper, Folder folder,bool showStateIcons=false)
        {
            if (folder == null)
            {
                return MvcHtmlString.Empty;
            }

            var action = "Explore";

            if (folder is CaseFolder)
            {
                action = "CaseFolderExplore";
            }

            var link =helper.ActionLink(folder.Title.SingleString, action, "Browser", new RouteValueDictionary
                                                                                              {
                                                                                                  {"Id", folder.Code},
                                                                                                  {"Area", "Document"}
                                                                                      }, null).ToString();
            if(showStateIcons)
            {
                var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
                if (folder.IsClosed)
                {

                    link += " " + helper.Image(urlhelper.Content(string.Format("~/Content/Images/closed{0}.png", (folder.IsRecord) ? "Certified" : "")), helper.Resource("Document, closed")).ToString();
                }
                
                if(folder.IsArchived)
                {
                    link += " " + helper.Image(urlhelper.Content("~/Content/Images/archive.gif"), "Archivada");
                }
            }
          
            return MvcHtmlString.Create(link);
        }

        public static MvcHtmlString CaseFolderTypeLink(this HtmlHelper helper, EntityTypeBase type)
        {
            if (type == null)
            {
                return MvcHtmlString.Empty;
            }

            var link = helper.ActionLink(type.Name.SingleString, "Show", "CaseFolderTypes", new RouteValueDictionary
                                                                                              {
                                                                                                  {"Id", type.Id},
                                                                                                  {"Area", "Document"}
                                                                                              }, null).ToString();

            var image = helper.EntityTypeImage(type).ToString();

            return MvcHtmlString.Create(String.Format("{0} {1}", image, link));
        }

        public static MvcHtmlString FolderTypeLink(this HtmlHelper helper, EntityTypeBase type)
        {
            if (type == null)
            {
                return MvcHtmlString.Empty;
            }

            var link = helper.ActionLink(type.Name.SingleString, "Show", "FolderTypes", new RouteValueDictionary
                                                                                              {
                                                                                                  {"Id", type.Id},
                                                                                                  {"Area", "Document"}
                                                                                              }, null).ToString();
            var image =
                helper.ShowImageByEntity(type.Id.ToString(), FolderType.SmallEmptyFolderImage, FileRepository.ImageTypeRepository,
                    FolderType.DefaultSmallEmptyFolderImageSource, string.Empty, string.Empty);

            return MvcHtmlString.Create(String.Format("{0} {1}", image, link));
        }

        public static MvcHtmlString DocumentTypeLink(this HtmlHelper helper, EntityTypeBase type)
        {
            if (type == null)
            {
                return MvcHtmlString.Empty;
            }

            var link = helper.ActionLink(type.Name.SingleString, "Show", "DocumentTypes", new RouteValueDictionary
                                                                                              {
                                                                                                  {"Id", type.Id},
                                                                                                  {"Area", "Document"}
                                                                                              }, null).ToString();

            var image = helper.EntityTypeImage(type).ToString();

            return MvcHtmlString.Create(String.Format("{0} {1}", image, link));
        }

        public static MvcHtmlString EntityTypeImage(this HtmlHelper helper, EntityTypeBase type)
        {
            if (type == null)
            {
                return MvcHtmlString.Empty;
            }

            return helper.ShowImage(type.Image ?? Guid.Empty, FileRepository.ImageTypeRepository, type.Name.SingleString,
                                    new Guid(DocumentType.DefaultDocTypeImageId), "width=\"16\"");
        }

        public static MvcHtmlString FolderImage(this HtmlHelper helper, Document document)
        {
            return FolderImage(helper, document, document.Folder.Name);
        }

        public static MvcHtmlString FolderImage(this HtmlHelper helper, Document document, string alt)
        {
            if (document == null)
            {
                return MvcHtmlString.Empty;
            }

            var image = "folder.gif";
            
            if (document.Folder as CaseFolder != null)
            {
                image = "file.gif";
            }

            var urlHelper = new UrlHelper(helper.ViewContext.RequestContext);
            var baseUrl = urlHelper.Content("~");

            return helper.Image(string.Format("{0}Content/Images/{1}", baseUrl, image), alt);
        }

        public static MvcHtmlString FolderImageAction(this HtmlHelper helper, Document document, string alt)
        {
            if (document == null)
            {
                return MvcHtmlString.Empty;
            }

            var image = "folder.gif";

            if (document.Folder as CaseFolder != null)
            {
                image = "file.gif";
            }

            var urlHelper = new UrlHelper(helper.ViewContext.RequestContext);
            var baseUrl = urlHelper.Content("~");

            var actionLink = "Explore";
            var ctr = "Browser";
            if (document.Parent as CaseFolder != null)
            {
                ctr = "CaseFolders";
                actionLink = "Contents";
                alt = null;
            }

            return helper.ImageActionLink(string.Format("{0}Content/Images/{1}", baseUrl, image), "", actionLink, ctr, alt, new { id = document.Parent.Id });
        }
    }
}
