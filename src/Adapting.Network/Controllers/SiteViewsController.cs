namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using Common.Licensing;
    using Common.Providers;
    using Core.Contents;
    using Core.Membership;
    using Core.Portal;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Providers;
    using Core.Web.Settings;
    using Models.Portal;
    using Common.Attributes;
    using Common.Util;
    using Microsoft.Practices.ServiceLocation;
    using Core.Web.ActionResults;
    using Network.Helpers;
    using Network.Models.Portal;
    using Services;
    using Core.Web.Binding;

    using File = Core.Contents.File;

    [Area("Network")]
    [ManagesEntity("SiteView")]
    public class SiteViewsController : CommonController<SiteViewViewModel>
    {
        private readonly ISiteService siteService;
        private readonly IUserService userService;

        public IApplicationService ApplicationService { get; set; }
        public IModuleProvider ModuleProvider { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }

        public SiteViewsController(ISiteService siteService, IUserService userService)
        {
            this.siteService = siteService;
            this.userService = userService;
        }

        [RequiresPermission("Copy")]
        [IsVisible]
        public ActionResult CreateCopyMultiple(SiteViewListViewModel model)
        {

            foreach (var site in model.Items)
            {
                CopySiteView(site);

                if (site.Logo != null)
                {
                    this.CreatePublicPermissions(site.Logo);
                }
            }

            TempData["success"] = this.Resource("Messages, CopyOK");

            return RedirectToAction("List");
        }

        [RequiresPermission("")]
        public ActionResult MarkAsDefaultSiteView(SiteViewListViewModel model)
        {
            if (model.Items.Count() > 1)
            {
                TempData[MessageType.Error] = this.Resource("Core, SelectOnlyOneSiteView");

                return RedirectToAction("List");
            }

            siteService.SetSiteViewAsDefault(model.Items.FirstOrDefault());

            TempData[MessageType.Success] = this.Resource("Messages, EditOK");

            return RedirectToAction("List");
        }

        [NonAction]
        private SiteView CopySiteView(SiteView site)
        {
            var copy = this.siteService.CreateAndSaveSiteViewCopy(site);

            return copy;
        }


        [RequiresPermission("")]
        public ActionResult DeleteLogo(int id)
        {
            var a = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "SiteView_Edit", "SiteView_EditPublic" });
            if (!AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "SiteView_Edit", "SiteView_EditPublic" }))
            {
                return Json(false);
            }
            var siteView = siteService.GetSiteView(id);

                if (siteView != null && siteView.Logo != null)
                {

                    // Borrado físico
                    RepositoryService.DeleteFile(NetworkModule.SiteViewLogoRepository, siteView.Logo.Id);

                    // Borrado lógico
                    var logo = siteView.Logo;

                    ContentService.DeleteFile(logo);
                    siteView.Logo = null;
                    siteService.SaveSiteView(siteView);
                }

                return Json(true);
        }

        [RequiresPermission("Edit")]
        public ActionResult DeleteNotFoundImage(int id)
        {
            var siteView = siteService.GetSiteView(id);

            if (siteView != null && siteView.NotFoundImage != null)
            {

                // Borrado físico
                RepositoryService.DeleteFile(NetworkModule.SiteViewLogoRepository, siteView.NotFoundImage.Id);

                // Borrado lógico
                var notfoundImg = siteView.NotFoundImage;

                ContentService.DeleteFile(notfoundImg);
                siteView.NotFoundImage = null;
                siteService.SaveSiteView(siteView);

                return Json(true);
            }

            return Json(false);
        }

        protected override void LoadModel(int id)
        {
            base.LoadModel(id);

            Model.Item = siteService.GetSiteView(id);

            if (!string.IsNullOrEmpty(Model.Item.Languages))
            {
                foreach (var language in Model.Item.Languages.Split(','))
                {
                    Model.Item.Cultures.Add(new CultureInfo(language));
                }
            }

            if (Model.Item != null && Model.Item.MetaKeyWords != null)
            {
                var listOrder = string.Empty;
                var listIds = string.Empty;

                foreach (var keyword in Model.Item.MetaKeyWords)
                {
                    listOrder += keyword.Position + ",";
                    listIds += keyword.Id + ",";
                }

                Model.MetatagsOrder = listOrder;
                Model.MetaTags = listIds;
            }

            Model.ColorTemplatePath = ThemeExtensions.GetThemeColorTemplatePath(Model.Item.Theme);

            if (!string.IsNullOrEmpty(Model.ColorTemplatePath))
            {
                var themePath = ThemeExtensions.GetThemePath(Model.Item.Theme);

                // Obtenemos los valores de los colores de la configuración del tema
                Model.StrongThemeColor = ThemeExtensions.GetThemeConfigurationEntry(themePath, "soft-color");
                Model.SoftThemeColor = ThemeExtensions.GetThemeConfigurationEntry(themePath, "strong-color");
            }
        }

        protected override void BindModel()
        {
            base.BindModel();

            UpdateModel(this.Model.Item,
                        new[] { "name", "theme", "domain", "defaultLanguage", "isProtected" },
                        this.Form.ToValueProvider());

            Model.Item.Roles.BindCheckBoxList("roles", this.Form, x => userService.GetRole(x), this);
            
            Model.Item.Cultures.Clear();
            Model.Item.Languages = "";
            string languageList = Form["languagesList"];
            foreach (var language in languageList.Split(','))
            {
                if (!string.IsNullOrEmpty(language) && Model.Cultures != null)
                {
                    foreach (var culture in Model.Cultures)
                    {
                        if (culture.Name == language)
                        {
                            Model.Item.Cultures.Add(culture);
                            Model.Item.Languages += culture.Name + ",";
                            break;
                        }
                    }
                }
            }

            if (Model.Item.DefaultLanguage != null)
            {
                // Si el idioma por defecto no esta entre los idiomas disponibles, lo añadimos
                var defaultCulture = new CultureInfo(Model.Item.DefaultLanguage);
                if (!Model.Item.Cultures.Contains(defaultCulture))
                {
                    Model.Item.Cultures.Add(defaultCulture);
                    Model.Item.Languages += defaultCulture.Name + ",";
                }
            }

            // Bind de roles
            Model.Item.Roles.Clear();
            var modelbinding = new ModelBindingContext {ValueProvider = Form.ToValueProvider()};
            var helperI = new ModelBindingHelper(modelbinding);
            Model.Item.Roles = helperI.BindGuidAndStringList("RoleLinkDefaultValue", userService.GetOrCreateAnyRol,
                                          userService.GetOrCreateAnyRol);
            
            Model.Item.DefaultRoute = Form["defaultRoute"];

            try
            {
                HttpPostedFileBase file = this.HttpContext.Request.Files["Logo"];

                if (file != null && file.ContentLength > 0)
                {
                    Model.Logo = file;
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta el fichero
            }

            try
            {
                HttpPostedFileBase file = this.HttpContext.Request.Files["NotFoundImage"];

                if (file != null && file.ContentLength > 0)
                {
                    Model.NotFoundImage = file;
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta el fichero
            }
            
            Model.ColorTemplatePath = this.GetThemeColorTemplate(this.Model.Item.Theme).Data.ToString();

            Model.StrongThemeColor = Form["strongThemeColor"];
            Model.SoftThemeColor = Form["softThemeColor"];

            //Recogemos los valores del SEO

            Model.Item.MetaTitle = BindingHelpers.BindTagCultureString(Model.Item.MetaTitle, "title", this.Form, this);
            Model.Item.MetaDescription = BindingHelpers.BindTagCultureString(Model.Item.MetaDescription, "description", this.Form, this);

            if (!string.IsNullOrEmpty(Form["listOrder"]))
            {
                List<string> listOrder = Form["listOrder"].Split(',').ToList();

                Model.Item.MetaKeyWords.Clear();

                int pos = 0;

                foreach (var p in listOrder)
                {
                    var id = p.Substring(9); // El 9 es por el numero de caracteres de liElement.

                    int intId;

                    var listElement = new MetaTagListElement();

                    if (int.TryParse(id, out intId))
                    {
                        listElement = siteService.GetListElement(intId);


                        if (listElement != null)
                        {
                            listElement.Value = BindingHelpers.BindTagCultureString(listElement.Value,
                                                                                    "listElement" + intId,
                                                                                    Form, this);
                            var code = Form["listElementCode" + intId];
                            listElement.Code = code;
                        }
                    }
                    else
                    {
                        listElement.Value = BindingHelpers.BindTagCultureString(listElement.Value, "listElement" + id, Form, this);

                        var code = Form["listElementCode" + id];
                        if (string.IsNullOrEmpty(code))
                        {
                            code = id.TrimStart("New".ToCharArray());
                        }

                        listElement.Code = code;
                    }

                    if (listElement != null)
                    {
                        listElement.Position = pos;


                        Model.Item.MetaKeyWords.Add(listElement);
                    }

                    pos++;
                }

            }
        }

        
        [RequiresPermission("")]
        public JsonResult GetThemeColorTemplate(string themeName)
        {
            return this.Json(ThemeExtensions.GetThemeColorTemplatePath(themeName));
        }

        [RequiresPermission("View")]
        public ActionResult Default()
        {
            return View("");
        }                

        protected override void OnNew()
        {
            // LICENSE::Feature New_SiteViews
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            License license;

            try
            {
                license = License.Load(dataPath);

                if (!HttpContext.User.IsInRole(Role.SuperUser) && !HttpContext.User.IsInRole(Role.Partner) && !license.IsFeatureEnabled(LicenseFeatures.NewSites))
                {
                    this.ActionToRedirect = Url.Action("InvalidLicense", "Errors", new { area = "Network" });
                }

                if(siteService.IsMaxWebSitesLicenceExceeded())
                {
                    this.ActionToRedirect = Url.Action("InvalidLicense", "Errors", new { area = "Network" });
                }
            }
            catch (LicenseException)
            {
                this.ActionToRedirect = Url.Action("InvalidLicense", "Errors", new { area = "Network" });
            }

            Model.Item = new SiteView();
            Model.Themes = ThemeExtensions.GetThemeCollection();
            Model.Roles = userService.FindAllRoles(false);

            Model.Cultures = new List<CultureInfo>();

            foreach (string culture in GlobalSettings.Current.AvailableCultures)
            {
                Model.Cultures.Add(new CultureInfo(culture));
            }

            Model.Cultures.OrderBy(lc => lc.Name.Length).ThenBy(lc => lc.DisplayName);

            var moduleNames = (from m in ApplicationService.GetModules()
                               select m.Name).ToList();

            var moduleNamesTraslated = new Dictionary<string, string>();

            foreach (var moduleName in moduleNames)
            {
                moduleNamesTraslated.Add(this.Resource(string.Format("Core, {0}Module", moduleName)), moduleName);
            }

            SetLeftTabs();

            SetFormAction(Model);
        }

        protected override void OnBeforeCreate()
        {
            base.OnBeforeCreate();

            Model.Item = new SiteView();

            Model.Cultures = new List<CultureInfo>();

            foreach (string culture in GlobalSettings.Current.AvailableCultures)
            {
                Model.Cultures.Add(new CultureInfo(culture));
            }

            Model.Cultures.OrderBy(lc => lc.Name.Length).ThenBy(lc => lc.DisplayName);
        }

        protected override void OnBeforeUpdate()
        {
            Model.Cultures = new List<CultureInfo>();

            foreach (string culture in GlobalSettings.Current.AvailableCultures)
            {
                Model.Cultures.Add(new CultureInfo(culture));
            }

            Model.Cultures.OrderBy(lc => lc.Name.Length).ThenBy(lc => lc.DisplayName);
        }

        protected override void OnCreate()
        {
            base.OnCreate();

            if (Model.Logo != null)
            {
                var file = Model.Logo.ToFile(Model.Item.Name);

                var siteViewLogoRepository = RepositoryService.GetRepository(NetworkModule.SiteViewLogoRepository);

                if (siteViewLogoRepository != null)
                {
                    siteViewLogoRepository.SaveContent(Model.Logo.InputStream, file);

                    ContentService.SaveFile(file);

                    CreatePublicPermissions(file);

                    Model.Item.Logo = file;
                }
            }

            if (Model.NotFoundImage != null)
            {
                var file = Model.NotFoundImage.ToFile(string.Format("404Image_{0}", Model.Item.Name));

                var siteViewLogoRepository = RepositoryService.GetRepository(NetworkModule.SiteViewLogoRepository);

                if (siteViewLogoRepository != null)
                {
                    siteViewLogoRepository.SaveContent(Model.NotFoundImage.InputStream, file);

                    ContentService.SaveFile(file);

                    CreatePublicPermissions(file);

                    Model.Item.NotFoundImage = file;
                }
            }

            siteService.SaveSiteView(Model.Item);



            SiteViewHelpers.ResetSiteView();
        }

        private void CreatePublicPermissions(File file)
        {
            var permissions = this.AuthorizationService.FindAllContentPermissions(file);

            var allRole = this.userService.GetRole(Role.All);

            if (permissions != null)
            {
                this.AuthorizationService.DeleteLocalStaticPermissions(file, allRole);
                
                this.AuthorizationService.DeletePermissionCache(file);
            }

            var viewPermissions = new ContentPermission
                                      {
                                          ViewPermission = true,
                                          EditPermission=false,
                                          DeletePermission = false,
                                          Role = allRole,
                                          StaticContent = file
                                      };

            this.AuthorizationService.SaveStaticPermission(viewPermissions);
        }


        [IsVisible]
        [RequiresPermission("EditPublic")]
        public ActionResult EditPublic(int id)
        {
            LoadModel(id);
            Model.FormAction = "Edit";
            Model.PageInfo.Header = this.Resource("Core, SiteView") + ": ";
            Model.PageInfo.SubHeader = Model.Item.Name;

            Model.Cultures = new List<CultureInfo>();

            foreach (string culture in GlobalSettings.Current.AvailableCultures)
            {
                Model.Cultures.Add(new CultureInfo(culture));
            }

            Model.Cultures.OrderBy(lc => lc.Name.Length).ThenBy(lc => lc.DisplayName);

            return View("EditPublic", Model);
        }


        protected override void OnEdit()
        {
            Model.Themes = ThemeExtensions.GetThemeCollection();
            Model.Roles = userService.FindAllRoles(false);
            
            // Roles que tienen permiso para ver el campo
            if (Model.Item.Roles.Any(x => x.Code == Role.All))
            {
                Role all = userService.GetRole(Role.All);
                Model.RolesNames += this.Resource("Core, All");
                Model.RolesIds = all.Id + ",";
            }
            else
            {
                foreach (var role in Model.Item.Roles)
                {
                    Model.RolesNames += role.Name + ",";
                    Model.RolesIds += role.Id + ",";
                }
            }

            Model.Cultures = new List<CultureInfo>();

            foreach (string culture in GlobalSettings.Current.AvailableCultures)
            {
                Model.Cultures.Add(new CultureInfo(culture));
            }

            Model.Cultures.OrderBy(lc => lc.Name.Length).ThenBy(lc => lc.DisplayName);

            var moduleNames = (from m in ApplicationService.GetModules()
                               select m.Name).ToList();

            var moduleNamesTraslated = new Dictionary<string, string>();

            foreach (var moduleName in moduleNames)
            {
                moduleNamesTraslated.Add(this.Resource(string.Format("Core, {0}Module", moduleName)), moduleName);
            }

            SetLeftTabs();
            SetRightTabs();

            SetFormAction(Model);
        }

        protected override void SetLeftTabs()
        {
            Model.LeftTabsActions = new List<RelatedAction>
                                        {
                                              new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","SiteViews",new {Id=Model.Id}),new {Class="tabgrande selected"},string.Empty),
                                        };
        }

        protected override void SetRightTabs()
        {
            Model.RigthTabsActions = new List<RelatedAction>
                                        {
                                            new RelatedAction(this.Resource("Core, Menus"), this.Url.Action("List","Menus",new {siteView=Model.Id}),new {Class="tabgrande"},string.Empty)
                                        };
        }

        [RequiresPermission("EditPublic")]
        public ActionResult UpdatePublic(FormCollection form,int id,bool edit = false)
        {
            this.Form = form;
            LoadModel(id);
            UpdateModel(this.Model.Item,
                        new[] { "defaultLanguage"},
                        this.Form.ToValueProvider());
            
            try
            {
                HttpPostedFileBase file = this.HttpContext.Request.Files["Logo"];

                if (file != null && file.ContentLength > 0)
                {
                    Model.Logo = file;
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta el fichero
            }

            Model.ColorTemplatePath = this.GetThemeColorTemplate(this.Model.Item.Theme).Data.ToString();

            Model.StrongThemeColor = Form["strongThemeColor"];
            Model.SoftThemeColor = Form["softThemeColor"];

            Model.Item.MetaTitle = BindingHelpers.BindTagCultureString(Model.Item.MetaTitle, "title", this.Form, this);

            if (Model.Logo != null)
            {
                var file = Model.Logo.ToFile(Model.Item.Name);

                var logoRepositoryService = RepositoryService.GetRepository(NetworkModule.SiteViewLogoRepository);

                if (logoRepositoryService != null)
                {
                    logoRepositoryService.SaveContent(Model.Logo.InputStream, file);

                    ContentService.SaveFile(file);

                    CreatePublicPermissions(file);

                    if (Model.Item.Logo != null)
                    {
                        var oldLogo = Model.Item.Logo;

                        Model.Item.Logo = null;

                        logoRepositoryService.RemoveContent(oldLogo.Path);
                        ContentService.DeleteFile(oldLogo);

                    }


                    Model.Item.Logo = file;
                }
            }
            
            // Si el tema admite colores, actualizamos la plantilla y guardamos los colores en la configuración
            if (!string.IsNullOrEmpty(Model.ColorTemplatePath))
            {
                var themePath = ThemeExtensions.GetThemePath(Model.Item.Theme);

                siteService.UpadateSiteThemeColorTemplate(
                    themePath,
                    System.Drawing.ColorTranslator.FromHtml(Model.StrongThemeColor),
                    System.Drawing.ColorTranslator.FromHtml(Model.SoftThemeColor));

                // Actualizamos configuración del tema
                ThemeExtensions.SetThemeConfigurationEntry(themePath, "soft-color", Model.StrongThemeColor);
                ThemeExtensions.SetThemeConfigurationEntry(themePath, "strong-color", Model.SoftThemeColor);
            }

            siteService.UpdateSiteView(Model.Item);

            SiteViewHelpers.ResetSiteView();
            return edit ? RedirectToAction("EditPublic", new { id = Model.Id }) : RedirectToAction("ShowPublic", new { id = Model.Id });
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            if (Model.Logo != null)
            {
                var file = Model.Logo.ToFile(Model.Item.Name);

                var logoRepositoryService = RepositoryService.GetRepository(NetworkModule.SiteViewLogoRepository);

                if (logoRepositoryService != null)
                {
                    logoRepositoryService.SaveContent(Model.Logo.InputStream, file);

                    ContentService.SaveFile(file);

                    CreatePublicPermissions(file);

                    if (Model.Item.Logo != null)
                    {
                        var oldLogo = Model.Item.Logo;

                        Model.Item.Logo = null;

                        logoRepositoryService.RemoveContent(oldLogo.Path);
                        ContentService.DeleteFile(oldLogo);

                    }


                    Model.Item.Logo = file;
                }
            }

            if (Model.NotFoundImage != null)
            {
                var file = Model.NotFoundImage.ToFile(string.Format("404Image_{0}", Model.Item.Name));

                var logoRepositoryService = RepositoryService.GetRepository(NetworkModule.SiteViewLogoRepository);

                if (logoRepositoryService != null)
                {
                    logoRepositoryService.SaveContent(Model.NotFoundImage.InputStream, file);

                    ContentService.SaveFile(file);

                    CreatePublicPermissions(file);

                    if (Model.Item.NotFoundImage != null)
                    {
                        var oldimage = Model.Item.NotFoundImage;

                        Model.Item.NotFoundImage = null;

                        logoRepositoryService.RemoveContent(oldimage.Path);
                        ContentService.DeleteFile(oldimage);

                    }

                    Model.Item.NotFoundImage = file;
                }
            }

            // Si el tema admite colores, actualizamos la plantilla y guardamos los colores en la configuración
            if (!string.IsNullOrEmpty(Model.ColorTemplatePath))
            {
                var themePath =  ThemeExtensions.GetThemePath(Model.Item.Theme);

                siteService.UpadateSiteThemeColorTemplate(
                    themePath,
                    System.Drawing.ColorTranslator.FromHtml(Model.StrongThemeColor),
                    System.Drawing.ColorTranslator.FromHtml(Model.SoftThemeColor));

                // Actualizamos configuración del tema
                ThemeExtensions.SetThemeConfigurationEntry(themePath, "soft-color", Model.StrongThemeColor);
                ThemeExtensions.SetThemeConfigurationEntry(themePath, "strong-color", Model.SoftThemeColor);
            }

            siteService.UpdateSiteView(Model.Item);

            SiteViewHelpers.ResetSiteView();
        }

        protected override void OnDelete()
        {
            base.OnDelete();

            if (!Model.Item.IsProtected && Model.Item.Id != 1)
            {
                siteService.DeleteSiteView(Model.Item);
            }
            else
            {
                TempData[MessageType.Error] = this.Resource("Messages, CantDeleteSiteViewBecauseIsProtected");

                this.ModelState.AddModelError("IsProtected", this.Resource("Messages, CantDeleteSiteViewBecauseIsProtected"));

                this.OnShow();
            }
        }

        protected override void OnMultipleDelete()
        {
            base.OnMultipleDelete();

            var siteViews = new List<SiteView>();

            siteViews.BindCheckBoxList("Ids_Check", Form, x => siteService.GetSiteView(x), this);

            var protectedSiteViews = siteViews.Where(x => x.IsProtected);

            if (protectedSiteViews.Any())
            {
                var protectedSiteViewLinks = new StringBuilder();

                foreach (var protectedSiteView in protectedSiteViews)
                {
                    var showLink = Url.Action("Show", "SiteViews", new { Id = protectedSiteView.Id, Area = "Network" });

                    protectedSiteViewLinks.AppendFormat(" <a href='{0}'>{1}</a>,", showLink, protectedSiteView.Name);
                }

                protectedSiteViewLinks.ToString().TrimEnd(',');

                TempData[MessageType.Error] =
                    this.Resource("Messages, CantDeleteSiteViewBecauseFollowingSitesAreProtected", protectedSiteViewLinks);

            }
            else
            {
                foreach (var site in siteViews)
                {
                    Model.Item = site;
                    OnDelete();
                }

                TempData["success"] = this.Resource("Messages, DeleteOK");
            }


        }

        protected override void OnList()
        {
            base.OnList();

            if (string.IsNullOrEmpty(Model.ListInfo.SortColumn))
            {
                Model.ListInfo.SortColumn = "Name";
                Model.ListInfo.SortAscending = false;
            }

            Model.Items = siteService.FindAllSiteViews();
            Model.Filter = new SiteViewFilter();
            UpdateModel(Model.Filter);

            if (Model.Filter.IsActive)
            {
                Model.Filter.Validate();

                if (ViewData.ModelState.IsValid)
                {
                    Model.Items = Model.Filter.Apply(Model.Items);
                }
            }

            Model.Items = Model.Items.OrderBy(Model.ListInfo.SortColumn, Model.ListInfo.SortAscending);
            Model.SiteViewLists = new List<SiteViewList>();

            var scheme = "http";

            if(System.Web.HttpContext.Current != null)
            {
                scheme = System.Web.HttpContext.Current.Request.Url.Scheme;
            }

            foreach (var view in Model.Items)
            {
                var siteViewMode = GlobalSettings.Current.SiteViewMode;
                var siteUrl = GlobalSettings.Current.SiteUrl;
                var url = string.Empty;

                switch (siteViewMode.ToLower())
                {
                    case "domain":
                        
                        if (scheme == "https")
                        {
                            url = string.Format("https://{0}.{1}/", view.Domain, siteUrl);
                        }
                        else
                        {
                            url = string.Format("http://{0}.{1}/", view.Domain, siteUrl);
                        }

                        break;

                    case "path":

                        if (scheme == "https")
                        {
                            url = string.Format("https://{0}/{1}/", siteUrl, view.Domain);
                        }
                        else
                        {
                            url = string.Format("http://{0}/{1}/", siteUrl, view.Domain);
                        }

                        break;
                }

                var siteViewList = new SiteViewList
                    {
                        SiteView = view,
                        SiteViewUrl = url
                    };

                Model.SiteViewLists.Add(siteViewList);
            }

            // LICENSE::NewSite
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            License license;

            try
            {
                license = License.Load(dataPath);

                Model.IsNewSiteEnabled = license.IsFeatureEnabled(LicenseFeatures.NewSites);
            }
            catch (LicenseException)
            {
                Model.IsNewSiteEnabled = false;
            }
        }

        private void SetPublicViewActions()
        {
            var buttonActions = new List<ListAction>();
            buttonActions.Add(new ListAction("EditPublic", this.Resource("Core, Edit"), new { Id = Model.Item.Id }));
            Model.ButtonActions = buttonActions;
        }

        [IsVisible]
        [RequiresPermission("ViewPublic")]
        public ActionResult ShowPublic(int id)
        {
            LoadModel(id);
            Model.PageInfo.Header = this.Resource("Core, SiteView") + ": ";
            Model.PageInfo.SubHeader = Model.Item.Name;
            SetPublicViewActions();
            return View("ViewPublic", Model);
        }

        protected override void OnShow()
        {
            base.OnShow();

            if (Model.Item != null)
            {
                Model.SiteViewUrl = SiteViewHelpers.GetSiteViewUrl(this.HttpContext, Model.Item.Domain);


                Model.PageInfo.Header = this.Resource("Core, SiteView") + ": ";
                Model.PageInfo.SubHeader = Model.Item.Name;

                SetLeftTabs();
                SetRightTabs();
            }
        }

        protected override void ValidateModel()
        {
            base.ValidateModel();

            if (string.IsNullOrEmpty(Model.Item.Theme))
            {
                ModelState.AddModelError("theme", this.Resource("Messages, SelectTheme"));                
            }

            if (Model.Logo != null && Model.Logo.ContentLength > 0 && !Common.Validation.ValidationHelpers.IsSupportedExtension(Model.Logo.FileName, GlobalSettings.Current.SupportedImageExtensions))
            {
                this.ModelState.AddModelError("Image", this.Resource("Core, UnSupportedExtension", ListExtensions.ToString(GlobalSettings.Current.SupportedImageExtensions)));
            }

            if (Model.StrongThemeColor == "#ffffff")
            {
                ModelState.AddModelError("color", this.Resource("Messages, SelectColor"));
            }
        }

        protected override void SetRelatedActions()
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, Print"), this.Url.Action("List","SiteViews",new {format=ListFormat.Print}), new {rel="external"},"print"),
                                         new RelatedAction(this.Resource("Core, ExportPdf"), this.Url.Action("List","SiteViews",new {format=ListFormat.Pdf}), new {rel="external"},"exportpdf"),
                                         new RelatedAction(this.Resource("Core, ExportXml"), this.Url.Action("List","SiteViews",new {format=ListFormat.Xml}), new {rel="external"},"exportxml"),
                                         new RelatedAction(this.Resource("Core, ExportCsv"), this.Url.Action("List","SiteViews",new {format=ListFormat.Csv}), new {rel="external"},"exportcsv")
                                     };


            if (Model.Item != null)
            {
                relatedActions.Add(
                    new RelatedAction(this.Resource("Core, NewEntity", this.Resource("Core, Menu")), this.Url.Action("New", "Menus", new { siteViewId = Model.Item.Id }), "newmenu")
                    );
            }

            Model.RelatedActions = new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") } };
        }

        protected override void SetListActions()
        {
            var buttonActions = new List<ListAction>
                                    {
                                        new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))                                        
                                    };

            var dropdownActions = new List<ListAction>
                {
                    new ListAction("CreateCopyMultiple", this.Resource("Core, Duplicate")),
                    new ListAction("MarkAsDefaultSiteView", this.Resource("Core, MarkAsDefaultSiteView"), this.Resource("Helps, SiteViewNotificationsAlert"))
                };

            Model.ButtonActions = buttonActions;
            Model.DropDownActions = dropdownActions;
        }

        protected override void SetViewActions()
        {
            var buttonActions = new List<ListAction>();

            if (!Model.Item.IsProtected || (Model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "SiteView_Edit" }))
                {
                    buttonActions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = Model.Item.Id }));
                    buttonActions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = Model.Item.Id }));
                }
            }

            Model.ButtonActions = buttonActions;

            Model.CancelAction = new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override PageInfo GetPageInfo(SiteViewViewModel model)
        {
            return new PageInfo
                       {
                           Title =
                               model.Item.Id == 0
                                   ? string.Format("{0} : {1}", this.Resource("Core, SiteView"), this.Resource("Core, New"))
                                   : string.Format("{0},{1}", this.Resource("Core, SiteView"), model.Item.Name)
                       };
        }

        [RequiresPermission("View")]
        public ActionResult ResetFilter()
        {
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(SiteViewFilter).Name;

            session.SetValue(sessionFilterName, null);

            return RedirectToAction("List");
        }


        protected override ActionResult GetResult(string listFormat)
        {
            var title = this.Resource("Core, SiteViewsList");

            if (listFormat == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id" };

                return new CsvResult(Model.Items, excludedCsvProperties);
            }
            else if (listFormat == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id" };
                return new XmlResult<SiteView>(Model.Items, excludedXmlProperties);
            }
            else if (listFormat == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Theme", this.Resource("Core, Theme")},
                                             {"Domain", this.Resource("Core, Domain")},
                                         };

                return new PdfResult(Model.Items, title, properties);
            }
            else if (listFormat == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Theme", this.Resource("Core, Theme")},
                                                {"Domain", this.Resource("Core, Domain")}
                                            };

                return new PrintPreviewResult(Model.Items, title, printProperties);
            }
            else
            {
                //Para ningun caso
            }
            return View("List", Model);
        }       
    }
}
