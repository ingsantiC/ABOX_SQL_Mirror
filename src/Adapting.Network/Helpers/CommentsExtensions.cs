namespace Adapting.Network.Helpers
{
    using System;
    using System.Security.Principal;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Microsoft.Web.Mvc;
    using Microsoft.Web.Mvc.Html;
    using NHibernate.Util;
    using Core.Web.Extensions.Helpers.Parsers;
    using System.Linq;
	using System.IO;
    using Adapting.Core.Metadata;
    using System.Collections.Generic;

    public static class CommentsExtensions
    {
		private static IContentService contentService;
        private static IContentService ContentService { get { return contentService ?? (contentService = ServiceLocator.Current.GetInstance<IContentService>()); } }											  																																							
        public static MvcHtmlString DrawCommentList(this HtmlHelper helper, UrlHelper urlHelper, IPrincipal loguedUser, StaticContent Item)
        {
            if (GlobalSettings.Current.HasUserComments)
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

                if (!authorizationService.CheckAccess(loguedUser, new[] {"Comment_View" }))
                {
                    return new MvcHtmlString(string.Empty);
                }

                var style = new TagBuilder("style");
                style.SetInnerText(
                    ".showComment{white-space: pre-line;display: inline-table;height: 0px;}\n" +
                    ".reduceText{display: -webkit-inline-box;"+
                        "-webkit-line-clamp: 1;"+
                        "-webkit-box-orient: vertical;"+
                        "overflow: hidden;"+
                        "height: 0px;" +
                        "vertical-align: text-top;"+
                    "}\n" +
                    ".reduceFileName{" + 
                        "width: 5%;" +
                        "text-overflow: ellipsis; " +
                        "display: inline-block; " +
                        "overflow: hidden; " +
                        "white-space: nowrap; " +
                        "}\n"+ ".showFullName{ display: inline-block; width: 8%;}"
                );

                var div = new TagBuilder("div");
                div.Attributes.Add("Id", "post_comment");

                var ul = new TagBuilder("ul");
                ul.AddCssClass("presentationComments");

               
                FieldValue fieldVaule = Item.GetFieldValue("Sop.Defecto.El");
                var result = GetRoleAllowed();
                var partner = HttpContext.Current.User.IsInRole(Role.Partner);
                var super = HttpContext.Current.User.IsInRole(Role.SuperUser);
                StaticContent doc = null;

                if (fieldVaule == null && !result && !partner && !super)
                {
                    if (Item.Comments.Any())
                    {
                        foreach (var comment in Item.Comments.Where(x => x.UserName == HttpContext.Current.User.Identity.Name.ToString()))
                        {
                            var li = new TagBuilder("li");
                            li.AddCssClass("presentationComment");
                            li.Attributes.Add("id", string.Format("comment_{0}", comment.Id.ToString()));
                            var spanUserName = new TagBuilder("span");
                            spanUserName.AddCssClass("userName");

                            var user = userService.GetUser(comment.UserName);

                            var image = helper.Image(user.Photo, NetworkModule.UserPhotoRepository)
                                    .Titled(user.UserName)
                                    .Default(new Guid(User.DefaultPhotoId))
                                    .MaxDimensions(200).Render();


                            spanUserName.SetInnerText(string.Format("{0}{1}", image, user.FullName));

                            var spanExpand = new TagBuilder("span");
                            spanExpand.AddCssClass("Expand");
                            spanExpand.SetInnerText(string.Format("<a href=\"#\" onclick=\"showComment(this)\">{0}</a>", helper.Image("~/Content/Images/eye.png", helper.Resource("Core, Show"), new { style = "margin-right: 0px" })));

                            var spanComment = new TagBuilder("span");
                            spanComment.AddCssClass("Comment");
                            spanComment.SetInnerText("<p class='reduceText' style='width: 60%;'>" +
                                (comment.IsRemoved ? helper.Resource("Core, DeleteComments", comment.GetDeletedFullName(),
                                                                comment.GetDeletedUser(), comment.GetDeletedDate()) : comment.Text) + "</p>");

                            var spanDate = new TagBuilder("span");
                            spanDate.AddCssClass("Date");
                            spanDate.SetInnerText(new DateTimeParser().Parse(comment.Date, DateTime.Now));

                            var spanImageAnnex = new TagBuilder("span value=" + (comment.IdAnnex != null ? comment.IdAnnex : Guid.Empty));

                            if (comment.IdReferenced != null) 
                            {
                                doc = ContentService.GetContent(comment.IdReferenced);
                            }
                                
                            var spanReference = new TagBuilder("span");
                            var spanReferenceImg = helper.ImageActionLink("~/Content/Images/Write-Document.png", "", "Show", "Documents", 
                                string.Format("{0} {1}", helper.Resource("Core, CommentReference"), doc != null ? doc.Code : ""), 
                                new { Id = comment.IdReferenced});

                            spanReference.SetInnerText(spanReferenceImg.ToHtmlString());

                            if (comment.IdAnnex != null)
                            {
                                comment.FileAnnex = ContentService.GetFile(comment.IdAnnex != null ? comment.IdAnnex : Guid.Empty);

                                if (comment.FileAnnex != null)
                                {
                                    if (!comment.FileAnnex.IsAnnexRemoved)
                                    {
                                        var fileimage = helper.FileImageActionLink(comment.FileAnnex, "Show", "DocumentAnnexes", new { id = comment.IdAnnex, itemId = doc != null ? doc.Id : Item.Id }, new { Class = "ImageAnnex" }, true);
                                        var link = string.Format("<a href=\"#\" onclick=\"showFileName(this)\">{0}</a>", helper.Image("~/Content/Images/eye.png"));
                                        var p = string.Format("<div class='reduceFileName'>" + (comment.FileAnnex.Name) + "</div>");

                                        if (comment.FileAnnex.Name.Length > 5)
                                        {
                                            spanImageAnnex.SetInnerText(string.Format("{0}", fileimage.ToHtmlString() + " " + p + link));
                                        }
                                        else
                                        {
                                            spanImageAnnex.SetInnerText(string.Format("{0}", fileimage.ToHtmlString() + " " + p));
                                        }

                                    }
                                }
                            }

                            if (!comment.IsRemoved && ((loguedUser.Identity.IsAuthenticated && authorizationService.CheckAccess(loguedUser, new[] { "Comment_Delete" })) || (loguedUser.Identity.Name == comment.UserName && Item.Comments.LastOrDefault().Equals(comment))))
                            {
                                var spanDelete = new TagBuilder("span");
                                spanDelete.AddCssClass("DeleteComment");
                                spanDelete.SetInnerText(string.Format("<a href=\"#\" onclick=\"if(confirm('{2}')){0}\">{1}</a>", "{" + string.Format("DeleteComment('{0}')", comment.Id.ToString()) + "}", helper.Image("~/Content/Images/delete.png"), helper.Resource("Messages, AlertUndo")));

                                li.SetInnerText(string.Format("{0} {1} {2} {3} {4} {5} {6}",
                                                    spanUserName.ToString(TagRenderMode.Normal),
                                                    spanExpand.ToString(TagRenderMode.Normal),
                                                    spanComment.ToString(TagRenderMode.Normal),
                                                    spanImageAnnex.ToString(TagRenderMode.Normal),
                                                    comment.IsReference ? spanReference.ToString(TagRenderMode.Normal) : "",
                                                    //spanAnnexId.ToString(TagRenderMode.Normal),									   
                                                    spanDate.ToString(TagRenderMode.Normal),
                                                    spanDelete.ToString(TagRenderMode.Normal)));
                            }
                            else
                            {
                                var spanDelete = new TagBuilder("span");
                                spanDelete.AddCssClass("DeleteComment");
                                spanDelete.SetInnerText(string.Format("<a href=\"#\" onclick=\"if(confirm('{2}')){0}\">{1}</a>", "{" + string.Format("DeleteComment('{0}')", comment.Id.ToString()) + "}", helper.Image("~/Content/Images/delete.png"), helper.Resource("Messages, AlertUndo")));

                                li.SetInnerText(string.Format("{0} {1} {2} {3} {4} {5} {6}",
                                                        spanUserName.ToString(TagRenderMode.Normal),
                                                        spanExpand.ToString(TagRenderMode.Normal),
                                                        spanComment.ToString(TagRenderMode.Normal),
                                                        spanImageAnnex.ToString(TagRenderMode.Normal),
                                                        comment.IsReference ? spanReference.ToString(TagRenderMode.Normal) : "",
                                                        spanDate.ToString(TagRenderMode.Normal),
                                                         comment.UserName == loguedUser.Identity.Name && !comment.IsRemoved ? spanDelete.ToString(TagRenderMode.Normal) : string.Empty));
                            }


                            ul.InnerHtml = ul.InnerHtml + HttpUtility.HtmlDecode(li.ToString(TagRenderMode.Normal));

                        }
                    }
                }
                else{

                    if (Item.Comments.Any())
                    {
                        foreach (var comment in Item.Comments)
                        {
                            var li = new TagBuilder("li");
                            li.AddCssClass("presentationComment");
                            li.Attributes.Add("id", string.Format("comment_{0}", comment.Id.ToString()));
                            var spanUserName = new TagBuilder("span");
                            spanUserName.AddCssClass("userName");

                            var user = userService.GetUser(comment.UserName);

                            var image = helper.Image(user.Photo, NetworkModule.UserPhotoRepository)
                                    .Titled(user.UserName)
                                    .Default(new Guid(User.DefaultPhotoId))
                                    .MaxDimensions(200).Render();


                            spanUserName.SetInnerText(string.Format("{0}{1}", image, user.FullName));

                            var spanExpand = new TagBuilder("span");
                            spanExpand.AddCssClass("Expand");
                            spanExpand.SetInnerText(string.Format("<a href=\"#\" onclick=\"showComment(this)\">{0}</a>", helper.Image("~/Content/Images/eye.png", helper.Resource("Core, Show"), new { style = "margin-right: 0px" })));

                            var spanComment = new TagBuilder("span");
                            spanComment.AddCssClass("Comment");
                            spanComment.SetInnerText("<p class='reduceText' style='width: 60%;'>" +
                                (comment.IsRemoved ? helper.Resource("Core, DeleteComments", comment.GetDeletedFullName(),
                                                                comment.GetDeletedUser(), comment.GetDeletedDate()) : comment.Text) + "</p>");

                            var spanDate = new TagBuilder("span");
                            spanDate.AddCssClass("Date");
                            spanDate.SetInnerText(new DateTimeParser().Parse(comment.Date, DateTime.Now));

                            var spanImageAnnex = new TagBuilder("span value=" + (comment.IdAnnex != null ? comment.IdAnnex : Guid.Empty));

                            if (comment.IdReferenced != null)
                            {
                                doc = ContentService.GetContent(comment.IdReferenced);
                            }

                            var spanReference = new TagBuilder("span");
                            var spanReferenceImg = helper.ImageActionLink("~/Content/Images/Write-Document.png", "", "Show", "Documents",
                                string.Format("{0} {1}", helper.Resource("Core, CommentReference"), doc != null ? doc.Code : ""),
                                new { Id = comment.IdReferenced});

                            spanReference.SetInnerText(spanReferenceImg.ToHtmlString());

                            if (comment.IdAnnex != null)
                            {
                                comment.FileAnnex = ContentService.GetFile(comment.IdAnnex != null ? comment.IdAnnex : Guid.Empty);

                                if (comment.FileAnnex != null)
                                {
                                    if (!comment.FileAnnex.IsAnnexRemoved)
                                    {
                                        var fileimage = helper.FileImageActionLink(comment.FileAnnex, "Show", "DocumentAnnexes", new { id = comment.IdAnnex, itemId = doc != null ? doc.Id : Item.Id }, new { Class = "ImageAnnex" }, true);
                                        var link = string.Format("<a href=\"#\" onclick=\"showFileName(this)\">{0}</a>", helper.Image("~/Content/Images/eye.png"));
                                        var p = string.Format("<div class='reduceFileName'>" + (comment.FileAnnex.Name) + "</div>");

                                        if (comment.FileAnnex.Name.Length > 5)
                                        {
                                            spanImageAnnex.SetInnerText(string.Format("{0}", fileimage.ToHtmlString() + " " + p + link));
                                        }
                                        else
                                        {
                                            spanImageAnnex.SetInnerText(string.Format("{0}", fileimage.ToHtmlString() + " " + p));
                                        }

                                    }
                                }
                            }

                            if (!comment.IsRemoved && ((loguedUser.Identity.IsAuthenticated && authorizationService.CheckAccess(loguedUser, new[] { "Comment_Delete" })) || (loguedUser.Identity.Name == comment.UserName && Item.Comments.LastOrDefault().Equals(comment))))
                            {
                                var spanDelete = new TagBuilder("span");
                                spanDelete.AddCssClass("DeleteComment");
                                spanDelete.SetInnerText(string.Format("<a href=\"#\" onclick=\"if(confirm('{2}')){0}\">{1}</a>", "{" + string.Format("DeleteComment('{0}')", comment.Id.ToString()) + "}", helper.Image("~/Content/Images/delete.png"), helper.Resource("Messages, AlertUndo")));

                                li.SetInnerText(string.Format("{0} {1} {2} {3} {4} {5} {6}",
                                                    spanUserName.ToString(TagRenderMode.Normal),
                                                    spanExpand.ToString(TagRenderMode.Normal),
                                                    spanComment.ToString(TagRenderMode.Normal),
                                                    spanImageAnnex.ToString(TagRenderMode.Normal),
                                                    comment.IsReference ? spanReference.ToString(TagRenderMode.Normal):"",
                                                    //spanAnnexId.ToString(TagRenderMode.Normal),									   
                                                    spanDate.ToString(TagRenderMode.Normal),
                                                    spanDelete.ToString(TagRenderMode.Normal))); ;
                            }
                            else
                            {
                                var spanDelete = new TagBuilder("span");
                                spanDelete.AddCssClass("DeleteComment");
                                spanDelete.SetInnerText(string.Format("<a href=\"#\" onclick=\"if(confirm('{2}')){0}\">{1}</a>", "{" + string.Format("DeleteComment('{0}')", comment.Id.ToString()) + "}", helper.Image("~/Content/Images/delete.png"), helper.Resource("Messages, AlertUndo")));

                                li.SetInnerText(string.Format("{0} {1} {2} {3} {4} {5} {6}",
                                                        spanUserName.ToString(TagRenderMode.Normal),
                                                        spanExpand.ToString(TagRenderMode.Normal),
                                                        spanComment.ToString(TagRenderMode.Normal),
                                                        spanImageAnnex.ToString(TagRenderMode.Normal),
                                                        comment.IsReference ? spanReference.ToString(TagRenderMode.Normal) : "",									   
                                                        spanDate.ToString(TagRenderMode.Normal),
                                                        comment.UserName == loguedUser.Identity.Name && !comment.IsRemoved ? spanDelete.ToString(TagRenderMode.Normal) : string.Empty ));
                            }
                            ul.InnerHtml = ul.InnerHtml + HttpUtility.HtmlDecode(li.ToString(TagRenderMode.Normal));

                        }
                    }
                }
 
                var sb = new StringBuilder();
                
                if (loguedUser.Identity.IsAuthenticated && authorizationService.CheckAccess(loguedUser,new[] {"Comment_New" }))
                {
                    sb.AppendFormat("<input type=\"hidden\" value=\"{0}\" name=\"commentContentId\" id=\"commentContentId\">", Item.Id);
                    sb.AppendFormat("<img id=\"ajaxLoader\" src=\"{0}\" alt=\"loading\" style=\"display: none\" />", urlHelper.Content("~/Content/Images/ajax-loader.gif"));
                    sb.Append("<br />");
                    sb.Append("<textarea name=\"commentText\" id=\"commentText\" class=\"text required\" style=\"width: 70%;\" rows=\"10\"></textarea>");
					sb.Append("<input name=\"IdAnnex\" id=\"IdAnnex\" hidden>");															
                    sb.Append(helper.ValidationMessage("commentText"));
                    sb.Append("<br />");
                    sb.Append("<br />");
					sb.Append("<div id=\"Popupseleccionados\" style=\"display: none; width: 15%; position: absolute;  margin: -59px; left: 247px; border: none; background: none; \"> <div onclick=\"deleteAnnex()\" id=\"AnnexSelected\" class=\"picker-target-list\" ></div></div>");																																																												
                    sb.Append(helper.Button("commentButton", helper.Resource("News, SendComment"), HtmlButtonType.Button, "AddComment(event)"));										  
                }
                
                div.SetInnerText(HttpUtility.HtmlDecode(string.Format("{0}&nbsp;{1}", ul.ToString(TagRenderMode.Normal), sb)));

                return MvcHtmlString.Create(HttpUtility.HtmlDecode(style.ToString(TagRenderMode.Normal) + div.ToString(TagRenderMode.Normal)));
            }

            return MvcHtmlString.Create(string.Empty);
        }

        public static bool GetRoleAllowed()
        {
            var UserService = ServiceLocator.Current.GetInstance<IUserService>();
            bool result = false;

            var codeUser = HttpContext.Current.User.Identity.Name;
            var valueKey = GlobalSettings.Current.RoleForComment;
            User user = UserService.GetUser(codeUser);
            if (valueKey.Count > 0)
            {
                var roleAll = valueKey.Where(z => z.Code == "__ALL__").FirstOrDefault();
                if (roleAll != null) return result = true;
                var idBd = valueKey.Select(y => y.Id).ToArray();
                var idUser = user.Roles.Select(x => x.Id).ToArray();
                foreach (var item in idUser)
                {
                    result = idBd.Contains(item);
                    if (result) break;

                }
            }

            return result;
        }
    }
}
