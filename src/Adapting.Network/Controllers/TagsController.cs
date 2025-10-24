namespace Adapting.Network.Controllers
{
    using System;
    using System.IO;
    using System.Web.Mvc;
    using Common;
    using Common.Attributes;
    using Common.Util;
    using Core.Contents;
    using Core.Tags;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Models;


    [Area("Document")]
    [ManagesEntity("Tag")]
    public class TagsController : BaseController<TagModel>
    {
        public ITagsService TagsService { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }

        [RequiresPermission("ToLabel")]
        [AcceptVerbs(new[] { "Post", "Get" })]
        [IsVisible]
        public ActionResult InitLabeled(TagModel model)
        {
            model.PageInfo = new PageInfo
            {
                Title = this.Resource("Core, Labeled")
            };

            model.Entities = TagsService.LoadLabelableEntities(this);

            if (model.Entity!=null)
            {
                var isPersistentObjectWithGuidId = model.Entity.IsSubclassOf(typeof(PersistentObjectWithTypedId<Guid>));

                var constructor = isPersistentObjectWithGuidId
                    ? typeof(TagModel<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { })
                    : typeof(TagModel<>).MakeGenericType(new[] { model.Entity }).GetConstructor(new Type[] { });


                if (constructor != null)
                {
                    var tagModel = constructor.Invoke(new object[] {}) as TagModel;

                    tagModel.Entity = model.Entity;
                    tagModel.PageInfo = model.PageInfo;
                    tagModel.Entities = model.Entities;
                    tagModel.FilterTag = model.FilterTag;
                    tagModel.FileId = model.FileId;

                    return View("Label", tagModel);
                }
            }

            return View("Label", model);

        }

        [RequiresPermission("Export")]
        [AcceptVerbs(new[] { "Post", "Get" })]
        public ActionResult AdvancedLabeled(TagModel model)
        {
            model.PageInfo = new PageInfo
            {
                Title = this.Resource("Core, Labeled")
            };

            model.Entities = TagsService.LoadLabelableEntities(this);

            model.Validate(this);

            if (ModelState.IsValid)
            {
                bool isPersistentObjectWithGuidId = model.Entity.IsSubclassOf(typeof(PersistentObjectWithTypedId<Guid>));

                var constructor = isPersistentObjectWithGuidId
                    ? typeof(TagModel<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { })
                    : typeof(TagModel<>).MakeGenericType(new[] { model.Entity }).GetConstructor(new Type[] { });


                var tagModel = constructor.Invoke(new object[] { }) as TagModel;

                model.ListInfo.SetDefaults("DateCreated", false);

                tagModel.ListInfo = model.ListInfo;
                tagModel.InitDate = model.InitDate;
                tagModel.EndDate = model.EndDate;
                tagModel.InitLabeledDate = model.InitLabeledDate;
                tagModel.EndLabeledDate = model.EndLabeledDate;
                tagModel.IsLabeled = model.IsLabeled;
                tagModel.Entity = model.Entity;
                tagModel.PageInfo = model.PageInfo;
                tagModel.Entities = model.Entities;
                tagModel.FilterTag = model.FilterTag;
                tagModel.ButtonActions = model.ButtonActions;
                tagModel.FileId = model.FileId;

                tagModel.Filter();
                
                return View("Label", tagModel);
            }

            return View("Label", model);
        }


        [RequiresPermission("ToLabel")]
        public ActionResult MultipleLabeled(TagModel model)
        {
            if (model.Entity == null)
            {
                return RedirectToAction("AdvancedLabeled");
            }

            bool isPersistentObjectWithGuidId = model.Entity.IsSubclassOf(typeof(PersistentObjectWithTypedId<Guid>));

            var constructor = isPersistentObjectWithGuidId
                ? typeof(TagModel<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { })
                : typeof(TagModel<>).MakeGenericType(new[] { model.Entity }).GetConstructor(new Type[] { });

            var tagModel = constructor.Invoke(new object[] { }) as TagModel;

            if (model.Selected && tagModel != null)
            {
                tagModel.GetType().GetProperty("SelectedIdsStrings").SetValue(tagModel, model.SelectedIdsStrings, null);
            }

            tagModel.Entity = model.Entity;
            tagModel.FilterTag = model.FilterTag;
            tagModel.IsLabeled = model.IsLabeled;
            tagModel.InitDate = model.InitDate;
            tagModel.EndDate = model.EndDate;
            tagModel.InitLabeledDate = model.InitLabeledDate;
            tagModel.EndLabeledDate = model.EndLabeledDate;
            tagModel.EntityType = model.EntityType;

            tagModel.Filter();            

            var guid = Guid.NewGuid();
            var tempFile = RepositoryService.GetRepository(FileRepository.TempRepository).RootPath + guid.ToString() + ".pdf";
            
            tagModel.CreateLabels(tempFile);

            if (!System.IO.File.Exists(tempFile))
            {
                return RedirectToAction("AdvancedLabeled");
            }

           

            var file = new Core.Contents.File
            {
                MimeType = MimeHelper.MimeType(tempFile),
                Code = guid.ToString(),
                Path = Path.GetFileName(tempFile),
                Name = Path.GetFileName(tempFile).Shorten(250),
                RepositoryName = FileRepository.TempRepository
            };

            ContentService.SaveFile(file);

            var myFile = RepositoryService.GetRepository(FileRepository.TempRepository).GetContent(tempFile);

            file.Size = myFile.Length;

            myFile.Close();

            ContentService.SaveFile(file);

            var rediretToAction = HttpContext.Request.UrlReferrer.PathAndQuery;

            if (rediretToAction.Contains("&file="))
            {
                rediretToAction = rediretToAction.Substring(0, rediretToAction.LastIndexOf("&"));
            }

            return Redirect(rediretToAction+ "&file=" + file.Id);
        }


        [RequiresPermission("ToLabel")]
        public ActionResult CreateLabel(TagModel model)
        {
            if (model.Entity == null)
            {
                return RedirectToAction("AdvancedLabel");
            }

            bool isPersistentObjectWithGuidId = model.Entity.IsSubclassOf(typeof(PersistentObjectWithTypedId<Guid>));

            var constructor = isPersistentObjectWithGuidId
                ? typeof(TagModel<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { })
                : typeof(TagModel<>).MakeGenericType(new[] { model.Entity }).GetConstructor(new Type[] { });

            var tagModel = constructor.Invoke(new object[] { }) as TagModel;
            
            tagModel.Entity = model.Entity;
            tagModel.FilterTag = model.FilterTag;
            tagModel.Id = model.Id;

            var tempFile = Path.GetTempFileName();

            tagModel.CreateLabel(tempFile);

            const int durationInSeconds = 5; // Extra 10 seconds

            string headerValue = string.Concat(durationInSeconds, ";Url=", HttpContext.Request.UrlReferrer.LocalPath);

            HttpContext.Response.AppendHeader("Refresh", headerValue);

            return File(tempFile, MimeHelper.MimeType("sample.pdf"), "barcode_" + DateTime.Now.ToString() + ".pdf");
        }

        [RequiresPermission("ToLabel")]
        public ActionResult UndoLabel(TagModel model)
        {
            if (model.Entity == null)
            {
                return RedirectToAction("AdvancedLabel");
            }

            bool isPersistentObjectWithGuidId = model.Entity.IsSubclassOf(typeof(PersistentObjectWithTypedId<Guid>));

            var constructor = isPersistentObjectWithGuidId
                ? typeof(TagModel<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { })
                : typeof(TagModel<>).MakeGenericType(new[] { model.Entity }).GetConstructor(new Type[] { });

            var tagModel = constructor.Invoke(new object[] { }) as TagModel;

            tagModel.Entity = model.Entity;
            tagModel.FilterTag = model.FilterTag;
            tagModel.Id = model.Id;
            
            tagModel.UndoLabel();

            return Redirect(HttpContext.Request.UrlReferrer.LocalPath);
        }


        [RequiresPermission("ToLabel")]
        public ActionResult MultipleUndoLabeled(TagModel model)
        {
            if (model.Entity == null)
            {
                return RedirectToAction("AdvancedLabeled");
            }

            bool isPersistentObjectWithGuidId = model.Entity.IsSubclassOf(typeof(PersistentObjectWithTypedId<Guid>));

            var constructor = isPersistentObjectWithGuidId
                ? typeof(TagModel<,>).MakeGenericType(new[] { model.Entity, typeof(Guid) }).GetConstructor(new Type[] { })
                : typeof(TagModel<>).MakeGenericType(new[] { model.Entity }).GetConstructor(new Type[] { });

            var tagModel = constructor.Invoke(new object[] { }) as TagModel;

            if (model.Selected && tagModel != null)
            {
                tagModel.GetType().GetProperty("SelectedIdsStrings").SetValue(tagModel, model.SelectedIdsStrings, null);
            }

            tagModel.Entity = model.Entity;
            tagModel.FilterTag = model.FilterTag;
            tagModel.IsLabeled = model.IsLabeled;
            tagModel.InitDate = model.InitDate;
            tagModel.EndDate = model.EndDate;
            tagModel.InitLabeledDate = model.InitLabeledDate;
            tagModel.EndLabeledDate = model.EndLabeledDate;
            tagModel.EntityType = model.EntityType;

            tagModel.Filter();
            
            tagModel.UndoLabels();

            return Redirect(HttpContext.Request.UrlReferrer.PathAndQuery);
        }
    }
}

