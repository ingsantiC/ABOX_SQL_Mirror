using Adapting.Common.Exceptions;

namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.Contracts;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Threading;
    using System.Web.Mvc;
    using Adapting.Core.Contents;
    using Core.Portal;
    using Core.Web.ActionFilters;
    using Core.Web.Binding;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Providers;
    using Models.Portal;
    using Common.Attributes;
    using Common.Util;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Membership;
    using ValidationHelpers = Common.Validation.ValidationHelpers;

    [Area("Network")]
    [ManagesEntity("MenuEntry")]
    public class MenuEntriesController : CommonController<MenuEntryViewModel, Guid>
    {
        private readonly ISiteService siteService;
        private readonly IModuleProvider moduleProvider;
        private readonly IUserService userService;
        private readonly IContentService contentService;

        public MenuEntriesController(ISiteService siteService, IModuleProvider moduleProvider, IUserService userService, IContentService contentService)
        {
            this.siteService = siteService;
            this.moduleProvider = moduleProvider;
            this.userService = userService;
            this.contentService = contentService;
        }

        protected override void LoadModel(Guid id)
        {
            base.LoadModel(id);

            Model.Item = siteService.GetMenuEntry(id);

            Model.CurrentMenu = siteService.GetMenu(Model.Item);

            if (Model.Item != null)
            {
                CustomFieldHelper.LoadFriendlyUrl(Model.Item);
            }
        }

        [RequiresPermission("Edit")]
        public ActionResult DuplicateMenuEntry(string id, string menuId)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData[MessageType.Error] = "id nulo";
            }

            Guid guid;
            Guid.TryParse(id, out guid);

            var menuEntry = siteService.GetMenuEntry(guid);

            if (menuEntry == null)
            {
                TempData[MessageType.Error] = "menu no encontrado";
            }
            else
            {
                try
                {
                    siteService.DuplicateMenuEntries((ActionMenuEntry)menuEntry, menuEntry.Parent);
                }
                catch (OperationNotPossibleException ex)
                {
                    TempData[MessageType.Error] = ex.Message + "<br />";
                }


                TempData[MessageType.Success] = this.Resource("Messages, DuplicateMenus");
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("Menus/Edit", new { Id = menuId });
        }

        [RequiresPermission("Edit")]
        public ActionResult ChangeStateMasive(string id, string menuId, bool state)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData[MessageType.Error] = "id nulo";
            }

            Guid guid;
            Guid.TryParse(id, out guid);

            var menuEntry = siteService.GetMenuEntry(guid);

            if (menuEntry == null)
            {
                TempData[MessageType.Error] = "menu no encontrado";
            }
            else
            {
                try
                {
                    siteService.ChangeStateMasive((ActionMenuEntry)menuEntry, state);
                }
                catch (OperationNotPossibleException ex)
                {
                    TempData[MessageType.Error] = ex.Message + "<br />";
                }


                TempData[MessageType.Success] = this.Resource("Messages, MasiveMenus");
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("Menus/Edit", new { Id = menuId });
        }

        protected override void BindModel()
        {
            base.BindModel();

            var entry = Model.Item as ActionMenuEntry;

            UpdateModel(entry, new[] { "controllerName", "actionName", "parameters" }, this.Form.ToValueProvider());

            entry.Name = BindingHelpers.BindTagCultureString(entry.Name, "name", this.Form, this);
            entry.Code = this.Form["code"];

            var isActive = this.Form["active"];
            bool.TryParse(this.Form["active"], out bool active);
            entry.Active = active;

            entry.FriendlyUrl = ModelBindingHelper.BindCultureString("friendlyurl", this.Form.ToValueProvider());

            Model.CurrentMenu = siteService.GetMenu(Model.Item);

            entry.Module = Request.Params["moduleName"];

            if (Request.Params["parentId"].IsGuid())
            {
                var parentId = new Guid(Request.Params["parentId"]);

                RouteParams.Add("parentId", parentId);
                entry.Parent = siteService.GetMenuEntry(parentId);
            }


            int menuId;

            if (int.TryParse(Request.Params["menuId"], out menuId))
            {
                Model.CurrentMenu = siteService.GetMenu(menuId);
            }

            entry.LinkType = (MenuLinkType)Enum.Parse(typeof(MenuLinkType), Form["type"], true);

            if (entry.LinkType == MenuLinkType.Internal && !string.IsNullOrEmpty(this.Form["controllerName"]))
            {
                entry.ControllerName = this.Form["controllerName"];

                entry.Module = moduleProvider.GetControllerFromAllModules(entry.ControllerName).Module;

                var actionName = this.Form["actionName"];

                if (!string.IsNullOrEmpty(actionName))
                {
                    entry.ActionName = actionName.Split('.')[1];
                    entry.Parameters = this.Form["parameters"];
                }
                else
                {
                    entry.ActionName = string.Empty;
                }

                entry.Url = string.Empty;
                entry.Target = Form["target"].Split(',')[0] == "true" ? "_blank" : "";
            }
            else if (entry.LinkType == MenuLinkType.WebPage)
            {
                var webPage = new Guid(Form["webPage"]);

                entry.StaticContent = contentService.GetContent(webPage);
            }
            else
            {
                entry.Target = Form["target"].Split(',')[0] == "true" ? "_blank" : "";
                entry.ActionName = string.Empty;
                entry.ControllerName = string.Empty;
                entry.Parameters = string.Empty;
                entry.Url = Form["url"].Contains("://") ? Form["url"] : string.Format("http://{0}", Form["url"]);
            }

            Model.Item.ViewRoles = new List<Role>();

            var valueProvider = Form.ToValueProvider();

            var result = ValueProvider.GetValue("RoleLinkDefaultValue");

            if (result == null)
            {
                Model.Item.ViewRoles = new List<Role>();
            }
            else
            {
                this.ViewData.ModelState.SetModelValue("RoleLinkDefaultValue", result);

                var guids = result.AttemptedValue.Split(',');

                var list = new List<Role>();

                foreach (var id in guids)
                {
                    Guid oId;

                    if (!string.IsNullOrEmpty(id))
                    {
                        if (id.IsGuid())
                        {
                            oId = new Guid(id);
                            list.Add(userService.GetOrCreateAnyRol(oId));
                        }
                        else
                        {
                            //Se ha realizado la comprabación id.Substring(2) porque esto se utiliza para roles de organizaciones, usuarios y rol-rol.
                            //El formato que viene es r_GUID, o_GUID, u_GUID esto no afecta el funcionamiento normal. (Excatamente se utiliza para la vista de popups para
                            //selección de roles (RoleLink) que se ha colocado en Menus y Submenus
                            list.Add(Guid.TryParse(id.Substring(2), out oId) ? userService.GetOrCreateAnyRol(oId) : userService.GetOrCreateAnyRol(id));
                        }
                    }
                }

                Model.Item.ViewRoles = list;
            }

        }

        protected override void ValidateModel()
        {
            base.ValidateModel();

            if (string.IsNullOrEmpty(Model.Item.Name.SingleString))
            {
                ModelState.AddModelError("name", this.Resource("Core, NotEmpty"));
            }

            if (((ActionMenuEntry)Model.Item).LinkType == MenuLinkType.Internal)
            {
                if (string.IsNullOrEmpty(((ActionMenuEntry)Model.Item).ControllerName))
                {
                    ModelState.AddModelError("controllerName", this.Resource("Messages, SelectContent"));
                }

                if (string.IsNullOrEmpty(((ActionMenuEntry)Model.Item).ActionName))
                {
                    ModelState.AddModelError("actionName", this.Resource("Messages, SelectActionName"));
                }

                bool isvalid;

                var invalidLanguages = this.siteService.ValidateFriendlyUrls(Model.Item, Model.Item.FriendlyUrl, out isvalid);

                if (!isvalid)
                {
                    var sbLanguages = new StringBuilder();


                    foreach (var language in invalidLanguages)
                    {
                        var cInfo = new CultureInfo(language);

                        sbLanguages.AppendFormat("{0}, ", cInfo.DisplayName);
                    }

                    ModelState.AddModelError("friendlyurl", this.Resource("Messages, InvalidfFriendlyUrls", sbLanguages));
                }
            }
            else
            {
                var message = string.Empty;

                if (((ActionMenuEntry)Model.Item).LinkType == MenuLinkType.External && !ValidationHelpers.IsValidUrl(((ActionMenuEntry)Model.Item).Url, out message))
                {
                    ModelState.AddModelError("url", "La dirección web no es correcta." + message);
                }
            }
        }

        protected override void OnNew()
        {
            Model.Cultures = GlobalSettings.Current.AvailableCultures;            

            // Hay que poner algo para que no sea null
            Model.Item = new ActionMenuEntry();

            Model.Item.ViewRoles = new List<Role>();

            Model.Item.ViewRoles.Add(userService.GetRole(Role.All));

            Model.ControllersNames = new SelectList(GetAvailableContents().OrderBy(x => x.Value), "Key", "Value");

            int menuId;

            if (int.TryParse(Request.Params["menuId"], out menuId))
            {
                Model.CurrentMenu = siteService.GetMenu(menuId);
            }

            if (Request.Params["parentId"].IsGuid())
            {
                var parentId = new Guid(Request.Params["parentId"]);

                Model.Item.Parent = siteService.GetMenuEntry(parentId);
            }

            Model.ModuleName = Request.Params["moduleName"];

            SetFormAction(Model);
        }

        private Dictionary<string, string> GetAvailableContents()
        {
            var controllers = new List<ControllerInfo>();
            if (moduleProvider != null)
            {
                controllers = (from controller in moduleProvider.Controllers.Where(x => x.IsProtected == false)
                               select controller).Distinct().ToList();
            }

            var controllersTranslated = new Dictionary<string, string>();
            foreach (var controller in controllers)
            {
                if (!controllersTranslated.ContainsKey(controller.Name) && !controllersTranslated.ContainsKey(controller.EntityName) && !string.IsNullOrEmpty(controller.Name))
                {
                    if (controller.Name == "Home" && controller.Module != "Network")
                    {
                        controllersTranslated.Add(string.Format("{0}_{1}", controller.Name, controller.Module), this.Resource(controller.Module + ", " + controller.Name));

                    }
                    else
                    {
                        if (controller.Name == "StaticContentLogs")
                        {
                            controllersTranslated.Add("StaticContentLog", this.Resource(controller.Module + ", " + controller.Name));
                        }
                        else
                        {
                            controllersTranslated.Add(controller.Name, this.Resource(controller.Module + ", " + controller.Name));
                        }

                    }
                }
            }
            return controllersTranslated;
        }

        protected override void OnBeforeCreate()
        {
            base.OnBeforeCreate();

            Model.Item = new ActionMenuEntry();
        }

        protected override void OnCreate()
        {
            base.OnCreate();

            // Le asigno el orden máximo+1 a la nueva entrada de menú
            if (Model.Item.Parent != null)
            {
                Model.Item.Position = siteService.GetMaxMenuEntryPosition(Model.Item.Parent) + 1;
            }

            siteService.SaveMenuEntry(Model.Item);

            siteService.SaveFriendlyUrls(Model.Item);

            // TODO :: No estoy seguro que se se guarde bien la jerarquía
            if (Model.Item.Parent != null)
            {
                Model.Item.Parent.ChildEntries.Add((ActionMenuEntry)Model.Item);
                siteService.SaveMenuEntry(Model.Item.Parent);
            }

            RemoveMenuCache(Model.Item);
        }

        /// <summary>
        /// Para que se refresque el menú en pantalla, borramos si existe cache del menú en sesión
        /// </summary>
        /// <param name="menuEntry"></param>
        private void RemoveMenuCache(MenuEntry menuEntry)
        {
            var currentMenu = siteService.GetMenu(Model.Item);

            if (HttpContext == null) return;

            foreach (var subEntry in currentMenu.RootEntry.ChildEntries)
            {
                var menuCacheKey = string.Format("{0}_{1}_{2}", new[] { HttpContext.User.Identity.Name, currentMenu.RootEntry.Name == null ? string.Empty : currentMenu.RootEntry.Name.ToString(), subEntry.Name.ToString() });

                if (HttpContext.Session != null && HttpContext.Session[menuCacheKey] != null)
                {
                    HttpContext.Session[menuCacheKey] = null;
                }
            }
        }

        protected override void OnEdit()
        {
            var actionMenuEntry = Model.Item as ActionMenuEntry;

            if (actionMenuEntry != null)
            {
                Model.Item = actionMenuEntry;
                var menuId = Request.Params["menuId"] ?? string.Empty;
                int id;
                if (int.TryParse(menuId,out id))
                {
                    var menu = siteService.GetMenu(id);
                    if (menu != null)
                    {
                        Model.CurrentMenu = menu;
                    }
                }
            }

            Model.Cultures = GlobalSettings.Current.AvailableCultures;

            if (Model.Item is ActionMenuEntry)
            {
                var aMenuEntry = Model.Item as ActionMenuEntry;

                if (HttpContext.Application != null)
                {
                    Model.ControllersNames = new SelectList(GetAvailableContents().OrderBy(x => x.Value), "Key", "Value", ((ActionMenuEntry)Model.Item).ControllerName);
                    Model.ActionSelected = aMenuEntry.ActionName;
                }
            }

            SetFormAction(Model);
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            siteService.UpdateMenuEntry(Model.Item);

            siteService.SaveFriendlyUrls(Model.Item);

            RemoveMenuCache(Model.Item);
        }

        protected override void OnList()
        {
            base.OnList();

            Model.Items = siteService.FindAllMenuEntries();
        }


        protected override void OnDelete()
        {
            base.OnDelete();

            siteService.DeleteMenuEntry(Model.Item);
        }

        protected override PageInfo GetPageInfo(MenuEntryViewModel model)
        {
            return new PageInfo()
                       {
                           Title =
                               model.Item.Id == Guid.Empty
                                   ? string.Format("{0} : {1}", this.Resource("Core, MenuEntry"), this.Resource("Core, New"))
                                   : string.Format("{0},{1}", this.Resource("Core, MenuEntry"), model.Item.Name.ToString(Thread.CurrentThread.CurrentCulture.Name)),

                           Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("Core, Menus"), "List",
                                                           new {Controller = "Menus"})
                                        }
                       };
        }

        [AcceptVerbs("GET")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveUp(Guid? id)
        {
            Contract.Requires(id != null, this.Resource("Messages, NoNullId"));

            if (id.HasValue)
            {
                LoadModel(id.Value);
            }

            MenuEntry entry = siteService.GetMenuEntryByPosition(Model.Item.Parent, Model.Item.Position - 1);
            ChangeEntryPosition(entry);

            return RedirectToAction("Edit", "Menus", new { id = siteService.GetMenu(Model.Item).Id });
        }

        [AcceptVerbs("GET")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveDown(Guid? id)
        {
            Contract.Requires(id != null, this.Resource("Messages, NoNullId"));

            if (id.HasValue)
            {
                LoadModel(id.Value);
            }

            MenuEntry entry = siteService.GetMenuEntryByPosition(Model.Item.Parent, Model.Item.Position + 1);
            ChangeEntryPosition(entry);

            return RedirectToAction("Edit", "Menus", new { id = siteService.GetMenu(Model.Item).Id });
        }

        /// <summary>
        /// Intercambia las posiciones de la entrada de menu actual con la pasada como parámetro
        /// </summary>
        /// <param name="entry"></param>
        [NonAction]
        private void ChangeEntryPosition(MenuEntry entry)
        {
            if (Model.Item.Position > 1 && entry != null)
            {
                int aux = Model.Item.Position;
                Model.Item.Position = entry.Position;
                entry.Position = aux;

                siteService.SaveMenuEntry(Model.Item);
                siteService.SaveMenuEntry(entry);
            }
        }

        [RequiresPermission("View")]
        public ActionResult GetActions(string controllerName)
        {
            IList<string> actions = new List<string>();

            if (string.IsNullOrEmpty(controllerName))
            {
                return Json(actions);
            }

            if (moduleProvider != null)
            {
                ControllerInfo controller;

                if (controllerName.Contains("Home_"))
                {
                    var moduleName = controllerName.Substring(controllerName.IndexOf("_") + 1);

                    controller = moduleProvider.Controllers.Where(x => x.Name == "Home" && x.Module == moduleName).FirstOrDefault();
                }
                else
                {
                    controller = moduleProvider.GetControllerFromAllModules(controllerName);
                }


                if (controller != null)
                {
                    actions = (from info in controller.GetVisibleActions()
                               orderby info.Name
                               select info.Name).ToList();
                }
            }

            var actionsTransalated = new Dictionary<string, string>();
            foreach (var action in actions)
            {
                actionsTransalated.Add(action, this.Resource("Network, " + action));
            }

            return Json(actionsTransalated.OrderBy(x => x.Value));
        }

        [RequiresPermission("View")]
        public ActionResult GetRequiredParameters(string controllerName, string actionName)
        {
            string parameters = "";

            ControllerInfo controller;

            if (controllerName.Contains("Home_"))
            {
                var moduleName = controllerName.Substring(controllerName.IndexOf("_") + 1);

                controller = moduleProvider.Controllers.Where(x => x.Name == "Home" && x.Module == moduleName).FirstOrDefault();
            }
            else
            {
                controller = moduleProvider.GetControllerFromAllModules(controllerName);
            }

            ActionInfo action = controller.GetAction(actionName);

            foreach (var p in action.Parameters)
            {
                parameters += p.ParameterName + ",";
            }

            return Json(parameters);
        }

        /// <summary>
        /// Comprueba si el código existe en la BD y no es el del menu que se esta editando
        /// </summary>
        /// <param name="code">Código a comprobar</param>
        /// <param name="oldCode">Código del menu que se esta editando</param>
        /// <returns></returns>  
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(false);
                }
            }

            var menu = siteService.GetMenuEntry(code);

            return Json(menu == null);
        }
    }
}

