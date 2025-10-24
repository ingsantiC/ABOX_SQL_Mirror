namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using Common.Exceptions;
    using Common.Licensing;
    using Common.NH;
    using Common.Providers;
    using Core.Application;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Common.Attributes;
    using Microsoft.Practices.ServiceLocation;
    using Network.Models.Membership;
    using System.Globalization;
    using System.Web.Mvc;
    using Core.Web.Settings;
    using Core.Contents;
    using System.IO;
    using Core.Web.Helpers;

    [ManagesEntity("Account")]
    [Area("Network")]
    public class AccountController : BaseController<AccountFormViewModel>
    {
        public IUserService UserService { get; set; }
        public IContentService ContentsService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }

        private IConfigurationService _configurationService;
        private IConfigurationService ConfigurationService
        {
            get
            {
                if (_configurationService == null)
                {
                    _configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
                }

                return _configurationService;
            }
        }

        protected User LoadItem(AccountFormViewModel model)
        {
            return UserService.GetUser(model.Id);
        }

        protected void LoadFormModelData(AccountFormViewModel model)
        {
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
            catch(LicenseException)
            {
                availableLanguages = availableLanguages.Where(x => x.Code == firstLanguage.Code);
            }

            model.IsEnabledChangeAndForgetPassword = model.ValidateChangeOrForgetPassword(model.Item);
            model.IsSuperUser = model.ValidateIsSuperUser(HttpContext.User);

            model.AvailableLanguages = new SelectList(availableLanguages, "Code", "Name", model.Item.DefaultLanguage ?? string.Empty);
        }

        protected PageInfo GetPageInfo(AccountFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Core, User") + "," + model.Item.FirstName + " " +
                          model.Item.LastName,
                Header = this.Resource("Core, MyAccount")
            };
        }

        [RequiresPermission("Edit")]
        public ActionResult DeleteUserPhoto(Guid id)
        {
            var user = this.UserService.GetUser(id);

            if (user.Photo.HasValue && user.Photo != Guid.Empty && user.Photo.ToString() != Core.Membership.User.DefaultPhotoId)
            {
                ImageHelper.DeleteImage(user.Photo.Value, NetworkModule.UserPhotoRepository);
                user.Photo = null;
                this.UserService.UpdateUser(user);
            }

            return Json(true);
        }

        [RequiresPermission("")]
        public ActionResult CancelSuscription(string email)
        {
            var model= new AccountFormViewModel();
            
            //Vemos si está cancelando la suscripción un usuario
            if (UserService.FindUsersByEmail(email).Count > 0)
            {
                
                if (HttpContext != null && !HttpContext.User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Index", "Login", new { area = "Network", ReturnUrl= Url.Action("CancelSuscription","Account",new {email= email}) });
                }
                

                model.Item = UserService.GetUser(HttpContext.User.Identity.Name);

                if (model.Item.Email == email)
                {
                    model.Item.AllowMailing = false;
                    UserService.SaveUser(model.Item);

                    model.PageInfo = new PageInfo
                    {
                        Title = this.Resource("Core, User") + "," + model.Item.FirstName + " " +
                                  model.Item.LastName,
                        Header = this.Resource("Core, CancelSuscription")
                    };

                    return View("CancelMailingSuscription", model);
                }

                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            var contact = UserService.GetContactByEmail(email);

            if (contact!=null)
            {
                contact.LOPD = false;
                UserService.SaveContact(contact);

                model.PageInfo = new PageInfo
                {
                    Title = this.Resource("Core, CancelSuscription"),
                    Header = this.Resource("Core, CancelSuscription")
                };

                return View("CancelMailingSuscription",model);
            }

            throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
        }

        protected void OnSave(AccountFormViewModel model, User item)
        {
            // Hay que borrar la cookie del idioma para que se recargue con el especificado
            CoreSettings.Current.Culture = model.Item.DefaultLanguage;

            // Actualiza el idioma de la interfaz y del hilo correctamente
            var currentCulture = CultureInfo.GetCultureInfo(model.Item.DefaultLanguage);

            Thread.CurrentThread.CurrentCulture = currentCulture;
            Thread.CurrentThread.CurrentUICulture = currentCulture;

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

            CustomFieldHelper.SaveCustomFields(item.Content, Request, model.Files, CustomFieldService);

            UserService.UpdateUser(item);
        }
        
        protected IList<RelatedActionsGroup> GetFormRelatedActions(AccountFormViewModel model)
        {
            var actions =  new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, NewEntity", "Core, Role"), Url.Action("New", "Roles", new { area = "core" }), "New"),
                                         new RelatedAction(this.Resource("Core, NewEntity", "Core, UserGroup"), Url.Action("New", "UserGroups", new { area = "core" }), "New"),
                                         new RelatedAction(this.Resource("Core, NewEntity", "Core, Organization"), Url.Action("New", "Organizations", new { area = "core" }), "New")
                                     };

            return new List<RelatedActionsGroup>{ new RelatedActionsGroup{ RelatedActions = actions }};
        }
        

        [IsVisible]
        [AcceptVerbs("GET")]
        [RequiresPermission("Edit")]
        public virtual ActionResult Edit(AccountFormViewModel model)
        {
            model.Item = this.LoadItem(model);

            this.LoadFormModelData(model);

            var auditService = ServiceLocator.Current.GetInstance<IAuditService>();

            var accessLog = auditService.FindAllQueryableAccessLogEntries();
            var logsDate = accessLog.Where(x => x.Action == AccessAction.LogOn && x.User.Id == model.Item.Id).ToList();

            if (logsDate.Any())
            {
                model.Item.LastLogOnDate = logsDate.Last().Date;
            }
            
            model.PageInfo = this.GetPageInfo(model);

            return View("Edit", model);
        }

        [ExceptionHandler(typeof(HttpAntiForgeryException))]
        [ActionName("Save"), AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Save(AccountFormViewModel model)
        {
            User item;

            item = this.LoadItem(model);
            
            model.Validate(this);

            if (ModelState.IsValid)
            {
                model.UpdateItem(item);

                TempData["success"] = model.IsNew()
                                          ? this.Resource("Messages, NewOK")
                                          : this.Resource("Messages, EditOK");

                this.OnSave(model, item);

                model.Item = item;

                if (!string.IsNullOrEmpty(model.ActionToRedirect))
                {
                    return Redirect(model.ActionToRedirect);
                }

                return RedirectToAction("Edit", model.GetFormRouteValues());
            }

            TempData["error"] = this.Resource("Messages, WrongDatas");

            this.LoadFormModelData(model);

            model.PageInfo = this.GetPageInfo(model);
           

            return View("Edit", model);
        }
       
    }
}
