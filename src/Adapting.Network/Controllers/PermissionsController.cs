namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Util;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Providers;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Web.Models.Membership;

    [Area("Network")]
    [ManagesEntity("Permission")]
    public class PermissionsController : BaseController<PermissionViewModel>
    {
        private readonly IUserService userService;
        private readonly IModuleProvider moduleProvider;
        private readonly IAuthorizationService authorizationService;
        private readonly ICoreSettings coreSettings;

        public IGlobalSettings GlobalSettings { get; set; }

        public FormCollection Form { get; protected set; }

        public PermissionsController(IModuleProvider moduleProvider, IUserService userService, IAuthorizationService authorizationService, ICoreSettings coreSettings)
        {
            this.userService = userService;
            this.moduleProvider = moduleProvider;
            this.authorizationService = authorizationService;
            this.coreSettings = coreSettings;

            Model = new PermissionViewModel();
        }

        [IsVisible]
        [RequiresPermission("Edit")]
        [AcceptVerbs("GET")]
        public ActionResult Step1(ListInfo listInfo)
        {
            this.LoadData();

            this.Model.ListInfo = listInfo;

            Model.ListInfo.SetDefaults("Entity", false);

            this.BindFilterForm();

            if (ModelState.IsValid && Model.Filter.IsActive)
            {
                Model.Items = Model.Filter.Apply(Model.Items);
            }

            Model.Items = Model.Items.ToList().OrderBy(Model.ListInfo.SortColumn, Model.ListInfo.SortAscending);

            this.SetRelatedActions();
            this.SetListActions();

            Model.PageInfo.Title = string.Format("{0},{1}", this.Resource("Core, AssignPermissions"),
                                                 this.Resource("Core, Step", 1, 3));

            return View("Step1", Model);
        }

        [RequiresPermission("Edit")]
        [ActionName("Step2"), AcceptVerbs("POST")]
        public ActionResult Step2(FormCollection form)
        {
            this.Form = form;

            this.BindModel();

            this.SetRelatedActions();


            Model.PageInfo.Title = string.Format("{0},{1}", this.Resource("Core, AssignPermissions"),
                                     this.Resource("Core, Step", 2, 3));

            return View("Step2", Model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs("GET")]
        public ActionResult Step3()
        {
            Model.PageInfo.Title = string.Format("{0},{1}", this.Resource("Core, AssignPermissions"),
                         this.Resource("Core, Step", 3, 3));

            return View("Step3", Model);
        }

        [RequiresPermission("Edit")]
        [ActionName("Step3"), AcceptVerbs("POST")]
        public ActionResult Step3(FormCollection form)
        {
            this.Form = form;

            Model.PageInfo.Title = string.Format("{0},{1}", this.Resource("Core, AssignPermissions"),
             this.Resource("Core, Step", 3, 3));

            Model.EntitiesPermissions = new Dictionary<string, IList<PermissionValue>>();
            Model.TraslatedEntitiesPermissions = new Dictionary<string, IList<PermissionValue>>();


            this.BindModel();

            this.GetCheckedItems();

            this.SetRelatedActions();

            foreach (var entity in Model.SelectedEntities)
            {
                var controllersInfo = this.moduleProvider.FindControllersByEntityName(entity.EntityName);
                var permissionsValues = new List<PermissionValue>();
                foreach (var controllerInfo in controllersInfo)
                {
                    foreach (var permissionValue in controllerInfo.Permissions)
                    {
                        if (!permissionsValues.Contains(permissionValue))
                        {
                            permissionsValues.Add(permissionValue);
                        }
                    }
                }

                if (entity.EntityName.ToLower() == "document")
                {
                    PermissionValue item = new PermissionValue(entity.EntityName, "DeleteReference", string.Empty);
                    if (!permissionsValues.Contains(item))
                    {
                        permissionsValues.Add(item);
                    }
                }

                Model.EntitiesPermissions.Add(entity.EntityName, permissionsValues);

            }

            //Reorganizamos los permisos, por orden alfabético de las acciones, ojo, traducidas!.

            foreach (var entityName in Model.EntitiesPermissions.GroupBy(x=>x.Key))
            {
                var permissionValuesList = new List<PermissionValue>();

                foreach (var action in Model.EntitiesPermissions[entityName.Key])
                {
                    permissionValuesList.Add(new PermissionValue(action.Entity,action.Action,this.Resource("Core, " + action.Action)));
                }

                permissionValuesList = permissionValuesList.OrderBy(x => x.TranslatedAction).ToList();
                Model.TraslatedEntitiesPermissions.Add(entityName.Key,permissionValuesList);
            }

            var selectedUsers = Model.SelectedUsers ?? new List<User>();
            var selectedRoles = Model.SelectedRoles ?? new List<Role>();
            var selectedOrganizations = Model.SelectedOrganizations ?? new List<Organization>();

            if (selectedUsers.Count == 0 && selectedRoles.Count == 0 && selectedOrganizations.Count == 0)
            {
                ViewData.ModelState.AddModelError("picker-target-holder", "Seleccione un rol, usuario y/u organización para asignarle permisos");
            }

            if (ViewData.ModelState.IsValid)
            {
                Model.PageInfo.Header = this.Resource("Core, Permissions") + ": ";
                Model.PageInfo.SubHeader = this.Resource("Core, Step", 3, 3);

                return View("Step3", Model);
            }

            return View("Step2", Model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs("GET")]
        public ActionResult Set()
        {
            return View("Set", Model);
        }

        /// <summary>
        /// Actualiza los permisos de los contenidos especificados
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [RequiresPermission("Edit")]
        [AcceptVerbs("POST")]
        public virtual ActionResult Set(FormCollection form)
        {
            this.Form = form;

            this.BindModel();

            this.ValidateModel();

            if (this.ModelState.IsValid)
            {
                // Borramos permisos antiguos
                this.DeleteAllPermissions();

                // Recorremos las entidades sobre las que se asignan los permisos (ejem: usuarios, roles, noticias, etc.)
                foreach (var entity in Model.SelectedEntities)
                {
                    // Obtenemos los controladores que manejan esas entidades
                    var controllersInfo = this.moduleProvider.FindControllersByEntityName(entity.EntityName);

                    foreach (var controllerInfo in controllersInfo)
                    {
                        // Recorremos los permisos que se pueden asignar a cada entidad
                        foreach (var p in controllerInfo.Permissions)
                        {
                            // Recorremos los usuarios a los que le aplicamos los permisos
                            foreach (var user in Model.SelectedUsers)
                            {
                                var values = Form.GetValues(p.Entity + "_" + p.Action + "_u_" + user.Id);
                                // Si el check esta marcado...
                                if (values != null && bool.Parse(values[0]))
                                {
                                    // Guardo permiso en BD
                                    this.UpdatePermission(p, "u", user.Id.ToString(), controllerInfo.Module);
                                }
                            }

                            // Recorremos los roles a los que le aplicamos los permisos
                            foreach (var role in Model.SelectedRoles)
                            {
                                var values = Form.GetValues(p.Entity + "_" + p.Action + "_r_" + role.Id);
                                // Si el check esta marcado...
                                if (values != null && bool.Parse(values[0]))
                                {
                                    // Guardo permiso en BD
                                    this.UpdatePermission(p, "r", role.Id.ToString(), controllerInfo.Module);
                                }
                            }

                            // Recorremos las organizaciones a los que le aplicamos los permisos
                            foreach (var organization in Model.SelectedOrganizations)
                            {
                                var values = Form.GetValues(p.Entity + "_" + p.Action + "_o_" + organization.Id);
                                // Si el check esta marcado...
                                if (values != null && bool.Parse(values[0]))
                                {
                                    // Guardo permiso en BD
                                    this.UpdatePermission(p, "o", organization.Id.ToString(), controllerInfo.Module);
                                }
                            }
                        }
                    }
                }

                TempData["success"] = "Los permisos se han aplicado correctamente";

                this.LoadData();

                this.BindFilterForm();

                this.SetListActions();

                Model.ListInfo.Page = 1;
                Model.ListInfo.PageSize = GlobalSettings.PageSize;

                return RedirectToAction("Step1");
            }

            TempData["error"] = this.Resource("Messages, WrongDatas");

            return RedirectToAction("Step1");
        }

        [AcceptVerbs("Get")]
        [RequiresPermission("View")]
        public ActionResult Show()
        {
            // Diccionario que contendrá "entidad - acción"
            IDictionary<Permission, string> permissions = new Dictionary<Permission, string>();

            // Obtengo todos los roles de la entidad a consultar los permisos
            string name = string.Empty;
            var itemId = Request["userId"];
            Model.EntityType = "Users";
            IList<Role> roles = new List<Role>();

            if (string.IsNullOrEmpty(itemId))
            {
                itemId = Request["organizationId"];

                Model.EntityType = "Organizations";

                if (string.IsNullOrEmpty(itemId))
                {
                    itemId = Request["roleId"];
                    Model.EntityType = "Roles";

                    if (!string.IsNullOrEmpty(itemId))
                    {
                        var role = this.userService.GetRole(Guid.Parse(itemId));
                        roles.Add(role);
                        name = role.Name;
                    }
                }
                else
                {
                    var organization = this.userService.GetOrganization(Guid.Parse(itemId));

                    name = organization.Name;

                    foreach (var role in organization.Roles)
                    {
                        roles.Add(role);
                    }
                }
            }
            else
            {
                var user = this.userService.GetUser(Guid.Parse(itemId));

                Model.EntityType = "Users";

                name = user.FullName;

                foreach (var role in user.Roles)
                {
                    roles.Add(role);
                }
            }


            Model.Modules = new Dictionary<string, string>();

            foreach (var info in this.moduleProvider.ManagementEntityControllers)
            {
                // Comprobamos si es uno de los módulos sobre los que tiene privilegios
                if (this.coreSettings.AllowedModules.Contains(info.Module))
                {
                    var newPermission = new Permission()
                    {
                        Entity = info.EntityName,
                        Module = info.Module,
                        EntityNameTranslated =
                            this.Resource(info.Module + ", " + info.EntityName),
                        ModuleNameTranslated = this.Resource("Core, " + info.Module)
                    };

                    var actions = string.Empty;

                    foreach (var role in roles)
                    {
                        foreach (var p in authorizationService.GetPermissions(role, info.EntityName))
                        {
                            if (p.Value.Allow)
                            {
                                if (!actions.Contains(p.Key.Split('_')[1]))
                                {
                                    actions += p.Key.Split('_')[1] + ", ";
                                }

                                if (!Model.Modules.ContainsKey(info.Module))
                                {
                                    Model.Modules.Add(info.Module, this.Resource("Core, " + info.Module));
                                }
                            }
                        }
                    }

                    Model.EntitiesNames += info.EntityName + ",";

                    if (!string.IsNullOrEmpty(actions))
                    {
                        permissions.Add(new KeyValuePair<Permission, string>(newPermission, actions.Substring(0, actions.Length - 2)));
                    }
                }
            }

            
            Model.Permissions = permissions;

            Model.ItemId = itemId;

            Model.IsPassiveUser = false;

            if (Model.EntityType.ToLower() == "users")
            {
                Guid userGuid;
                Guid.TryParse(Model.ItemId, out userGuid);

                var user = userService.GetUser(userGuid);
                if (user != null)
                {
                    Model.IsPassiveUser = user.Roles.Where(x => x.Code == Role.Passive).Any();
                }
            }

            Model.PageInfo.Header = this.Resource("Core, Permissions") + ": " + this.Resource("Core, " + Model.EntityType);
            Model.PageInfo.SubHeader = name;

            return View("View", Model);
        }

        protected void BindModel()
        {
            var selected = Form["ids_check"] ?? Form["selectedEntitiesNames"];
            Model.SelectedEntitiesNames = selected;

            Model.SelectedEntities = this.GetSelectedEntities(selected);

            this.BindUsersRolesAndOrganizations();
        }

        private void BindUsersRolesAndOrganizations()
        {
            Model.SelectedUsers = new List<User>();
            Model.SelectedRoles = new List<Role>();
            Model.SelectedOrganizations = new List<Organization>();

            // Obtenemos usuarios seleccionados
            string userIds = Form["hUsers"];
            Model.HiddenUsers = userIds;

            if (!string.IsNullOrEmpty(userIds))
            {
                foreach (var id in userIds.Split(','))
                {
                    if (!string.IsNullOrEmpty(id))
                    {
                        Guid userId;
                        if (Guid.TryParse(id, out userId))
                        {
                            var user = this.userService.GetUser(userId);

                            if (user != null)
                            {
                                Model.SelectedUsers.Add(user);
                            }
                        }
                    }
                }
            }

            // Obtenemos roles seleccionados
            string roleIds = Form["hRoles"];
            Model.HiddenRoles = roleIds;

            if (!string.IsNullOrEmpty(roleIds))
            {
                foreach (var id in roleIds.Split(','))
                {
                    if (!string.IsNullOrEmpty(id))
                    {
                        Guid roleId;
                        if (Guid.TryParse(id, out roleId))
                        {
                            var role = this.userService.GetRole(roleId);

                            if (role != null)
                            {
                                Model.SelectedRoles.Add(role);
                            }
                        }
                        else
                        {
                            var role = this.userService.GetRole(id);

                            if (role != null)
                            {
                                Model.SelectedRoles.Add(role);
                            }

                        }
                    }
                }
            }

            // Obtenemos las organizaciones seleccionadas
            string organizationIds = Form["hOrganizations"];
            Model.HiddenOrganizations = organizationIds;

            if (!string.IsNullOrEmpty(organizationIds))
            {
                foreach (var id in organizationIds.Split(','))
                {
                    if (!string.IsNullOrEmpty(id))
                    {
                        Guid organizationId;
                        if (Guid.TryParse(id, out organizationId))
                        {
                            var organization = this.userService.GetOrganization(organizationId);

                            if (organization != null)
                            {
                                Model.SelectedOrganizations.Add(organization);
                            }
                        }
                    }
                }
            }
        }

        protected void ValidateModel()
        {
            if (Model.SelectedEntities.Count <= 0)
            {
                ModelState.AddModelError("messageError", "Debe seleccionar algún elemento");
            }

            if (Model.SelectedRoles.Count == 0 && Model.SelectedUsers.Count == 0 && Model.SelectedOrganizations.Count == 0)
            {
                ModelState.AddModelError("messageError", "Debe seleccionar algún elemento");
            }
        }


        private void LoadData()
        {
            Model.Roles = this.userService.FindAllRoles().ToList();

            // Obtenemos todas las entidades a las que le podemos asignar permisos
            Model.Modules = new Dictionary<string, string>();
            var permissions = new List<Permission>();

            foreach (var info in this.moduleProvider.ManagementEntityControllers)
            {
                // Comprobamos si es uno de los módulos sobre los que tiene privilegios
                if (this.coreSettings.AllowedModules.Contains(info.Module))
                {
                    permissions.Add(new Permission() { Entity = info.EntityName, Module = info.Module, EntityNameTranslated = this.Resource(info.Module + ", " + info.EntityName), ModuleNameTranslated = this.Resource("Core, " + info.Module) });
                    if (!Model.Modules.ContainsKey(info.Module))
                    {
                        Model.Modules.Add(info.Module, this.Resource("Core, " + info.Module + "Module"));
                    }
                }
            }

            // Ordenamos los módulos por orden alfabético
            var sortedModules = (from moduleName in Model.Modules orderby moduleName.Value ascending select moduleName).ToList();

            Model.Modules.Clear();

            foreach (var sortedModule in sortedModules)
            {
                Model.Modules.Add(sortedModule.Key, sortedModule.Value);
            }

            Model.Items = permissions;
        }

        protected void SetRelatedActions()
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, NewEntity", this.Resource("Core, Role")), this.Url.Action("New","Roles"),string.Empty),
                                         new RelatedAction(this.Resource("Core, NewEntity", this.Resource("Core, UserGroup")), this.Url.Action("New","UserGroups"),"newUserGroup"),
                                         new RelatedAction(this.Resource("Core, NewFEntity", this.Resource("Core, Organization")), this.Url.Action("New","Organizations"),"newOrganization")
                                     };

            Model.RelatedActions = new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") } };
        }

        protected void SetListActions()
        {
            var buttonActions = new List<ListAction>
                                    {
                                        new ListAction("Step2", this.Resource("Core, AssignPermissions"))
                                    };

            Model.ButtonActions = buttonActions;
        }

        
        /// <summary>
        /// Obtenemos todas las acciones a cargar por defecto
        /// </summary>
        private void GetCheckedItems()
        {
            foreach (var entity in Model.SelectedEntities)
            {
                foreach (var user in Model.SelectedUsers)
                {
                    ViewData[entity.EntityName + "_u_" + user.Id + "_ActionsChecked"] = string.Empty;
                    foreach (var role in user.Roles)
                    {
                        foreach (var p in this.authorizationService.GetPermissions(role, entity.EntityName))
                        {
                            var id = entity.EntityName + "_u_" + user.Id + "_ActionsChecked";
                            if (p.Value.Allow && !ViewData[id].ToString().Split(',').Contains(p.Key))
                            {
                                ViewData[id] += p.Key + ",";
                            }
                        }
                    }
                }

                foreach (var organization in Model.SelectedOrganizations)
                {
                    ViewData[entity.EntityName + "_o_" + organization.Id + "_ActionsChecked"] = string.Empty;

                    foreach (var role in organization.Roles)
                    {
                        foreach (var p in this.authorizationService.GetPermissions(role, entity.EntityName))
                        {
                            var id = entity.EntityName + "_o_" + organization.Id + "_ActionsChecked";
                            if (p.Value.Allow && !ViewData[id].ToString().Split(',').Contains(p.Key))
                            {
                                ViewData[id] += p.Key + ",";
                            }
                        }
                    }
                }

                foreach (var role in Model.SelectedRoles)
                {
                    ViewData[entity.EntityName + "_r_" + role.Id + "_ActionsChecked"] = string.Empty;
                    foreach (var p in this.authorizationService.GetPermissions(role, entity.EntityName))
                    {
                        var id = entity.EntityName + "_r_" + role.Id + "_ActionsChecked";
                        if (p.Value.Allow && !ViewData[id].ToString().Split(',').Contains(p.Key))
                        {
                            ViewData[id] += p.Key + ",";
                        }
                    }
                }
            }
        }

        private IList<PermissionsSelectedEntity> GetSelectedEntities(string selectedEntityNames)
        {
            var selectedEntities = new List<PermissionsSelectedEntity>();

            if (!string.IsNullOrEmpty(selectedEntityNames))
            {
                foreach (var name in selectedEntityNames.Split(',').ToList())
                {
                    if (!string.IsNullOrEmpty(name))
                    {
                        var controllersInfo = this.moduleProvider.FindControllersByEntityName(name);

                        if (controllersInfo.Count() > 0)
                        {
                            selectedEntities.Add(new PermissionsSelectedEntity { EntityName = controllersInfo[0].EntityName, Module = controllersInfo[0].Module });
                        }
                    }
                }
            }

            return selectedEntities;
        }

        private void DeleteAllPermissions()
        {
            //Por cada entidad seleccionada borramos todos los permisos de los roles seleccionados.
            foreach (var entity in Model.SelectedEntities)
            {
                // Borramos los permisos para cada usuario seleccionado
                foreach (var user in Model.SelectedUsers)
                {
                    var role = this.userService.GetRole("u" + user.Id);

                    if (role != null)
                    {
                        this.authorizationService.DeleteAllPermissions(role, entity.EntityName);
                    }
                }

                // Borramos los permisos para role seleccionado
                foreach (var role in Model.SelectedRoles)
                {
                    this.authorizationService.DeleteAllPermissions(role, entity.EntityName);
                }

                // Borramos los permisos para cada organización seleccionada
                foreach (var organization in Model.SelectedOrganizations)
                {
                    var role = this.userService.GetRole("o" + organization.Id);

                    if (role != null)
                    {
                        this.authorizationService.DeleteAllPermissions(role, entity.EntityName);
                    }
                }
            }
        }

        private void UpdatePermission(PermissionValue permissionValue, string entityType, string entityId, string module)
        {
            // Compruebo si existe el rol al que asignarle el permiso                        
            string roleName = string.Empty;
            string roleCode = string.Empty;
            IHasRoles entity = null;

            switch (entityType)
            {
                case "u":
                    var u = this.userService.GetUser(Guid.Parse(entityId));
                    roleName = u.FullName;
                    roleCode = "u" + entityId;
                    entity = u;

                    break;
                case "uG":
                    var uG = this.userService.GetUserGroup(Guid.Parse(entityId));
                    roleName = uG.Name;
                    roleCode = "uG" + entityId;
                    entity = uG;

                    break;
                case "o":
                    var o = this.userService.GetOrganization(Guid.Parse(entityId));
                    roleName = o.Name;
                    roleCode = "o" + entityId;
                    entity = o;

                    break;
                case "oG":
                    var oG = this.userService.GetOrganizationGroup(Guid.Parse(entityId));
                    roleName = oG.Name;
                    roleCode = "oG" + entityId;
                    entity = oG;

                    break;
                case "r":
                    var r = this.userService.GetRole(Guid.Parse(entityId));
                    roleCode = r.Code;
                    roleName = r.Name;
                    break;
            }

            var role = this.userService.GetRole(roleCode);

            if (role == null)
            {
                role = new Role
                           {
                               DateCreated = DateTime.Now,
                               DateModified = DateTime.Now,
                               Description = string.Format("Internal Role for {0}.", roleName),
                               Hidden = true,
                               Name = roleName,
                               Code = roleCode
                           };

                // Creamos nuevo rol dinámico
                this.userService.SaveRole(role);

                // Le asignamos a la entidad el rol
                if (entity != null && !entity.Roles.Contains(role))
                {
                    entity.Roles.Add(role);
                }
            }

            // Guardamos el permiso
            this.authorizationService.Allow(role, permissionValue, module);
        }

        /// <summary>
        /// Función llamada por Json desde la vista
        /// </summary>
        /// <param name="moduleFilter">Nombre del módulo</param>
        /// <returns>Json con los nombres de las entidades del módulo</returns>
        [RequiresPermission("View")]
        public ActionResult GetEntities(string moduleFilter)
        {
            // TODO :: devolver solo los módulos que tenga habilitados el usuario
            var entities = new List<ControllerInfo>();

            if (string.IsNullOrEmpty(moduleFilter))
            {
                return Json(entities);
            }

            if (this.moduleProvider != null)
            {
                entities = (from entity in this.moduleProvider.ManagementEntityControllers
                            where entity.Module == moduleFilter
                            orderby entity.Name
                            select entity).ToList();
            }

            var dictionaryEntities = entities.ToDictionary(entity => entity.EntityName, entity => this.Resource(entity.Module + ", " + entity.EntityName));

            var myOrderDict = (from entry in dictionaryEntities orderby entry.Value ascending select entry);

            dictionaryEntities = myOrderDict.ToDictionary(keyValuePair => keyValuePair.Key, keyValuePair => keyValuePair.Value);

            var result = dictionaryEntities.Aggregate("", (current, entity) => current + (entity.Key + ":" + entity.Value + ","));

            return Json(result);
        }

        private void BindFilterForm()
        {
            Model.Filter = new PermissionFilter();

            this.UpdateModel(Model.Filter);
        }

        [RequiresPermission("View")]
        public ActionResult ResetFilter()
        {
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(PermissionFilter).Name;

            session.SetValue(sessionFilterName, null);

            return RedirectToAction("Step1");
        }

    }
}