using System.Web.Routing;
using Adapting.Core.Web.Helpers;
using Adapting.Network.Utils;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Network.Web.Controllers
{
    using System.Security.Principal;
    using MvcContrib.Pagination;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using Common.Interfaces;
    using Common.Lucene;
    using Common.Util;
    using Core.Contents;
    using Core.Web.Controllers;
    using Core.Web.Models;
    using Core.Web.Models.Search;
    using Core.Web.Settings;
    using Common;
    using Common.Attributes;
    using Common.Providers;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.ActionFilters;
    using Core.Workflow;
    using Lucene.Net.Search;
    using Models;
    using Network.Models;
    using Services;
    using System.Linq;
    using Core.Web.Extensions;
    using System.Reflection;
    using System.Diagnostics;
    using Adapting.Network.Providers;
    using Adapting.Common.Exceptions;


    [ManagesEntity("Search")]
    public class SearchController : BaseController<SearchFormViewModel>
    {
        private readonly ISearchService searchService;
        public ICustomFieldService CustomFieldService { get; set; }
        public IUserService UserService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IAuthorizationService AuthorizationService { get; set; }
        public IPersistentUtil PersistentUtil { get; set; }

        public BaseContactProvider BaseContactProvider { get; set; }

        public SearchController(ISearchService searchService)
        {
            this.searchService = searchService;
        }


        [RequiresPermission("SimpleSearch")]
        public ActionResult LoadUserSearchBox(SearchBoxViewModel model)
        {
            LoadModuleEntitiesToSearch(model);
            return View("SearchUserBox", model);
        }

        [RequiresPermission("SimpleSearch")]
        public ActionResult LoadSearchBox(SearchBoxViewModel model)
        {
            LoadModuleEntitiesToSearch(model);
            return View("SearchBox", model);
        }

        private void LoadModuleEntitiesToSearch(SearchBoxViewModel model)
        {
            if (model.Module != null)
            {
                var module = model.Module.Name;
                if (string.IsNullOrEmpty(module))
                {
                    module = "Core";
                }

                if (module == "Network")
                {
                    module = "Core";
                }
                var list = (from entity in GetKnownEntities(module)
                            select new KeyValuePair<string, string>(entity.Key, entity.Value)).ToList();

                if (module == "Document" && GlobalSettings.Current.SearchInactive)
                {
                    list.Add(new KeyValuePair<string, string>("DocumentCompressed", "Documentos inactivos"));
                    list.Add(new KeyValuePair<string, string>("FolderCompressed", "Expedientes inactivos"));
                }

                model.ModuleEntities = list;
  
                var defaultSearchUser = TemporalDatasUtils.Sessions.SimpleSearchDefaultEntitySession.Get(User.Identity.Name, module) ?? "";

                var defaultEntity =
                    model.ModuleEntities.FirstOrDefault(
                        x => String.Equals(x.Key.Trim(), defaultSearchUser.Trim(), StringComparison.CurrentCultureIgnoreCase));
                if (defaultEntity.Key != null)
                {
                    model.DefaultSearch = defaultEntity.Key;
                }

            }
        }

        public ActionResult GetQuery(SearchFormViewModel model)
        {
            return View("Query", model);
        }

        [IsVisible]
        [AcceptVerbs("GET", "POST")]
        [RequiresPermission("AdvancedSearch")]
        public ActionResult AdvancedSearch(SearchFormViewModel model, string selectBaseContacts = null)
        {
            var valueKey = HttpContext.Request.RawUrl;
            if (!string.IsNullOrEmpty(valueKey) && (valueKey.ToLower().Contains("when") || valueKey.ToLower().Contains("host_name") || valueKey.ToLower().Contains("end") || valueKey.ToLower().Contains("random") || valueKey.ToLower().Contains("select+")))
            {
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }


            model.Load(this);

            model.Validate(this);

            model.RelatedActions=new List<RelatedActionsGroup>();

            if (ModelState.IsValid)
            {
                var query = model.Query;
                var countAbox = model.CountLuceneOrAbox;
                if (query != null && !model.UpdateForm)
                {
                    try
                    {
                        model.ResultModel = GetResultModel(model.Entity, query, model.ListInfo.Page, model.ListInfo.PageSize, selectBaseContacts, countAbox);
                        if (model.Module != null && (model.Module.Name == "Document" || model.Module.Name == "Archivo") && !string.IsNullOrEmpty(model.RawEntity) && model.RawEntity.ToLower() != "folder")
                        {
                            model.RelatedActions = model.RelatedActions.Union(GetListRelatedActions()).ToList();    
                        }
                    }
                    catch (TargetInvocationException)
                    {

                        TempData[MessageType.Error] = this.Resource("Core, SpecificSearch");

                        model.ResultModel = new SearchResultsModel();

                        UpdateModel(model,
                                   new[]
                                {
                                    "query", "page", "pageSize", "criterions", "operations", "OperatorValue", "DrwMetadata"
                                    , "DrwSpecificMetadata", "DrwTypesSpecificMetadata", "values", "entity", "module",
                                    "advanced"
                                }, ValueProvider);


                        var globalModel = new GlobalSearchResultsModel { SearchResultModels = new List<SearchResultsModel> { model.ResultModel }, Entities = model.Entity.Name };
                        
                        return View("List", globalModel);

                    }

                }
            }

            model.PageInfo = GetPageInfo(model);
            model.RelatedActions = model.RelatedActions.Union(GetFormRelatedActions(model)).ToList();
            //model.RelatedActions = GetFormRelatedActions(model);

            return View("Edit", model);
        }

        private IList<RelatedActionsGroup> GetFormRelatedActions(SearchFormViewModel model)
        {
            var groupActionList = new List<RelatedActionsGroup>();

            if (model.Entity != null)
            {
                var searchEntiesActionGroup = GetSavedSearchActionGroup(model.Entity.Name);

                if (searchEntiesActionGroup != null)
                {
                    groupActionList.Add(searchEntiesActionGroup);
                }

            }
            return groupActionList;
        }

        private IEnumerable<RelatedActionsGroup> GetListRelatedActions()
        {
            var groupActionList = new List<RelatedActionsGroup>();

            var baseUrl = BaseUrlHelper.GetBaseUrl(this.HttpContext);
            //var documentPath = string.Concat(baseUrl, "Document/");
            var documentPath = baseUrl;

            var actions = new List<RelatedAction>();
            actions.Add(new RelatedAction(this.Resource("Core, WorkWithSearchResults"), "javascript:void(0);", new { onclick = "adapting.common.search.listutils.exportResultAsListClickEvent('destacadodocument', '" + documentPath + "')" }, "export_to_list"));
            groupActionList.Add(new RelatedActionsGroup{RelatedActions = actions,Title = this.Resource("Core, Actions")});
            return groupActionList;
        }

        [RequiresPermission("")]
        [HttpGet,ValidateInput(true)]
        public ActionResult ExportResultAsList(string ids,string entityController)
        {
            return RedirectToAction("List", entityController, new { externalIds = ids, area = "Document" });
        }

        private RelatedActionsGroup GetSavedSearchActionGroup(string entityName)
        {
            var user = UserService.GetUser(User.Identity.Name);
            var actions = new List<RelatedAction>();

            if (user != null)
            {
                // Obtenemos todas las búsquedas que el usuario tenga permiso de ver
                var savedSearches = searchService.FindAllViewSavedSearches(User);

                savedSearches = savedSearches.Where(x => x.SavedSearchCategory != null && !x.SavedSearchCategory.Code.StartsWith("fav_")).ToList();

                actions.AddRange(savedSearches.Select(savedSearch => new RelatedAction(savedSearch.Name, string.Format("{0}?module={1}&entity={2}&operator={3}&{4}&savedSearchId={5}&hideEditSearch=true", Url.Action("AdvancedSearch", "Search"), savedSearch.ModuleName, savedSearch.EntityName, savedSearch.Operator, savedSearch.SearchUrl, savedSearch.Id), string.Empty)));
            }

            if (actions.Count > 0)
            {
                return new RelatedActionsGroup { Title = this.Resource("Core, SavedSearches"), RelatedActions = actions };
            }

            return null;
        }

        private PageInfo GetPageInfo(SearchFormViewModel model)
        {
            if (model.SavedSearch != null)
            {
                return new PageInfo
                {
                    Title = this.Resource("Core, SearchResults") + "," + model.SavedSearch.Name
                };
            }

            if (model.Module != null)
            {
                return new PageInfo
                {
                    Title = string.Format("{0}", this.Resource("Core, AdvancedSearchIn", model.Module.Name == "Network" ? "Core" : model.Module.Name))
                };
            }

            return null;
        }
        StaticContent  GetStaticContent(IList <StaticContent > lstcontent)
        {
            StaticContent content = null;
            if (lstcontent.Count > 0 )
            {
                if (lstcontent.Count == 1)
                {
                    content = lstcontent.FirstOrDefault();
                }
                else
                {
                    var name = lstcontent[0].GetType().Name;
                    if (name == "Document")
                    {
                        for (var i = 0; i <= lstcontent.Count - 1; i++)
                        {
                            bool.TryParse(lstcontent[i].GetType().GetProperty("IsActiveVersion").GetValue(lstcontent[i], null).ToString(), out bool IsActiveVersion);
                            if (IsActiveVersion)
                            {
                                content = lstcontent[i];
                                break;
                            }
                        }
                    }
                }
            }
            return content;
        }
        [ValidateInput(true)]
        [RequiresPermission("SimpleSearch")]
        
        public ActionResult Search(string entities, string query, bool? advanced, int? page, int? pageSize, string module, string entitySelected, string selectBaseContacts = null)
        {
            var valueKey = HttpContext.Request.RawUrl;
            if (!string.IsNullOrEmpty(valueKey) && (valueKey.ToLower().Contains("when") || valueKey.ToLower().Contains("host_name") || valueKey.ToLower().Contains("random") || valueKey.ToLower().Contains("select+")))
            {
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }


            TemporalDatasUtils.Sessions.SimpleSearchDefaultEntitySession.Set(User.Identity.Name, module, entitySelected);
            if (!entitySelected.IsNullOrEmpty())
            {
                if (!entitySelected.ToLower().Contains("compressed"))
                {
                    var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                    if (contentService != null)
                    {
                        var lstcontent = contentService.FindContentsByCode(query);
                        StaticContent content = GetStaticContent(lstcontent);
                        if (content != null && content.GetType().Name.ToLower().Equals(entitySelected.ToLower()))
                        {
                            var result = RedirectToEntity(content, module, content.GetType().Name);
                            if (result != null)
                            {
                                return result;
                            }
                        }

                    }
                }
               

            }
            return SimpleSearch(entitySelected.IsNullOrEmpty() ? entities : entitySelected, query, advanced, page, pageSize, module, entitySelected, selectBaseContacts);
        }
        List <Type> GetTypes(string module, string entities)
        {
            if (string.IsNullOrEmpty(entities))
            {
                var knownEntities = GetKnownEntities(module);
                entities = knownEntities.Aggregate(entities, (current, entity) => current + (entity.Key + ","));
                if (entities.EndsWith(","))
                {
                    entities = entities.TrimEnd(',');
                }
            }

            var types = entities.Split(',').Select(EntityRegistry.GetType).ToList();
            return types;
        }

        [ValidateInput(true)]
        [RequiresPermission("SimpleSearch")]

        public ActionResult SimpleSearch(string entities, string query, bool? advanced, int? page, int? pageSize, string module, string selectedEntity, string selectBaseContacts = null)
        {
            if (string.IsNullOrEmpty(module)|| module == "Network")
            {
                module = "Core";
            }

            List<Type> types = new List<Type>();
            if (!entities.ToLower().Contains("compressed"))
            {
                types = GetTypes(module, entities);
            }

            // Obtiene el constructor genérico para el tipo dado y lo invoca
            //query = string.Format("*{0}*", query.RemoveAccentsAndLowercase());            
            if (types.Count > 1 && !string.IsNullOrEmpty(selectedEntity) && types.Any(x => x.Name.ToLower() == selectedEntity.ToLower()))
            {
                types.RemoveAll(x => x.Name.ToLower() != selectedEntity.ToLower());
            }

            if(types.Count == 1 && !string.IsNullOrEmpty(selectedEntity) && types.First().Name.ToLower() == selectedEntity.ToLower())
            {
                selectedEntity = types.First().Name;
            }

            try
            {
                var models = GetResultModel(types, query, advanced, page, pageSize, selectBaseContacts);
                var goingtoredirect = -1;
                int SumTotalSearch = 0;
                SearchResultsModel actualModel = null;
                foreach (var model in models)
                {
                    model.AllModuleResult = string.IsNullOrEmpty(selectedEntity);
                    model.RelatedActions = new List<RelatedActionsGroup>();
                    var searchEntriesActionGroup = GetSavedSearchActionGroup(model.Entity);
                    if (searchEntriesActionGroup != null)
                    {
                        model.RelatedActions.Add(searchEntriesActionGroup);
                    }

                    if (model.Module!=null && model.Module=="Document" && !model.AllModuleResult && (!string.IsNullOrEmpty(selectedEntity) && selectedEntity.ToLower()!="folder"))
                    {
                        model.RelatedActions = model.RelatedActions.Union(GetListRelatedActions()).ToList();
                    }

                    if(model.Total == 1 && goingtoredirect != 0)
                    {
                        actualModel = model;
                        goingtoredirect = 1;
                    }else
                    {
                        if (model.Total > 0)
                        {
                            goingtoredirect = 0;
                        }
                    }
                    SumTotalSearch  =SumTotalSearch  + model.Total;
                   
                }

                var globalModel = new GlobalSearchResultsModel { SearchResultModels = models, Entities = entities, Module = module, Entity = selectedEntity};

                //Esto se hace cuando hay un solo resultado, si la busqueda contine varias entidades, la variable actualModel contiene el modelo con el unico resultado.
                //Se debe tener en cuenta que se esta asumiendo que los controladores llevan el mismo nombre de la entidad con una s al final Ej: DocumentsController
                if (goingtoredirect == 1)
                {
                    try
                    {

                        var contents = actualModel.GetType().GetProperty("PagedItems").GetValue(actualModel, null) as IEnumerable<IEntity<Guid>>;

                        var content = contents.FirstOrDefault();

                        if (content != null)
                        {
                            if (actualModel.Entity == "BaseContact")
                            {
                                var redirectTo = RedirectToEntity(content, content.GetType().Name, content.GetType().Name);
                                if (redirectTo != null)
                                {
                                    return redirectTo;
                                }
                            }
                            else
                            {
                                var redirectTo = RedirectToEntity(content, actualModel.Module, actualModel.Entity);
                                if (redirectTo != null)
                                {
                                    return redirectTo;
                                }
                            }

                        }

                    }
                    catch (Exception){


                    }
                }

                if (SumTotalSearch == 0 && GlobalSettings.Current.SearchInactive && entities.ToLower().Contains("compressed"))
                {
                  
                    return RedirectToAction("SearchCompress", "Compress",
                        new { area = module, search = query.Trim(), entityselect = !entities.Contains(";") ? entities + ";" : entities });
                }

                return View("List", globalModel);
            }
            catch (TargetInvocationException)
            {

                TempData[MessageType.Error] = this.Resource("Core, SpecificSearch");

                var model = new SearchResultsModel();

                UpdateModel(model,
                           new[]
                                {
                                    "query", "page", "pageSize", "criterions", "operations", "OperatorValue", "DrwMetadata"
                                    , "DrwSpecificMetadata", "DrwTypesSpecificMetadata", "values", "entity", "module",
                                    "advanced"
                                }, ValueProvider);

                var globalModel = new GlobalSearchResultsModel { SearchResultModels = new List<SearchResultsModel> { model }, Entities = entities, Module = module, Entity = selectedEntity };

                return View("List", globalModel);
            }
        }

        private ActionResult RedirectToEntity(IEntity<Guid> content, string module, string entity)
        {
            try
            {

                if (content != null)
                {
                    var routers = new RouteCollection();
                    routers.MapRoute("test", "{controller}/{action}/{id}",
                        new {area = module, Id = content.Id});
                    if (module.ToLower() == "core")
                        return RedirectToAction("Show", entity + "s",
                            new {area = "Network", Id = content.Id});
                    var Method = "show";
                    switch (entity)
                    {
                        case"CaseFolder":
                            {
                                entity = entity + "s";
                                break;
                            }
                        case "DocumentCompressed":
                            {
                                entity = "Compress";
                                Method = "showCompress";
                                break;
                            }
                        case "Document":
                            {
                                entity = entity + "s";
                                break;
                            }
						case "Folder":
                            {
                                entity = entity + "s";
                                break;
                            }



                    }
                    return RedirectToAction(Method , entity ,
                        new {area = module, Id = content.Id});
                }

            }
            catch (Exception)
            {
                
            }
            return null;
        }

        private static SearchResultsModel CreateResultModel(Type entity)
        {
            var constructor = entity.IsSubclassOf(typeof(PersistentObjectWithTypedId<Guid>))
                          ? typeof(SearchResultsModel<,>).MakeGenericType(new[] { entity, typeof(Guid) }).
                                GetConstructor(new Type[] { })
                          : typeof(SearchResultsModel<>).MakeGenericType(new[] { entity }).GetConstructor(
                              new Type[] { });

            var model = constructor.Invoke(new object[] { }) as SearchResultsModel;

            if (model == null)
            {
                throw new NullReferenceException("El SearchResultModel es nulo, revise el nombre de la entidad.");
            }

            return model;
        }

        private SearchResultsModel GetResultModel(Type entity, Query query)
        {
            var model = CreateResultModel(entity);

            var timer = Stopwatch.StartNew();

            // Obtiene el método genérico de búsqueda para el tipo de dato indicado
            var searchMethod = searchService.GetType().GetMethod("Search", new[] { typeof(Query), typeof(IPrincipal), typeof(int), typeof(int) }).MakeGenericMethod(entity);

            //var user = UserService.GetUser(User.Identity.Name);
            
            var results = searchMethod.Invoke(searchService, new object[] { query , User , 0, 0});

            ProccessModelResults(model, results, entity);

            timer.Stop();

            model.Time = TimeSpan.FromMilliseconds(timer.ElapsedMilliseconds).TotalSeconds;

            return model;
        }

        private SearchResultsModel GetResultModel(Type entity, Query query, int? page, int? pageSize, string typeContacts = null, bool countAbox = false)
        {
            var model = CreateResultModel(entity);

            var timer = Stopwatch.StartNew();

            object results;

            if(entity.Name.ToLower() == "basecontact")
            {
                var contactType = BaseContactProvider.GetContactType(typeContacts);

                if (contactType != null)
                {
                    var searchMethod = searchService.GetType().GetMethod("SearchPaginated", new[] { typeof(Query), typeof(IPrincipal), typeof(int), typeof(int) }).MakeGenericMethod(contactType);
                    results = searchMethod.Invoke(searchService, new object[] { query, User, page, pageSize });
                }
                else
                {
                    throw new TargetInvocationException(new Exception("No se puede buscar por: " + typeContacts.ToString()));
                }
                
            }
            else
            {
                // Obtiene el método genérico de búsqueda para el tipo de dato indicado
                var searchMethod = searchService.GetType().GetMethod("SearchPaginated", new[] { typeof(Query), typeof(IPrincipal), typeof(int), typeof(int), typeof(bool) }).MakeGenericMethod(entity);

                //var user = UserService.GetUser(User.Identity.Name);

                results = searchMethod.Invoke(searchService, new object[] { query, User, page, pageSize, countAbox });
            }
    
            ProccessModelResults(model, results, entity);

            timer.Stop();

            model.Time = TimeSpan.FromMilliseconds(timer.ElapsedMilliseconds).TotalSeconds;

            return model;
        }

        private void ProccessModelResults(SearchResultsModel model, object results, Type entity)
        {
            if (typeof(IEnumerable).IsAssignableFrom(results.GetType()))
            {
                if (typeof(IEnumerable<StaticContent>).IsAssignableFrom(results.GetType()))
                {
                    //results = ProcessResults((IEnumerable)results, entity);
                }
                else
                {
                    var users = results as User[];
                    if (users != null && users.Count() > 1999)
                    {
                        throw new TargetInvocationException(new Exception(""));
                    }

                    if (users != null)
                    {
                        results = users.Where(user => !user.Hidden).ToList();
                    }

                    var roles = results as Role[];
                    if (roles != null && roles.Count() > 1999)
                    {
                        throw new TargetInvocationException(new Exception(""));
                    }

                    if (roles != null)
                    {
                        results = roles.Where(role => !role.Hidden).ToList();
                    }
                }
            }

            //model.GetType().GetProperty("Results").SetValue(model, results, null);
            if(entity.Name.ToLower() == "basecontact")
            {
                var conver = results as IEnumerable<BaseContact>;
                var list = conver.ToList();
                var item = list.AsPagination(1);
                model.GetType().GetProperty("PagedItems").SetValue(model, item, null);
            }
            else
            {
                //if (!entity.Name.ToLower().Contains("compressed"))
                      model.GetType().GetProperty("PagedItems").SetValue(model, results, null);
            }
            

            var listresult = results as IPagination;

            model.GetType().GetProperty("Total").SetValue(model, listresult.TotalItems, null);

            UpdateModel(model,
            new[]
                                {
                                    "query", "page", "pageSize", "criterions", "operations", "OperatorValue", "DrwMetadata"
                                    , "DrwSpecificMetadata", "DrwTypesSpecificMetadata", "values", "entity", "module", "advanced"
                                }, ValueProvider);

            // FIXME :: no se porque no tiene valor entity después de hacer el UpdateModel
            if (string.IsNullOrEmpty(model.Entity))
            {
                model.Entity = entity.Name;
            }

            if (model.Page <= 0)
            {
                model.Page = 1;
            }

            if (model.PageSize <= 0)
            {
                model.PageSize = GlobalSettings.Current.PageSize;
            }

            model.ResultViewName = GetViewFor(entity.Name);
        }

        private IList<SearchResultsModel> GetResultModel(IEnumerable<Type> entities, string query, bool? advanced, int? page, int? pageSize, string selectBaseContacts = null)
        {
            //TODO: Deberia depender del idioma de la aplicación.
            AnalyzerFactory.SetAnalyzer(new CultureInfo("es"));
            query = SearchUtils.FormatQuery(query.RemoveAccentsAndLowercase());

            var models = new List<SearchResultsModel>();
            var folderPageSize = GlobalSettings.Current.FoldersPageSize;

            foreach (var entity in entities)
            {
                if (entity.Name.ToLower().Contains("compressed")) continue;

                var model = new SearchResultsModel();
               
                model = CreateResultModel(entity);
               
                var timer = Stopwatch.StartNew();

                // Obtiene el método genérico de búsqueda para el tipo de dato indicado
                var searchMethod =
                    searchService.GetType().GetMethod("SearchPaginated", new[] { typeof(string), typeof(bool), typeof(IPrincipal), typeof(int), typeof(int) }).
                        MakeGenericMethod(entity);

                object results;
                var actualPage = 1;
                if(page != null && page > 0)
                {
                    actualPage = page.Value;
                }
                switch (entity.Name)
                {
                    case "Folder":
                        results = searchMethod.Invoke(searchService, new object[] { query, advanced ?? false, User, actualPage, folderPageSize });
                        break;

                    case "CaseFolder":
                        results = searchMethod.Invoke(searchService, new object[] { query, advanced ?? false, User, actualPage, folderPageSize });
                        break;
                    case "BaseContact":
                        var docsPageSizeC = GlobalSettings.Current.PageSize;
                        var contactType = BaseContactProvider.GetContactType(selectBaseContacts);
                        if(contactType!= null)
                        {
                            var searchMethodC =
                                searchService.GetType().GetMethod("SearchPaginated", new[] { typeof(string), typeof(bool), typeof(IPrincipal), typeof(int), typeof(int) }).MakeGenericMethod(contactType);
                            results = searchMethodC.Invoke(searchService, new object[] { query, advanced ?? false, User, actualPage, docsPageSizeC });
                        }
                        else
                        {
                            throw new TargetInvocationException(new Exception("No se puede buscar por: " + selectBaseContacts.ToString()));
                        }
                        
                        break;

                    default:
                        var docsPageSize = GlobalSettings.Current.PageSize;
                        results = searchMethod.Invoke(searchService, new object[] { query, advanced ?? false, User, actualPage, docsPageSize });
                        break;
                }

                ProccessModelResults(model, results, entity);

                timer.Stop();
                model.Time = TimeSpan.FromMilliseconds(timer.ElapsedMilliseconds).TotalSeconds;

                models.Add(model);
            }

            return models;
        }

        private static string GetViewFor(string entityName)
        {
            return string.Format("{0}List", entityName);
        }


        public ActionResult ShowCriteriaTable(SearchFormViewModel model)
        {
            model.Load(this);
            return View("CriteriaTable", model);
        }

        private IEnumerable ProcessResults(IEnumerable results, Type entityType)
        {
            var inputType = typeof(List<>).MakeGenericType(new[] { entityType });

            var constructor = inputType.GetConstructor(new Type[] { });

            var filteredResults = constructor.Invoke(new object[] { }) as IList;

            var contents = results as IList<StaticContent>;

            if (contents != null)
            {
                if (contents.Count > 1999)
                {
                    throw new TargetInvocationException(new Exception(""));
                }

                foreach (var content in contents)
                {
                    // Comprobar perisos
                   
                    if (content.GetTypeUnproxied() == entityType)
                    {
                        if (AuthorizationService.CheckStaticAccess("View", User, content))
                        {
                            filteredResults.Add(content);
                        }
                    }
                }
            }

            return filteredResults;
        }

        private IEnumerable<KeyValuePair<string, string>> GetKnownEntities(string moduleName)
        {
            return EntityRegistry.GetKeys(moduleName).ToDictionary(key => key, key => this.Resource(string.Format("{0}, {1}", moduleName, Inflector.Pluralize(key))));
        }
    }
}
