namespace Adapting.Network.Controllers
{
    using System.Web;
    using System.Web.Routing;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using System.IO;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Search;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Providers;
    using Models.Search;
    using Services;

    [Area("Network")]
    [ValidateInput(false)]
    [ManagesEntity("SavedSearch")]
    public class SavedSearchesController : CommonController<SavedSearch, Guid, SavedSearchListViewModel, SavedSearchFormViewModel>
    {
        public IUserService UserService { get; set; }
        public ISearchService SearchService { get; set; }
        public IModuleProvider ModuleProvider { get; set; }

        public ActionResult ShowResults(SavedSearchFormViewModel model)
        {
            model.Item = SearchService.GetSavedSearch(model.Id);

            return View("df");
        }

        [RequiresPermission("New")]
        [AcceptVerbs("Post")]
        public ActionResult New_Step1()
        {
            var model = new SavedSearchFormViewModel();
            this.UpdateModel(model);

            model.Item.User = UserService.GetUser(this.User.Identity.Name);

            var value = this.ValueProvider.GetValue("searchCompleteUrl");

            if (value != null)
            {
                var indexOfParameters = value.AttemptedValue.IndexOf("?");
                model.Item.SearchUrl = value.AttemptedValue.Substring(indexOfParameters, value.AttemptedValue.Length - indexOfParameters);
            }

            model.PageInfo = this.GetPageInfo(model);
            return View("Edit", model);
        }

        /// <summary>
        /// Llamado dentro de la acción List. Debe completarse porque aquí se carga la información en los
        /// listados para luego aplicar los filtros.
        /// </summary>
        /// <param name="model">The model.</param>
        protected override void OnList(SavedSearchListViewModel model)
        {
            DeleteTempWithDateGreaterthan24();

            model.CanCreateSavedSearch = AuthorizationService.CheckAccess(HttpContext.User, new[] { "SavedSearch_New" });
            model.ListInfo.SetDefaults("Name", false);

            model.Items = SearchService.FindAllViewSavedSearches(HttpContext.User).Where(x => !x.Code.StartsWith(x.GetInitalTempSec()));

            if (!AuthorizationService.IsAllAccessUser(HttpContext.User) && model.Items != null)
            {
                model.Items = model.Items.Where(x => x.SavedSearchCategory != null && !x.SavedSearchCategory.Code.StartsWith("fav_"));
            }
        }

        private void DeleteTempWithDateGreaterthan24()
        {
            var savedSearch = new SavedSearch();
            var lastdate = DateTime.Today.ToLocalTime().AddHours(7);

            // Eliminar Temp
            var lastTemp = SearchService.FindAllSavedSearches().Where(x => x.Code.StartsWith(savedSearch.GetInitalTempSec()) && x.DateCreated < lastdate);
                

            if (lastTemp.Any())
            {
                var lastCode = lastTemp.Select(x => x.Code).ToList();
                DeleteLastTemp(lastCode);
            }
        }
        /// <summary>
        /// Carga los datos del filtro a partir de lo que se recoge en el formulario de filtro.
        /// </summary>
        /// <returns>Devuelve el filtro para aplicar o null si no hay filtro.</returns>
        protected override IViewFilter<SavedSearch> BindFilter()
        {
            var filter = new SavedSearchFilter();

            UpdateModel(filter);

            var savedSearchCategories = SearchService.FindAllSavedSearchCategories();

            filter.CanCreateCategory = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Category_New" });

            filter.Categories = savedSearchCategories.Where(x => x.Code.StartsWith("user_")).ToList();

            if (AuthorizationService.IsAllAccessUser(HttpContext.User) || HttpContext.User.IsInRole(Role.Admin))
            {
                filter.Categories = savedSearchCategories.ToList();
            }

            if (!filter.Categories.Any())
            {
                filter.Categories = savedSearchCategories.ToList();
            }

            if (filter.Categories.Count > 0)
                filter.Categories = filter.Categories.OrderBy(x => x.Name).ToList();

            if (!AuthorizationService.IsAllAccessUser(HttpContext.User) && filter != null && filter.Categories != null && filter.Categories.Any())
            {
                filter.Categories = filter.Categories.Where(x => !x.Code.StartsWith("fav_")).ToList();
            }

            return filter;
        }

        /// <summary>
        /// Obtiene las acciones de los botones de la lista.
        /// </summary>
        /// <returns>Listado de acciones múltiples.</returns>
        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>()
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        /// <summary>
        /// Obtiene los elementos del combo de acciones de la lista.
        /// </summary>
        /// <returns>Listado de acciones múltiples.</returns>
        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        /// <summary>
        /// Obtiene las acciones relacionadas con el listado de entidades.
        /// </summary>
        /// <returns>Listado de acciones relacionadas.</returns>
        protected override IList<RelatedActionsGroup> GetListRelatedActions(SavedSearchListViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        /// <summary>
        /// Establece las pestañas de la derecha de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListRightTabs(SavedSearchListViewModel model)
        {
            return new List<RelatedAction>();
        }

        /// <summary>
        /// Establece las pestañas de la izquierda de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListLeftTabs(SavedSearchListViewModel model)
        {
            return new List<RelatedAction>();
        }

        /// <summary>
        /// Carga el item con los datos básicos especificados.
        /// </summary>
        /// <param name="model">The model. Debería tener por lo menos el Id establecido.</param>
        /// <returns>Una objeto del tipo de la entidad manejada.</returns>
        protected override SavedSearch LoadItem(SavedSearchFormViewModel model)
        {
            return !Guid.Empty.Equals(model.Id)? SearchService.GetSavedSearch(model.Id):
                                                 SearchService.GetSavedSearch(model.Code);
        }

        /// <summary>
        /// Carga los datos necesarios para mostrar el formulario de vista o edición.
        /// </summary>
        /// <param name="model">El modelo a completar.</param>
        protected override void LoadFormModelData(SavedSearchFormViewModel model)
        {
            model.Operators =  new Dictionary<string, string> { { "And", this.Resource("Core, All") }, { "Or", this.Resource("Core, Anyof") } };
            model.Categories = new List<SavedSearchCategory>();

            model.IsSuperUser = AuthorizationService.IsAllAccessUser(HttpContext.User);

            IQueryable<SavedSearchCategory> findAllSavedSearchCategories = SearchService.FindAllSavedSearchCategories();

            if (findAllSavedSearchCategories != null && findAllSavedSearchCategories.Any())
            {
                model.Categories = findAllSavedSearchCategories.Where(x => x.Code.StartsWith("user_")).ToList();

                if (AuthorizationService.IsAllAccessUser(HttpContext.User) || HttpContext.User.IsInRole(Role.Admin))
                {
                    model.Categories = findAllSavedSearchCategories.ToList();
                }

                if (!model.Categories.Any())
                {
                    model.Categories = findAllSavedSearchCategories.ToList();
                }

                if (!AuthorizationService.IsAllAccessUser(HttpContext.User) && model.Categories.Any())
                {
                    model.Categories = model.Categories.Where(x => !x.Code.StartsWith("fav_")).ToList();
                }

            }
        }

        /// <summary>
        /// Llamado dentro de la acción New. En general puede estar en blanco salvo que se necesite
        /// precargar datos del elemento específicos como valores por defecto.
        /// </summary>
        /// <param name="model">El modelo nuevo.</param>
        protected override void OnNew(SavedSearchFormViewModel model)
        {

           this.UpdateModel(model);

           var random = new Random();
           model.Item.User = UserService.GetUser(this.User.Identity.Name);
           model.Item.Code = string.Format("{0}.{1}.{2}.{3}", this.User.Identity.Name, model.Item.EntityName, DateTime.Now.ToLocalTime().ToString("yyyyMMdd"), random.Next(1000,9999));
           
        }

        /// <summary>
        /// Llamado dentro de la acción Edit. En general puede estar en blanco salvo que haya que realizar
        /// alguna operación específica al editar una entidad.
        /// </summary>
        /// <param name="model">El modelo a editar.</param>
        protected override void OnEdit(SavedSearchFormViewModel model)
        {
            var savedSearch = model.Item;
            if (savedSearch != null)
            {
                model.Item.ViewUsers = UserService.GetUsersByRolList(savedSearch.ViewRoles.ToList());
                model.Item.EditUsers = UserService.GetUsersByRolList(savedSearch.EditRoles.ToList());

                model.Item.ViewOrganizations = UserService.GetOrganizationsByRolList(savedSearch.ViewRoles.ToList());
                model.Item.EditOrganizations = UserService.GetOrganizationsByRolList(savedSearch.EditRoles.ToList());
            }
        }

        /// <summary>
        /// Llamado dentro de la acción Save. No debe dejarse en blanco ya que es el único punto donde se
        /// puede persistir el objeto creado/editado. Generalmente contendrá una llamada al servicio para
        /// hacer un Save de la entidad, como mínimo.
        /// </summary>
        /// <param name="model">El modelo cargado.</param>
        /// <param name="item">La entidad a guardar.</param>
        protected override void OnSave(SavedSearchFormViewModel model, SavedSearch item)
        {
            if (model.IsNew() && model.Id != Guid.Empty)
            {
                DeleteTempWithDateGreaterthan24();

                var newTempCode = item.GetTempCodeByUser(this.HttpContext.User.Identity.Name, model.Id.ToString());

                SearchService.DeleteSavedSearch(newTempCode);

                item.Code = newTempCode;

                var originalSavedSearch = SearchService.GetSavedSearch(model.Id);
                if (originalSavedSearch != null)
                {
                    if (originalSavedSearch.ViewRoles != null && originalSavedSearch.ViewRoles.Count > 0)
                    {
                        foreach (var viewroles in originalSavedSearch.ViewRoles)
                        {
                            if (!item.ViewRoles.Contains(viewroles))
                            {
                                item.ViewRoles.Add(viewroles);
                            }
                        }
                    }

                    if (originalSavedSearch.EditRoles != null && originalSavedSearch.EditRoles.Count > 0)
                    {
                        foreach (var editroles in originalSavedSearch.EditRoles)
                        {
                            if (!item.EditRoles.Contains(editroles))
                            {
                                item.EditRoles.Add(editroles);
                            }
                        }
                    }

                    if (originalSavedSearch.ViewUsers != null && originalSavedSearch.ViewUsers.Count > 0)
                    {
                        foreach (var viewusers in originalSavedSearch.ViewUsers)
                        {
                            if (!item.ViewUsers.Contains(viewusers))
                            {
                                item.ViewUsers.Add(viewusers);
                            }
                        }
                    }

                    if (originalSavedSearch.EditUsers != null && originalSavedSearch.EditUsers.Count > 0)
                    {
                        foreach (var editusers in originalSavedSearch.EditUsers)
                        {
                            if (!item.EditUsers.Contains(editusers))
                            {
                                item.EditUsers.Add(editusers);
                            }
                        }
                    }

                    if (originalSavedSearch.ViewOrganizations != null && originalSavedSearch.ViewOrganizations.Count > 0)
                    {
                        foreach (var vieworganizations in originalSavedSearch.ViewOrganizations)
                        {
                            if (!item.ViewOrganizations.Contains(vieworganizations))
                            {
                                item.ViewOrganizations.Add(vieworganizations);
                            }
                        }
                    }

                    if (originalSavedSearch.EditOrganizations != null && originalSavedSearch.EditOrganizations.Count > 0)
                    {
                        foreach (var editorganizations in originalSavedSearch.EditOrganizations)
                        {
                            if (!item.EditOrganizations.Contains(editorganizations))
                            {
                                item.EditOrganizations.Add(editorganizations);
                            }
                        }
                    }
                }
            }
           
            SearchService.SaveSavedSearch(item);
        }

        private void DeleteLastTemp(List<string> lastTemp)
        {
            foreach(var code in lastTemp)
            {
                SearchService.DeleteSavedSearch(code);
            }
        }

        /// <summary>
        /// Elimina la entidad especificada.
        /// </summary>
        /// <param name="model">El modelo. Típicamente solamente tendrá especificado el Id.</param>
        /// <returns>El listado de entidades.</returns>
        [RequiresPermission("")]
        public override ActionResult Delete(SavedSearchFormViewModel model)
        {
            return base.Delete(model);
        }

        /// <summary>
        /// Llamado dentro de la acción Delete. No debe dejarse en blanco y contendrá los métodos específicos
        /// para eliminar la entidad indicada, típicamente una llamada al método Delete del servicio.
        /// </summary>
        /// <param name="model">El modelo cargado.</param>
        /// <param name="item">La entidad a eliminar.</param>
        protected override void OnDelete(SavedSearchFormViewModel model, SavedSearch item)
        {
            var hasSavedSearchDeletePermission = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "SavedSearch_Delete" });
            var result = DeleteIfCanOrOwner(item, hasSavedSearchDeletePermission, MessageType.Error, "Permiso denegado.");
            if (result)
            {
                TempData[MessageType.Success] = this.Resource("Messages, DeleteSearch");
            }
        }

        /// <summary>
        /// Llamado dentro de la acción Show. Puede dejarse en blanco si no hay nada especial que cargar
        /// a la hora de mostrar la entidad.
        /// </summary>
        /// <param name="model">The model.</param>
        protected override void OnShow(SavedSearchFormViewModel model)
        {
           
        }

        protected override bool CheckCustomPermissions(SavedSearch item, ContentPermissionType permission)
        {
            if (HttpContext.User.Identity.Name == item.User.UserName || HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
            {
                return true;
            }
            
            // Si no tiene un rol para poder verla
            if (permission == ContentPermissionType.View && !item.ViewRoles.Any(role => HttpContext.User.IsInRole(role.Code)))
            {
                return false;
            }

            // Si no tiene un rol para poder verla
            if (permission == ContentPermissionType.Edit && !item.EditRoles.Any(role => HttpContext.User.IsInRole(role.Code)))
            {
                return false;
            }

            return base.CheckCustomPermissions(item, permission);
        }

        /// <summary>
        /// Obtiene las acciones que aparecen al pie del formulario.
        /// </summary>
        /// <param name="model">El modelo, para recoger el Id.</param>
        /// <returns>Listado de acciones.</returns>
        protected override IList<ListAction> GetFormActions(SavedSearchFormViewModel model)
        {
            var actions = new List<ListAction>();
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "SavedSearch_Edit" }))
            {
                if ((HttpContext.User.Identity.Name == "super" || HttpContext.User.Identity.Name == "partner" || HttpContext.User.Identity.Name == model.Item.User.UserName) || model.Item.EditRoles.Any(role => HttpContext.User.IsInRole(role.Code)))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new {Id = model.Item.Id}));
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                }                
            }

            return actions;
        }

        /// <summary>
        /// Obtiene la accion de cancelar del formulario.
        /// </summary>
        /// <returns>Acción de cancelar.</returns>
        protected override ListAction GetCancelAction(SavedSearchFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"),new{area="Network"});
        }

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(SavedSearchFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        /// <summary>
        /// Establece las pestañas de la izquierda de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormLeftTabs(SavedSearchFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        /// <summary>
        /// Obtiene las acciones relacionadas con la entidad.
        /// </summary>
        /// <returns>Listado de acciones relacionadas.</returns>
        protected override IList<RelatedActionsGroup> GetFormRelatedActions(SavedSearchFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override PageInfo GetPageInfo(SavedSearchFormViewModel model)
        {
            return new PageInfo()
                       {

                           Title = model.IsNew()
                                       ? string.Format("{0} : {1}", this.Resource("Core, SavedSearch"),
                                                       this.Resource("Core, New"))
                                       : this.Resource("Core, SavedSearch") + "," + model.Item.Name,
                       };
        }

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var savedSearches = new List<SavedSearch>();

            savedSearches.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.SearchService.GetSavedSearch(x), this);

            var hasSavedSearchDeletePermission = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "SavedSearch_Delete" });

            var error = false;
            var msgError = string.Empty;
            var warning = false;
            foreach (var savedSearch in savedSearches)
            {
                try
                {
                    var result=DeleteIfCanOrOwner(savedSearch, hasSavedSearchDeletePermission, MessageType.Warning, "No tiene permisos para borrar alguna(s) de las busquedas guardadas.");
                    if(!result)
                    {
                        warning = true;
                    }
                }
                catch (OperationNotPossibleException ex)
                {
                    msgError += ex.Message + "<br />";
                    error = true;
                }
            }

            if (!error)
            {
                if (!warning)
                {
                    TempData[MessageType.Success] = this.Resource("Messages, DeleteSearchEntries");
                }
            }
            else
            {
                TempData[MessageType.Error] = msgError;
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            return RedirectToRoute("SavedSearches/List");
        }

        [IsVisible]
        [RequiresPermission("")]
        public ActionResult Apply(SavedSearchFormViewModel model)
        {
            model.Item = LoadItem(model);
            var hideEditSearch = HttpContext.Request.QueryString["hideEditSearch"];

            if (model.Item.IsSearch())
            {
                var dictionary =
                    new RouteValueDictionary(
                        new
                        {
                            actualModule = model.Item.ModuleName,
                            entity = model.Item.EntityName,
                            @operator = model.Item.Operator,
                            savedSearchId = model.Item.Id
                        });
                AddQueryStringToDictionary(dictionary, model.Item.SearchUrl);
                LoadFormModelData(model);
                if (!string.IsNullOrEmpty(hideEditSearch))
                {
                    dictionary.Add("hideEditSearch", hideEditSearch);
                }
                return RedirectToAction("AdvancedSearch", "Search", dictionary);
            }
            else
            {
                var dictionary = new RouteValueDictionary();
                if (model.Item.ModuleName != "")
                {
                    dictionary.Add("area", model.Item.ModuleName);
                }
                if (model.Item.SearchUrl.Contains("="))
                {
                    var parameters = model.Item.SearchUrl;

                    if (model.Item.SearchUrl.Contains("?"))
                    {
                        var idvector = model.Item.SearchUrl.Split('?');
                        var idvalue = idvector[0];
                        dictionary.Add("id", idvalue);
                        parameters = parameters.Remove(0, idvalue.Length + 1);
                    }
                    
                    AddQueryStringToDictionary(dictionary, parameters);
                }
                else
                {
                    if (model.Item.SearchUrl != "") dictionary.Add("id", model.Item.SearchUrl);
                }
                if(dictionary.Count > 0)
                    return RedirectToAction(model.Item.Operator, model.Item.EntityName, dictionary);
                else
                    return RedirectToAction(model.Item.Operator, model.Item.EntityName);
            }
        }

        private static void AddQueryStringToDictionary(IDictionary<string, object> dictionary,string queryString)
        {
            var dic=HttpUtility.ParseQueryString(queryString);
            foreach (var val in dic.AllKeys)
            {
                dictionary.Add(val,dic[val]);
            }
        }

        private bool DeleteIfCanOrOwner(SavedSearch savedSearch, bool hasSavedSearchDeletePermission, string messageType, string warningMessage)
        {
            var current = HttpContext.User.Identity.Name;
            var isOwner = !string.IsNullOrEmpty(current) && current == savedSearch.User.UserName;
            var isEspeciaRole = HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner);
            var isInEditRolesSavedSearch = savedSearch.EditRoles.Any(role => HttpContext.User.IsInRole(role.Code));
            if (isEspeciaRole || isOwner || (hasSavedSearchDeletePermission && isInEditRolesSavedSearch))
            {
                this.SearchService.DeleteSavedSearch(savedSearch);
                return true;
            }

            TempData[messageType] = warningMessage;
            return false;
        }

        [RequiresPermission("Edit")]
        public ActionResult Update(SavedSearchFormViewModel model)
        {
            this.LoadFormModelData(model);

            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);
            model.PageInfo = this.GetPageInfo(model);

            this.UpdateModel(model); 

            return View("Edit", model);
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvaliable(string code)
        {
            return Json(!SearchService.ExistSavedSearch(code));
        }

        /// <summary>
        /// Actualiza la fecha de comprobación del Hash
        /// </summary>
        /// <param name="bookmarkid">Id del marcador a editar</param>
        /// <param name="name">Nombre del marcador</param>
        /// <param name="categoryid">Id de la categoría del marcador (Opcional)</param>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult AddOrEditBookmark(string bookmarkid, string name, string categoryid)
        {
            SavedSearchCategory category = null;
            if (name == "")
                return Json(new { error = true, message = "El nombre no puede ser vacío" });

            if (bookmarkid == "")
            {
                try
                {
                    var routeData = GetRouteDataFromUrlReferrer();

                    var validate = ValidateRoteData(routeData);
                    if (validate != null) return validate;

                    if (routeData != null && Request.UrlReferrer != null)
                    {
                        // Extract the data    
                        var values = routeData.Values;
                        var controllerName = values["controller"].ToString();
                        var actionName = values["action"].ToString();

                        var areaName = routeData.DataTokens["area"] != null
                            ? routeData.DataTokens["area"].ToString()
                            : "";

                        var param = routeData.Values["id"] + Request.UrlReferrer.Query;

                        var user = UserService.GetUser(this.User.Identity.Name);

                        Guid catId;

                        var existCat = Guid.TryParse(categoryid, out catId);

                        if (existCat)
                        {
                            category = SearchService.GetSavedSearchCategory(catId);
                        }

                        var savesearch = new SavedSearch()
                        {
                            Name = name,
                            Code = DateTime.Now.ToLocalTime().ToString("yyyyMMddhhmmss") + "_" + user.UserName,
                            ModuleName = areaName,
                            EntityName = controllerName,
                            Operator = actionName,
                            SearchUrl = param,
                            SavedSearchCategory = category,
                            User = user,
                            EditRoles = null,
                            ViewRoles = null,
                            EditUsers = null,
                            ViewUsers = null,
                            EditOrganizations = null,
                            ViewOrganizations = null

                        };

                        var savesearchResult = SearchService.SaveSavedSearch(savesearch);

                        return Json(new {error = false, id = savesearchResult.Id, name = savesearchResult.Name, category = savesearchResult.SavedSearchCategory != null ? savesearchResult.SavedSearchCategory.Id.ToString() : ""});
                    }
                    else
                    {
                        return Json(new {error = true, message = "Problemas en la obtención del marcador"});
                    }
                }
                catch (Exception)
                {
                    return Json(new {error = true, message = "No puede ser añadida a marcadores"});
                }
            }
            else
            {
                try
                {
                    Guid bookmarkGuid;

                    var existBookmark = Guid.TryParse(bookmarkid, out bookmarkGuid);

                    if (existBookmark)
                    {
                        var bookmark = SearchService.GetSavedSearch(bookmarkGuid);
                        if (bookmark != null)
                        {
                            Guid catId;
                            var existCat = Guid.TryParse(categoryid, out catId);
                            if (existCat)
                            {
                                category = SearchService.GetSavedSearchCategory(catId);
                            }

                            var haschanges = false;

                            if ((category != null ? category.Id.ToString() : "") != (bookmark.SavedSearchCategory != null ? bookmark.SavedSearchCategory.Id.ToString() : ""))
                            {
                                haschanges = true;
                                bookmark.SavedSearchCategory = category;
                            }

                            if (bookmark.Name != name)
                            {
                                haschanges = true;
                                bookmark.Name = name;
                            }

                            if (haschanges)
                            {
                                var savesearchResult = SearchService.SaveSavedSearch(bookmark);
                                return Json(new { error = false, id = savesearchResult.Id, name = savesearchResult.Name, category = savesearchResult.SavedSearchCategory != null ? savesearchResult.SavedSearchCategory.Id.ToString() : "" });
                            }
                            return Json(new { error = false, id = "" });
                        }
                    }
                    return Json(new { error = true, message = "Se ha presentado un error al editar el marcador" });
                }
                catch (Exception)
                {
                    return Json(new { error = true, message = "Se ha presentado un error al editar el marcador" });
                }
            }
        }

        private RouteData GetRouteDataFromUrlReferrer()
        {
            if (Request != null && Request.UrlReferrer != null)
            {
                // Split the url to url + query string
                var fullUrl = Request.UrlReferrer.ToString();
                var questionMarkIndex = fullUrl.IndexOf('?');
                string queryString = null;
                string url = fullUrl;
                if (questionMarkIndex != -1) // There is a QueryString
                {
                    url = fullUrl.Substring(0, questionMarkIndex);
                    queryString = fullUrl.Substring(questionMarkIndex + 1);
                }

                // Arranges
                var request = new HttpRequest(null, url, queryString);
                var response = new HttpResponse(new StringWriter());
                var httpContext = new HttpContext(request, response);

                return RouteTable.Routes.GetRouteData(new HttpContextWrapper(httpContext));
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Actualiza la fecha de comprobación del Hash
        /// </summary>
        /// <param name="bookmarkid">Id del Bookmark</param>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult RemoveBookmark(string bookmarkid)
        {
            try
            {
                Guid bookmarkGuid;

                var existBookmark = Guid.TryParse(bookmarkid, out bookmarkGuid);

                if (existBookmark)
                {
                    var bookmark = SearchService.GetSavedSearch(bookmarkGuid);
                    if (bookmark != null)
                    {
                        SearchService.DeleteSavedSearch(bookmark);
                        return Json(new { error = false });
                    }
                }
                return Json(new { error = true, message = "Se ha presentado un error al borrar el marcador" });
            }
            catch (Exception)
            {
                return Json(new { error = true, message = "Se ha presentado un error al borrar el marcador" });
            }
        }

        private JsonResult ValidateRoteData(RouteData routeData)
        {
            if(routeData != null)
            {
                var controllerName = routeData.Values["controller"].ToString();
                var actionName = routeData.Values["action"].ToString();
                var id = routeData.Values["id"].ToString();
                if (controllerName == "SavedSearches" && actionName == "Update" && id.IsNullOrEmpty())
                {
                    return Json(new { error = true, message = "Faltan parámetros en la URL. No es posible guardar y reconstruir búsquedas temporales." });
                }
            }
            return null;
        }

    }
}
