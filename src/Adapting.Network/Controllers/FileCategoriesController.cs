namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Attributes;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    using Models.Contents;
    using Services;

    [Area("Core")]
    [ManagesEntity("FileCategories")]
    public class FileCategoriesController : CommonController<StaticContentCategory, Guid, StaticContentCategoryListViewModel, StaticContentCategoryFormViewModel>
    {
        public IFileService FileService { get; set; }
        public ICategoryService CategoryService { get; set; }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupSelection(StaticContentCategoryFormViewModel model)
        {
            model.Item = LoadItem(model);

            model.RootCategories = this.CategoryService.FindAllRootCategories<FileCategory>().OrderBy(x => x.Name).ToList();
            
            return View("PopupSelector", model);
        }

        /// <summary>
        /// Llamado dentro de la acción List. Debe completarse porque aquí se carga la información en los
        /// listados para luego aplicar los filtros.
        /// </summary>
        /// <param name="model">The model.</param>
        protected override void OnList(StaticContentCategoryListViewModel model)
        {
            model.ListInfo.SetDefaults("Title", false);

            model.Items = this.CategoryService.FindAllCategories<FileCategory>();

            var rootCategories = this.CategoryService.FindAllRootCategories<FileCategory>();

            model.RootCategories = new List<StaticContentCategory>();

            foreach (var rootParent in rootCategories.OrderBy(x => x.Name))
            {
                model.RootCategories.Add(rootParent);
            }

        }

        /// <summary>
        /// Carga los datos del filtro a partir de lo que se recoge en el formulario de filtro.
        /// </summary>
        /// <returns>Devuelve el filtro para aplicar o null si no hay filtro.</returns>
        protected override IViewFilter<StaticContentCategory> BindFilter()
        {
            var filter = new StaticContentCategoryFilter();
            UpdateModel(filter);

            if (filter.Parent != null)
            {
                filter.SelectedParents = (filter.Parent).CalculateAllParents().ToList();

                if ((filter.Parent.Code != FileCategory.FileCategoryRoot && AuthorizationService.CheckAccess(this.User, new[] { "FileCategory_Edit" })) || ((this.User.IsInRole(Role.SuperUser) || this.User.IsInRole(Role.Partner))))
                {
                    filter.CanEdit = true;
                }
            }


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

        protected override PageInfo GetPageInfo(StaticContentCategoryFormViewModel model)
        {
            var title = model.Item.Title != null ? model.Item.Title.SingleString : string.Empty;

            return new PageInfo
            {
                Title = model.IsNew()
                                   ? string.Format("{0} : {1}", this.Resource("Core, FileCategory"), this.Resource("Core, New"))
                                   : this.Resource("Core, FileCategory") + "," + model.Item.Title.SingleString,
                Header = this.Resource("Core, FileCategories") + ": ",
                SubHeader = title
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
        protected override IList<RelatedAction> GetListRightTabs(StaticContentCategoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        /// <summary>
        /// Establece las pestañas de la izquierda de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListLeftTabs(StaticContentCategoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        /// <summary>
        /// Carga el item con los datos básicos especificados.
        /// </summary>
        /// <param name="model">The model. Debería tener por lo menos el Id establecido.</param>
        /// <returns>Una objeto del tipo de la entidad manejada.</returns>
        protected override StaticContentCategory LoadItem(StaticContentCategoryFormViewModel model)
        {
            return this.CategoryService.GetCategory(model.Id);
        }

        /// <summary>
        /// Carga los datos necesarios para mostrar el formulario de vista o edición.
        /// </summary>
        /// <param name="model">El modelo a completar.</param>
        protected override void LoadFormModelData(StaticContentCategoryFormViewModel model)
        {
            model.RootFileCategory = this.CategoryService.GetCategory(FileCategory.FileCategoryRoot);
        }

        /// <summary>
        /// Llamado dentro de la acción New. En general puede estar en blanco salvo que se necesite
        /// precargar datos del elemento específicos como valores por defecto.
        /// </summary>
        /// <param name="model">El modelo nuevo.</param>
        protected override void OnNew(StaticContentCategoryFormViewModel model)
        {
            UpdateModel(model);

            var a = ServiceLocator.Current.GetInstance<IFileService>();

            model.Item.Code = FileService.GenerateFileCategoryCode();

            
            model.RootFileCategory = this.CategoryService.GetCategory(FileCategory.FileCategoryRoot);
        }

        /// <summary>
        /// Llamado dentro de la acción Edit. En general puede estar en blanco salvo que haya que realizar
        /// alguna operación específica al editar una entidad.
        /// </summary>
        /// <param name="model">El modelo a editar.</param>
        protected override void OnEdit(StaticContentCategoryFormViewModel model)
        {

        }

        /// <summary>
        /// Llamado dentro de la acción Save. No debe dejarse en blanco ya que es el único punto donde se
        /// puede persistir el objeto creado/editado. Generalmente contendrá una llamada al servicio para
        /// hacer un Save de la entidad, como mínimo.
        /// </summary>
        /// <param name="model">El modelo cargado.</param>
        /// <param name="item">La entidad a guardar.</param>
        protected override void OnSave(StaticContentCategoryFormViewModel model, StaticContentCategory item)
        {
            item.Entity = "FileCategory";

            if (model.Item.Parent != null)
            {
                //Cambia la categoria padre, en caso de ser necesario.
                if (item.Parent != model.Item.Parent)
                {
                    if (item.Parent != null)
                    {
                        item.Parent.RemoveChildren(item);
                    }

                    model.Item.Parent.AddChildren(item);
                }

            }

            this.FileService.SaveFileCategory(item, model.HasChangeParent);
        }

        /// <summary>
        /// Llamado dentro de la acción Delete. No debe dejarse en blanco y contendrá los métodos específicos
        /// para eliminar la entidad indicada, típicamente una llamada al método Delete del servicio.
        /// </summary>
        /// <param name="model">El modelo cargado.</param>
        /// <param name="item">La entidad a eliminar.</param>
        protected override void OnDelete(StaticContentCategoryFormViewModel model, StaticContentCategory item)
        {
            try
            {
                this.FileService.DeleteFileCategory(item);

                TempData[MessageType.Success] = this.Resource("Core, FileCategoryDeleteSuccess");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }            
        }

        protected override bool OnMultipleDelete(StaticContentCategoryListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    this.FileService.DeleteFileCategory(item);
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
        protected override void OnShow(StaticContentCategoryFormViewModel model)
        {

        }

        /// <summary>
        /// Obtiene las acciones que aparecen al pie del formulario.
        /// </summary>
        /// <param name="model">El modelo, para recoger el Id.</param>
        /// <returns>Listado de acciones.</returns>
        protected override IList<ListAction> GetFormActions(StaticContentCategoryFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "FileCategories_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));

                if (!model.Item.IsProtected)
                {
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new {Id = model.Item.Id}));
                }
            }


            return actions;
        }

        /// <summary>
        /// Obtiene la accion de cancelar del formulario.
        /// </summary>
        /// <returns>Acción de cancelar.</returns>
        protected override ListAction GetCancelAction(StaticContentCategoryFormViewModel model)
        {
            if (!model.IsNew())
            {
                if (model.Item.Parent != null)
                {
                    return new ListAction("List", this.Resource("Core, Cancel"), new { parentId = model.Item.Parent.Id });
                }
            }
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(StaticContentCategoryFormViewModel model)
        {
            if (model.Item.NoInheritPermissions)
            {
                return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, StaticPermissions"),Url.Action("Show","FileCategoryPermissions",new{entity="FileCategory",Id=model.Id,area="Network"}),new{Class="tabgrande"},"NoInherit.png")
                       };
            }
            else
            {
                return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, StaticPermissions"),Url.Action("Show","FileCategoryPermissions",new{entity="FileCategory",Id=model.Id,area="Network"}),new{Class="tabgrande"},string.Empty)
                       };
            }
          
        }

        /// <summary>
        /// Establece las pestañas de la izquierda de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormLeftTabs(StaticContentCategoryFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, BasicData"),
                                             Url.Action("Show", "FileCategories", new {area = "Network", Id = model.Id,}),
                                             new {Class = "tabgrande selected"}, string.Empty)
                       };
        }

        /// <summary>
        /// Obtiene las acciones relacionadas con la entidad.
        /// </summary>
        /// <returns>Listado de acciones relacionadas.</returns>
        protected override IList<RelatedActionsGroup> GetFormRelatedActions(StaticContentCategoryFormViewModel model)
        {
            return GetCategoriesCommonOperations(this, model.Item);
        }


        public static IList<RelatedActionsGroup> GetCategoriesCommonOperations(Controller controller, StaticContentCategory category)
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(controller.Resource("Core, Print"), "javascript:print();",
                                                           "print")
                                     };

            if (authorizationService.CheckAccess(controller.User, new[] { "Permission_Edit" }))
            {
                relatedActions.Add(new RelatedAction(controller.Resource("Core, AssignPermissions"), controller.Url.Action("Step1", "StaticPermissions", new { area = "Network", staticId = category.Id }), "assign"));
            }

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = controller.Resource("Core, Actions") } };
        }

        protected override ActionResult GetListResult(StaticContentCategoryListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                return new CsvResult(model.Items);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                return new XmlResult<StaticContentCategory>(model.Items);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")},
                                             {"DateModified", this.Resource("Core, DateModified")},

                                         };

                return new PdfResult(model.Items, "Listado de categorías", properties);
            }else if(model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Core, Categories"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        [RequiresPermission("View")]
        public JsonResult GetChilFileCategoriesBrowser(string root, string fileCategoryId)
        {
            var result = new List<object>();

            var currentCategory = new StaticContentCategory();

            Guid categoryId;

            if (Guid.TryParse(fileCategoryId, out categoryId))
            {
                currentCategory = this.CategoryService.GetCategory(categoryId);
            }

            Guid rootId;

            if (Guid.TryParse(root, out rootId))
            {
                var category = this.CategoryService.GetCategory(rootId);

                var subCategory = category.GetContents<StaticContentCategory>();

                foreach (var child in subCategory.OrderBy(x => x.Name))
                {
                    var numChildren = child.Children.Count;

                    result.Add(new
                    {
                        text = child.Name,
                        href =
                    Url.Action("List", "FileCategories", new { parentId = child.Id }),
                        expanded = false,
                        hasChildren = numChildren > 0,
                        id = child.Id,
                        classes =
                    string.Format("{0} {1}", "tipodoc",
                                  child == currentCategory ? "selected" : ""),
                        linked = true
                    }
                        );

                }
            }


            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}
