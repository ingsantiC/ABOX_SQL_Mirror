namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Exceptions;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Models.Contents;
    using Common.Attributes;
    using Common.Util;
    using System.IO;
    using System.Configuration;
    using System.Xml;
    
    using Network.Models.Contents;
    using Scheduler;
    using Adapting.Core.Metadata;
    using Microsoft.Practices.ServiceLocation;

    [Area("Network")]
    [ManagesEntity("Permission")]
    [IsProtected]
    public class StaticPermissionsController : CommonController<StaticPermissionsViewModel>
    {
        private readonly IUserService userService;
        private readonly IAuthorizationService authorizationService;
        private readonly IContentService contentsService;
        public ICustomFieldService customFieldService;
        public ICustomFieldService CustomFieldService { get { return this.customFieldService ?? (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }



        public StaticPermissionsController(IUserService userService, IAuthorizationService authorizationService, IContentService contentsService)
        {
            this.userService = userService;
            this.authorizationService = authorizationService;
            this.contentsService = contentsService;           
        }

        [RequiresPermission("")]
        public ActionResult RebuildPermissionProcessInfo()
        {

            var model = new RebuilPermissionsProcessInfoModel();


            if (RebuildPermissionsControl.PendingContents() != null)
            {
                model.PenddingContents = RebuildPermissionsControl.PendingContents().Count;

            }

            model.Progress = RebuildPermissionsControl.Progress();

            return View("RebuildPermissionProcessInfo", model);
        }

        private void BindUsersRolesAndOrganizations()
        {
            Model.AllPermissions = new Dictionary<string, StaticPermissionsViewModel.StaticPermissionDetails>();
            Model.InheritedPermissions = new Dictionary<string, StaticPermissionsViewModel.StaticPermissionDetails>();
            Model.LocalPermissions = new Dictionary<string, StaticPermissionsViewModel.StaticPermissionDetails>();

            Model.SelectedUsers = new List<SelectedContent>();
            Model.SelectedRoles = new List<SelectedContent>();
            Model.SelectedOrganizations = new List<SelectedContent>();

            // Obtenemos usuarios seleccionados
            string userIds = Form["hUsers"];
            Model.UsersIds = userIds;

            if (!string.IsNullOrEmpty(userIds))
            {
                foreach (var id in userIds.Split(','))
                {
                    if (string.IsNullOrEmpty(id))
                    {
                        continue;
                    }

                    var user = userService.GetUser(Guid.Parse(id));
                    var role = userService.GetRole("u" + user.Id) ?? CreateHiddenRole("u", user.Id);

                    foreach (var content in Model.StaticContents)
                    {


                        var permission = this.authorizationService.GetContentPermissionLevel(role, content);

                        Model.SelectedUsers.Add(new SelectedContent { Entity = user, Permission = permission, StaticContent = content });
                    }
                }
            }

            // Obtenemos roles seleccionados
            string roleIds = Form["hRoles"];
            Model.RolesIds = roleIds;

            if (!string.IsNullOrEmpty(roleIds))
            {
                foreach (var id in roleIds.Split(','))
                {
                    if (string.IsNullOrEmpty(id))
                    {
                        continue;
                    }

                    Guid roleId;

                    var role = Guid.TryParse(id, out roleId) ? userService.GetRole(Guid.Parse(id)) : userService.GetRole(id);

                    if (role != null)
                    {
                        foreach (var content in Model.StaticContents)
                        {
                            var permission = this.authorizationService.GetContentPermissionLevel(role, content);
                            Model.SelectedRoles.Add(new SelectedContent
                                                        {
                                                            Entity = role,
                                                            Permission = permission,
                                                            StaticContent = content
                                                        });
                        }
                    }
                }
            }

            // Obtenemos las organizaciones seleccionadas
            string organizationIds = Form["hOrganizations"];
            Model.OrganizationsIds = organizationIds;

            if (!string.IsNullOrEmpty(organizationIds))
            {
                foreach (var id in organizationIds.Split(','))
                {
                    if (string.IsNullOrEmpty(id))
                    {
                        continue;
                    }

                    var organization = userService.GetOrganization(Guid.Parse(id));
                    var role = userService.GetRole("o" + organization.Id) ?? CreateHiddenRole("o", organization.Id);
                    foreach (var content in Model.StaticContents)
                    {
                        var permission = this.authorizationService.GetContentPermissionLevel(role, content);
                        Model.SelectedOrganizations.Add(new SelectedContent
                                                            {
                                                                Entity = organization,
                                                                Permission = permission,
                                                                StaticContent = content
                                                            });
                    }
                }
            }
        }

        /// <summary>
        /// Obtiene un conjunto de contenidos a los que se les va a asignar permiso
        /// </summary>
        /// <returns></returns>
        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleAssignment()
        {
            Model.UrlReferer = HttpContext.Request.UrlReferrer.LocalPath;

            InitializeCollections();

            Model.StaticContents.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.contentsService.GetContent(x), this);

            if (Model.StaticContents.Count == 1)
            {
                return RedirectToAction("Step1", new { staticId = Model.StaticContents[0].Id });
            }

            foreach (var staticContent in Model.StaticContents)
            {
                Model.StaticContentsIds += staticContent.Id + ",";
            }

            Model.IsMultipleAssignment = true;

            return View("Step1", Model);
        }

        [AcceptVerbs("GET")]
        [RequiresPermission("View")]
        public ActionResult Step1(string staticId, string urlreferer)
        {
            InitializeCollections();

            if (staticId.IsGuid())
            {
                Model.StaticContents.Add(contentsService.GetContent(new Guid(staticId)));

                Model.StaticContentsIds = Model.StaticContents[0].Id.ToString();

                Model.IsMultipleAssignment = false;

                var roles = authorizationService.FindAllRolesWithPermissions(Model.StaticContents);

                GetPermissions(roles);
            }

            if (!string.IsNullOrEmpty(urlreferer))
            {
                Model.UrlReferer = urlreferer;
            }
            else
            {
                Model.UrlReferer = HttpContext.Request.UrlReferrer == null ? string.Empty : HttpContext.Request.UrlReferrer.PathAndQuery;
            }

            return View("Step1", Model);
        }

        private void GetPermissions(IEnumerable<Role> roles)
        {
            foreach (var role in roles)
            {
                var allpermissions = authorizationService.GetAllStaticPermissions(Model.StaticContents[0], new List<Role> { role });
                if (allpermissions.Count > 0)
                {
                    Model.AllPermissions.Add(role.Code, new StaticPermissionsViewModel.StaticPermissionDetails(role.Name, allpermissions[0], role.RoleType));
                }

                var inheritPermissions = authorizationService.GetInheritedStaticPermissions(Model.StaticContents[0], role.Code);
                if (inheritPermissions.Count > 0)
                {
                    Model.InheritedPermissions.Add(role.Code, new StaticPermissionsViewModel.StaticPermissionDetails(role.Name, inheritPermissions[0], role.RoleType));
                }

                var localPermissions = authorizationService.GetLocalStaticPermission(Model.StaticContents[0], role);
                if (localPermissions.Count > 0)
                {
                    Model.LocalPermissions.Add(role.Code, new StaticPermissionsViewModel.StaticPermissionDetails(role.Name, localPermissions[0], role.RoleType));
                }
            }
        }

        private void InitializeCollections()
        {
            Model.StaticContents = Model.StaticContents ?? new List<StaticContent>();

            Model.AllPermissions = Model.AllPermissions ?? new Dictionary<string, StaticPermissionsViewModel.StaticPermissionDetails>();
            Model.InheritedPermissions = Model.InheritedPermissions ?? new Dictionary<string, StaticPermissionsViewModel.StaticPermissionDetails>();
            Model.LocalPermissions = Model.LocalPermissions ?? new Dictionary<string, StaticPermissionsViewModel.StaticPermissionDetails>();
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult Step2(FormCollection form)
        {
            this.Form = form;

            LoadStaticContents();

            Model.UrlReferer = Form["urlReferer"];

            BindUsersRolesAndOrganizations();

            var roles = authorizationService.FindAllRolesWithPermissions(Model.StaticContents);

            GetPermissions(roles);

            Model.PageInfo.Header = this.Resource("Core, Permissions") + ": ";

            Model.PageInfo.SubHeader = Model.IsMultipleAssignment
                                           ? "Asignación de permisos (2 de 2)"
                                           : "Asignación de permisos para " + Model.StaticContents[0].Name + " (2 de 2)";

            return View("Step2", Model);
        }

        private void LoadStaticContents()
        {
            Model.StaticContents = Model.StaticContents ?? new List<StaticContent>();

            if (!string.IsNullOrEmpty(Form["staticContentsIds"]))
            {
                foreach (var id in Form["staticContentsIds"].Split(','))
                {
                    if (id.IsGuid())
                    {
                        Model.StaticContents.Add(contentsService.GetContent(new Guid(id)));
                        Model.StaticContentsIds += id + ",";
                    }
                }
            }
            else
            {
                Model.StaticContents = new List<StaticContent>();
            }

            Model.IsMultipleAssignment = Model.StaticContents.Count != 1;
        }

        [AcceptVerbs("GET")]
        [RequiresPermission("View")]
        public ActionResult Set()
        {
            return View("Set", Model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult Set(FormCollection form)
        {
            this.Form = form;

            LoadStaticContents();

            Model.UrlReferer = Form["urlReferer"];
            Model.NotAssignChildren = Form["notAssignChildren"]?.ToLower() == "true";

            if (Model.StaticContents.Count > 0)
            {
                BindUsersRolesAndOrganizations();

                // Recorremos los usuarios a los que le aplicamos los permisos
                foreach (var user in Model.SelectedUsers)
                {
                    var u = userService.GetUser(user.Entity.Id);

                    if (u!=null)
                    {
                        var role = userService.GetOrCreateHiddenRoleForUser(u);

                        //Recogemos el valor del radio, para el staticcontect concreto:
                        var permission = Form.GetValue(user.StaticContent.Id + "_u_" + user.Entity.Id);

                        EvaluateStaticPermissions(permission, user.StaticContent, role);
                    }
       
                }

                // Recorremos los roles a los que le aplicamos los permisos
                foreach (var role in Model.SelectedRoles)
                {
                    //Recogemos el valor del radio
                    var permission = Form.GetValue(role.StaticContent.Id + "_r_" + role.Entity.Id);

                    EvaluateStaticPermissions(permission, role.StaticContent, (Role)role.Entity);
                }

                // Recorremos los usuarios a los que le aplicamos los permisos
                foreach (var organization in Model.SelectedOrganizations)
                {
                    var o = userService.GetOrganization(organization.Entity.Id);

                    if (o!=null)
                    {
                        var role = userService.GetOrCreateHiddenRoleForOrganization(o);

                        //Recogemos el valor del radio
                        var permission = Form.GetValue(organization.StaticContent.Id + "_o_" + organization.Entity.Id);

                        EvaluateStaticPermissions(permission, organization.StaticContent, role);
                    }

                }
            }

            TempData[MessageType.Success] = Model.NotAssignChildren ? this.Resource("Core, AssignedPermissionsWithoutChildrenOk") : this.Resource("Core, AssignedPermissionsOk");

            if (!string.IsNullOrEmpty(Model.UrlReferer))
            {
                return Redirect(Model.UrlReferer);
            }

            return RedirectToAction("Step1", new { staticId = Model.StaticContents[0].Id.ToString() });
        }

        [RequiresPermission("Edit")]
        public ActionResult NotInheritPermissions(StaticContentPermissionsFormViewModel model)
        {
            if (model.Item.StaticContent == null)
            {
                throw new ResourceNotFoundException(typeof(StaticContent), string.Empty);
            }

            contentsService.NotInheritPermissionsStaticContent(model.Item.StaticContent);

            if (model.NotAssignPermissionChildren)
            {
                AuthorizationService.DeleteInheritPermissionCacheChildren(model.Item.StaticContent, model.NotAssignPermissionChildren);
                AuthorizationService.RebuildPermissionCacheChildren(model.Item.StaticContent, model.NotAssignPermissionChildren);
            }
            else
            {
                AuthorizationService.DeleteInheritPermissionCache(model.Item.StaticContent);
                AuthorizationService.RebuildPermissionCache(model.Item.StaticContent);
            }

            contentsService.SaveContent(model.Item.StaticContent, true);

            TempData["success"] = "Los permisos se han aplicado correctamente";

            if (!string.IsNullOrEmpty(model.UrlReferer))
            {
                return Redirect(model.UrlReferer);
            }

            return RedirectToAction("Step1", new { staticId = model.Item.StaticContent.Id.ToString() });
        }

        [RequiresPermission("Edit")]
        public ActionResult InheritPermissions(StaticContentPermissionsFormViewModel model)
        {
            if (model.Item.StaticContent == null)
            {
                throw new ResourceNotFoundException(typeof(StaticContent), string.Empty);
            }

            contentsService.InheritPermissionsStaticContent(model.Item.StaticContent);

            if (model.NotAssignPermissionChildren)
            {
                AuthorizationService.DeleteInheritPermissionCacheChildren(model.Item.StaticContent, model.NotAssignPermissionChildren);
                AuthorizationService.RebuildPermissionCacheChildren(model.Item.StaticContent, model.NotAssignPermissionChildren);
            }
            else
            {
                AuthorizationService.DeleteInheritPermissionCache(model.Item.StaticContent);
                AuthorizationService.RebuildPermissionCache(model.Item.StaticContent);
            }
           
            contentsService.SaveContent(model.Item.StaticContent, true);

            TempData["success"] = "Los permisos se han aplicado correctamente";

            if (!string.IsNullOrEmpty(model.UrlReferer))
            {
                return Redirect(model.UrlReferer);
            }

            return RedirectToAction("Step1", new { staticId = model.Item.StaticContent.Id.ToString() });
        }

        private void EvaluateStaticPermissions(ValueProviderResult permission, StaticContent content, Role role)
        {
            if (permission != null)
            {
                var level =
                    (ContentPermissionLevel)Enum.Parse(typeof(ContentPermissionLevel), permission.AttemptedValue);

                ContentPermission contentPermission;

                switch (level)
                {
                    case ContentPermissionLevel.Total:
                        AuthorizationService.SetStaticPermission(true, true, true, content, role);

                        contentPermission = new ContentPermission
                        {
                            StaticContent = content,
                            Role = role,
                            EditPermission = true,
                            ViewPermission = true,
                            DeletePermission = true
                        };
                        //Actualiza la cache del Content que estamos cambiando los permisos, para el rol que la estamos cambiando, y para sus hijos.
                        AuthorizationService.RebuildPermissionCacheNode(contentPermission, !Model.NotAssignChildren);
                        break;

                    case ContentPermissionLevel.Access:
                        AuthorizationService.SetStaticPermission(true, false, false, content, role);

                        contentPermission = new ContentPermission
                        {
                            StaticContent = content,
                            Role = role,
                            ViewPermission = true,
                            EditPermission = false,
                            DeletePermission = false
                        };

                        //Actualiza la cache del Content que estamos cambiando los permisos, para el rol que la estamos cambiando, y para sus hijos.
                        AuthorizationService.RebuildPermissionCacheNode(contentPermission, !Model.NotAssignChildren);
                        break;
                    case ContentPermissionLevel.Modify:
                        AuthorizationService.SetStaticPermission(true, true, false, content, role);

                        contentPermission = new ContentPermission
                        {
                            StaticContent = content,
                            Role = role,
                            EditPermission = true,
                            ViewPermission = true,
                            DeletePermission = false
                        };

                        //Actualiza la cache del Content que estamos cambiando los permisos, para el rol que la estamos cambiando, y para sus hijos.
                        AuthorizationService.RebuildPermissionCacheNode(contentPermission, !Model.NotAssignChildren);
                        break;
                    case ContentPermissionLevel.None:
                        AuthorizationService.SetStaticPermission(false, false, false, content, role);

                        contentPermission = new ContentPermission
                        {
                            StaticContent = content,
                            Role = role,
                            EditPermission = false,
                            ViewPermission = false,
                            DeletePermission = false
                        };

                        //Actualiza la cache del Content que estamos cambiando los permisos, para el rol que la estamos cambiando, y para sus hijos.
                        AuthorizationService.RebuildPermissionCacheNode(contentPermission, !Model.NotAssignChildren);
                        break;

                    case ContentPermissionLevel.Inherit:
                        AuthorizationService.DeleteLocalStaticPermissions(content, role);
                        var inheritPermissions = AuthorizationService.GetInheritedStaticPermissions(content, new[] { role.Code });

                        if (inheritPermissions.Count() == 0)
                        {
                            AuthorizationService.DeletePermissionCache(content, role);
                        }
                        else
                        {
                            var inheritPermission = inheritPermissions.ToList()[0];

                            contentPermission = new ContentPermission
                            {
                                StaticContent = content,
                                Role = role,
                                EditPermission = inheritPermission.Edit,
                                ViewPermission = inheritPermission.View,
                                DeletePermission = inheritPermission.Delete
                            };

                            //Actualiza la cache del Content que estamos cambiando los permisos, para el rol que la estamos cambiando, y para sus hijos.
                            AuthorizationService.RebuildPermissionCacheNode(contentPermission, !Model.NotAssignChildren);
                        }

                        break;
                }


            }
        }


        private Role CreateHiddenRole(string entityType, Guid entityId)
        {
            // Compruebo si existe el rol al que asignarle el permiso                        
            string roleCode = string.Empty;
            var entityName = string.Empty;
            IHasRoles entity = null;

            Role role = null;

            switch (entityType)
            {
                case "u":

                    var u = userService.GetUser(entityId);
                    role = userService.GetOrCreateHiddenRoleForUser(u);
                    entity = u;

                    break;
                case "uG":
                    var uG = userService.GetUserGroup(entityId);

                    roleCode = "uG" + entityId;
                    entity = uG;
                    entityName = uG.Name;

                    break;
                case "o":
                    var o = userService.GetOrganization(entityId);
                    role = userService.GetOrCreateHiddenRoleForOrganization(o);
                    roleCode = "o" + entityId;
                    entity = o;
                    entityName = o.Name;

                    break;
                case "oG":
                    var oG = userService.GetOrganizationGroup(entityId);

                    roleCode = "oG" + entityId;
                    entity = oG;
                    entityName = oG.Name;

                    break;
                case "r":
                    var r = userService.GetRole(entityId);
                    roleCode = r.Code;
                    entityName = r.Name;
                    break;
            }

            

            if (role == null)
            {
                role = userService.GetRole(roleCode);
                if (role==null)
                {
                    role = new Role
                    {
                        DateCreated = DateTime.Now,
                        DateModified = DateTime.Now,
                        Description = string.Format("Internal Role for {0}.", roleCode),
                        Hidden = true,
                        Name = entityName,
                        Code = roleCode
                    };

                    // Creamos nuevo rol dinámico
                    userService.SaveRole(role);

                    // Le asignamos a la entidad el rol
                    if (entity != null && !entity.Roles.Contains(role))
                    {
                        entity.Roles.Add(role);
                        ////userService.UpdateUser(user);
                    }
                }
                
            }

            return role;
        }

        /// <summary>
        /// Obtiene los roles para los que la entidad ya tiene algún permiso (#2389). La finalidad es facilitar la edición de permisos.
        /// </summary>
        /// <param name="contentId"></param>
        /// <returns></returns>
        [RequiresPermission("")]
        public ActionResult AddCurrentRoles(string contentId)
        {
            var result = new List<object>();

            if (!contentId.IsGuid())
            {
                return new JsonResult();
            }

            var content = contentsService.GetContent(new Guid(contentId));

            foreach (var role in userService.FindAllRoles())
            {
                var permissionCollection = authorizationService.GetAllStaticPermissions(content, role.Code);

                if (permissionCollection.Any())
                {
                    var entityId = role.Id.ToString();
                    var dialogId = "hRoles";
                    var entity = "hRoles";
                    if (role.Hidden)
                    {
                        // Si es un rol oculto se tratará de un permiso de usuario u organización
                        if (role.Code.StartsWith("u"))
                        {
                            dialogId = "hUsers";
                            entity = "hUsers";
                            entityId = role.Code.TrimStart('u');

                            if (!entityId.IsGuid())
                            {
                                // Puede que se esté utilizando el código en lugar del id
                                var user = userService.GetUser(entityId);
                                if (user != null)
                                {
                                    entityId = user.Id.ToString();
                                }
                            }
                        }
                        else
                        {
                            if (role.Code.StartsWith("o"))
                            {
                                dialogId = "hOrganizations";
                                entity = "hOrganizations";
                                entityId = role.Code.TrimStart('o');

                                if (!entityId.IsGuid())
                                {
                                    var organization = userService.GetOrganization(entityId);
                                    if (organization != null)
                                    {
                                        entityId = organization.Id.ToString();
                                    }
                                }
                            }
                        }
                    }

                    result.Add(new { roleName = role.Name, roleId = role.Id, dialogId = dialogId, entity = entity, entityId = entityId });
                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }


        
        
    }
}
