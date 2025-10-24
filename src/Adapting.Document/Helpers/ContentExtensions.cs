namespace Adapting.Document.Helpers
{
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Contents;
    using Core.Web.Models;
    using Domain;
    using System;
    using Microsoft.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Interfaces;
    using System.Web;
    using Core.Web.Extensions;
    using Core.Metadata;
    using Microsoft.Practices.ServiceLocation;
    using System.Linq;

    public static class ContentExtensions
    {
        public static MvcHtmlString DrawEntityTypeInheritance(this HtmlHelper helper, ITypedNode content, string controller)
        {
            if (content == null) return MvcHtmlString.Empty;
            var result = string.Empty;
            try
            {
                var current = content.EntityType;
                result += helper.ActionLink(string.Format("{0}{1}",current.Name.SingleString, !current.Inactive ? "" : "("+helper.Resource("Core, Inactive")+")"), "Show", controller,
                                            new { Id = current.Id }, null).ToHtmlString();
                current = current.Parent;
                while (current != null)
                {

                    result = helper.ActionLink(current.Name.SingleString, "Show", controller,
                                                new { Id = current.Id }, null).ToHtmlString() + " > " + result;
                    current = current.Parent;
                }
            }
            catch (Exception)
            {
                //Código para capturar excepción
            }

            return MvcHtmlString.Create(result);
        }

        public static MvcHtmlString DrawFolderInheritance(this HtmlHelper helper, StaticContent content, string controller,bool showFolderImages=true)
        {
            if (content == null) return MvcHtmlString.Empty;

            var current = content.Parent as Folder;
            return DrawFolderInheritance(helper,current, controller,showFolderImages);
        }

        public static MvcHtmlString DrawFolderInheritance(this HtmlHelper helper, Folder currentFolder, string controller, bool showFolderImages = true)
        {
            var result = string.Empty;
            var drawImage = false;

            Folder lastElement = null;
            Folder current = currentFolder;

            int sw = 0;

            if(current.IsClosed)
            {
                var str2 = new UrlHelper(helper.ViewContext.RequestContext).Content("~");
                result = helper.Image(string.Format("{0}Content/Images/closed{1}.png", str2, (current.IsRecord) ? "Certified" : ""), current.Name).ToString();
            }

            while (current != null)
            {
                if (lastElement != null)
                {
                    var isLastElementCaseFolder = lastElement as CaseFolder;
                    var isCurrentElementCaseFolder = current as CaseFolder;

                    if (isLastElementCaseFolder != isCurrentElementCaseFolder)
                    {
                        drawImage = true;
                    }

                    //if (drawImage && !lastElement.IsClosed)
                    if (drawImage)
                    {
                        result = ((showFolderImages) ? FolderImage(helper, lastElement).ToHtmlString() : "") + " " + result;
                    }
                }

                var actionName = "Explore";
                var controllerName = controller;

                if (current is CaseFolder)
                {
                    actionName = "Contents";
                    controllerName = "CaseFolders";
                }

                if(current.IsClosed && sw == 0)
                {
                    result = helper.ActionLink(current.Name, actionName, controllerName,
                    new { Id = current.Id, area = "Document" }, null).ToHtmlString() + ((!string.IsNullOrEmpty(result)) ? "  " : "") + result;
                    sw = 1;
                }
                else
                {
                    result = helper.ActionLink(current.Name, actionName, controllerName,
                    new { Id = current.Id ,area = "Document"}, null).ToHtmlString() + ((!string.IsNullOrEmpty(result)) ? " > " : "") + result;
                }          
                lastElement = current;
                current = current.Parent;

                if (current == null && !lastElement.IsClosed)
                {
                    result = ((showFolderImages) ? FolderImage(helper, lastElement).ToHtmlString() : "") + " " + result;
                }

                drawImage = false;
            }

            return MvcHtmlString.Create(result);
        }

        public static MvcHtmlString FolderImage(this HtmlHelper helper, IEntity<Guid> folder)
        {
            if (folder == null)
            {
                return MvcHtmlString.Empty;
            }
            
            var str1 = "folder.gif";

            if (folder is CaseFolder)
            {
                str1 = "file.gif";
            }
            
            var str2 = new UrlHelper(helper.ViewContext.RequestContext).Content("~");
            var a = helper.Image(string.Format("{0}Content/Images/{1}", str2, str1), folder.Name);
            return a;
        }

        public static MvcHtmlString FolderImage(this HtmlHelper helper,string imageName)
        {
            var str1 = new UrlHelper(helper.ViewContext.RequestContext).Content("~");
            return helper.Image(string.Format("{0}Content/Images/{1}", str1, imageName), "");
        }

        public static MvcHtmlString IdentificationInformationExpander(this HtmlHelper helper, string labelName, Guid guid)
        {
            if (guid == Guid.Empty) return MvcHtmlString.Empty;

            return IdentificationInformationExpander(helper, labelName, "ID", guid.ToString());
        }

        public static MvcHtmlString IdentificationInformationExpander(this HtmlHelper helper, string labelName,string nameToShow, string codeToShow)
        {
            var localLabelName = (!string.IsNullOrEmpty(labelName)) ? labelName : "additionalIdentificationInformation";
     
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            var scripts = helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.extensions.additionalIdentificationInformationExpander.js"));

            var result = "<script type=\"text/javascript\">" +
                        "$(document).ready(function () {" +
                            "var additionalIdentificationInformationExpander=adapting.extensions.additionalIdentificationInformationExpander;" +
                            "$('#" + labelName + "Trigger').html(additionalIdentificationInformationExpander.imagePlus);" +
                        "});" +
                    "</script>";
            result += "<span>"+
                            "<span id=\"" + localLabelName + "Trigger\" onClick=\"adapting.extensions.additionalIdentificationInformationExpander.onClickExpander(this)\" title=\""+helper.Resource("Core, AdditionalIdentificationInformation")+"\"></span>" +
                            "<span style=\"display:none;margin-left: 3px;\" id=\"" + localLabelName + "Block\"><strong>" + nameToShow + ":</strong> " + codeToShow + "</span>" +
				        "</span>";

            return MvcHtmlString.Create(scripts+result);
        }

        public static void SaveImageType(EntityTypeBase item, HttpPostedFileBase fileStream, string suffix)
        {
            if (fileStream == null || item == null || item.Id==Guid.Empty) return;

            suffix = "_" + suffix;

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var baseId = item.Id + suffix;

            var image = contentService.GetFile(baseId);

            if (image != null)
            {
                contentService.DeleteFile(image.Id);
            }

            var ext = Path.GetExtension(fileStream.FileName);
            var file = new Core.Contents.File
            {
                Name = item.Id + suffix,
                Code = item.Id + suffix,
                Path = item.Id + suffix + ext,
                Size = fileStream.ContentLength,
                MimeType = fileStream.ContentType,
                RepositoryName = FileRepository.ImageTypeRepository
            };

            repositoryService.GetRepository(FileRepository.ImageTypeRepository).SaveContent(fileStream.InputStream, file);

            contentService.SaveFile(file);
        }

        public static void SaveImageTypeImport(EntityTypeBase item, Stream fileStream, string suffix, string name)
        {
            if (fileStream == null || item == null || item.Id == Guid.Empty) return;

            string NameImage = string.Empty;
            suffix = "_" + suffix;

            if (!string.IsNullOrEmpty(name))
            {
                name = name.Replace("\\", "/").Replace("~", "..");
                if (name.Contains("/"))
                {
                    NameImage = name.Split('/').Last().ToString();
                }
                
            }

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var baseId = item.Id + suffix;

            var image = contentService.GetFile(baseId);

            if (image != null)
            {
                contentService.DeleteFile(image.Id);
            }

            var ext = Path.GetExtension(!string.IsNullOrEmpty(NameImage) ? NameImage : string.Empty);
            var file = new Core.Contents.File
            {
                Name = item.Id + suffix,
                Code = item.Id + suffix,
                Path = item.Id + suffix + ext,
                Size = fileStream.Length,
                MimeType = MimeHelper.MimeType(!string.IsNullOrEmpty(NameImage) ? NameImage : "image/png"),
                RepositoryName = FileRepository.ImageTypeRepository
            };

            repositoryService.GetRepository(FileRepository.ImageTypeRepository).SaveContent(fileStream, file);

            contentService.SaveFile(file);
        }

        //Estos métodos fueron movidos para Adapting.Core.Web/Extensions/ContentExtensions.cs
        //public static MvcHtmlString NumberBox(this HtmlHelper helper, string labelName, int value, string errorMessage, string onErrorFunction)
        //public static MvcHtmlString NumberBox(this HtmlHelper helper, string labelName, int value)
        //public static MvcHtmlString NumberBox(this HtmlHelper helper, string labelName, int value, string onErrorFunction)


        public static MvcHtmlString DrawViewActions(this HtmlHelper helper, UrlHelper urlHelper, IList<ListAction> buttonActions, Folder folder, string concatJsAction = "")
        {
            var sb = new StringBuilder();

            // Pintamos botones
            if (buttonActions != null && buttonActions.Count > 0)
            {
                foreach (var action in buttonActions)
                {
                    if (action.Action.ToLower() != "archive")
                    {
                        if (action.Action.ToLower() == "searchfromcasefolder")
                        {
                            sb.Append(helper.Button(action.Action + "Button", action.ActionName, HtmlButtonType.Button,
                                string.Format(
                                    "javaScript:window.open('{0}','{1}');",
                                    urlHelper.Action(action.Action, action.RouteValues), "_blank")).ToString());
                        }
                        else
                        {
                            sb.Append(DrawButtonAction(helper, action, urlHelper, concatJsAction));
                        }
                    }
                    else
                    {
                        if (folder.IsClosed)
                        {
                            sb.Append(DrawButtonAction(helper, action, urlHelper, concatJsAction));
                        }
                    }
                }
            }
            return MvcHtmlString.Create(sb.ToString());
        }

        private static string DrawButtonAction(HtmlHelper helper, ListAction action, UrlHelper urlHelper, string concatJsAction = "")
        {
            return helper.Button(action.Action + "Button", action.ActionName, HtmlButtonType.Button,
                                 !action.HasMessage
                                     ? string.Format(
                                           "javaScript:RequestActionConfirmation{3}('{0}','{1}','{2}');",
                                           action.Message.EscapeJs('\''),
                                           urlHelper.Action(action.Action, action.RouteValues),
                                           helper.Resource("Core, NoItemSelected"), concatJsAction)
                                     : string.Format("javaScript:ExecuteAction{2}('{0}','{1}')",
                                                     urlHelper.Action(action.Action, action.RouteValues),
                                                     helper.Resource("Core, NoItemSelected"), concatJsAction)).ToString();
        }
    }

}
