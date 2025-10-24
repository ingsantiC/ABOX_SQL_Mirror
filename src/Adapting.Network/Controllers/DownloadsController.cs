namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Culture;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Banners;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Attributes;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Helpers;
    using Models.Contents;
    using MvcContrib.Pagination;
    using NHibernate;
    using Services;

    /// <summary>
    /// Este controlador se utiliza para la descarga de ficheros externos a la aplicación
    /// </summary>
    [Area("Network")]
    [ManagesEntity("Downloads")]
    public class DownloadsController : CommonController<DownloadFile, Guid, DownloadFileListModel, DownloadFileFormModel>
    {
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public IFileService FileService { get; set; }
        public IRenderFileService RenderFileService { get; set; }
        public ICategoryService CategoryService { get; set; }
        public IBannerService BannerService { get; set; }

        /// <summary>
        /// Esta acción se utiliza para la descarga de ficheros externos a la aplicación.
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        [RequiresPermission("")]
        public ActionResult Download(string path)
        {
            return Redirect("http://downloads.adapting.com/" + path);
        }

        [PopupAction]
        [RequiresPermission("View")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult ShowGallery(DownloadsPopupModel model, ListInfo listInfo)
        {
            if (model.Banner)
            {
                model.All = this.FileService.FindAllDownloads();
            }
            else
            {
                model.All = model.Downloads
                    ? this.FileService.FindAllDownloads().Where(x => x.FileType == DownloadsType.File).OrderBy(x => x.Name)
                    : this.FileService.FindAllDownloads().Where(x => x.FileType == DownloadsType.Image).OrderBy(x => x.Name);
            }



            model.ListInfo = listInfo;
            model.ListInfo.SetDefaults("DateCreated", false);
            model.Selected = new List<DownloadFile>();
            model.BaseUrl = BaseUrlHelper.GetBaseUrl(HttpContext);
            model.Filter = BindFilter();


            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.All = model.Filter.Apply(model.All).ToList();
                    }
                }
                else
                {
                    TempData["error"] = this.Resource("Messages, FilterError");
                }
            }
            model.All = model.All
                .OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

            if (model.Downloads)
            {
                return View("SimpleFilePopup", model);
            }

            return View("SimpleImagePopup", model);
        }

        public override void ApplyFilter(DownloadFileListModel model)
        {
            model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
        }


        private bool IsCodeInjection()
        {
            string query = HttpUtility.UrlDecode(this.Request.Url.Query);

            int containsScript = Regex.Matches(query, @"script", RegexOptions.IgnoreCase).Count;

            if (containsScript >= 2)
            {
                return true;
            }

            if (Regex.IsMatch(query, @"[<>]\s*"))
            {
                return true;
            }

            return false;
        }


        [RequiresPermission("View")]
        [IsVisible]
        [AcceptVerbs("GET", "POST")]
        public ActionResult RenderList(ListInfo listInfo)
        {
            if (IsCodeInjection())
            {
                return this.Redirect("/Core/Downloads/RenderList");
            }

            var model = new RenderListViewModel<DownloadFile>
            {
                ListInfo = listInfo,
                QueryItems = this.FileService.FindAllAllowedDownloadFiles(this.User, "View"),
                Filter = this.BindFilter(),
                BaseUrl = BaseUrlHelper.GetBaseUrl(HttpContext),
                User = HttpContext.User,
                PageInfo = new PageInfo { Title = this.Resource("Core, DownloadFile") }
            };


            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            model.ListInfo.SetDefaults("DateCreated", true);

            model.PagedItems = OrderAndPaginationQueryOver(model.QueryItems, model.ListInfo);

            model.List = RenderFileService.RenderListDownloadFile(model, this);

            return View("RenderList", model);
        }

        private IPagination<DownloadFile> OrderAndPaginationQueryOver(IQueryOver<DownloadFile, DownloadFile> items, ListInfo listInfo)
        {
            if (items != null)
            {
                items.OrderBy(listInfo.SortColumn, listInfo.SortAscending);
                return items.AsPagination(listInfo.Page, listInfo.PageSize);
            }

            return null;
        }

        private static IQueryOver<DownloadFile, DownloadFile> ApplyFilterToQueryOver(IViewFilter<DownloadFile> filter, IQueryOver<DownloadFile, DownloadFile> items)
        {
            var downloadFileFilter = filter as INhViewFilter<DownloadFile>;

            if (downloadFileFilter != null)
            {
                return downloadFileFilter.Apply(items);
            }

            return items;
        }


        /// <summary>
        /// Llamado dentro de la acción List. Debe completarse porque aquí se carga la información en los
        /// listados para luego aplicar los filtros.
        /// </summary>
        /// <param name="model">The model.</param>
        protected override void OnList(DownloadFileListModel model)
        {
            model.ListInfo.SetDefaults("DateCreated", true);
            model.QueryItems = FileService.FindAllAllowedDownloadFiles(this.User, "View");
        }

        public override void OrderAndPaginationItems(DownloadFileListModel model)
        {
            if (model.QueryItems != null)
            {
                model.PagedItems = OrderAndPaginationQueryOver(model.QueryItems, model.ListInfo);
            }
        }
        
        /// <summary>
        /// Carga los datos del filtro a partir de lo que se recoge en el formulario de filtro.
        /// </summary>
        /// <returns>Devuelve el filtro para aplicar o null si no hay filtro.</returns>
        protected override IViewFilter<DownloadFile> BindFilter()
        {
            var filter = new DownloadsFilter();
            UpdateModel(filter);

            filter.Categories = CategoryService.FindAllRootCategories<FileCategory>().ToList();

            return filter;
        }

        /// <summary>
        /// Obtiene las acciones de los botones de la lista.
        /// </summary>
        /// <returns>Listado de acciones múltiples.</returns>
        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }
        

        protected override IList<RelatedActionsGroup> GetListRelatedActions(DownloadFileListModel model)
        {
            var groups = new List<RelatedActionsGroup>();

            var relatedActions = base.GetCommonListAction(new List<string>());

            var newcategoryAction = new RelatedAction(this.Resource("Core, NewFEntity", this.Resource("Core, FileCategory")),
                                                     Url.Action("New", "FileCategories", new { }), string.Empty,
                                                     "ico_categoria");

            relatedActions.Add(newcategoryAction);


            groups.Add(new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") });


            var previewActions = PreviewActionExtensions.GetPreviewGroupActions(this.HttpContext.User.Identity.Name,
                                                                             this.Resource("Core, PreviewIn"),
                                                                             "Core", "Downloads", null, true);
            if (previewActions.Count() > 0)
            {
                groups.Add(new RelatedActionsGroup { RelatedActions = previewActions, Title = this.Resource("Core, Previews") });
            }

            return groups;
        }

        protected override PageInfo GetPageInfo(DownloadFileFormModel model)
        {
            var title = model.Item.Title != null ? model.Item.Title.SingleString : string.Empty;

            return new PageInfo
            {
                Title = model.IsNew()
                                   ? string.Format("{0} : {1}", this.Resource("Core, File"), this.Resource("Core, New"))
                                   : this.Resource("Core, File") + "," + model.Item.Title.SingleString,
                Header = this.Resource("Core, Downloads") + ": ",
                SubHeader = title
            };
        }

        protected override PageInfo GetListPageInfo(DownloadFileListModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Core, List") + "," + this.Resource("Core, Files"),
                Header = this.Resource("Core, Downloads") + ": ",
                SubHeader = this.Resource("Core, Files"),
            };
        }

        /// <summary>
        /// Obtiene los elementos del combo de acciones de la lista.
        /// </summary>
        /// <returns>Listado de acciones múltiples.</returns>
        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }


        /// <summary>
        /// Establece las pestañas de la derecha de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListRightTabs(DownloadFileListModel model)
        {
            return new List<RelatedAction>();
        }

        /// <summary>
        /// Establece las pestañas de la izquierda de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListLeftTabs(DownloadFileListModel model)
        {
            return new List<RelatedAction>();
        }

        /// <summary>
        /// Carga el item con los datos básicos especificados.
        /// </summary>
        /// <param name="model">The model. Debería tener por lo menos el Id establecido.</param>
        /// <returns>Una objeto del tipo de la entidad manejada.</returns>
        protected override DownloadFile LoadItem(DownloadFileFormModel model)
        {
            return this.FileService.GetDowloadFile(model.Id);
        }

        /// <summary>
        /// Carga los datos necesarios para mostrar el formulario de vista o edición.
        /// </summary>
        /// <param name="model">El modelo a completar.</param>
        protected override void LoadFormModelData(DownloadFileFormModel model)
        {
            model.RootFileCategory = this.CategoryService.GetCategory(FileCategory.FileCategoryRoot);

            model.DownloadsTypes = ListExtensions.EnumToDictionary<DownloadsType>(this, "Core");
        }

        /// <summary>
        /// Llamado dentro de la acción New. En general puede estar en blanco salvo que se necesite
        /// precargar datos del elemento específicos como valores por defecto.
        /// </summary>
        /// <param name="model">El modelo nuevo.</param>
        protected override void OnNew(DownloadFileFormModel model)
        {
            model.UploadFileForm = new UploadFileFormViewModel();

            UpdateModel(model);

            //Info para subir el archivo
            model.UploadFileForm = model.UploadFileForm ?? new UploadFileFormViewModel();
            model.UploadFileForm.MaxFileSize = GlobalSettings.Current.MaxFileSize;
            model.UploadFileForm.SupportedExtensions = string.Join(",",GlobalSettings.Current.SupportedExtensions.Select( x => "." + x));
        }

        /// <summary>
        /// Llamado dentro de la acción Edit. En general puede estar en blanco salvo que haya que realizar
        /// alguna operación específica al editar una entidad.
        /// </summary>
        /// <param name="model">El modelo a editar.</param>
        protected override void OnEdit(DownloadFileFormModel model)
        {
            //Info para subir el archivo
            model.UploadFileForm = model.UploadFileForm ?? new UploadFileFormViewModel();
            model.UploadFileForm.MaxFileSize = GlobalSettings.Current.MaxFileSize;
            model.UploadFileForm.SupportedExtensions = string.Join(",", GlobalSettings.Current.SupportedExtensions.Select(x => "." + x));
        }

        /// <summary>
        /// Llamado dentro de la acción Save. No debe dejarse en blanco ya que es el único punto donde se
        /// puede persistir el objeto creado/editado. Generalmente contendrá una llamada al servicio para
        /// hacer un Save de la entidad, como mínimo.
        /// </summary>
        /// <param name="model">El modelo cargado.</param>
        /// <param name="item">La entidad a guardar.</param>
        protected override void OnSave(DownloadFileFormModel model, DownloadFile item)
        {
            if (model.UploadFileForm != null)
            {
                if (model.UploadFileForm.File != null)
                {
                    var stream =
                        RepositoryService.GetRepository(FileRepository.TempRepository).GetContent(
                            model.UploadFileForm.File.Path);

                    RepositoryService.GetRepository(NetworkModule.DownloadsRepository).SaveContent(stream, item);

                    item.MimeType = model.UploadFileForm.File.MimeType;
                    item.Size = stream.Length;

                    if (string.IsNullOrEmpty(item.Name))
                    {
                        item.Name = model.UploadFileForm.File.Name;
                    }

                    stream.Close();

                    RepositoryService.GetRepository(NetworkModule.DownloadsRepository).RemoveContent(
                        model.UploadFileForm.File.Path);
                }
            }

            if (item != null)
            {
                item.RepositoryName = NetworkModule.DownloadsRepository;
            }

            this.FileService.SaveDownloadFile(item, model.HasChangeParent);
        }

        /// <summary>
        /// Llamado dentro de la acción Delete. No debe dejarse en blanco y contendrá los métodos específicos
        /// para eliminar la entidad indicada, típicamente una llamada al método Delete del servicio.
        /// </summary>
        /// <param name="model">El modelo cargado.</param>
        /// <param name="item">La entidad a eliminar.</param>
        protected override void OnDelete(DownloadFileFormModel model, DownloadFile item)
        {
            try
            {
                this.FileService.DeleteDownloadFile(item);

                TempData[MessageType.Success] = this.Resource("Core, DownloadDeleteSuccess");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }

        }

        protected override bool OnMultipleDelete(DownloadFileListModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    this.FileService.DeleteDownloadFile(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }


        /// <summary>
        /// Llamado dentro de la acción Show. Puede dejarse en blanco si no hay nada especial que cargar
        /// a la hora de mostrar la entidad.
        /// </summary>
        /// <param name="model">The model.</param>
        protected override void OnShow(DownloadFileFormModel model)
        {

        }

        /// <summary>
        /// Obtiene las acciones que aparecen al pie del formulario.
        /// </summary>
        /// <param name="model">El modelo, para recoger el Id.</param>
        /// <returns>Listado de acciones.</returns>
        protected override IList<ListAction> GetFormActions(DownloadFileFormModel model)
        {
            var actions = new List<ListAction>();


            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Downloads_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            }


            return actions;
        }

        /// <summary>
        /// Obtiene la accion de cancelar del formulario.
        /// </summary>
        /// <returns>Acción de cancelar.</returns>
        protected override ListAction GetCancelAction(DownloadFileFormModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), false, new { });
        }

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(DownloadFileFormModel model)
        {
            return new List<RelatedAction>();
        }

        /// <summary>
        /// Establece las pestañas de la izquierda de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormLeftTabs(DownloadFileFormModel model)
        {
            return new List<RelatedAction>();
        }

        /// <summary>
        /// Obtiene las acciones relacionadas con la entidad.
        /// </summary>
        /// <returns>Listado de acciones relacionadas.</returns>
        protected override IList<RelatedActionsGroup> GetFormRelatedActions(DownloadFileFormModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override ActionResult GetListResult(DownloadFileListModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                model.Items = model.Items ?? model.QueryItems.List();
                return new CsvResult(model.Items, new List<string> { "HasCachedAcl", "ActionNames", "NoInheritPermissions", "Contents", "Children", "FieldValues", "Schemas", "AclCache", "AclEntries", "Id", "Hash", "Code", "Reference", "Path", "Parent" });
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                model.Items = model.Items ?? model.QueryItems.List();
                return new XmlResult<DownloadFile>(model.Items.ToList());
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Size", this.Resource("Core, Size")},
                                             {"MimeType", this.Resource("Core, MimeType")},
                                             {"Category", this.Resource("Core, Category")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}

                                         };
                model.Items = model.Items ?? model.QueryItems.List();
                return new PdfResult(model.Items, "Listado de categorías", properties);
            }
            else if(model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Size", this.Resource("Core, Size")},
                                                {"MimeType", this.Resource("Core, MimeType")},
                                                {"Category", this.Resource("Core, Category")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };
                model.Items = model.Items ?? model.QueryItems.List();
                return new PrintPreviewResult(model.Items, this.Resource("Core, Categories"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        [RequiresPermission("")]
        public ActionResult GetDownloadFileLink(DownloadFileFormModel model)
        {
            model.Item = this.FileService.GetDowloadFile(model.Id);

            if (model.Item != null)
            {
                this.AuthorizationService.CheckStaticAccess("View", this.User, model.Item);

                return View("DownloadLink", model);
            }

            throw new ResourceNotFoundException(typeof(DownloadFile), model.Id);
        }


        [RequiresPermission("New")]
        public ActionResult AddDownload(DownloadFileFormModel model)
        {
            switch (model.Item.FileType)
            {
                case DownloadsType.Image:
                    model.PopupName = "PopupGallery";
                    break;

                case DownloadsType.File:
                    model.PopupName = "PopupDowloads";
                    break;
            }

            return View("AddImage", model);
        }

        [RequiresPermission("New")]
        [AcceptVerbs("POST")]
        public ActionResult SaveAddedDownload(DownloadFileFormModel model)
        {
            var result = new List<object>();

            if (model.UploadFileForm != null)
            {
                if (model.UploadFileForm.File != null)
                {
                    var stream =
                        RepositoryService.GetRepository(FileRepository.TempRepository).GetContent(
                            model.UploadFileForm.File.Path);

                    RepositoryService.GetRepository(NetworkModule.DownloadsRepository).SaveContent(stream, model.Item);

                    model.Item.MimeType = model.UploadFileForm.File.MimeType;
                    model.Item.Size = stream.Length;
                    model.Item.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.ToString(), model.SimpleTitle);
                    model.Item.Alt = model.Item.Title;
                    model.Item.Category = CategoryService.GetCategory(FileCategory.FileCategoryRoot);

                    if (string.IsNullOrEmpty(model.Item.Name))
                    {
                        model.Item.Name = model.UploadFileForm.File.Name;
                    }

                    stream.Close();
                }
            }


            if (model.Item != null)
            {
                model.Item.RepositoryName = NetworkModule.DownloadsRepository;

                switch (model.Item.FileType)
                {
                    case DownloadsType.Image:
                        result.Add(new
                                       {
                                           downloads = false,
                                       });
                        model.PopupName = "PopupGallery";
                        break;
                    case DownloadsType.File:
                        result.Add(new
                        {
                            downloads = true,
                        });
                        model.PopupName = "PopupDowloads";
                        break;
                }
            }

            model.Validate(this);

            if (ModelState.IsValid)
            {
                this.FileService.SaveDownloadFile(model.Item, false);
                result.Add(new { saved = true });
                return Json(result);
                
            }

            return View("AddImage", model);
        }

        [RequiresPermission("New")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult Prueba()
        {
            return View("Prueba");
        }
    }
}
