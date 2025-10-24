
namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    using Core.Contents;
    using Core.Web.Events;

    using Common.Util;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Attributes;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Tasks;
    using Core.Web.ActionResults;
    using Models.Membership;
    using Microsoft.Practices.ServiceLocation;

    [Area("Network")]
    [ManagesEntity("Role")]
    public class RolesController : CommonController<Role, Guid, RoleListViewModel, RoleFormViewModel>
    {
        public IUserService UserService { get; set; }

        public ITaskService TaskService { get; set; }

        public IContentService ContentsService { get; set; }

        protected override void OnList(RoleListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            // Mostrados todos los roles No Ocultos, a excepción de los roles Todos y Registrados
            model.Items = this.UserService.FindAllRoles().Where(x => !x.Hidden || (x.Hidden && (x.Code == Role.All || x.Code == Role.Registered)));
        }

        protected override IViewFilter<Role> BindFilter()
        {
            var filter = new RoleFilter();

            this.UpdateModel(filter);

            // Si no se hace el ToList() previo a la ordenación, falla
            filter.UserTypes = UserService.FindAllUserTypes().ToList().OrderBy(x => x.Name.SingleString).ToList();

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
            ContentsService.BeforeShowListDropDownActionsEvent(typeof(Role), new ListActionsEventArgs() { Actions = actions, Controller = this });

            return actions;
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(RoleListViewModel model)
        {
            var actions = this.GetCommonListAction();

            var newUserAction = new RelatedAction(string.Format("{0} {1}", this.Resource("Core, New"), this.Resource("Core, User")),
                                                      Url.Action("New", "Users", new { }), "newUser",
                                                      "newUser");

            actions.Add(newUserAction);

            var newUserGroupAction = new RelatedAction(string.Format("{0} {1}", this.Resource("Core, New"), this.Resource("Core, UserGroup")),
                                                     Url.Action("New", "UserGroups", new { }), "newUserGroup",
                                                     "newUserGroup");

            actions.Add(newUserGroupAction);

            var newOrganizationAction = new RelatedAction(string.Format("{0} {1}", this.Resource("Core, NewF"), this.Resource("Core, Organization")),
                                                    Url.Action("New", "Organizations", new { }), "newOrganization",
                                                    "newOrganization");

            actions.Add(newOrganizationAction);

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        protected override IList<RelatedAction> GetListRightTabs(RoleListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(RoleListViewModel model)
        {
            return new List<RelatedAction>();
        }

        #region Private Methods

        private void PopulateFixedRoles(RolePopupViewModel model)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var allRole = userService.GetRole(Role.All);
            var registeredRole = userService.GetRole(Role.Registered);
            model.AllRole = allRole;
            model.RegisteredRole = registeredRole;
        }

        #endregion

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var roles = new List<Role>();

            roles.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.UserService.GetRole(x), this);

            foreach (var role in roles)
            {
                if (!role.IsProtected)
                {
                   DeleteDependences(role);

                    UserService.DeleteRole(role);
                }
            }

            TempData[MessageType.Success] = this.Resource("Messages,DeleteOK");

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("Roles/List");
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string actualId)
        {
            Guid roleId;

            if (Guid.TryParse(actualId, out roleId))
            {
                var roles = UserService.FindRolesByCodeExceptActual(code, roleId);

                return Json(roles.Count == 0 ? true : false);
            }
            else
            {
                var roles = UserService.FindRolesByCode(code);

                return Json(roles.Count == 0 ? true : false);
            }
        }

        protected override PageInfo GetPageInfo(RoleFormViewModel model)
        {
            return new PageInfo
            {
                Title =
                    model.Item.Id == Guid.Empty
                        ? string.Format("{0} : {1}", this.Resource("Core, Role"), this.Resource("Core, New"))
                        : string.Format("{0},{1}", this.Resource("Core, Role"), model.Item.Name)

            };
        }

        protected override Role LoadItem(RoleFormViewModel model)
        {
            Role role;

            if (string.IsNullOrEmpty(model.Code))
            {
                role = UserService.GetRole(model.Id);
            }
            else
            {
                role = UserService.GetRole(model.Code);
                model.Id = role.Id;
            }

            return role;
        }

        protected override void LoadFormModelData(RoleFormViewModel model)
        {
            var rootUserType = UserService.GetUserType(UserType.RootCode);

            model.UserTypes = HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner)
                                  ? UserService.FindAllActiveUserTypes().ToList()
                                  : UserService.FindAllActiveUserTypes().Except(new[] { rootUserType }).ToList();


            model.AllVisibleRoles = UserService.FindAllRoles(false).ToList();
        }

        protected override void OnNew(RoleFormViewModel model)
        {

        }

        protected override void OnEdit(RoleFormViewModel model)
        {

        }

        protected override void OnSave(RoleFormViewModel model, Role item)
        {
            var newRole = UserService.SaveRole(item);

            // Desvinculo del rol los usuarios que no pertenezcan a ninguno 
            // de los tipos de usuario asociados al rol
            var users = UserService.GetUsers(false, "", null, item);
            foreach (var user in users)
            {
                if (!item.UserTypes.Contains(user.UserType))
                {
                    user.Roles.Remove(item);
                    UserService.UpdateUser(user);
                }
            }

            // Si se indica un rol del que copiar los permisos, los copiamos
            if (model.CopyRol != null)
            {
                AuthorizationService.CopyPermissionsFromRoleToRole(model.CopyRol, newRole);
            }
        }

        protected override void OnDelete(RoleFormViewModel model, Role item)
        {
            // Quitamos las dependencias antes de borrar
            DeleteDependences(item);

            UserService.DeleteRole(item);
        }

        private void DeleteDependences(Role item)
        {
            // Almacenar las colecciones en variables locales para evitar llamadas repetidas
            var users = UserService.FindAllUsers().Where(x => x.Roles.Contains(item)).ToList();
            var organizations = UserService.FindAllOrganizations().Where(x => x.Roles.Contains(item)).ToList();
            var userGroups = UserService.FindAllUserGroups().Where(x => x.Roles.Contains(item)).ToList(); 
            var organizationGroups = UserService.FindAllOrganizationGroups().Where(x => x.Roles.Contains(item)).ToList();
            var fields = CustomFieldService.FindAllFields().Where(x => x.ViewRoles.Contains(item) && x.EditRoles.Contains(item)).ToList();
            var permissions = UserService.FindAllPermissions().Where(x => x.Role == item).ToList(); ;
            var tasks = TaskService.FindAllTasks().Where(x => x.Roles.Contains(item) && !x.IsArchived).ToList();

            string entidad = "";

            List<string> entidades = new List<string>();

            if (users.Any()) entidades.Add("Usuarios");
            if (organizations.Any()) entidades.Add("Organizaciones");
            if (userGroups.Any()) entidades.Add("Grupos de Usuarios");
            if (organizationGroups.Any()) entidades.Add("Grupos de Organizaciones");
            if (fields.Any()) entidades.Add("field-ViewRoles o field-EditRoles ");
            if (permissions.Any()) entidades.Add("Permisos");
            if (tasks.Any()) entidades.Add("Tareas");

            if (entidades.Count > 0)
            {
                if (entidades.Count == 1)
                {
                    entidad = entidades[0];
                }
                else
                {
                    entidad = string.Join(", ", entidades.GetRange(0, entidades.Count - 1)) + " y " + entidades[entidades.Count - 1];
                }

                TempData[MessageType.Warning] = this.Resource("Porfavor desligar el rol: <b>" + item + "</b> de las entidades: " + entidad);

                if (HttpContext.Request.UrlReferrer != null)
                {
                    Response.Redirect(HttpContext.Request.UrlReferrer.ToString());
                }
                else
                {
                    Response.Redirect(Url.RouteUrl("Roles/List"));
                }
                return;
            }
            else {
                // Eliminar el rol de las colecciones
                foreach (var user in users)
                {
                    user.Roles.Remove(item);
                }

                foreach (var organization in organizations)
                {
                    organization.Roles.Remove(item);
                }

                foreach (var userGroup in userGroups)
                {
                    userGroup.Roles.Remove(item);
                }

                foreach (var organizationGroup in organizationGroups)
                {
                    organizationGroup.Roles.Remove(item);
                }

                foreach (var field in fields)
                {
                    // Eliminamos el rol de los campos
                    field.ViewRoles.Remove(item);
                    field.EditRoles.Remove(item);
                }

                foreach (var permission in permissions)
                {
                    if (permission.Role == item)
                    {
                        UserService.DeletePermission(permission);
                    }
                }

                foreach (var task in tasks)
                {
                    task.Roles.Remove(item);
                }
            }
           
        }


        protected override void OnShow(RoleFormViewModel model)
        {
            if(model==null || model.Item==null || model.Item.Users==null)return;

            model.UserCount = model.Item.GetNotHiddenUsers().Count();
            model.ActiveUserCount = model.Item.Users.Count(x=>x.Enabled);
        }

        protected override IList<ListAction> GetFormActions(RoleFormViewModel model)
        {
            var actions = new List<ListAction>();
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Role_Edit" }))
            {
                if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code }));
                }
            }

            if (!model.Item.IsProtected && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Role_Delete" }))
            {
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(RoleFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(RoleFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(RoleFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(RoleFormViewModel model)
        {
            var actions = new List<RelatedAction>
                             {
                                 new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print"),
                                 new RelatedAction(this.Resource("Core, NewEntity", this.Resource("Core, User")), Url.Action("New","Users"), "newUser"),
                                 new RelatedAction(this.Resource("Core, NewEntity",this.Resource("Core, UserGroup").ToLowerInvariant()), Url.Action("New","UserGroups"),  "newUserGroup"),
                                 new RelatedAction(this.Resource("Core, NewFEntity",this.Resource("Core, Organization").ToLowerInvariant()), Url.Action("New","Organizations"), "newOrganization"),
                             };

            // Punto de extensión para añadir nuevas acciones           
            ContentsService.BeforeShowFormRelatedActionsEvent(model.Item, new FormActionsEventArgs() { Actions = actions, Controller = this });

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        protected override ActionResult GetListResult(RoleListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                return new CsvResult(model.Items);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                return new XmlResult<Role>(model.Items);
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

                return new PdfResult(model.Items, "Listado de roles", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Core, roles"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        /// <summary>
        /// Actualiza los usuarios asociados a un role
        /// </summary>
        /// <param name="roleId">Identificador del role</param>
        /// <param name="userIds">Identificador de los usuarios</param>
        [AcceptVerbs("GET")]
        public void UpdateUsers(string roleId, string userIds)
        {
            Guid roleIdInt;
            if (Guid.TryParse(roleId, out roleIdInt))
            {
                var role = UserService.GetRole(roleIdInt);

                role.Users.Clear();
                foreach (var id in userIds.Split(','))
                {
                    Guid idInt;
                    if (Guid.TryParse(id, out idInt))
                    {
                        role.Users.Add(UserService.GetUser(idInt));
                    }
                }

                UpdateUsersRole(role);
            }
        }

        private void UpdateUsersRole(Role role)
        {
            // Desvinculamos todos los usuarios que pertenecían a este role
            foreach (var user in role.Users)
            {
                user.Roles.Remove(role);
                UserService.UpdateUser(user);
            }

            UserService.SaveRole(role);

            // Usuarios que pertenecen al role tras la actualización
            foreach (var user in role.Users)
            {
                if (!user.Roles.Contains(role))
                {
                    user.Roles.Add(role);
                    UserService.UpdateUser(user);
                }
            }
        }

        /// <summary>
        /// Muestra un popup con un listado de roles
        /// </summary>
        /// <returns></returns>
        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupRoles(RolePopupViewModel model, ListInfo listInfo)
        {
            model.All = UserService.FindAllRoles(false);

            model.Selected = new List<Role>();
            model.ListInfo = listInfo;

            model.ListInfo.SetDefaults("Name", false);

            model.Filter = BindFilter();

            model.LabelName = (string.IsNullOrEmpty(model.LabelName)) ? "roles" : model.LabelName;

            ((RoleFilter)model.Filter).UserTypes = HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser)
                                                        ? ((RoleFilter)model.Filter).UserTypes.ToList()
                                                        : ((RoleFilter)model.Filter).UserTypes.Where(x => x.Code != UserType.RootCode).ToList();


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

            Role all = UserService.GetRole(Role.All);

            foreach (var id in model.SelectedIds.Split(','))
            {
                var roleId = id.Substring(id.IndexOf('_') + 1, id.Length - id.IndexOf('_') - 1);

                if (roleId == all.Id.ToString())
                {
                    // Si esta el role anónimo, es el equivalente a tener todos los roles seleccionados
                    model.Selected.Clear();

                    foreach (var role in model.All)
                    {
                        model.Selected.Add(role);
                    }

                    model.Selected.Add(all);
                    break;
                }

                foreach (var role in model.All)
                {
                    if (roleId == role.Id.ToString())
                    {
                        model.Selected.Add(role);
                        break;
                    }
                }
            }

            model.All = model.All
                .OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

            PopulateFixedRoles(model);

            if (model.SingleResult)
            {
                return View("PopupSingleRole", model);
            }

            return View("PopupRoles", model);
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupRolesPermissions(RolePopupViewModel model, ListInfo listInfo)
        {
            var allRoles = UserService.FindAllRoles(false).ToList();

            var addPassiveRole = false;

            // Si es super, agregamos el rol Pasivo
            if (HttpContext.User.IsInRole(Role.SuperUser))
            {
                addPassiveRole = true;
            }
            else
            {
                // Si estoy en asignación de permisos a contenidos
                if (Request.UrlReferrer != null && Request.UrlReferrer.AbsolutePath.Contains("StaticPermissions"))
                {
                    addPassiveRole = true;
                }
            }

            if (addPassiveRole)
            {
                var passiveRole = UserService.GetRole(Role.Passive);

                if (passiveRole != null)
                {
                    allRoles.Add(passiveRole);
                }
            }

            model.All = allRoles;

            model.Selected = new List<Role>();
            model.ListInfo = listInfo;

            model.ListInfo.SetDefaults("Name", false);

            model.Filter = BindFilter();


            var rootUserType = UserService.GetUserType(UserType.RootCode);
            ((RoleFilter)model.Filter).UserTypes = ((RoleFilter)model.Filter).UserTypes.Except(new[] { rootUserType }).ToList();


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

            Role all = UserService.GetRole(Role.All);
            Role registered = UserService.GetRole(Role.Registered);

            foreach (var id in model.SelectedIds.Split(','))
            {
                if (string.IsNullOrEmpty(id)) continue;
                
                var roleId = id.Substring(id.IndexOf('_') + 1, id.Length - id.IndexOf('_') - 1);

                if (roleId == all.Id.ToString())
                {
                    model.Selected.Add(all);
                }

                if (roleId == registered.Id.ToString())
                {
                    model.Selected.Add(registered);
                }

                foreach (var role in model.All)
                {
                    if (roleId == role.Id.ToString())
                    {
                        var guisRolSelected = model.Selected.Select(x => x.Id);
                        if (!guisRolSelected.Contains(role.Id))
                        {
                            model.Selected.Add(role);
                        }
                        break;
                    }
                }
            }

            if (model.SingleResult)
            {
                return View("PopupSingleRole", model);
            }

            return View("PopupRolesPermissions", model);
        }
    }
}
