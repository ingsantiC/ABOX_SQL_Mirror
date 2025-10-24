namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Validation;
    using System.Text.RegularExpressions;

    using Adapting.Common.Attributes;
    using Adapting.Common.Exceptions;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Licensing;
    using Adapting.Common.Providers;
    using Adapting.Common.Util;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.ActionFilters;
    using Adapting.Core.Web.ActionResults;
    using Adapting.Core.Web.Attributes;
    using Adapting.Core.Web.Controllers;
    using Adapting.Core.Web.Events;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Helpers;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Web.Settings;
    using Adapting.Network.Models;
    using Adapting.Network.Models.Membership;
    using Adapting.Network.Web.Models.Membership;
    using System.Text;
    using Core.Application;
    using Core.TempData;
    


    using NHibernate;
    using NHibernate.Transform;
    using NHibernate.Criterion;
    using System.Web.Security;
    using Adapting.Common.NH;
    using Adapting.Network.Domain.Messaging;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Common.Messaging;
    using Adapting.Network.Utils;
    using MvcContrib.Pagination;

    [ManagesEntity("User")]
    [Area("Network")]
    public class UsersController : CommonController<User, Guid, UserListViewModel, UserFormViewModel>
    {
        public IUserService UserService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public IContentService ContentsService { get; set; }
        public IConfigurationService ConfigurationService { get; set; }
        public ITemporalDataService TempDataService { get; set; }

        private const string IntervalDay = "IntervalDay";
        private const string IntervalMonth = "IntervalMonth";
        private const string IntervalYear = "IntervalYear";

        [RequiresPermission("Edit")]
        public ActionResult Enable(UserFormViewModel model)
        {
            var user = LoadItem(model);

            user.Enabled = !user.Enabled;

            if(user.Enabled)
            {
                user.FailedLoginAttempt = 0;
            }

            UserService.SaveUser(user);

            TempData[MessageType.Success] = user.Enabled ? this.Resource("Messages, EnableUser") : this.Resource("Messages, DisableUser");

            return RedirectToAction("List");
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var users = new List<User>();

            users.BindCheckBoxList("Ids_Check", ValueProvider, x => UserService.GetUser(x), this);

            var error = false;
            var msgError = string.Empty;

            foreach (var user in users)
            {
                if (!user.IsProtected)
                {
                    try
                    {
                        UserService.DeleteUser(user, HttpContext.User);
                    }
                    catch (OperationNotPossibleException ex)
                    {
                        msgError += ex.Message + "<br />";
                        error = true;
                    }
                }
            }

            if (error)
            {
                TempData[MessageType.Error] = msgError;
            }
            else
            {
                TempData[MessageType.Success] = this.Resource("Messages, DeleteUsers");
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            return RedirectToRoute("Users/List");
        }


        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ExportToXml()
        {
            var users = new List<User>();

            users.BindCheckBoxList("Ids_Check", ValueProvider, x => UserService.GetUser(x), this);

            var model = new UserListViewModel
                            {
                                ListInfo = new ListInfo { Format = ListFormat.Xml },
                                Items = users
                            };

            return GetListResult(model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleEnable()
        {
            var users = new List<User>();

            users.BindCheckBoxList("Ids_Check", ValueProvider, x => UserService.GetUser(x), this);

            var errorMessage = string.Empty;
            bool isSuccess = true;
            foreach (var user in users)
            {
                if (UserService.IsExcludedLicenseUser(user)) continue;

                if (user.UserType.Code != UserType.PassiveCode && ValidateMaxActiveUserLicense())
                {
                    isSuccess = false;
                    errorMessage = this.Resource("Configuration, LicenseMaxActiveUsersMessage");
                    break;
                }

                if (user.UserType.Code == UserType.PassiveCode && ValidateMaxPassiveUserLicense())
                {
                    isSuccess = false;
                    errorMessage = this.Resource("Configuration, LicenseMaxPassiveUsersMessage");
                    break;
                }

                user.FailedLoginAttempt = 0;
                user.Enabled = true;
                UserService.UpdateUser(user);
            }

            if (isSuccess)
            {
                TempData[MessageType.Success] = this.Resource("Messages, EnableUsers");
            }
            else
            {
                TempData[MessageType.Error] = errorMessage;
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            return RedirectToRoute("Users/List");
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDisable()
        {
            var users = new List<User>();

            users.BindCheckBoxList("Ids_Check", ValueProvider, x => UserService.GetUser(x), this);

            foreach (var user in users)
            {
                if (UserService.IsExcludedLicenseUser(user)) continue;

                user.Enabled = false;
                UserService.UpdateUser(user);
            }

            TempData["success"] = this.Resource("Messages, DisableUsers");

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            return RedirectToRoute("Users/List");
        }

        [RequiresPermission("Edit")]
        public ActionResult SelectUserType(UserFormViewModel model)
        {
            var organizationIds = string.Empty;

            if (model.Item != null && model.Item.Organizations != null)
            {
                foreach (var organization in model.Item.Organizations)
                {
                    if (organization != null)
                    {
                        organizationIds += organization.Id + ",";
                    }

                }
            }



            return RedirectToAction("New", new RouteValueDictionary { { "UserType", model.Item.UserType.Id }, { "hOrganizations", organizationIds } });
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleEnableNotification()
        {
            var users = new List<User>();

            users.BindCheckBoxList("Ids_Check", ValueProvider, x => UserService.GetUser(x), this);

            foreach (var user in users)
            {
                if (UserService.IsExcludedLicenseUser(user) || user.AllowMailing) continue;
                user.AllowMailing = true;
                UserService.UpdateUser(user);
            }

            TempData["success"] = this.Resource("Messages, EnableNotificationUsers");

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            return RedirectToRoute("Users/List");
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDisableNotification()
        {
            var users = new List<User>();

            users.BindCheckBoxList("Ids_Check", ValueProvider, x => UserService.GetUser(x), this);

            foreach (var user in users)
            {
                if (UserService.IsExcludedLicenseUser(user) || !user.AllowMailing) continue;
                user.AllowMailing = false;
                UserService.UpdateUser(user);
            }

            TempData["success"] = this.Resource("Messages, DisableNotificationUsers");

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("Users/List");
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleNotificationToUser()
        {
            var users = new List<User>();

            users.BindCheckBoxList("Ids_Check", ValueProvider, x => UserService.GetUser(x), this);

            foreach (var user in users)
            {
                var passNew = PasswordHelper.GenerateNewPassword();
                user.Password = PasswordHelper.CreatePasswordHash(passNew, user.Salt);

                UserService.NotifyForUser(user, passNew, "SendNotificationToUser");

                UserService.UpdateUser(user);
            }

            TempData["success"] = this.Resource("Messages, NotificationToUser");

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            
            return RedirectToRoute("Users/List");
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleEnableEulaRequest()
        {
            var users = new List<User>();

            users.BindCheckBoxList("Ids_Check", ValueProvider, x => UserService.GetUser(x), this);

            foreach (var user in users)
            {
                if (!user.IsEulaConfirmed) continue;
                user.IsEulaConfirmed = false;
                UserService.UpdateUser(user);
            }

            TempData["success"] = this.Resource("Messages, EnableEulaRequestUsers");

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("Users/List");
        }

        [RequiresPermission("Edit")]
        public ActionResult EditUserType(UserFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(User), model.Id);
            }

            LoadFormModelData(model);

            model.PageInfo = GetChangeUserTypePageInfo(model);

            TempData[MessageType.Warning] = this.Resource("Messages, ChangeUserTypeWarning");

            return View("ChangeUserType", model);
        }

        [IsVisible]
        [RequiresPermission("ChangeUserType")]
        public ActionResult ChangeUserType(UserFormViewModel model)
        {
            var user = LoadItem(model);
            model.PageInfo = GetChangeUserTypePageInfo(model);

            try
            {
                UserService.ChangeUserType(user, model.Item.UserType);
                TempData[MessageType.Success] = this.Resource("Messages, ChangeUserTypeOK");
            }
            catch(Exception exception)
            {
                model.Item = user;
                LoadFormModelData(model);
                TempData[MessageType.Error] = exception.Message;
                return View("ChangeUserType", model);
            }
            
            return RedirectToAction("Show", new { Id = model.Id });
        }

        /// <summary>
        /// Comprueba si el nombre de usuario existe en la BD y no es el del usuario q se esta editando
        /// </summary>
        /// <param name="code">Nombre de usuario a comprobar</param>
        /// <param name="oldUsername">Nombre de usuario del usuario que se esta editando</param>
        /// <returns>Resultado de la acción.</returns> 
        [RequiresPermission("Edit")]
        public ActionResult IsUsernameAvailable(string code, string oldUsername)
        {
            var user = UserService.FindUsersByUserName(code);

            // Si el usuario editado ya tenía ese código, no hay problema.
            if (!string.IsNullOrEmpty(oldUsername))
            {
                if (code == oldUsername)
                {
                    return Json(true);
                }
            }

            return Json(user.Count == 0 ? true : false);
        }

        [RequiresPermission("Edit")]
        public ActionResult DeleteUserPhoto(Guid id)
        {
            var user = UserService.GetUser(id);

            if (user.Photo.HasValue && user.Photo != Guid.Empty)
            {
                ImageHelper.DeleteImage(user.Photo.Value, NetworkModule.UserPhotoRepository);
                user.Photo = null;
                UserService.UpdateUser(user);
            }

            return Json(true);
        }

        protected override User LoadItem(UserFormViewModel model)
        {
            User user;

            if (!string.IsNullOrEmpty(model.Code))
            {
                user = UserService.GetUser(model.Code);
                model.Id = user.Id;
            }
            else
            {
                user = UserService.GetUser(model.Id);
            }

            return user;
        }

        protected override void LoadFormModelData(UserFormViewModel model)
        {
            model.UserTypes = this.UserService.FindAllUserTypes().Where(x => x.Code != UserType.RootCode);

            model.Roles = UserService.FindAllRoles(false).ToList();
            model.Organizations = UserService.FindAllRootOrganizations();
            model.UserGroups = UserService.FindAllUserGroups();

            if (!GlobalSettings.Current.HasUserTypes)
            {
                model.Item.UserType = UserService.GetUserType(UserType.RootCode);
            }

            // LICENSE::MultiLanguage
            var availableLanguages = from lang in GlobalSettings.Current.AvailableCultures
                                     let culture = new CultureInfo(lang)
                                     select new { Code = culture.ToString(), Name = culture.DisplayName };

            var firstLanguage = availableLanguages.First();

            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            try
            {
                var license = License.Load(dataPath);

                if (!license.IsFeatureEnabled(LicenseFeatures.MultiLanguage))
                {
                    availableLanguages = availableLanguages.Where(x => x.Code == firstLanguage.Code);
                }
            }
            catch (LicenseException)
            {
                availableLanguages = availableLanguages.Where(x => x.Code == firstLanguage.Code);
            }

            model.ExpirationOptions = new SelectList(GetExpirationOption(), "Code", "Name", model.Item.ExpirationOption);
            model.AvailableLanguages = new SelectList(availableLanguages, "Code", "Name", model.Item.DefaultLanguage ?? GlobalSettings.Current.AvailableCultures[0]);

            var membershipProviders = GetMembersihpProviders(model.Item);

            var joinMembershipProviders = string.Join(",", membershipProviders.ToArray());
            joinMembershipProviders = string.IsNullOrEmpty(joinMembershipProviders) ? string.Empty : "{ \"providers\": [ " + joinMembershipProviders + " ] }";

            model.MembershipProviders = joinMembershipProviders;

            if (model.Item.DefaultLanguage == null)
            {
                ModelState.SetModelValue("defaultLanguage", new ValueProviderResult(GlobalSettings.Current.AvailableCultures[0], GlobalSettings.Current.AvailableCultures[0], CultureInfo.InvariantCulture));
            }

            model.IsExcludedLicenseUser=UserService.IsExcludedLicenseUser(model.Item);

        }

        //[HttpPost]
        [RequiresPermission("Edit")]
        public ActionResult DeactivateUsersByDeactivationDate()
        {
            StringBuilder msg = new StringBuilder();
            msg.Append("Usuarios desactivados: ");
            int countUserD = 0;
            foreach (var item in UserService.FindAllUsers().Where(x => x.Enabled && x.DeactivationDate != null && x.DeactivationDate <= DateTime.Now).ToList())
            {
                var user = item;
                user.Enabled = false;
                user.DateModified = DateTime.Now;
                UserService.UpdateUser(user);
                AuditService.RegisterEntityAction(EventAction.Update, HttpContext.User, item, item.Id, string.Format("Desactivación de usuario: {0}", user.FirstName));
                msg.Append($"{user.UserName},");
                countUserD++;
            }

            if(countUserD > 0)
            {
                TempData[MessageType.Success] = msg.ToString();
            }
            else
            {
                TempData[MessageType.Info] = "No se encontró usuarios que cumplan con la condición";
            }

            return RedirectToAction(nameof(List));
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinLicenseInfo()
        {
            //usuarios activos
            var maxActiveUsers = ConfigurationService.GetConfigurationEntry("Network", "MaxActiveUsers").Value;
            int userActiveAvailable;
            if (string.IsNullOrEmpty(maxActiveUsers))
            {
                userActiveAvailable = UserService.CountUsersLicence(false);
            }
            else
            {
                int maxActiveUsersInt;
                int.TryParse(maxActiveUsers, out maxActiveUsersInt);
                userActiveAvailable = maxActiveUsersInt;
            }
            var countUserActive = UserService.GetCountUserWithoutUserSpecial(false);

            var maxPassiveUsers = ConfigurationService.GetConfigurationEntry("Network", "MaxPassiveUsers").Value;
            int userPassiveAvailable;
            if (string.IsNullOrEmpty(maxPassiveUsers))
            {
                userPassiveAvailable = UserService.CountUsersLicence(true);
            }
            else
            {
                int maxPassiveUsersInt;
                int.TryParse(maxPassiveUsers, out maxPassiveUsersInt);
                userPassiveAvailable = maxPassiveUsersInt;
            }
            var countUserPassive = UserService.GetCountUserWithoutUserSpecial(true);

            var result = new StringBuilder();
            
            const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
            result.Append("<table><tbody>");
            result.AppendFormat(formatdivs, "Usuarios Activos","");
            result.AppendFormat(formatdivs, "Usuarios :", countUserActive);
            result.AppendFormat(formatdivs, "Limite :", userActiveAvailable == -1 ? "ilimitado" : userActiveAvailable.ToString());
            result.AppendFormat(formatdivs, "Disponibles :", userActiveAvailable == -1 ? "ilimitado" :  (userActiveAvailable - countUserActive).ToString());
            result.Append("</tbody></table>");

            result.Append("<br><hr>");
            result.Append("<table><tbody>");
            result.AppendFormat(formatdivs, "Usuarios Pasivos", "");
            result.AppendFormat(formatdivs, "Usuarios :", countUserPassive);
            result.AppendFormat(formatdivs, "Limite :", userPassiveAvailable == -1 ? "ilimitado" : userPassiveAvailable.ToString());
            result.AppendFormat(formatdivs, "Disponibles :", userPassiveAvailable == -1 ? "ilimitado" : (userPassiveAvailable - countUserPassive).ToString());
            result.Append("</tbody></table>");
            

            return Json(new { error = false, reason = result.ToString() });
        }

        protected override void OnList(UserListViewModel model)
        {
            model.ListInfo.SetDefaults("FullName", false);

            UpdateModel(model);

            model.QueryItems = UserService.FindAllQueryUsers();

            model.CanNewUser = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "User_New" });
            
        }

        private bool ValidateMaxActiveUserLicense()
        {
            bool validateMaxActiveUserLicen;
            var maxActiveUsers = ConfigurationService.GetConfigurationEntry("Network", "MaxActiveUsers").Value;
            if (string.IsNullOrEmpty(maxActiveUsers))
            {
                validateMaxActiveUserLicen = UserService.IsMaxActiveUsersLicenceExceeded();
            }
            else
            {
                int maxActiveUsersInt;
                int.TryParse(maxActiveUsers, out maxActiveUsersInt);
                validateMaxActiveUserLicen = UserService.IsMaxActiveUsersLicenceExceeded(maxActiveUsersInt);
            }
            return validateMaxActiveUserLicen;
        }

        private bool ValidateMaxPassiveUserLicense()
        {
            bool validateMaxPassiveUserLicen;
            var maxPassiveUsers = ConfigurationService.GetConfigurationEntry("Network", "MaxPassiveUsers").Value;
            if (string.IsNullOrEmpty(maxPassiveUsers))
            {
                validateMaxPassiveUserLicen = UserService.IsMaxPassiveUsersLicenceExceeded();
            }
            else
            {
                int maxPasiveUsersInt;
                int.TryParse(maxPassiveUsers, out maxPasiveUsersInt);
                validateMaxPassiveUserLicen = UserService.IsMaxPassiveUsersLicenceExceeded(maxPasiveUsersInt);
            }
            return validateMaxPassiveUserLicen;
        }

        protected override void OnNew(UserFormViewModel model)
        {
            UpdateModel(model);
            
            if (model.Item.UserType != null && !model.Item.UserType.IsPassive && ValidateMaxActiveUserLicense())
            {
                TempData[MessageType.Error] = this.Resource("Configuration, LicenseMaxActiveUsersMessage");

                return;
            }

            if (model.Item.UserType != null && model.Item.UserType.IsPassive && ValidateMaxPassiveUserLicense())
            {
                TempData[MessageType.Error] = this.Resource("Configuration, LicenseMaxPassiveUsersMessage");

                return;
            }

            model.Item.Enabled = true;
            model.Item.IsEulaConfirmed = false;
        }

        protected override void OnEdit(UserFormViewModel model)
        {
        }

        protected override void OnSave(UserFormViewModel model, User item)
        {
            if (HttpContext.User != null && HttpContext.User.Identity.Name == item.UserName)
            {
                // Si se ha editado el usuario de la sesión abierta, actualizamos el idioma en la configuración actual
                CoreSettings.Current.Culture = model.Item.DefaultLanguage;

            }

            var pass = model.Item.Password;
            var dbExpirationOption = item.ExpirationOption;
            var dbExpirationIntervalNumber = item.ExpirationIntervalNumber;
            var dbPassword = item.Password;
            var dbId = item.Id;
            var dateToExpire = DateTime.Now;

           
            if (model.Photo != null)
            {
                // Borramos foto antigua
                if (item.Photo.HasValue && item.Photo != Guid.Empty && item.Photo.ToString() != Core.Membership.User.DefaultPhotoId)
                {
                    ImageHelper.DeleteImage(item.Photo.Value, NetworkModule.UserPhotoRepository);
                    item.Photo = null;
                }

                var ext = Path.GetExtension(model.Photo.FileName);
                var file = new Core.Contents.File
                {
                    Code = item.UserName + "_file",
                    Name = item.UserName,
                    Path = item.UserName + ext,
                    Size = model.Photo.ContentLength,
                    MimeType = model.Photo.ContentType,
                    RepositoryName = NetworkModule.UserPhotoRepository
                };

                RepositoryService.GetRepository(NetworkModule.UserPhotoRepository).SaveContent(model.Photo.InputStream, file);

                ContentsService.SaveFile(file);

                item.Photo = file.Id;
            }

            if (model.IsNew())
            {
                item.Content.Code = item.UserName + "_content";
                item.Content.Parent = UserService.GetUserContent(Core.Membership.User.RootCode);

                if (item.UserType.IsPassive)
                {
                    item.Roles.Clear();
                    item.Roles.Add(UserService.GetRole(Role.Passive));
                }
            }

            item.LogOnExpirationDate = RecalculatePasswordExpirationDate(model.Item, dbPassword,dbId, dbExpirationOption, dbExpirationIntervalNumber);

            item.ExpirationOption = model.Item.ExpirationOption;
            item.ExpirationIntervalNumber = model.Item.ExpirationIntervalNumber;

            // Se modifica a mano porque sino no se actualizaría al actualizar sólo los metadatos
            item.DateModified = DateTime.Now.ToUniversalTime();

            
            if (!model.IsNew())
            {
                if (model.ChangeEnableStatus)
                {
                    item.FailedLoginAttempt = 0;
                    item.LastLoginAttempt = null;
                    if (item.DeactivationDate == null && !item.Enabled)
                    {
                        item.DeactivationDate = DateTime.Now;
                    }
                }
            }

            if (model.ChangeRoles)
            {
                //eliminamos los  datos temporales 
                var tempData = TempDataService.FindAllTemporalDatasWithoutDomain(item.UserName);
                foreach (var data in tempData)
                {
                    TempDataService.DeleteTemporalData(data);
                }

                //Registramos el cambio de roles en auditoría
                var rolesList = item.Roles.Where(x => !x.Hidden).Select(x => x.Name).ToList();
                string roles = string.Join(",", rolesList);
                AuditService.RegisterEntityAction(EventAction.Update, HttpContext.User, item, item.Id, string.Format("Actualización de roles: {0}", roles));

            }

            //Actualizo las organizaciones del usuario.
            if (GlobalSettings.Current.HasOrganizations)
            {
                this.UserService.UpdateUserOrganizations(item, model.Item.Organizations, model.IsNew());
                if (model.ChangeOrgnations)
                {
                    //eliminamos los  datos temporales 
                    var tempData = TempDataService.FindAllTemporalDatasWithoutDomain(item.UserName);
                    foreach (var data in tempData)
                    {
                        TempDataService.DeleteTemporalData(data);
                    }

                    //Registramos el cambio de organizaciones en auditoría
                    var orgList = item.Organizations.Select(x => x.Name).ToList();
                    string organizations = string.Join(",", orgList);
                    AuditService.RegisterEntityAction(EventAction.Update, HttpContext.User, item, item.Id, string.Format("Actualización de organizaciones: {0}", organizations));
                }
            }

            //Enviamos correo para que renueve su password si su caducidad es menor a la fecha actual.
            if (item.AllowInfoToUser && item.LogOnExpirationDate < dateToExpire)
            {
                UserService.NotifyForUserWithPassExpired(item);
            }
            else if (item.AllowInfoToUser)
            {
                //Caso contrario se envia las credenciales de ingreso normalmente.
                UserService.NotifyForUser(item, pass, "SendNotificationToUser");
            }

            CustomFieldHelper.SaveCustomFields(item.Content, Request, model.Files, CustomFieldService);
            item.OldDeactivationDate = model.Item.OldDeactivationDate;
            UserService.SaveUser(item);
        }

        protected override void OnDelete(UserFormViewModel model, User item)
        {
            try
            {
                UserService.DeleteUser(item, HttpContext.User);
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(UserFormViewModel model)
        {
            if (model.Item.LastLoginAttempt != null)
            {
                if (DateTime.Today > model.Item.LastLoginAttempt.Value && model.Item.FailedLoginAttempt != 0)
                {
                    model.Item.FailedLoginAttempt = 0;
                    UserService.SaveUser(model.Item);
                }
            }
        }

        protected override PageInfo GetPageInfo(UserFormViewModel model)
        {
            return new PageInfo
                       {

                           Title = model.IsNew()
                                   ? string.Format("{0} : {1}", this.Resource("Core, User"), this.Resource("Core, New"))
                                   : this.Resource("Core, User") + "," + model.Item.FirstName + " " +
                                     model.Item.LastName,
                           Header = this.Resource("Core, Network"),
                           SubHeader = this.Resource("Core, User"),
                       };
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(UserListViewModel model)
        {
            var actions = this.GetCommonListAction();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "UserGroup_New" }))
            {
                var newUserGroupAction = new RelatedAction(this.Resource("Core, NewEntity", this.Resource("Core, Group")),
                                                     Url.Action("New", "UserGroups", new { }), string.Empty,
                                                     "newUserGroup");
                actions.Add(newUserGroupAction);
            }

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Role_New" }))
            {
                var newRoleAction = new RelatedAction(this.Resource("Core, NewEntity", this.Resource("Core, Role")),
                                                      Url.Action("New", "Roles", new {}), string.Empty,
                                                      "newrole");
                actions.Add(newRoleAction);
            }

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Organization_New" }))
            {
                var newOrganizationAction =
                    new RelatedAction(this.Resource("Core, NewFEntity", this.Resource("Core, Organization")),
                                      Url.Action("New", "Organizations", new {}), string.Empty,
                                      "newOrganization");
                actions.Add(newOrganizationAction);
            }

            if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
            {
                var user = UserService.GetUser(Core.Membership.User.Test);

                if (user != null)
                {
                    var linkText = "Mostrar usuario de test";
                    var hide = false;

                    if (!user.Hidden)
                    {
                        linkText = "Ocultar usuario de test";
                        hide = true;
                    }

                    actions.Add(new RelatedAction(linkText, Url.Action("UserTest", "Users", new { hide = hide }), string.Empty, "active_user"));
                }
            }

            actions.Add(new RelatedAction(this.Resource("Core, DeactivateUsersByDeactivationDate"), Url.Action("DeactivateUsersByDeactivationDate", "Users"), ""));

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };

        }

        /// <summary>
        /// Establece las pestañas de la derecha de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListRightTabs(UserListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(UserListViewModel model)
        {
            return new List<RelatedAction>();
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
            var actions = new List<ListAction>
                       {
                           new ListAction("MultipleEnable", this.Resource("Core, Activate")),
                           new ListAction("MultipleDisable", this.Resource("Core, Deactivate")),
                           new ListAction("MultipleEnableNotification", this.Resource("Core, EnableNotification")),
                           new ListAction("MultipleDisableNotification", this.Resource("Core, DisableNotification")),
                           new ListAction("MultipleNotificationToUser", this.Resource("Core, sendInfoToUser")),
                           new ListAction("MultipleEnableEulaRequest", this.Resource("Core, OverridingAcceptedEula")),
                           new ListAction("ExportToXml", this.Resource("Core, ExportXml"), new { rel = "external" })
                       };

            // Registro a evento para acciones personalizadas
            ContentsService.BeforeShowListDropDownActionsEvent(typeof(User), new ListActionsEventArgs() { Actions = actions, Controller = this });

            return actions;
        }

        protected override IList<ListAction> GetFormActions(UserFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "User_Edit" }))
                {
                    if (!UserService.IsUneditatbleUser(model.Item))
                    {
                        actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.UserName }));
                        actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                    }
                }
            }

            return actions;
        }

        protected override ListAction GetCancelAction(UserFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(UserFormViewModel model)
        {
            var listActions = new List<RelatedAction>();

            listActions.Add(new RelatedAction(this.Resource("Document, History"), this.Url.Action("Show", "UsersHistory", new { Id = model.Id, version = "" }), string.Empty));

            return listActions;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(UserFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(UserFormViewModel model)
        {
            var actionGroups = new List<RelatedActionsGroup>();

            var actions = new List<RelatedAction>
                       {                           
                           new RelatedAction(this.Resource("Core, Print"),"javascript:print();","print"),
                           new RelatedAction(this.Resource("Core, UserStats"),this.Url.Action("List","StaticContentLogs",new {Id=model.Item.Id}),"Certificate_rojo"),
                           new RelatedAction(this.Resource("Core, NewEntity",this.Resource("Core, Role")),this.Url.Action("New","Roles"),"newRole"),                                    
                           new RelatedAction(this.Resource("Core, NewEntity",this.Resource("Core, UserGroup")),this.Url.Action("New","UserGroups"),"newUserGroup"),                                    
                           new RelatedAction(this.Resource("Core, NewFEntity",this.Resource("Core, Organization")),this.Url.Action("New","Organizations"),"newOrganization"),                                    
                           new RelatedAction(this.Resource("Core, ChangeUserType"),this.Url.Action("EditUserType","Users",new {Id=model.Item.Id}),"changeUserType"),
                       };

            // Punto de extensión para añadir nuevas acciones
            ContentsService.BeforeShowFormRelatedActionsEvent(model.Item, new FormActionsEventArgs() { Actions = actions, Controller = this });

            actionGroups.Add(new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") });

            return actionGroups;
        }

        public override void ApplyFilter(UserListViewModel model)
        {
            var filter = model.Filter as INhViewFilter<User>;

            if (filter != null)
            {
                model.QueryItems = filter.Apply(model.QueryItems);
            }
        }

        public override void OrderAndPaginationItems(UserListViewModel model)
        {
            if (model.QueryItems != null)
            {
                model.QueryItems.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

                model.PagedItems = model.QueryItems.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize);
            }
        }

        protected override IViewFilter<User> BindFilter()
        {
            var filter = new UserFilter();

            UpdateModel(filter);

            var result = ValueProvider.GetValue("state");

            var state = string.Empty;

            // FIXME :: ESTO NO ES ASI
            if (result != null)
            {
                state = result.AttemptedValue;
            }

            var states = new Dictionary<string, string>
                             {
                                 {"all", this.Resource("Core, AllStates")},
                                 {"enabled", this.Resource("Core, Active")},
                                 {"disabled", this.Resource("Core, Inactive")}
                             };
            
            filter.States = new SelectList(states, "key", "value", state);

            filter.HasUserTypes = GlobalSettings.Current.HasUserTypes;
            filter.HasUserGroups = GlobalSettings.Current.HasUserGroups;
            filter.HasOrganizations = GlobalSettings.Current.HasOrganizations;

            filter.UserGroups = UserService.FindAllUserGroups();

            filter.Roles = UserService.FindAllRoles(false).ToList();
            filter.UserTypes = UserService.FindAllUserTypes();

            return filter;
        }

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetOrganizationsFilter(string orgCode, string organizationTypeRolelink = "")
        {
            var orgs = new List<object>();

            if (!string.IsNullOrEmpty(orgCode))
            {
                var orgType = new Guid();
                Guid.TryParse(organizationTypeRolelink, out orgType);

                if (orgType != null && orgType != Guid.Empty)
                {
                    orgs.AddRange(UserService.FindAllEnableOrganizations().Where(x => x.OrganizationType.Id == orgType && ( x.Name.ToLower().Contains(orgCode.ToLower()) ||
                         x.Code.ToLower().Contains(orgCode.ToLower()))).OrderBy((x => x.Name)).
                         Select(x => new { id = x.Id + "", name = x.Name, code = x.Code }));
                }
                else
                {
                    orgs.AddRange(UserService.FindAllEnableOrganizations().Where(x => x.Name.ToLower().Contains(orgCode.ToLower()) ||
                         x.Code.ToLower().Contains(orgCode.ToLower())).OrderBy((x => x.Name)).
                         Select(x => new { id = x.Id + "", name = x.Name, code = x.Code }));
                }                
            }

            return Json(orgs);
        }

        [RequiresPermission("View")]
        protected override ActionResult GetListResult(UserListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id", "Content", "Name", "Reason", "Schemas", "Password", "Salt", "LastLogOnDate", "AclCacheHierarchies", "FilesDownloaded" };

                var listadoUsers = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new CsvResult(listadoUsers, excludedCsvProperties);

            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Password", "Salt", "FilesDownloaded" };
                var listadoUsers = PaginationQueryOver(model.QueryItems, model.ListInfo);
                // Crear el XML usando XmlResult
                var xmlResult = new XmlResult<User>(listadoUsers, excludedXmlProperties);
                var xmlString = xmlResult.XmlToString(); 
                var fileBytes = Encoding.UTF8.GetBytes(xmlString);
                return File(fileBytes, "application/xml", "Users.xml");

            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"FullName", this.Resource("Core, Name")},
                                             {"DateCreated", this.Resource("Core, DateCreated")},
                                             {"DateModified", this.Resource("Core, DateModified")},
                                             {"Roles", this.Resource("Core, Roles")},
                                             {"Email", this.Resource("Core, Email")}
                                         };

                if (model.QueryItems == null) return new PdfResult(model.Items, "Listado de usuarios", properties);

                var listadoUsers = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new PdfResult(listadoUsers, "Listado de usuarios", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"FullName", this.Resource("Core, Name")},
                                                {"DateModified", this.Resource("Core, DateModified")},
                                                {"DateCreated", this.Resource("Core, DateCreated")},
                                                {"Roles", this.Resource("Core, roles")},
                                                {"Email", this.Resource("Core, email")}
                                            };

                if (model.QueryItems == null) new PrintPreviewResult(model.Items, "Listado de usuarios", printProperties);

                var listadoUsers = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new PrintPreviewResult(listadoUsers, "Listado de usuarios", printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }
        private IPagination<User> PaginationQueryOver(IQueryOver<User, User> items, ListInfo listInfo)
        {
            if (items != null)
            {
                int pageSize = listInfo.PageSize - (listInfo.Page - 1);
                IEnumerable<User> listado = items.Skip((listInfo.Page - 1)).Take(pageSize).Future<User>();
                return new CustomPagination<User>(listado, listInfo.Page, listInfo.PageSize, items.RowCount());
            }

            return new List<User>().AsPagination(listInfo.Page);
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupUsers(UserPopupViewModel model, ListInfo listInfo)
        {
            model.Selected = new List<User>();

            model.Filter = BindFilter();

            model.OrganizationTypeRolelink = Request.QueryString["orgTypeRolelink"];


            var userListViewModel = new UserListViewModel
                                        {
                                            QueryItems = UserService.FindAllQueryUsers(),
                                            ListInfo = listInfo,
                                            Filter = model.Filter
                                        };

            userListViewModel.ListInfo.SetDefaults("FullName", false);

            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        this.ApplyFilter(userListViewModel);
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            this.OrderAndPaginationItems(userListViewModel);

            model.PagedItems = userListViewModel.PagedItems;

            var guidsSelected = model.PagedItems.Select(x => x.Id);

            if (!string.IsNullOrEmpty(model.SelectedIds))
            {
                Guid.TryParse(model.SelectedIds, out var idSelected);
                if (idSelected == Guid.Empty)
                {
                    var user = UserService.GetUser(model.SelectedIds.ToString());
                    if (user != null)
                    {
                        model.SelectedIds = user.Id.ToString();
                    }
                }

                foreach (var userId in model.SelectedIds.Split(','))
                {
                    if (!string.IsNullOrEmpty(userId))
                    {
                        if (!guidsSelected.Contains(Guid.Parse(userId)))
                        {
                            User userpagination = UserService.GetUser(Guid.Parse(userId));
                            model.Selected.Add(userpagination);
                        }

                        foreach (var user in model.PagedItems)
                        {
                            if (userId == user.Id.ToString())
                            {
                                var userSelected = model.Selected.Select(x => x.Id);
                                if (!userSelected.Contains(user.Id))
                                {
                                    model.Selected.Add(user);
                                    break;
                                }
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(GlobalSettings.Current.FieldPopupsUserSelection))
            {
                var field = CustomFieldService.GetField(GlobalSettings.Current.FieldPopupsUserSelection);
                if (field != null)
                {
                    model.MetadataTitle = field.Name.SingleString;
                }
                else
                {
                    model.MetadataTitle = string.Empty;
                }
            }

            if (model.SingleResult)
            {
                return View("PopupSingleUser", model);
            }

            return View("PopupUsers", model);
        }

        [PopupAction]
        [RequiresPermission("")]
        public ActionResult ShowAuthorizedUsersPopup(AuthorizedUserPopupViewModel model, ListInfo listInfo)
        {
            IQueryOver<User, User> userQueryOver = null;
            var contents = new List<StaticContent>();

            model.notifyType = Request.Params["type"];
            if (model.Content != null)
            {
                contents.Add(model.Content);
                userQueryOver = model.notifyType == "SendByMail" ? UserService.FindAllQueryUsers().Where(x => x.Enabled && x.AllowMailing) : GetAuthorizedUsersByContent(contents);
            }
            else
            {
                var comp = new Guid();
                bool comprobacion = model.SelectedIdsToChoose != null;
                if(comprobacion)
                    comprobacion = model.SelectedIdsToChoose.Split(',').Count() > 0;
                if (comprobacion)
                    comprobacion = Guid.TryParse(model.SelectedIdsToChoose.Split(',')[0], out comp);
                if(comprobacion)
                    comprobacion = ContentsService.GetContent(comp) != null;
                if(comprobacion)
                {
                    foreach (var guid in model.SelectedIdsToChoose.Split(','))
                    {
                        Guid guidr;
                        if (Guid.TryParse(guid, out guidr))
                        {
                            if (ContentsService.GetContent(guidr) != null)
                            {
                                contents.Add(ContentsService.GetContent(guidr));
                            }
                        }
                    }
                    userQueryOver = contents.Count > 0 && model.notifyType != "SendByMail" ? GetAuthorizedUsersByContent(contents) : UserService.FindAllQueryUsers().Where(x => x.Enabled && x.AllowMailing);
                }
                else
                {
                    // En el caso de notificaciones múltiples, no filtramos por permisos para evitar problemas de rendimiento
                    userQueryOver = UserService.FindAllQueryUsers().Where(x => x.Enabled && x.AllowMailing);
                }
            }

            model.Selected = new List<User>();
            model.ListInfo = listInfo;
            model.ListInfo.SetDefaults("FullName", false);


            model.Filter = BindFilter();

            var userListViewModel = new UserListViewModel
            {
                QueryItems = userQueryOver,
                ListInfo = listInfo,
                Filter = model.Filter
            };

            userListViewModel.ListInfo.SetDefaults("FullName", false);

            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        this.ApplyFilter(userListViewModel);
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            foreach (var userId in model.SelectedIds.Split(','))
            {
                foreach (var user in userListViewModel.QueryItems.List<User>())
                {
                    if (userId == user.Id.ToString())
                    {
                        model.Selected.Add(user);
                        break;
                    }
                }
            }

            this.OrderAndPaginationItems(userListViewModel);

            model.PagedItems = userListViewModel.PagedItems;

            return View("AuthorizedUsersPopup", model);
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GenerateCode()
        {
            var result = PasswordHelper.GenerateNewPassword();
            return Json(result);
        }

        private IQueryOver<User, User> GetAuthorizedUsersByContent(IEnumerable<StaticContent> content)
        {
            var rolesIn = new List<Role>();
            var rolesNotIn = new List<Role>();

            foreach (var staticContent in content)
            {
                var contentPermissions = AuthorizationService.GetStaticAcl(staticContent);

                //Se diferencia si el usuario posee roles generales (Registrados y Todos)
                var permisos = staticContent.AclEntries.Where(x => (x.Role.Code == Role.Registered || x.Role.Code == Role.All)).ToList();

                //Si el usuario tiene un rol general y luego una negación permisos o aprovación de permisos, la especifica prima.
                if (permisos.Count > 0 && permisos.All(x => x.ViewPermission))
                {
                    // Obtenemos todos los roles que no tienen permiso para ver el documento
                    foreach (var contentPermission in contentPermissions)
                    {
                        if (!rolesNotIn.Contains(contentPermission.Role) && !contentPermission.ViewPermission)
                        {
                            rolesNotIn.Add(contentPermission.Role);
                        }
                    }
                }
                else
                {
                    // Obtenemos todos los roles que tienen permiso para ver el documento))
                    foreach (var contentPermission in contentPermissions)
                    {
                        if (!rolesIn.Contains(contentPermission.Role) && contentPermission.ViewPermission)
                        {
                            rolesIn.Add(contentPermission.Role);
                        }

                        if (rolesIn.Contains(contentPermission.Role) && !contentPermission.ViewPermission)
                        {
                            rolesIn.Remove(contentPermission.Role);
                        }
                    }
                }

            }
            // Buscamos todos los usuarios del sistema
            var userQueryOverTemp = UserService.FindAllQueryUsers().Where(x => x.Enabled && x.AllowMailing);

            //Esta variable se crea para poder usar el join con Alias.
            Role subroles = null;

            //Dependiendo si se tienen roles a negar y/o a aprovar asi se filtra
            if (rolesIn.Count > 0 && rolesNotIn.Count > 0)
            {
                var usersNotIn = userQueryOverTemp.Clone().JoinAlias(x => x.Roles, () => subroles).WhereRestrictionOn(() => subroles.Id).IsIn(rolesNotIn.Select(x => x.Id).ToArray()).List();
                var usersIn = userQueryOverTemp.Clone().WhereRestrictionOn(x => x.UserName).Not.IsIn(usersNotIn.Select(x => x.UserName).ToArray()).List();
                return userQueryOverTemp.JoinAlias(x => x.Roles, () => subroles).WhereRestrictionOn(() => subroles.Id).IsIn(rolesIn.Select(x => x.Id).ToArray()).WhereRestrictionOn(x => x.UserName).IsIn(usersIn.Select(x => x.UserName).ToArray());
            }
            if (rolesIn.Count > 0)
            {
                var usersIn = userQueryOverTemp.Clone().JoinAlias(x => x.Roles, () => subroles).WhereRestrictionOn(() => subroles.Id).IsIn(rolesIn.Select(x => x.Id).ToArray()).List();
                return userQueryOverTemp.WhereRestrictionOn(x => x.UserName).IsIn(usersIn.Select(x => x.UserName).ToArray());
            }
            if (rolesNotIn.Count > 0)
            {
                var usersNotIn = userQueryOverTemp.Clone().JoinAlias(x => x.Roles, () => subroles).WhereRestrictionOn(() => subroles.Id).IsIn(rolesNotIn.Select(x => x.Id).ToArray()).List();
                return userQueryOverTemp.WhereRestrictionOn(x => x.UserName).Not.IsIn(usersNotIn.Select(x => x.UserName).ToArray());
            }
            return userQueryOverTemp;
        }

        private PageInfo GetChangeUserTypePageInfo(UserFormViewModel model)
        {
            return new PageInfo
                       {
                           Title = string.Format("{0} : {1} {2}", this.Resource("Core, ChangeUserType"), model.Item.FirstName, model.Item.LastName)
                       };
        }

        /// <summary>
        /// Muestra u oculta el usuario de test para pruebas de los partners
        /// </summary>
        /// <param name="hide"></param>
        /// <returns></returns>
        [RequiresPermission("View")]
        public ActionResult UserTest(bool hide)
        {
            var userTest = UserService.GetUser(Core.Membership.User.Test);

            if (userTest != null)
            {
                userTest.Hidden = hide;

                UserService.UpdateUser(userTest);

                var message = hide ? "Usuario de test oculto." : "Usuario de test visible, recuerde ocultarlo al finalizar las pruebas.";

                TempData[MessageType.Success] = message;
            }
            else
            {
                TempData[MessageType.Error] = "No se ha encontrado ningún usuario de test en la base de datos.";
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return new ContentResult() { Content = "Acción realizada", ContentType = "text/plain" };
        }

        private IEnumerable<object> GetExpirationOption()
        {
            var expirationOptions = new List<object>();

            expirationOptions.Add(new { Code = "Date", Name = this.Resource("Core, Date") });
            expirationOptions.Add(new { Code = IntervalDay, Name = string.Format("{0} ({1})", this.Resource("Core, Interval"), this.Resource("Core, Day")) });
            expirationOptions.Add(new { Code = IntervalMonth, Name = string.Format("{0} ({1})", this.Resource("Core, Interval"), this.Resource("Core, Month")) });
            expirationOptions.Add(new { Code = IntervalYear, Name = string.Format("{0} ({1})", this.Resource("Core, Interval"), this.Resource("Core, Year")) });

            return expirationOptions;
        }

        private List<string> GetMembersihpProviders(User user)
        {
            var listMembershipProivers = new List<string>();
            var registerProviders = new List<string>();

            var providers = Membership.Providers;

            foreach (MembershipProvider provider in providers)
            {
                var name = this.Resource(string.Format("Core,{0}", provider.Name));
                name = name.StartsWith("Core,") ? provider.Name : name;

                listMembershipProivers.Add("{ \"code\": \"" + provider.Name + "\", \"name\": \"" + name + "\" }");
                registerProviders.Add(provider.Name);
            }

            if (user != null)
            {
                var listProviderUser = string.IsNullOrEmpty(user.MembershipProviders) ? null : user.MembershipProviders.Split(',');

                if (listProviderUser != null && listProviderUser.Length > 0)
                {
                    foreach (var provider in listProviderUser)
                    {
                        if (registerProviders.IndexOf(provider) == -1)
                        {
                            var name = this.Resource(string.Format("Core,{0}", provider));
                            name = name.StartsWith("Core,") ? provider : name;

                            listMembershipProivers.Add("{ \"code\": \"" + provider + "\", \"name\": \"" + name + "\" }");
                        }
                    }
                }
            }

            return listMembershipProivers;
        }

        private DateTime? RecalculatePasswordExpirationDate(User currentUser, string dbPassword, Guid dbId, string dbExpirationOption, string dbExpirationIntervalNumber)
        {
            var expirationDate = currentUser.LogOnExpirationDate;

            var samePassword = dbId != Guid.Empty && (Core.Membership.User.DefaultPassword == currentUser.Password ||
                                        EqualPassword(currentUser.Password, dbPassword, dbId));

            var isNullNumber = string.IsNullOrEmpty(currentUser.ExpirationIntervalNumber) || currentUser.ExpirationIntervalNumber == "0";

            if (!samePassword || currentUser.ExpirationOption != dbExpirationOption || currentUser.ExpirationIntervalNumber != dbExpirationIntervalNumber)
            {
                expirationDate = GetRecalculatePasswordInterval(currentUser.ExpirationOption, isNullNumber, currentUser.ExpirationIntervalNumber, expirationDate);
            }
            
            return expirationDate;
        }

        private bool EqualPassword(string newPass, string oldPass, Guid userId)
        {
            if (userId != Guid.Empty)
            {
                return oldPass == newPass;
            }

            return false;
        }

        public static DateTime? GetRecalculatePasswordInterval(string expirationOption, bool isNullNumber, string expirationIntervalNumber, DateTime? expirationDate, bool changePass = false, int passwordExpirationDays = 0)
        {
            switch (expirationOption)
            {
                case IntervalDay:
                    if (!isNullNumber)
                    {
                        return DateTime.Now.AddDays(int.Parse(expirationIntervalNumber));
                    }
                 
                    return null;
                case IntervalMonth:
                    if (!isNullNumber)
                    {
                        return DateTime.Now.AddMonths(int.Parse(expirationIntervalNumber));
                    }

                    return null;
                case IntervalYear:
                    if (!isNullNumber)
                    {
                        return DateTime.Now.AddYears(int.Parse(expirationIntervalNumber));
                    }
                    return null;
                default:
                    if (changePass)
                    {
                        return passwordExpirationDays < 1
                                           ? (DateTime?)null
                                           : DateTime.Now.AddDays(passwordExpirationDays);
                    }
                    break;
            }

            return expirationDate;
        }
    }
}
