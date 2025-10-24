namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Application;
    using Core.Banners;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Models;
    using Models.Contents;

    [ManagesEntity("Banner")]
    [Area("Network")]
    public class BannersController : CommonController<Banner, Guid, BannerListViewModel, BannerFormViewModel>
    {
        public IBannerService BannerService { get; set; }
        public IFileService FileService { get; set; }
        
        protected override void OnList(BannerListViewModel model)
        {
            model.ListInfo.SetDefaults("Title", false);
            model.Items = this.BannerService.FindAllBanners();
        }

        protected override bool OnMultipleDelete(BannerListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    this.BannerService.DeleteBanner(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

        protected override IViewFilter<Banner> BindFilter()
        {
            var filter = new BannerFilter();
           
            UpdateModel(filter);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected IList<ListAction> GetFileButtonActions(string bannerId)
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDeleteFilesInBanner", this.Resource("Core, Remove"), this.Resource("Core, RemoveFileAlert"),new {bannerId = bannerId})
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(BannerListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(BannerListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Banner LoadItem(BannerFormViewModel model)
        {
            return this.BannerService.GetBanner(model.Id);
        }

        protected override void LoadFormModelData(BannerFormViewModel model)
        {
            model.IsCodeEditable = BannerService.IsBannerCodeEditable();
        }

        protected override void OnNew(BannerFormViewModel model)
        {
            model.Item.Code = BannerService.GenerateBannerCode();
        }

        protected override void OnEdit(BannerFormViewModel model)
        {

        }

        protected override void OnSave(BannerFormViewModel model, Banner item)
        {
           this.BannerService.SaveBanner(item);
        }

        protected override void OnDelete(BannerFormViewModel model, Banner item)
        {
            try
            {
                this.BannerService.DeleteBanner(item);

                TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }

        }

        protected override void OnShow(BannerFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(BannerFormViewModel model)
        {
            var actions = new List<ListAction>();
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Banner_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new {Id = model.Item.Id}));
            }

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Banner_Delete" }))
            {
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"),
                                           new {Id = model.Item.Id}));
            }
            return actions;
        }

        protected override ListAction GetCancelAction(BannerFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(BannerFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, Banners"), this.Url.Action("List","BannerFiles",new {banner=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                       };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(BannerFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Banners",new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                       };


        }

        protected IList<RelatedAction> GetBannersFormRightTabs(BannerFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, Files"), this.Url.Action("List","BannerFiles",new {banner=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                       };
        }

        protected IList<RelatedAction> GetBannersFormLeftTabs(BannerFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Banners",new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                       };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(BannerFormViewModel model)
        {
            var relatedActions = new List<RelatedAction> { new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print") };

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") } };

        }


        protected override ActionResult GetListResult(BannerListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                return new CsvResult(model.Items);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                return new XmlResult<Banner>(model.Items);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Code", this.Resource("Core, Code")},
                                             {"Title", this.Resource("Core, Title")}
                                         };

                return new PdfResult(model.Items, "Listado de banners", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Code", this.Resource("Core, Code")},
                                                {"Title", this.Resource("Core, Title")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Core, Banners"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }


        protected override PageInfo GetPageInfo(BannerFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("Core, Ticker", this.Resource("Core, Banner")), this.Resource("Core, New")) : this.Resource("Core, Ticker", this.Resource("Core, Banner")) + "," + model.Item.Title.SingleString,
            };
        }


        [RequiresPermission("View")]
        public ActionResult ShowFiles(BannerFormViewModel model, ListInfo listInfo)
        {
            model.Item = LoadItem(model);

            model.DownloadFileListModel= new DownloadFileListModel
                                             {
                                                 //Items = model.Item.Files,
                                                 ListInfo = listInfo,
                                                 ButtonActions = GetFileButtonActions(model.Item.Id.ToString())
                                             };

            model.RelatedActions = this.GetFormRelatedActions(model);
            model.LeftTabsActions = this.GetBannersFormLeftTabs(model);
            model.RigthTabsActions = this.GetBannersFormRightTabs(model);
            model.PageInfo = this.GetPageInfo(model);

            return View("ShowFiles", model);
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteFilesInBanner(Guid bannerId)
        {
            var banner = BannerService.GetBanner(bannerId);

            var filesToDelete = new List<DownloadFile>();

            filesToDelete.BindCheckBoxList("ids_check", ValueProvider, x => FileService.GetDowloadFile(x), this);

            foreach (var file in filesToDelete)
            {
                //banner.Files.Remove(file)
            }

            BannerService.SaveBanner(banner);

            TempData["success"] = this.Resource("Messages, FilesDeleted");

            return RedirectToAction("ShowFiles", new { Id = bannerId });
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            // Si el usuario editado ya tenía ese código, no hay problema.
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(true);
                }
            }

            var banner = BannerService.GetBanner(code);

            return Json(banner==null);
        }


        [RequiresPermission("View")]
        public ActionResult SaveFiles(BannerFormViewModel model, string hSelectedFilesIds)
        {
            model.Item = LoadItem(model);

            if (!string.IsNullOrEmpty(hSelectedFilesIds))
            {
                foreach (var selectedFileId in hSelectedFilesIds.Split(','))
                {
                    Guid fileId;

                    if (Guid.TryParse(selectedFileId, out fileId))
                    {
                        var downloadFile = FileService.GetDowloadFile(fileId);

                        //if (!model.Item.Files.Contains(downloadFile)) model.Item.Files.Add(downloadFile)
                    }
                }

                BannerService.SaveBanner(model.Item);
            }

            return RedirectToAction("ShowFiles", model);
        }
    }
}
