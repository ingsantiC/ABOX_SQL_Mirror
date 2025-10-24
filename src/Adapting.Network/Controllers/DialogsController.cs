namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Common.Culture;
    using Models.Dialogs;
    using Web.Helpers;
    using Web.Models.Dialogs;
    using Core.Web.Settings;

    [CheckRequiresPermission]
    [Localization]
    [IsProtected]
    [ValidateInput(false)]
    public class DialogsController : Controller
    {
        private readonly IUserService userService;

        public DialogsController(IUserService userService)
        {
            this.userService = userService;
        }

        [RequiresPermission("View")]
        public ActionResult ShowLegalAdvice()
        {
            var settings = GlobalSettings.Current;

            // TODO :: Poner en configuración
            var partnerName = settings.PartnerName;
            var partnerSite = settings.PartnerSite;

            var link = string.Format("<a href=\"{1}\" rel=\"external\">{0}</a>", partnerName, partnerSite);

            var clientAddress = settings.Address;
            var clientPhone = settings.PhoneNumber;
            var clientMail = MailSettings.Current.WebmasterMail;

            var clientInfo = clientAddress;

            if (!string.IsNullOrEmpty(clientPhone))
            {
                clientInfo += ", " + clientPhone;
            }

            if (!string.IsNullOrEmpty(clientMail))
            {
                clientInfo += ", " + string.Format("<a href=\"mailto:{0}\">{0}</a>", clientMail);
            }
            
            var model = new LegalAdviceViewModel
                            {
                                PartnerLink = link,
                                Client = GlobalSettings.Current.Client,
                                ContactInfo = clientInfo,
                                Year = DateTime.Now.Year.ToString()
                            };

            return View("LegalAdvice", model);
        }

        [RequiresPermission("")]
        public ActionResult ShowCaptureDownloads()
        {
            return View("CaptureDownloads");
        }

        [RequiresPermission("")]
        public ActionResult ShowContactForm()
        {
            return View("ContactForm");
        }

        /// <summary>
        /// Muestra un popup con un listado de usuarios
        /// </summary>
        /// <param name="selectedIds">Usuarios que aparecerán seleccionados</param>
        /// <param name="filter">Contienen el filtro a aplicar al listado</param>
        /// <returns></returns>
        [Obsolete]
        public ActionResult ShowPopupUsers(string selectedIds, string filter)
        {
            var users = this.userService.GetUsers(false);

            if (!string.IsNullOrEmpty(filter))
            {
                var filterParams = StringExtensions.SplitParams(filter);
                if (filterParams.ContainsKey("userTypes"))
                {
                    var userTypeIds = filterParams["userTypes"].ToString().Split(',');
                    var userTypes = new List<UserType>();
                    foreach (var userTypeId in userTypeIds)
                    {
                        if (Common.Util.StringExtensions.IsGuid(userTypeId))
                        {
                            userTypes.Add(userService.GetUserType(new Guid(userTypeId)));
                        }
                    }
                    users = users.Where(x => userTypes.Contains(x.UserType));
                }
            }
            
            var model = new DialogViewModel<User>
                            {
                                All = users.ToList(),
                                Selected = new List<User>()
                            };

            foreach (var userId in selectedIds.Split(','))
            {
                foreach (var user in model.All)
                {
                    if (userId == user.Id.ToString())
                    {
                        model.Selected.Add(user);
                        break;
                    }
                }
            }

            return View("PopupUsers", model);
        }

        [Obsolete]
        public ActionResult ShowPopupOrganizations(string selectedIds)
        {
            var model = new DialogViewModel<Organization>
                            {
                                All = this.userService.FindAllOrganizations(),
                                Selected = new List<Organization>()
                            };

            foreach (var organizationId in selectedIds.Split(','))
            {
                foreach (var organization in model.All)
                {
                    if (organizationId == organization.Id.ToString())
                    {
                        model.Selected.Add(organization);
                        break;
                    }
                }
            }

            return View("PopupOrganizations", model);
        }

        /// <summary>
        /// Muestra un popup con un listado de roles
        /// </summary>
        /// <param name="selectedIds">Roles que aparecerán seleccionados</param>
        /// <param name="filter">Contienen el filtro a aplicar al listado</param>
        /// <returns></returns>
        [Obsolete]
        public ActionResult ShowPopupRoles(string selectedIds, string filter)
        {
            var roles = this.userService.FindAllRoles(false);

            if (!string.IsNullOrEmpty(filter))
            {
                var filterParams = StringExtensions.SplitParams(filter);
                if (filterParams.ContainsKey("userType"))
                {
                    var userTypeId = filterParams["userType"].ToString();                    
                    if (Common.Util.StringExtensions.IsGuid(userTypeId))
                    {
                        var userType = userService.GetUserType(new Guid(userTypeId));
                        roles = roles.Where(x => x.UserTypes.Contains(userType));
                    }                                    
                }
            }

            var model = new DialogViewModel<Role>
                            {
                                All = roles.ToList(),
                                Selected = new List<Role>()
                            };

            Role all = userService.GetRole(Role.All);

            foreach (var id in selectedIds.Split(','))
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

            return View("PopupRoles", model);
        }

        [Obsolete]
        public ActionResult ShowPopupRolesPermissions(string selectedIds)
        {
            var model = new DialogViewModel<Role>
                            {
                                All = userService.FindAllRoles(false).ToList(),
                                Selected = new List<Role>()
                            };

            Role all = userService.GetRole(Role.All);
            Role registered = userService.GetRole(Role.Registered);

            foreach (var id in selectedIds.Split(','))
            {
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
                        model.Selected.Add(role);
                        break;
                    }
                }
            }
            return View("PopupRolesPermissions", model);
        }

        [RequiresPermission("")]
        public ActionResult ShowPopupLocalization(FormCollection form)
        {
            var model = new LocalizationPopupViewModel();
            var cultureList = new List<CultureInfo>();

            model.Value = null;

            var valueProvider = form.ToValueProvider();

            var labelValue = form.AllKeys.FirstOrDefault(x => x.Contains("-LabelName"));

            model.LabelName = valueProvider.GetValue(labelValue).AttemptedValue;

            foreach (var key in form.AllKeys)
            {
                var index = key.IndexOf("-" + model.LabelName);
                if (index != -1)
                {
                    var culture = new CultureInfo(key.Substring(0, index));

                    cultureList.Add(culture);

                    if (model.Value == null)
                    {
                        model.Value = new CultureString(culture.Name, valueProvider.GetValue(key).AttemptedValue);
                    }
                    else
                    {
                        model.Value.AddValue(culture.Name, valueProvider.GetValue(key).AttemptedValue);
                    }
                }
            }

            model.Cultures = cultureList;
            model.DefaultLanguage = new CultureInfo(form.GetValue(string.Format("{0}-DefaultLanguage", model.LabelName)).AttemptedValue ?? string.Empty);

            return View("PopupLocalization", model);
        }

        public ActionResult CreateScriptsPopup(string itemName, string title, string urlPopup, string ids, string items, bool returnCount)
        {
            var model = new SelectorPopupViewModel
                            {
                                Result = returnCount,
                                PopupUrl = urlPopup,
                                ItemName = itemName,
                                Title = title,
                                Names = items,
                                Ids = ids
                            };

            return View("ScriptsPopup", model);
        }

        public ActionResult CreateLocalizationPopup([Bind(Exclude="labelName")] string labelName, CultureString value, string[] cultures, bool hideOtherCultures)
        {            
            var model = new LocalizationPopupViewModel
            {
                LabelName = labelName,
                Cultures = (from c in cultures select new CultureInfo(c)).ToList(),
                Value = value,
                //DefaultLanguage = new CultureInfo(cultures[0]),
                DefaultLanguage = new CultureInfo(CoreSettings.Current.Culture),
                HideOtherCultures = hideOtherCultures
            };            

            return View("ScriptsLocalizationPopup", model);
        }

        public ActionResult CreateLocalizationPopupHome([Bind(Exclude = "labelName")] string labelName, CultureString value, string[] cultures, bool hideOtherCultures)
        {
           var model = new LocalizationPopupViewModel
            {
                LabelName = labelName,
                Cultures = (from c in cultures select new CultureInfo(c)).ToList(),
                Value = value,
                DefaultLanguage = new CultureInfo(cultures[0]),
                HideOtherCultures = hideOtherCultures
            };
         
            return View("ScriptsLocalizationPopupHome", model);
         
        }

        [RequiresPermission("")]
        public ActionResult CreateEmptyLocalizationPopup(string labelName, string cultures)
        {

            var Cultures = new List<CultureInfo>();
            foreach (var c in cultures.Split(','))
            {
                if (!string.IsNullOrEmpty(c))
                {
                    Cultures.Add(new CultureInfo(c));
                }
            }

            var model = new LocalizationPopupViewModel
            {
                LabelName = labelName,
                Cultures = Cultures,
                Value = new CultureString(CultureInfo.CurrentCulture.Name, ""),
                DefaultLanguage = Cultures[0]
            };

            return View("ScriptsLocalizationPopup", model);
        }
    }
}
