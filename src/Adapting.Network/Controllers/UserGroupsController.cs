namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Attributes;
    using Network.Models;
    using Models.Membership;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Web.ActionResults;
    using Network.Models.Membership;
    using System.Linq;

    [ManagesEntity("UserGroup")]
    [Area("Network")]
    public class UserGroupsController : CommonController<UserGroup, Guid, UserGroupListViewModel, UserGroupFormViewModel>
    {
        private readonly IUserService userService;

        public UserGroupsController(IUserService userService)
        {
            this.userService = userService;
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var userGroups = new List<UserGroup>();

            userGroups.BindCheckBoxList("Ids_Check", this.ValueProvider, x => userService.GetUserGroup(x), this);

            foreach (var group in userGroups)
            {
                this.OnDelete(null, group);
            }

            TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");

            return RedirectToAction("List");
        }

        protected override UserGroup LoadItem(UserGroupFormViewModel model)
        {
            return this.userService.GetUserGroup(model.Id);
        }

        protected override void LoadFormModelData(UserGroupFormViewModel model)
        {
            model.UserIds = model.Item.Users.ToStringList(x => x.Id);
        }

        protected override void OnNew(UserGroupFormViewModel model)
        {
        }

        protected override void OnEdit(UserGroupFormViewModel model)
        {
        }

        protected override void OnSave(UserGroupFormViewModel model, UserGroup item)
        {
            UpdateUsers(item);

            userService.SaveUserGroup(item);
        }

        protected override void OnDelete(UserGroupFormViewModel model, UserGroup item)
        {
            // Antes de borrar quitamos las dependencias
            foreach (var user in userService.FindAllUsers())
            {
                user.UserGroups.Remove(item);
            }

            foreach (var role in userService.FindAllRoles())
            {
                role.UserGroups.Remove(item);
            }

            userService.DeleteUserGroup(item);
        }

        protected override void OnShow(UserGroupFormViewModel model)
        {
        }

        protected override void OnList(UserGroupListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            if (string.IsNullOrEmpty(model.ListInfo.SortColumn))
            {
                model.ListInfo.SortColumn = "Name";
                model.ListInfo.SortAscending = false;
            }

            model.Items = this.userService.FindAllUserGroups();

            model.Items = model.Items.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

        }

        protected override PageInfo GetPageInfo(UserGroupFormViewModel model)
        {
            return new PageInfo
                       {
                           Title =
                               model.IsNew()
                                   ? string.Format("{0} : {1}", this.Resource("Core, UserGroup"), this.Resource("Core, New"))
                                   : string.Format("{0},{1}", this.Resource("Core, UserGroup"), model.Item.Name)
                       };
        }

        protected override IViewFilter<UserGroup> BindFilter()
        {
            var filter = new UserGroupsFilter();

            UpdateModel(filter);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete",
                                          this.Resource("Core, Delete"),
                                          this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetFormActions(UserGroupFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "UserGroup_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"),
                                           new { Id = model.Item.Id }));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(UserGroupFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(UserGroupFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(UserGroupFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(UserGroupFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(UserGroupListViewModel model)
        {
            var actions = this.GetCommonListAction();

            var newRoleAction = new RelatedAction(this.Resource("Core, New", this.Resource("Core, Role")),
                                                      Url.Action("New", "Roles", new { }), string.Empty,
                                                      "newrole");

            actions.Add(newRoleAction);

            var newUserAction = new RelatedAction(this.Resource("Core, New", this.Resource("Core, User")),
                                                     Url.Action("New", "Users", new { }), string.Empty,
                                                     "newuser");

            actions.Add(newUserAction);

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        /// <summary>
        /// Establece las pestañas de la derecha de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListRightTabs(UserGroupListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(UserGroupListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override ActionResult GetListResult(UserGroupListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                return new XmlResult<UserGroup>(model.Items);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"DateCreated", this.Resource("Core, DateCreated")},
                                             {"DateModified", this.Resource("Core, DateModified")},

                                         };

                return new PdfResult(model.Items, "Listado de grupos de usuarios", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {

                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"DateModified", this.Resource("Core, DateModified")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, "Listado de grupos de usuarios", printProperties);
            }
            else
            {
                //Para ningun caso
            }
            return View("List", model);
        }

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

            return Json(userService.GetUserGroup(code) == null);
        }

        /// <summary>
        /// Actualiza los usuarios pertenecientes al grupo (relación inversa de usuario -> grupo)
        /// Esto es necesario porque en la gestión de grupos se pueden cambiar los usuarios que pertenecen al mismo.
        /// </summary>
        private void UpdateUsers(UserGroup group)
        {
            // Desvinculamos todos los usuarios que pertenecían a este grupo
            var users = userService.GetUsers(false, string.Empty, null, null, null, group);

            foreach (var user in users)
            {
                user.UserGroups.Remove(group);
                userService.UpdateUser(user);
            }

            // Usuarios que pertenecen al grupo tras la actualización
            foreach (var user in group.Users)
            {
                if (!user.UserGroups.Contains(group))
                {
                    user.UserGroups.Add(group);
                    userService.UpdateUser(user);
                }
            }
        }
        /// <summary>
        /// Muestra un popup con un listado de roles
        /// </summary>
        /// <returns></returns>
        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupUserGroups(UserGroupPopupViewModel model, ListInfo listInfo)
        {
            model.All = userService.FindAllUserGroups();

            model.Selected = new List<UserGroup>();
            model.ListInfo = listInfo;

            model.ListInfo.SetDefaults("Name", false);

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

            model.All = model.All.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);
            if (model.SelectedIds != null)
            {
                foreach (var userGroupId in model.SelectedIds.Split(','))
                {
                    Guid userGroupGuid;

                    if (Guid.TryParse(userGroupId, out userGroupGuid))
                    {
                        var userGroup = userService.GetUserGroup(userGroupGuid);

                        if (userGroup != null)
                        {
                            model.Selected.Add(userGroup);
                        }

                    }
                }
            }

            return View("PopupUserGroups", model);
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinUserGroupPopupInfo(string Id)
        {
            Guid guid = Guid.Empty;
            Guid.TryParse(Id, out guid);
            var userGroup = userService.GetUserGroup(guid);
            const string formatdivs = "<tr><td><strong>{0}</strong></td></tr><tr><td></br></td></tr><tr><td></br></td></tr>";
            var result = "";
            if (userGroup != null)
            {
                result = "<table><tbody>";
                foreach (var user in userGroup.Users)
                {
                    if (user != null)
                    {
                        if (string.IsNullOrEmpty(user.LastName))
                        {
                            result += string.Format(formatdivs, string.Format("{0}({1})", user.FirstName, user.Email));    
                        }
                        else
                        {
                            result += string.Format(formatdivs, string.Format("{0}, {1}({2})", user.LastName, user.FirstName, user.Email));
                        }
                        
                    }
                }
            
                result += "</tbody></table>";
            }

            return Json(new { error = false, reason = result });
        }
    }
}
