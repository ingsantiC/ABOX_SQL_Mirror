using Adapting.Core.Search;
using Adapting.Network.Utils;
using MvcContrib.Pagination;
using NHibernate;

namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.Linq;

    using Adapting.Core.Portal;

    using Common.Attributes;
    using Common.Licensing;
    using Common.Providers;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Models;
    using Network.Services;
    using Services;
    using Core.Web.Helpers;
    using Core.Tasks;
    using Network.Models;
    using Adapting.Core.Web.Models;

    /// <summary>
    /// Controlador de la home del document para la zona de usuario
    /// </summary>    
    public class HomeDocumentController : CommonController
    {
        public IDocumentService DocumentService { get; set; }
        public IUserService UserService { get; set; }
        public ISearchService SearchService { get; set; }
        public ITaskService TasksService { get; set; }
        public IFolderService FolderService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IContentService ContentService { get; set; }
        private const int pageSize = 10;

        /// <summary>
        /// Home de usuario
        /// </summary>
        /// <returns></returns>
        [IsVisible]
        [AcceptVerbs("POST", "GET")]
        [RequiresPermission("")]
        public ActionResult Index(HomeDocumentViewModel model, bool calculate = false)
        {
            if (HttpContext != null && !HttpContext.User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Login", new { area = "Network" });
            }

            model.DocumentsListInfo.SetDefaults("DateCreated", false);
            model.ReCalculate = calculate;

            model = LoadModel(model);

            if (model.ReCalculate)
            {
                return PartialView("MySpaceBox", model);
            }

            return View("Index", model);
        }

        /// <summary>
        /// Home de usuario
        /// </summary>
        [IsVisible]
        [AcceptVerbs("POST", "GET")]
        [RequiresPermission("")]
        public ActionResult HomeExtranet(HomeDocumentViewModel model, bool calculate = false)
        {
            if (HttpContext != null && !HttpContext.User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Login", new { area = "Network" });
            }

            model.DocumentsListInfo.SetDefaults("DateCreated", false);
            model.ReCalculate = calculate;
            
            model = LoadModel(model);

            if (model.ReCalculate)
            {
                return PartialView("MySpaceBox", model);
            }

            return View("Extranet", model);
        }

        /// <summary>
        /// Retorna a la vista el item selecionado
        /// </summary>
        [IsVisible]
        [AcceptVerbs("POST", "GET")]
        [RequiresPermission("")]
        public ActionResult LoadItemSelected(HomeDocumentViewModel model)
        {
            if (HttpContext != null && !HttpContext.User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Login", new { area = "Network" });
            }

            model.DocumentsListInfo.SetDefaults("DateCreated", false);

            IQueryable<CaseFolder> allexp = null;
            IQueryable<Document> allDocs = null;

            switch (model.Selected)
            {
                //Nov
                case MySpaceSelector.MyNovelties:
                    allDocs = DocumentService.FindAllAllowedDocumentsQueryable(HttpContext.User, "View").Where(x => x.Author == HttpContext.User.Identity.Name 
                    && !x.IsRemoved && x.IsActiveVersion && x.DateCreated > DateTime.Now.AddMonths(-1).ToUniversalTime() && x.DateCreated < DateTime.Now.ToUniversalTime()).OrderByDescending(x=> x.DateCreated);

                    model.UserDocumentNoveltiesPaged = allDocs.AsPagination(model.InnovationsListInfo.Page, pageSize);
                    model.UserDocumentNoveltiesPagedCount = allDocs.Count();
                    break;
                case MySpaceSelector.MyNoveltiesIn:
                    allDocs = DocumentService.FindAllAllowedDocumentsQueryable(HttpContext.User, "View").Where(x => x.Author == HttpContext.User.Identity.Name
                    && !x.IsRemoved && x.IsActiveVersion && x.DateCreated > DateTime.Now.AddMonths(-1).ToUniversalTime() && x.DateCreated < DateTime.Now.ToUniversalTime()).OrderByDescending(x => x.DateCreated);

                    var mynovsIn = allDocs.Where(x => x.Mode == DocumentRegistryMode.In);
                    model.UserDocumentNoveltiesPagedIn = mynovsIn.AsPagination(model.InnovationsListInfo.Page, pageSize);
                    model.UserDocumentNoveltiesPagedInCount = mynovsIn.Count();
                    break;
                case MySpaceSelector.MyNoveltiesOut:
                    allDocs = DocumentService.FindAllAllowedDocumentsQueryable(HttpContext.User, "View").Where(x => x.Author == HttpContext.User.Identity.Name
                    && !x.IsRemoved && x.IsActiveVersion && x.DateCreated > DateTime.Now.AddMonths(-1).ToUniversalTime() && x.DateCreated < DateTime.Now.ToUniversalTime()).OrderByDescending(x => x.DateCreated);

                    var mynovsOut = allDocs.Where(x => x.Mode == DocumentRegistryMode.Out);
                    model.UserDocumentNoveltiesPagedOut = mynovsOut.AsPagination(model.InnovationsListInfo.Page, pageSize);
                    model.UserDocumentNoveltiesPagedOutCount = mynovsOut.Count();
                    break;
                case MySpaceSelector.MyNoveltiesNormal:
                    allDocs = DocumentService.FindAllAllowedDocumentsQueryable(HttpContext.User, "View").Where(x => x.Author == HttpContext.User.Identity.Name
                    && !x.IsRemoved && x.IsActiveVersion && x.DateCreated > DateTime.Now.AddMonths(-1).ToUniversalTime() && x.DateCreated < DateTime.Now.ToUniversalTime()).OrderByDescending(x => x.DateCreated);

                    var mynovsNormal = allDocs.Where(x => x.Mode == DocumentRegistryMode.Normal);
                    model.UserDocumentNoveltiesPagedNormal = mynovsNormal.AsPagination(model.InnovationsListInfo.Page, pageSize);
                    model.UserDocumentNoveltiesPagedNormalCount = mynovsNormal.Count();
                    break;

                //docs
                case MySpaceSelector.MyDocuments:
                    allDocs = DocumentService.FindAllAllowedDocumentsQueryable(HttpContext.User, "View").Where(x => x.Author == HttpContext.User.Identity.Name 
                    && !x.IsRemoved && x.IsActiveVersion && x.DateCreated >= DateTime.Now.AddMonths(-1).ToUniversalTime()).OrderByDescending(x => x.DateModified);

                    model.UserDocumentsPaged = allDocs.Distinct().AsPagination(model.DocumentsListInfo.Page, pageSize);
                    model.UserDocumentsPagedCount = allDocs.Distinct().Count();
                    break;
                case MySpaceSelector.MyDocumentsIn:
                    allDocs = DocumentService.FindAllAllowedDocumentsQueryable(HttpContext.User, "View").Where(x => x.Author == HttpContext.User.Identity.Name
                    && !x.IsRemoved && x.IsActiveVersion && x.DateCreated >= DateTime.Now.AddMonths(-1).ToUniversalTime()).OrderByDescending(x => x.DateModified);

                    var AllDocIn = allDocs.Where(x => x.Mode == DocumentRegistryMode.In);
                    model.UserDocumentsPagedIn = AllDocIn.Distinct().AsPagination(model.DocumentsListInfo.Page, pageSize);
                    model.UserDocumentsPagedInCount = AllDocIn.Distinct().Count();
                    break;
                case MySpaceSelector.MyDocumentsOut:
                    allDocs = DocumentService.FindAllAllowedDocumentsQueryable(HttpContext.User, "View").Where(x => x.Author == HttpContext.User.Identity.Name
                    && !x.IsRemoved && x.IsActiveVersion && x.DateCreated >= DateTime.Now.AddMonths(-1).ToUniversalTime()).OrderByDescending(x => x.DateModified);

                    var AllDocOut = allDocs.Where(x => x.Mode == DocumentRegistryMode.Out);
                    model.UserDocumentsPagedOut = AllDocOut.Distinct().AsPagination(model.DocumentsListInfo.Page, pageSize);
                    model.UserDocumentsPagedOutCount = AllDocOut.Distinct().Count();
                    break;
                case MySpaceSelector.MyDocumentsNormal:
                    allDocs = DocumentService.FindAllAllowedDocumentsQueryable(HttpContext.User, "View").Where(x => x.Author == HttpContext.User.Identity.Name
                    && !x.IsRemoved && x.IsActiveVersion && x.DateCreated >= DateTime.Now.AddMonths(-1).ToUniversalTime()).OrderByDescending(x => x.DateModified);

                    var AllDocNormal = allDocs.Where(x => x.Mode == DocumentRegistryMode.Normal);
                    model.UserDocumentsPagedNormal = AllDocNormal.Distinct().AsPagination(model.DocumentsListInfo.Page, pageSize);
                    model.UserDocumentsPagedNormalCount = AllDocNormal.Distinct().Count();
                    break;
                //Exp
                case MySpaceSelector.MyCaseFolders:
                    allexp = DocumentService.FindAllAllowedCaseFoldersQueryable(HttpContext.User, "View").Where(x => x.Author == HttpContext.User.Identity.Name && !x.IsRemoved);
                    model.UserCaseFoldersPaged = allexp.Where(x => x.DateCreated > DateTime.Now.AddMonths(-1)).Distinct().AsPagination(model.CaseFoldersListInfo.Page, pageSize);
                    model.UserCaseFoldersPagedCount = model.UserCaseFoldersPaged.Count();
                    break;
                case MySpaceSelector.MyLastCaseFolders:
                    allexp = DocumentService.FindAllAllowedCaseFoldersQueryable(HttpContext.User, "View").Where(x => x.Author == HttpContext.User.Identity.Name && !x.IsRemoved);
                    model.UserLastCaseFolders = allexp.Where(x => x.DateCreated > DateTime.Now.AddDays(-30)).Distinct().AsPagination(model.CaseFoldersListInfo.Page, pageSize);
                    model.UserCaseFoldersLastPaged = model.UserLastCaseFolders.AsPagination(model.CaseFoldersListInfo.Page, pageSize);
                    model.UserCaseFoldersLastPagedCount = model.UserLastCaseFolders.Count();
                    break;
                //Sea
                case MySpaceSelector.MySearches:
                    model.UserSearchs = SearchService.FindAllViewSavedSearches(HttpContext.User);
                    model.UserSearchsCount = model.UserSearchs.Count();
                    break;
                default:
                    break;
            }

            return PartialView("MySpaceBox", model);
        }



        private HomeDocumentViewModel LoadModel(HomeDocumentViewModel model)
        {
            var message = LicenseMessage();

            if (!string.IsNullOrEmpty(message))
                TempData[MessageType.Warning] = message;

            model.RootFolders = FolderService.FindAllowedRootFolders(User, "View").ToList();
            model.Roots = new List<Folder>();

            foreach (var folder in model.RootFolders)
                model.Roots.Add(folder);

            model.RootFolder = DocumentService.GetFolder(Folder.RootCode);
            model.RootType = DocumentService.GetDocumentType(DocumentType.RootCode);
            model.ExcludeFolders = f => f.GetType() == typeof(CaseFolder);
            model.UserInfo= UserService.GetUser(HttpContext.User.Identity.Name).Id.ToString();

            if (model.ReCalculate)
            {
                var allexp = DocumentService.FindAllAllowedCaseFoldersQueryable(HttpContext.User, "View").Where(x => x.Author == HttpContext.User.Identity.Name && !x.IsRemoved).OrderByDescending(x => x.DateModified);
                var allDocs = DocumentService.FindAllAllowedDocumentsQueryable(HttpContext.User, "View").Where(x => x.Author == HttpContext.User.Identity.Name && !x.IsRemoved && x.IsActiveVersion);

                //------------------------------------ Mis novedades -------------------------------------------------------------
                var mynovs = allDocs.Where(x => x.DateCreated > DateTime.Now.AddMonths(-1).ToUniversalTime() && x.DateCreated < DateTime.Now.ToUniversalTime()).OrderByDescending(x => x.DateCreated);
                model.UserDocumentNoveltiesPaged = mynovs.AsPagination(model.InnovationsListInfo.Page, pageSize);
                model.UserDocumentNoveltiesPagedCount = mynovs.Count();

                var mynovsIn = mynovs.Where(x => x.Mode == DocumentRegistryMode.In);
                model.UserDocumentNoveltiesPagedIn = mynovsIn.AsPagination(model.InnovationsListInfo.Page, pageSize);
                model.UserDocumentNoveltiesPagedInCount = mynovsIn.Count();

                var mynovsOut = mynovs.Where(x => x.Mode == DocumentRegistryMode.Out);
                model.UserDocumentNoveltiesPagedOut = mynovsOut.AsPagination(model.InnovationsListInfo.Page, pageSize);
                model.UserDocumentNoveltiesPagedOutCount = mynovsOut.Count();

                var mynovsNormal = mynovs.Where(x => x.Mode == DocumentRegistryMode.Normal);
                model.UserDocumentNoveltiesPagedNormal = mynovsNormal.AsPagination(model.InnovationsListInfo.Page, pageSize);
                model.UserDocumentNoveltiesPagedNormalCount = mynovsNormal.Count();
                //----------------------------------------------------------------------------------------------------------------

                //------------------------------------ Mis Documentos ------------------------------------------------------------
                var mydocs = allDocs.Where(x => x.DateCreated >= DateTime.Now.AddMonths(-1).ToUniversalTime()).OrderByDescending(x=> x.DateModified);
                model.UserDocumentsPaged = mydocs.AsPagination(model.DocumentsListInfo.Page, pageSize);
                model.UserDocumentsPagedCount = mydocs.Count();

                var AllDocIn = mydocs.Where(x => x.Mode == DocumentRegistryMode.In);
                model.UserDocumentsPagedIn = AllDocIn.AsPagination(model.DocumentsListInfo.Page, pageSize);
                model.UserDocumentsPagedInCount = AllDocIn.Count();

                var AllDocOut = mydocs.Where(x => x.Mode == DocumentRegistryMode.Out);
                model.UserDocumentsPagedOut = AllDocOut.AsPagination(model.DocumentsListInfo.Page, pageSize);
                model.UserDocumentsPagedOutCount = AllDocOut.Count();

                var AllDocNormal = mydocs.Where(x => x.Mode == DocumentRegistryMode.Normal);
                model.UserDocumentsPagedNormal = AllDocNormal.AsPagination(model.DocumentsListInfo.Page, pageSize);
                model.UserDocumentsPagedNormalCount = AllDocNormal.Count();
                //----------------------------------------------------------------------------------------------------------------

                //------------------------------------ Mis Expedientes -----------------------------------------------------------
                model.UserCaseFoldersPaged = allexp.Where(x => x.DateCreated >= DateTime.Now.AddMonths(-1)).Distinct().AsPagination(model.CaseFoldersListInfo.Page, pageSize);
                model.UserCaseFoldersPagedCount = model.UserCaseFoldersPaged.Count();

                model.UserLastCaseFolders = allexp.Where(x => x.DateCreated > DateTime.Now.AddDays(-30)).Distinct().AsPagination(model.CaseFoldersListInfo.Page, pageSize);
                model.UserCaseFoldersLastPaged = model.UserLastCaseFolders.AsPagination(model.CaseFoldersListInfo.Page, pageSize);
                model.UserCaseFoldersLastPagedCount = model.UserLastCaseFolders.Count();
                //----------------------------------------------------------------------------------------------------------------

                //------------------------------------ Mis Busquedas -------------------------------------------------------------
                model.UserSearchs = SearchService.FindAllViewSavedSearches(HttpContext.User);
                model.UserSearchsCount = model.UserSearchs.Count();
                //----------------------------------------------------------------------------------------------------------------

            }
            else
            {
                //Novedades
                model.UserDocumentNoveltiesPaged = new List<Document>().AsPagination(model.InnovationsListInfo.Page, pageSize);
                model.UserDocumentNoveltiesPagedIn = new List<Document>().AsPagination(model.InnovationsListInfo.Page, pageSize);
                model.UserDocumentNoveltiesPagedOut = new List<Document>().AsPagination(model.InnovationsListInfo.Page, pageSize);
                model.UserDocumentNoveltiesPagedNormal = new List<Document>().AsPagination(model.InnovationsListInfo.Page, pageSize);

                //Documentos
                model.UserDocumentsPaged = new List<Document>().AsPagination(model.DocumentsListInfo.Page, pageSize);
                model.UserDocumentsPagedIn = new List<Document>().AsPagination(model.DocumentsListInfo.Page, pageSize);
                model.UserDocumentsPagedOut = new List<Document>().AsPagination(model.DocumentsListInfo.Page, pageSize);
                model.UserDocumentsPagedNormal = new List<Document>().AsPagination(model.DocumentsListInfo.Page, pageSize);

                //Expedientes
                model.UserCaseFoldersPaged = new List<CaseFolder>().AsPagination(model.CaseFoldersListInfo.Page, pageSize);
                model.UserCaseFoldersLastPaged = new List<CaseFolder>().AsPagination(model.CaseFoldersListInfo.Page, pageSize);

                //Busquedas
                model.UserSearchs = new List<SavedSearch>(); 

            }




            model.Cultures = GlobalSettings.Current.AvailableCultures;
            var currentSiteView = HttpContext.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(HttpContext);
            model.ThemeName = currentSiteView == null ? "AdminBlue" : currentSiteView.Theme;

            model.NextCode = DocumentService.GenerateDocumentCode(DocumentService.GetDocumentType(DocumentType.RootCode), model.RootFolder);
            model.HasPermissionNewDocument = AuthorizationService.CheckAccess(HttpContext.User, new string[] { "Document_New" });
            model.DocumentFormViewModel = new DocumentFormViewModel();
            UpdateModel(model.DocumentFormViewModel);
            model.DocumentFormViewModel.Item.Code = DocumentService.GenerateDocumentCode(model.DocumentFormViewModel.Item.EntityType, model.DocumentFormViewModel.Item.Folder, model.DocumentFormViewModel.Item.Mode);
            model.HideBrowser = HideBrowser();

            //Busqueda simple por defecto
            model.DefaultSearch = TemporalDatasUtils.Sessions.SimpleSearchDefaultEntitySession.Get(User.Identity.Name, "Document") ?? "";





            var user = UserService.GetUser(HttpContext.User.Identity.Name);
            model.IsTaskManager = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Task_Supervise", "Task_SuperviseMyRoles" });
            //Mis tareas Creadas
            IQueryOver<Task, Task> taskCreate = user != null ? TasksService.GetCreatedTasksQO(user).Where(x => !x.IsCompleted) : null;
            if (taskCreate != null)
            {
                model.UserTasksCreate = taskCreate;
                model.UserTaskCreateCount = taskCreate.OrderBy(x => x.DateModified).Desc.Take(pageSize).ToRowCountQuery().TotalCount();
                model.UserTasksCreatePaged = taskCreate.AsPagination(model.TaskCreateListInfo.Page, pageSize, model.UserTaskCreateCount);
            }

            //Mis tareas Pendientes
            var taskPending = user != null ? TasksService.GetTasksQO(user).Where(x => !x.IsCompleted) : null;
            if (taskPending != null)
            {
                model.UserTasksPending = taskPending;
                model.UserTaskPendingCount = taskPending.OrderBy(x => x.DateModified).Desc.Take(pageSize).ToRowCountQuery().TotalCount();
                model.UserTasksPendingPaged = taskPending.AsPagination(model.TaskPendingListInfo.Page, pageSize, model.UserTaskPendingCount);
            }

            //Mis tareas Supervisadas
            var hasSuperviseAllPermission = false;

            if (model.IsTaskManager)
            {
                hasSuperviseAllPermission = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Task_Supervise" });
            }

            var taskSupervise = model.IsTaskManager ? hasSuperviseAllPermission ? TasksService.FindAllTasksWithoutOursQO(user) : TasksService.GetTasksToSuperviseQO(user) : TasksService.GetCreatedTasksQO(user);

            if (taskSupervise != null)
            {
                model.UserTasksSupervise = taskSupervise.Where(x => !x.IsCompleted);
                model.UserTasksSuperviseCount = taskSupervise.OrderBy(x => x.DateModified).Desc.Take(pageSize).ToRowCountQuery().TotalCount();
                model.UserTasksSupervisePaged = taskSupervise.AsPagination(model.TaskSuperviseListInfo.Page, pageSize, model.UserTasksSuperviseCount);
            }

            return model;
        }
        /// <summary>
        /// Indica si se ha de ocultar el árbol de carpetas para el usuario actual
        /// </summary>        
        private bool HideBrowser()
        {
            foreach (var role in DocumentSettings.Current.HideFolderBrowserToRoles.Split(','))
            {
                if (role.Trim() == Role.All) return true;

                if (User.Identity.IsAuthenticated && role.Trim() == Role.Registered) return true;

                if (User.IsInRole(role.Trim()))
                {
                    return true;
                }
            }

            return false;
        }

        [RequiresPermission("")]
        public ActionResult UserMenu(UserMenuViewModel model)
        {
            var user = UserService.GetUser(HttpContext.User.Identity.Name);

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Task_Supervise", "Task_SuperviseMyRoles" }))
            {
                model.IsTaskManager = true;

            }

            model.PendingTasks = user != null ? this.TasksService.GetTasksQO(user).Where(x => !x.IsCompleted).TotalCount() : 0;

            model.CompletedTasks = user != null ? this.TasksService.GetTasksQO(user).Where(x => x.IsCompleted && !x.IsArchived).TotalCount() : 0;
          
            model.CreatedTasks = user != null ? this.TasksService.GetCreatedTasksQO(user).Where(x => !x.IsCompleted).RowCount() : 0;

            model.Bookmarks = SearchService.FindAllViewBookmarksQueryable(HttpContext.User);

            model.BookmarkCategories = SearchService.FindAllSavedSearchCategories().Where(x => x.Code.ToLower().StartsWith("fav_")).ToList();

            return View("UserMenu", model);
        }

        private string LicenseMessage()
        {
            // LICENSE::ExpirationDate --> Si es Admin, aviso si faltan menos de 30 días para que caduque la licencia
            if (HttpContext.User.IsInRole(Role.Admin) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser))
            {
                var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

                try
                {
                    var license = License.Load(dataPath);

                    if (license.ExpirationDate != DateTime.MaxValue && license.ExpirationDate.AddDays(-30) < DateTime.Now
                        || license.RemainingUsageDays < 30)
                    {
                        var daysToExpire = (license.ExpirationDate - DateTime.Now).TotalDays;

                        if (license.RemainingUsageDays < 30 && license.RemainingUsageDays < daysToExpire)
                        {
                            daysToExpire = license.RemainingUsageDays;
                        }

                        if (daysToExpire > 0)
                        {
                            return this.Resource("Configuration, LicenseExpirationDate", Math.Truncate(daysToExpire));
                        }
                    }
                }
                catch (LicenseException ex)
                {
                    return ex.Message;
                }
            }

            return string.Empty;
        }
    }
}
