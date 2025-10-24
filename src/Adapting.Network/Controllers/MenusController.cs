using System;

namespace Adapting.Network.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Web.Mvc;

    using Adapting.Core.Membership;

    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Util;
    using Core.Portal;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Providers;
    using Helpers;
    using Models.Portal;
    using Services;
    using Core.Web.ActionResults;
    using Adapting.Core.Web.Settings;

    [Area("Network")]
    [ManagesEntity("Menu")]
    public class MenusController : CommonController<Menu, int, MenuListViewModel, MenuFormViewModel>
    {
        public ISiteService SiteService { get; set; }

        public IUserService UserService { get; set; }

        public IModuleProvider ModuleProvider { get; set; }
        public IApplicationService ApplicationService { get; set; }

        protected override void OnList(MenuListViewModel model)
        {
            model.ListInfo.SetDefaults("Position", false);

            var siteViewId = int.Parse(Request.Params["siteView"]);

            model.SiteView = SiteService.GetSiteView(siteViewId);

            model.Items = siteViewId > 0 ? SiteService.GetMenusBySiteView(SiteService.GetSiteView(siteViewId)).ToList() : SiteService.GetMenus().ToList();
        }

        protected override IViewFilter<Menu> BindFilter()
        {
            var filter = new MenuFilter();

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete",
                                          this.Resource("Core, Delete"),
                                          this.Resource("Core, AlertDelete")),
                                          new ListAction("MultipleDuplicate",
                                          this.Resource("Core, Duplicate"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(MenuListViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, Menus"), this.Url.Action("List","Menus",new {siteview=model.SiteView.Id}), new {Class="tabgrande selected"},string.Empty)
                       };

        }

        protected override IList<RelatedAction> GetListLeftTabs(MenuListViewModel model)
        {
            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","SiteViews",new {Id=model.SiteView.Id}), new {Class="tabgrande"},string.Empty)
                       };
        }

        protected override Menu LoadItem(MenuFormViewModel model)
        {
            return SiteService.GetMenu(model.Id);
        }

        protected override void LoadFormModelData(MenuFormViewModel model)
        {
            model.LinkType = MenuHelpers.GetMenuLinkType(model.Item);

            if (model.LinkType == LinkType.Internal)
            {

                var route = model.Item.DefaultRoute.Split('/');

                model.ControllerName = route[0];

                var action = route[1].Split('?');

                model.ActionName = action[0];

                if (action.Length > 1)
                {
                    model.Parameters = action[1];
                }
            }

            model.SiteViews = new SelectList(SiteService.FindAllSiteViews(),
                                             "Id",
                                             "Name",
                                             model.Item.SiteView == null ? string.Empty : model.Item.SiteView.Id.ToString());

            model.ControllerNames = new SelectList(ModuleProvider.ManagementEntityControllers,
                                                   "Name",
                                                   "Name",
                                                   model.ControllerName);

            var moduleNames = (from m in ApplicationService.GetModules()
                               select m.Name).ToList();

            var moduleNamesTraslated = new Dictionary<string, string>();

            foreach (var moduleName in moduleNames)
            {
                moduleNamesTraslated.Add(moduleName, this.Resource(string.Format("Core, {0}Module", moduleName)));
            }

            // ordenamos los módulos alfabéticamente
            var sortedModules = (from moduleName in moduleNamesTraslated orderby moduleName.Value ascending select moduleName).ToList();

            moduleNamesTraslated.Clear();

            foreach (var sortedModule in sortedModules)
            {
                moduleNamesTraslated.Add(sortedModule.Key, sortedModule.Value);
            }

            model.ModuleNames = new SelectList(moduleNamesTraslated, "key", "value", model.Item.ModuleName);


            model.SiteViewId = model.Item.SiteView == null ? int.Parse(Request.Params["siteviewId"]) : model.Item.SiteView.Id;

            model.Item.SiteView = SiteService.GetSiteView(model.SiteViewId);
        }

        protected override void OnNew(MenuFormViewModel model)
        {
            model.ViewRoles = new List<Role>(){ UserService.GetRole(Role.All) };
        }

        protected override void OnEdit(MenuFormViewModel model)
        {
        }

        protected override void OnSave(MenuFormViewModel model, Menu item)
        {
            if (model.IsNew())
            {
                MenuEntry root = new RootMenuEntry { Active = false, Name = new CultureString(Thread.CurrentThread.CurrentCulture.Name, "Root" + item.Name), Parent = null, Position = 0 };

                this.SiteService.SaveMenuEntry(root);

                item.RootEntry = root;
            }

            // Actualiza las entradas de menú
            this.UpdateMenuEntryOrder(item);
            
            this.SiteService.SaveMenu(item);
        }

        protected override void OnDelete(MenuFormViewModel model, Menu item)
        {
            this.SiteService.DeleteMenu(item);
        }

        protected override void OnShow(MenuFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(MenuFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Menu_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(MenuFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { siteview = model.Item.SiteView.Id });
        }

        protected override IList<RelatedAction> GetFormRightTabs(MenuFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(MenuFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(MenuFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }


        protected override PageInfo GetPageInfo(MenuFormViewModel model)
        {
            return new PageInfo
                       {
                           Title =
                               model.Item.Id == 0
                                   ? string.Format("{0} : {1}", this.Resource("Core, Menu"), this.Resource("Core, New"))
                                   : string.Format("{0},{1}", this.Resource("Core, Menu"), model.Item.Name.SingleString)
                       };
        }

        protected override ActionResult GetListResult(MenuListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id" };

                return new XmlResult<Menu>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"ModuleName", this.Resource("Core, Module")}
                                         };

                return new PdfResult(model.Items, "Listado de roles", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"ModuleName", this.Resource("Core, Module")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Core, menus"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            model.CancelAction = new ListAction("List", this.Resource("Core, Cancel"), new { Controller = "SiteViews" });

            return View("List", model);
        }

        private void UpdateMenuEntryOrder(Menu menu)
        {
            // Actualizamos el orden de las entradas de menú

            var level1Entries = this.ValueProvider.GetValue("h_entriesLevel1");

            if (level1Entries != null)
            {
                var listOrderLevel1 = level1Entries.AttemptedValue.Split(',');

                var chieldEntriesLvl1 = ChangeParentMenuEntryPosition(menu.RootEntry, listOrderLevel1);
                foreach (var entryLevel1 in chieldEntriesLvl1)
                {
                    SetMenuEntryPosition(entryLevel1, listOrderLevel1);

                    var level2Entries = this.ValueProvider.GetValue("h_entriesLevel2_" + entryLevel1.Id);

                    if (level2Entries != null)
                    {
                        var listOrderLevel2 = level2Entries.AttemptedValue.Split(',');

                        var chieldEntriesLvl2 = ChangeParentMenuEntryPosition(entryLevel1, listOrderLevel2);
                        foreach (var entryLevel2 in chieldEntriesLvl2)
                        {
                            SetMenuEntryPosition(entryLevel2, listOrderLevel2);

                            var level3Entries = this.ValueProvider.GetValue("h_entriesLevel3_" + entryLevel2.Id);

                            if (level3Entries != null)
                            {
                                var listOrderLevel3 = level3Entries.AttemptedValue.Split(',');
                                var chieldEntriesLvl3 = ChangeParentMenuEntryPosition(entryLevel2, listOrderLevel3);
                                foreach (var entryLevel3 in chieldEntriesLvl3)
                                {
                                    SetMenuEntryPosition(entryLevel3, listOrderLevel3);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void SetMenuEntryPosition(MenuEntry entry, string[] listOrder)
        {
            // busco en que posición del vector esta el elemento actual
            int pos = 0;

            foreach (var idli in listOrder)
            {
                var id = idli.Split('_');
                pos++;

                if (id[1] == entry.Id.ToString())
                {
                    entry.Position = pos;
                    break;
                }
            }

            SiteService.UpdateMenuEntry(entry);
        }

        private IList<ActionMenuEntry> ChangeParentMenuEntryPosition(MenuEntry parent, string[] listChildNew)
        {
            if (listChildNew.Any() && !string.IsNullOrEmpty(listChildNew[0]))
            {
                var ids = listChildNew.Select(s => s.Split('_')[1]).ToList();
                var listChild = parent.ChildEntries.Select(x => x.Id.ToString());

                var result = from l1 in ids where !(from l2 in listChild select l2).Contains(l1) select l1;

                //hacer empanada
                var enumerable = result as List<string> ?? result.ToList();
                if (enumerable.Any())
                {
                    foreach (var id in enumerable)
                    {
                        Guid guid;
                        Guid.TryParse(id, out guid);
                        var child = SiteService.GetMenuEntry(guid);
                        child.Parent = parent;
                        parent.AddMenuEntry(child);
                        SiteService.SaveMenuEntry(child);
                    }
                    SiteService.UpdateMenuEntry(parent);
                }
            }
            return parent.ChildEntries;
        }

        /// <summary>
        /// Obtiene los nombres de los controladores a partir del módulo
        /// </summary>
        /// <param name="sourceName">Nombre del módulo</param>
        /// <returns></returns>
        [RequiresPermission("View")]
        public ActionResult GetContents(string sourceName)
        {
            sourceName = sourceName == "System" ? "Network" : sourceName;

            var controllers = new List<string>();

            if (string.IsNullOrEmpty(sourceName))
            {
                return Json(controllers);
            }

            if (ModuleProvider != null)
            {
                controllers = (from controller in ModuleProvider.Controllers.Where(x => x.Module == sourceName && !x.IsProtected)
                               select controller.Name).Distinct().ToList();
            }

            var controllersTranslated = new Dictionary<string, string>();
            foreach (var controller in controllers)
            {
                controllersTranslated.Add(controller, this.Resource(sourceName + ", " + controller));
            }

            return Json(controllersTranslated.OrderBy(x => x.Value));
        }

        /// <summary>
        /// Obtiene los nombres de las acciones a partir del controlador
        /// </summary>
        /// <param name="sourceName">Nombre del controlador</param>
        /// <param name="module">Nombre del modulo</param>
        /// <returns></returns>
        [RequiresPermission("View")]
        public ActionResult GetActions(string sourceName, string module)
        {
            IList<string> actions = new List<string>();

            if (string.IsNullOrEmpty(sourceName))
            {
                return Json(actions);
            }

            if (ModuleProvider != null)
            {
                var controllerInfo = ModuleProvider.GetController(sourceName, module);
                if (controllerInfo == null)
                {
                    return Json(actions);
                }

                actions =
                    (from info in controllerInfo.GetVisibleActions()
                     orderby info.Name
                     select info.Name)
                        .ToList();
            }

            var actionsTransalated = new Dictionary<string, string>();
            foreach (var action in actions)
            {
                if (!actionsTransalated.Keys.Contains(action))
                {
                    actionsTransalated.Add(action, this.Resource("Network, " + action));
                }
            }

            return Json(actionsTransalated.OrderBy(x => x.Value));
        }

        [RequiresPermission("View")]
        public ActionResult GetRequiredParameters(string controllerName, string actionName, string moduleName)
        {
            string parameters = "";


            ActionInfo action = ModuleProvider.GetController(controllerName, moduleName).GetAction(actionName);
            foreach (var p in action.Parameters)
            {
                parameters += p.ParameterName + ",";
            }

            return Json(parameters);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveUp(string id)
        {
            var model = new MenuListViewModel();

            int fieldIdInt;
            if (int.TryParse(id, out fieldIdInt))
            {
                var menu = SiteService.GetMenu(fieldIdInt);

                var previousMenu = SiteService.GetPreviousMenu(menu);

                SiteService.ChangeMenuPositions(menu, previousMenu);

                model.Items = SiteService.GetMenusBySiteView(menu.SiteView);


                TempData[MessageType.Success] = this.Resource("Core, ModifiedOrder");
            }

            return View("Grid", model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveDown(string id)
        {
            var model = new MenuListViewModel();

            int fieldIdInt;
            if (int.TryParse(id, out fieldIdInt))
            {
                var menu = SiteService.GetMenu(fieldIdInt);

                var nextMenu = SiteService.GetNextMenu(menu);

                SiteService.ChangeMenuPositions(menu, nextMenu);

                model.Items = SiteService.GetMenusBySiteView(menu.SiteView);

                TempData[MessageType.Success] = this.Resource("Core, ModifiedOrder");
            }

            return View("Grid", model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveTop(string id)
        {
            var model = new MenuListViewModel();

            int menuIdInt;
            if (int.TryParse(id, out menuIdInt))
            {
                var menu = SiteService.GetMenu(menuIdInt);

                var oldPosition = menu.Position;

                menu.Position = 1;
                SiteService.UpdateMenu(menu);

                model.Items = SiteService.GetMenusBySiteView(menu.SiteView).ToList();

                // Actualizamos las posiciones de los menus de ese site
                foreach (var m in model.Items)
                {
                    if (m != menu && m.Position < oldPosition)
                    {
                        m.Position++;
                        SiteService.UpdateMenu(m);
                    }
                }

                model.Items = SiteService.GetMenusBySiteView(menu.SiteView).ToList();

                TempData[MessageType.Success] = this.Resource("Core, ModifiedOrder");
            }

            return View("Grid", model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveBottom(string id)
        {
            var model = new MenuListViewModel();

            int menuIdInt;
            if (int.TryParse(id, out menuIdInt))
            {
                var menu = SiteService.GetMenu(menuIdInt);

                var lastMenu = SiteService.GetLastMenu(menu);

                var oldPosition = menu.Position;

                menu.Position = lastMenu.Position;

                model.Items = SiteService.GetMenusBySiteView(menu.SiteView).ToList();

                foreach (var m in model.Items.Where(x => x.Position > oldPosition))
                {
                    if (m != menu)
                    {
                        m.Position--;
                        SiteService.UpdateMenu(m);
                    }
                }

                SiteService.UpdateMenu(menu);

                model.Items = SiteService.GetMenusBySiteView(menu.SiteView).ToList();

                TempData[MessageType.Success] = this.Resource("Core, ModifiedOrder");
            }

            return View("Grid", model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult Grid(MenuListViewModel model)
        {
            return View("Grid", model);
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var menus = new List<Menu>();

            menus.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.SiteService.GetMenu(x), this);


            foreach (var menu in menus)
            {
                SiteService.DeleteMenu(menu);
            }

            TempData[MessageType.Success] = this.Resource("Messages, DeleteMenus");


            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            return RedirectToRoute("Menus/List");
        }


        /// <summary>
        /// Duplica las keywords de un documento al documento copia
        /// </summary>
        /// <param name="source">Documento original</param>
        /// <param name="target">Documento al que se van a copiar las keywords</param>
        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDuplicate()
        {
            var menus = new List<Menu>();

            menus.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.SiteService.GetMenu(x), this);

            foreach (var menu in menus)
            {
                SiteService.CreateAndSaveMenuCopy(menu);
            }

            TempData[MessageType.Success] = this.Resource("Messages, DuplicateMenus");


            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            return RedirectToRoute("Menus/List");
        }

        protected override PageInfo GetListPageInfo(MenuListViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Core, SiteView") + "," + model.SiteView.Name,
            };
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ShowMySpace()
        {
            if (GlobalSettings.Current.ShowMySpace && Request.IsAuthenticated && !HttpContext.User.IsInRole(Role.Passive))
            {
                return Json(true);
            }
            
            return Json(false);
        }
    }
}