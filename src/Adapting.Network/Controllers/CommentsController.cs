using System;
using System.Linq;
using Adapting.Core.Membership;
using Adapting.Core.Web.Extensions;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Network.Controllers
{
    using System.Web.Mvc;
    using Adapting.Common.Util;
    using Adapting.Core.Interfaces;
    using Adapting.Core.Web.Settings;
    using Common.Attributes;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Models;

    [ManagesEntity("Comment")]
    [Area("Network")]
    public class CommentsController : BaseController<CommentFormViewModel>
    {
        public IContentService ContentService { get; set; }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("New")]
        public ActionResult AddComment(CommentFormViewModel model)
        {
            if (model.Item.Content != null)
            {
                ContentService.SaveComment(model.Item);

                var docType = GetDocumentTypeToComment(model.Item.Content, GlobalSettings.Current.DocumentTypeForComment);

                var files = model.Item.Content.Contents.Where(x => x.Id == model.Item.IdAnnex).FirstOrDefault();

                if (files != null)
                {
                    model.Item.FileAnnex = ContentService.GetFile(model.Item.IdAnnex);
                }

                model.Item.Content.Comments.Add(model.Item);

                ContentService.SaveContent(model.Item.Content);

                if (docType)
                {
                    AddCommentToParent(model);
                }

            }

            return View("PostComment", model);
        }

        private void AddCommentToParent(CommentFormViewModel model)
        {
            if (model.Item.Content != null)
            {
                var modelito = new CommentFormViewModel();
                modelito.Item = new Comment();

                try
                {
                    var SContent = ContentService.GetContent(model.Item.Content.Parent.Id);
                    modelito.Item.Content = SContent;

                    modelito.Item.UserName = model.Item.UserName;
                    modelito.Item.Text = model.Item.Text;
                    modelito.Item.Date = model.Item.Date;
                    modelito.Item.IdAnnex = model.Item.IdAnnex;
                    modelito.Item.IdReferenced = model.Item.Content.Id;
                    modelito.Item.IsReference = true;

                    ContentService.SaveComment(modelito.Item);

                    var files = model.Item.Content.Contents.Where(x => x.Id == model.Item.IdAnnex).FirstOrDefault();

                    if (files != null)
                    {
                        modelito.Item.FileAnnex = ContentService.GetFile(model.Item.IdAnnex);
                    }

                    modelito.Item.Content.Comments.Add(modelito.Item);
                    
                    ContentService.SaveContent(modelito.Item.Content);
                }
                catch (Exception)
                {
                    TempData[MessageType.Error] = "Ocurrio un error interno";
                }


            }
        }

        private bool GetDocumentTypeToComment(StaticContent content, string DocumentTypeForComment)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(DocumentTypeForComment))
                {
                    var Content = content as IWorkflableContent;
                    return Content.EntityType.Code.Equals(DocumentTypeForComment);
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }

        }

        [RequiresPermission("View")]
        public ActionResult Show ()
        {
            return View("");
        }

        [RequiresPermission("Delete")]
        public ActionResult Delete()
        {
            return View("");
        }

        [RequiresPermission("")]
        [AcceptVerbs("GET","POST")]
        public ActionResult AddCommentForAnnex(string IdAnnex,string Content)
        {
            var model = new CommentFormViewModel();
            model.Item = new Comment();

            Guid.TryParse(Content, out Guid idContent);

            var sContent = ContentService.GetContent(idContent);
            if (sContent != null) model.Item.Content = sContent;

            Guid.TryParse(IdAnnex, out Guid guidAnnex);

            model.Item.IdAnnex = guidAnnex;
            model.Item.UserName = HttpContext.User.Identity.Name;
            return View("PopupCommentInListAnnex", model);
        }
        [RequiresPermission("")]
        [AcceptVerbs("GET", "POST")]
        public ActionResult CommentPopup(string IdAnnex, string Content, string commentText)
        {
            var model = new CommentFormViewModel();
            model.Item = new Comment();
            
            try
            {
                Guid IdContent = Guid.Parse(Content);
                var SContent = ContentService.GetContent(IdContent);
                model.Item.Content = SContent;

                model.Item.IdAnnex = Guid.Parse(IdAnnex);
                model.Item.UserName = HttpContext.User.Identity.Name;
                model.Item.Date = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
                model.Item.Text = commentText;

                SaveComment(model);
                AddCommentToParent(model);
            }
            catch (Exception e)
            {
                TempData[MessageType.Error] = $"Ocurrio un error - {e.Message}";
            }
            TempData[MessageType.Success] = "Comentario guardado exitosamente";

            return RedirectToAction("Show", "Documents", new {Id = Content, selectedTab = "tabComments", Area = "Document" });

        }

        public void SaveComment(CommentFormViewModel model)
        {
            try
            {
                if (model.Item.Content != null)
                {
                    ContentService.SaveComment(model.Item);

                    var files = model.Item.Content.Contents.Where(x => x.Id == model.Item.IdAnnex).FirstOrDefault();

                    if (files != null)
                    {
                        model.Item.FileAnnex = ContentService.GetFile(model.Item.IdAnnex);
                    }

                    model.Item.Content.Comments.Add(model.Item);

                    ContentService.SaveContent(model.Item.Content);
                }
            }
            catch (Exception)
            {
                return;
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult DeleteComment(string commentId)
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            
            Guid id;
            if (Guid.TryParse(commentId, out id))
            {
                var comment = ContentService.GetComment(id);
                if (comment != null)
                {
                    if (authorizationService.CheckAccess(HttpContext.User, new[] { "Comment_Delete" }) || comment.UserName == HttpContext.User.Identity.Name || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser))
                    {
                        if (comment.Content.Comments.LastOrDefault().Equals(comment))
                        {
                            ContentService.DeleteComment(comment);
                            return Json(new { success = true, text = string.Empty });
                        }
                        else
                        {
                            var userService = ServiceLocator.Current.GetInstance<IUserService>();
                            var user = userService.GetUser(HttpContext.User.Identity.Name);
                            comment.Text = string.Format("del_{0}, {1}_{2}_{3}", user.FirstName, user.LastName,
                                                         user.UserName, DateTime.Now.ToLocalTime());
                            ContentService.SaveComment(comment);
                            return Json(new { success = true, text = "<p class=\"reduceText\" style=\"width: 60%;\"><b>" + this.Resource("Core, Deleted") + "</b></p>" });
                        }
                    }
                }
            }
            return Json(new { success = false, text = string.Empty });
        }
    }
}
