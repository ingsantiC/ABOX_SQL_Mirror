namespace Adapting.News.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    using Adapting.Core.Web.Events;

    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Network.Models.Contents;
    using Services;


    [Area("News")]
    [ManagesEntity("Category")]
    public class CategoriesController : CommonController<StaticContentCategory, Guid, StaticContentCategoryListViewModel, StaticContentCategoryFormViewModel>
    {
        public INewsService NewsService { get; set;}
        public ICategoryService CategoryService { get; set; }

        public IContentService ContentService { get; set; }


        protected override void OnList(StaticContentCategoryListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            model.Items = this.CategoryService.FindAllCategories<Category>();
        }

        protected override bool OnMultipleDelete(StaticContentCategoryListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    this.NewsService.DeleteCategory(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

        protected override IViewFilter<StaticContentCategory> BindFilter()
        {
            var filter = new StaticContentCategoryFilter();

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

        protected override IList<ListAction> GetDropDownActions()
        {
            var actions = new List<ListAction>();

            // Registro a evento para acciones personalizadas
            ContentService.BeforeShowListDropDownActionsEvent(typeof(Category), new ListActionsEventArgs() { Actions = actions, Controller = this });

            return actions;
        }

        protected override IList<RelatedAction> GetListRightTabs(StaticContentCategoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(StaticContentCategoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override StaticContentCategory LoadItem(StaticContentCategoryFormViewModel model)
        {
            return this.CategoryService.GetCategory(model.Id);
        }

        protected override void LoadFormModelData(StaticContentCategoryFormViewModel model)
        {
            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        protected override void OnNew(StaticContentCategoryFormViewModel model)
        {
            model.Item.Code = NewsService.GenerateCategoryCode();
        }

        protected override void OnEdit(StaticContentCategoryFormViewModel model)
        {
            
        }

        protected override void OnSave(StaticContentCategoryFormViewModel model, StaticContentCategory item)
        {
            item.Entity = "Category";

            if (item.Parent == null)
            {
                var rootCategory=CategoryService.GetRootCategory<Category>();
                
                rootCategory.AddChildren(item);

                item.Parent = rootCategory;
            }

            this.NewsService.SaveCategory(item);
        }

        protected override void OnDelete(StaticContentCategoryFormViewModel model, StaticContentCategory item)
        {
            try
            {
                if (!item.IsProtected)
                {
                    this.NewsService.DeleteCategory(item);
                }
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(StaticContentCategoryFormViewModel model)
        {
            
        }

        protected override IList<ListAction> GetFormActions(StaticContentCategoryFormViewModel model)
        {
            var actions = new List<ListAction>();
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Category_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));

                if (!model.Item.IsProtected)
                {
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new {Id = model.Item.Id}));
                }
            }

            return actions;
        }

        protected override ListAction GetCancelAction(StaticContentCategoryFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(StaticContentCategoryFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Document, StaticPermissions"), this.Url.Action("Show","CategoryPermission",new {Id=model.Id, entity="category"}), new {Class="tabgrande"},string.Empty)
                       };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(StaticContentCategoryFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Categories",new {Id=model.Id}), new {Class="tabgrande selected"},string.Empty)
                       };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(StaticContentCategoryFormViewModel model)
        {
            return GetCategoriesCommonOperations(this, model.Item);
        }


        protected override ActionResult GetListResult(StaticContentCategoryListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                return new CsvResult(model.Items);
            } else if (model.ListInfo.Format == ListFormat.Xml)
            {

                return new XmlResult<StaticContentCategory>(model.Items);
            } else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")},
                                             {"DateModified", this.Resource("Core, DateModified")},

                                         };

                return new PdfResult(model.Items, "Listado de categorías", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("News, Categories"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code)
        {
            var categories = this.CategoryService.GetCategory(code);

            return Json(categories != null);
        }


        protected override PageInfo GetPageInfo(StaticContentCategoryFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("News, Category"), this.Resource("Core, New")) : this.Resource("News, Category") + "," + model.Item.Title.SingleString,
            };
        }


        [RequiresPermission("View")]
        public ActionResult ShowPopupCategories(StaticContentCategoryPopupViewModel model, ListInfo listInfo)
        {
            model.All = CategoryService.FindAllCategories<Category>();

            model.Selected = new List<StaticContentCategory>();

            model.ListInfo = listInfo;
            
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
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            foreach (var categoryId in model.SelectedIds.Split(','))
            {
                foreach (var category in model.All)
                {
                    if (categoryId == category.Reference)
                    {
                        model.Selected.Add(category);
                        break;
                    }
                }
            }

            return View("PopupCategories", model);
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

            // Punto de extensión para añadir nuevas acciones
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var eventArgs = new FormActionsEventArgs() { Actions = relatedActions, Controller = controller };

            contentService.BeforeShowFormRelatedActionsEvent(category, eventArgs);

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = controller.Resource("Core, Actions") } };
        }

    }
   
}
