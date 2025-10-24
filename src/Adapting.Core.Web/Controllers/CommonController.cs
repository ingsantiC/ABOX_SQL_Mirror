namespace Adapting.Core.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.Contracts;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using ActionFilters;
    using Common;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Common.Exceptions;
    using Core.Contents;
    using Core.Metadata;
    using Application;
    using Extensions;
    using Interfaces;
    using Membership;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network.Web.Models;
    using Settings;
    using System.Linq;
    using Adapting.Core.Web.Helpers;
    using System.IO;
    using System.Reflection;

    [Localization]
    [SetPermissions]
    [SetMenu]
    [CheckRequiresPermission]
    [HandleResourceNotFound("Error", Order = 1)]
    [HandleUnauthorizedContent(Order = 2)]
    [CustomHandleError(Order = 2)]
    [SetHeader(Order=4)]
    [SetSeo(Order = 3)]
    [ValidateInput(false)]
    public abstract class CommonController : Controller
    {
        protected CommonController()
        {
            this.RouteParams = new RouteValueDictionary();
        }

        protected CommonController(ICustomFieldService customFieldService)
        {
            this.CustomFieldService = customFieldService;
        }

        /// <summary>
        /// Gets or sets the action to redirect.
        /// NOTA: No usar en el nuevo CommonController
        /// </summary>
        /// <value>The action to redirect.</value>
        protected string ActionToRedirect { get; set; }

        /// <summary>
        /// Parametros adicionales pasados a un controlador        
        /// </summary>
        // TODO :: eliminar esta atributo, los parámetros se pasan en FormViewModel: GetListRouteValues() y GetFormRouteValues()
        protected RouteValueDictionary RouteParams { get; set; }

        public ICustomFieldService CustomFieldService { get; set; }

        public IAuthorizationService AuthorizationService { get; set; }

        private IAuditService _auditService;
        protected internal IAuditService AuditService
        {
            get { return _auditService ?? (_auditService = ServiceLocator.Current.GetInstance<IAuditService>()); }
        }

        public FormCollection Form { get; protected set; }

        protected override void OnException(ExceptionContext filterContext)
        {
            base.OnException(filterContext);
        }


        protected override void HandleUnknownAction(string actionName)
        {
            IController errorController = ServiceLocator.Current.GetInstance<IErrorsController>();

            Response.Clear();
            var routeData = new RouteData();
            routeData.Values["controller"] = "Errors";
            routeData.Values["action"] = "Http404";

            routeData.DataTokens.Add("Area", "Network");


            errorController.Execute(new RequestContext(new HttpContextWrapper(System.Web.HttpContext.Current), routeData));
        }
    }

    public abstract class CommonController<TModel> : CommonController<TModel, int> where TModel : IViewModel<int>, new()
    {
    }

    public abstract class CommonController<TModel, IdT> : CommonController where TModel : IViewModel<IdT>, new()
    {
        protected CommonController()
        {
            this.Model = new TModel();
        }

        public TModel Model { get; protected set; }

        [IsVisible]
        [RequiresPermission("View")]
        public virtual ActionResult Show(IdT id)
        {
            Contract.Requires(id != null, this.Resource("Messages, NoNullId"));

            this.LoadModel(id);

            if (!this.CheckStaticAccess("View"))
            {
                TempData[MessageType.Error] = this.Resource("Messages, DeniedPermission");

                return this.RedirectToAction("Authorization", "Errors", new { area = string.Empty });
            }

            this.OnShow();

            Model.PageInfo = this.GetPageInfo(Model);

            return View("View", this.Model);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public virtual ActionResult List(ListInfo listInfo)
        {
            if (!this.CheckStaticAccess("View"))
            {
                TempData[MessageType.Error] = this.Resource("Messages, DeniedPermission");

                return this.RedirectToAction("Authorization", "Errors", new { area = string.Empty });
            }

            this.Model.ListInfo = listInfo;

            this.OnList();

            if (!string.IsNullOrEmpty(listInfo.Format))
            {
                return this.GetResult(listInfo.Format);
            }

            return View(this.ActionToRedirect ?? "List", this.Model);
        }

        [IsVisible]
        [AcceptVerbs("GET")]
        [RequiresPermission("New")]
        public virtual ActionResult New()
        {
            if (!this.CheckStaticAccess("New"))
            {
                TempData[MessageType.Error] = this.Resource("Messages, DeniedPermission");

                return this.RedirectToAction("Authorization", "Errors", new { area = string.Empty });
            }

            this.OnNew();

            Model.PageInfo = this.GetPageInfo(Model);

            if (!string.IsNullOrEmpty(this.ActionToRedirect))
            {
                return Redirect(this.ActionToRedirect);
            }

            return View("Edit", this.Model);
        }

        [ActionName("New"), AcceptVerbs("POST")]
        [RequiresPermission("New")]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Create(FormCollection form)
        {
            this.Form = form;

            this.OnBeforeCreate();

            this.BindModel();

            this.ValidateModel();

            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var confidenciality = Form["LevelConfidentiality"];
            if (confidenciality == null)
            {
                if (ModelState.IsValid)
                {
                    this.OnCreate();

                    TempData[MessageType.Success] = this.Resource("Messages, NewOK");


                    this.ActionToRedirect = Form["actionToRedirect"];


                    if (!string.IsNullOrEmpty(this.ActionToRedirect))
                    {
                        return Redirect(this.ActionToRedirect);
                    }

                    return RedirectToAction("Edit", this.Model);
                }

                // Lanza la edición contra los datos actuales                
                this.OnEdit();

                Model.PageInfo = this.GetPageInfo(Model);

                TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

                return View("Edit", this.Model);
            }
            else
            {
                try
                {
                    bool isAll = false;
                    this.ActionToRedirect = Form["actionToRedirect"];
                    string[] view;
                    try
                    {
                        view = Form["hViewRoles"].Split(',');
                    }
                    catch (Exception)
                    {
                        view = null;
                    }
                    Role rolview;
                    foreach (var visible in view)
                    {
                        if (!visible.IsNullOrEmpty())
                        {
                            rolview = userService.GetRole(new Guid(visible));
                            if (rolview.Code == "__ALL__" && confidenciality == "2" || rolview.Code == "__ALL__" && confidenciality == "3")
                            {
                                isAll = true;
                            }
                            else if (rolview.Code == "__ALL__" && confidenciality == "4")
                            {
                                isAll = true;
                            }
                        }

                    }
                    string[] edit;
                    try
                    {
                         edit = Form["hEditRoles"].Split(',');
                    }
                    catch (Exception)
                    {
                        edit = null;
                    }
                    Role roledit;
                    foreach (var editable in edit)
                    {
                        if (!editable.IsNullOrEmpty())
                        {
                            roledit = userService.GetRole(new Guid(editable));
                            if (roledit.Code == "__ALL__" && confidenciality == "2" || roledit.Code == "__ALL__" && confidenciality == "3")
                            {
                                isAll = true;
                            }
                            else if (roledit.Code == "__ALL__" && confidenciality == "4")
                            {
                                isAll = true;
                            }
                        }

                    }
                    if (isAll)
                    {
                        this.OnEdit();
                        Model.PageInfo = this.GetPageInfo(Model);

                        TempData[MessageType.Error] = this.Resource("Messages, ErrorConfidenciality");



                        return View("Edit", this.Model);
                    }
                    else
                    {
                        if (ModelState.IsValid)
                        {
                            this.OnCreate();

                            TempData[MessageType.Success] = this.Resource("Messages, NewOK");


                            this.ActionToRedirect = Form["actionToRedirect"];


                            if (!string.IsNullOrEmpty(this.ActionToRedirect))
                            {
                                return Redirect(this.ActionToRedirect);
                            }

                            return RedirectToAction("Edit", this.Model);
                        }

                        // Lanza la edición contra los datos actuales                
                        this.OnEdit();

                        Model.PageInfo = this.GetPageInfo(Model);

                        TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

                        return View("Edit", this.Model);
                    }
                }
                catch (Exception e)
                {
                    TempData[MessageType.Error] = e.Message;
                }

            }
            return View("Edit", this.Model);

        }

        [IsVisible]
        [AcceptVerbs("GET")]
        [RequiresPermission("Edit")]
        public virtual ActionResult Edit(IdT id)
        {
            Contract.Requires(id != null, this.Resource("Messages, NoNullId"));

            this.LoadModel(id);

            if (!this.CheckStaticAccess("Edit"))
            {
                TempData[MessageType.Error] = this.Resource("Messages, DeniedPermission");

                return this.RedirectToAction("Authorization", "Errors", new { area = string.Empty });
            }

            this.OnEdit();

            Model.PageInfo = this.GetPageInfo(Model);

            return View("Edit", this.Model);
        }

        [ActionName("Edit"), AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Update(IdT id, FormCollection form)
        {
            Contract.Requires(id != null, this.Resource("Messages, NoNullId"));

            this.Form = form;

            this.OnBeforeUpdate();

            this.LoadModel(id);


            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var confidenciality = Form["LevelConfidentiality"];
            if (confidenciality == null)
            {
                this.BindModel();

                this.ValidateModel();


                if (ModelState.IsValid)
                {
                    this.OnUpdate();

                    TempData[MessageType.Success] = this.Resource("Messages, EditOK");


                    this.ActionToRedirect = Form["actionToRedirect"];


                    if (!string.IsNullOrEmpty(this.ActionToRedirect))
                    {
                        return Redirect(this.ActionToRedirect);
                    }

                    return RedirectToAction("Edit", RouteParams);
                }

                // TODO :: Buscar un método más genérico de abortar los cambios

                // Reintenta la acción de edición
                this.OnEdit();

                Model.PageInfo = this.GetPageInfo(Model);

                TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

                return View("Edit", this.Model);
            }
            else
            {
                try
                {
                    bool isAll = false;
                    string[] view;
                    try
                    {
                        view = Form["hViewRoles"].Split(',');
                    }
                    catch (Exception)
                    {
                        view = null;
                    }
                    Role rolview;
                    foreach (var visible in view)
                    {
                        if (!visible.IsNullOrEmpty())
                        {
                            rolview = userService.GetRole(new Guid(visible));
                            if (rolview.Code == "__ALL__" && confidenciality == "2" || rolview.Code == "__ALL__" && confidenciality == "3")
                            {
                                isAll = true;
                            }
                            else if (rolview.Code == "__ALL__" && confidenciality == "4")
                            {
                                isAll = true;
                            }
                        }
                        
                    }
                    string[] edit;
                    try
                    {
                        edit = Form["hEditRoles"].Split(',');
             
                    }
                    catch (Exception)
                    {
                        edit = null;
                    }
                    Role roledit;
                    foreach (var editable in edit)
                    {
                        if (!editable.IsNullOrEmpty())
                        {
                            roledit = userService.GetRole(new Guid(editable));
                            if (roledit.Code == "__ALL__" && confidenciality == "2" || roledit.Code == "__ALL__" && confidenciality == "3")
                            {
                                isAll = true;
                            }
                            else if (roledit.Code == "__ALL__" && confidenciality == "4")
                            {
                                isAll = true;
                            }
                        }
                       
                    }
                    if (isAll)
                    {
                        this.OnEdit();
                        Model.PageInfo = this.GetPageInfo(Model);

                        TempData[MessageType.Error] = this.Resource("Messages, ErrorConfidenciality");

                        return View("Edit", this.Model);
                    }
                    else
                    {
                        this.BindModel();
                        this.ValidateModel();

                        if (ModelState.IsValid)
                        {
                            this.OnUpdate();

                            TempData[MessageType.Success] = this.Resource("Messages, EditOK");


                            this.ActionToRedirect = Form["actionToRedirect"];


                            if (!string.IsNullOrEmpty(this.ActionToRedirect))
                            {

                                return Redirect(this.ActionToRedirect);
                            }

                            return RedirectToAction("Edit", RouteParams);
                        }

                        // TODO :: Buscar un método más genérico de abortar los cambios

                        // Reintenta la acción de edición
                        this.OnEdit();

                        Model.PageInfo = this.GetPageInfo(Model);

                        TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");


                        return View("Edit", this.Model);
                    }
                }
                catch (Exception e)
                {
                    TempData[MessageType.Error] = e.Message;
                }

            }
            return View("Edit", this.Model);

        }

        [RequiresPermission("Delete")]
        public virtual ActionResult Delete(IdT id)
        {
            Contract.Requires(id != null, this.Resource("Messages, NoNullId"));

            this.LoadModel(id);

            if (!this.CheckStaticAccess("Delete"))
            {
                TempData[MessageType.Error] = this.Resource("Messages, DeniedPermission");

                return this.RedirectToAction("Authorization", "Errors", new { area = string.Empty });
            }

            this.OnDelete();

            if (ViewData.ModelState.IsValid)
            {
                TempData[MessageType.Success] = this.Resource("Messages, OKDelete");

                var actionToRedirect = this.ValueProvider.GetValue("actionToRedirect");

                if (actionToRedirect != null)
                {
                    return Redirect(actionToRedirect.AttemptedValue);
                }

                return RedirectToAction("List", RouteParams);
            }

            Model.PageInfo = this.GetPageInfo(Model);

            return View("View", this.Model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("Delete")]
        public virtual ActionResult MultipleDelete(FormCollection form)
        {
            this.Form = form;

            this.OnMultipleDelete();

            return RedirectToAction("List", RouteParams);
        }

        protected virtual void BindModel()
        {
        }

        protected virtual void LoadModel(IdT id)
        {
        }

        protected virtual void ValidateModel()
        {
            this.Model.Validate(this);
        }

        protected virtual void OnNew()
        {
        }

        protected virtual void OnBeforeCreate()
        {
        }

        protected virtual void OnCreate()
        {
        }

        protected virtual void OnEdit()
        {
        }

        protected virtual void OnBeforeUpdate()
        {
        }

        protected virtual void OnUpdate()
        {
        }

        protected virtual void OnList()
        {
            this.SetListActions();
            this.SetRelatedActions();

            this.Model.PageInfo.Title = this.Resource("Core, List");
        }

        protected virtual void OnShow()
        {
            this.SetViewActions();
            this.SetRelatedActions();
        }

        protected virtual void OnDelete()
        {
        }

        protected virtual void OnMultipleDelete()
        {
        }

        protected virtual void SetListActions()
        {
        }

        protected virtual void SetRelatedActions()
        {
        }

        protected virtual void SetViewActions()
        {
        }

        protected virtual void SetLeftTabs()
        {
        }

        protected virtual void SetRightTabs()
        {
        }

        protected virtual ActionResult GetResult(string listFormat)
        {
            return View();
        }

        protected virtual void SetFormAction(TModel model)
        {
            var isNew = true;

            if (model.Id.GetType() == typeof(int) && int.Parse(model.Id.ToString()) > 0)
            {
                isNew = false;
            }
            else
            {
                if (model.Id.GetType() == typeof(Guid) && new Guid(model.Id.ToString()) != Guid.Empty)
                {
                    isNew = false;
                }
            }

            if (!isNew)
            {
                model.FormAction = "Edit";
            }
            else
            {
                model.FormAction = "New";
            }
        }

        protected virtual PageInfo GetPageInfo(TModel model)
        {
            return null;
        }

        [NonAction]
        private bool CheckStaticAccess(string permission)
        {
            // Si se trata de un contenido estático, compruebo el acceso
            var interfaceType = this.Model.GetType().GetInterface("IViewModelOf`1");

            if (interfaceType != null)
            {
                var content = this.Model.GetType().GetProperty("Item").GetValue(this.Model, null) as StaticContent;

                if (content != null)
                {
                    if (!this.AuthorizationService.CheckStaticAccess(permission, this.User, content))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }

    public abstract class CommonController<T, TId, TListModel> : CommonController
        where T : PersistentObjectWithTypedId<TId>, new()
        where TListModel : ListViewModel<T>, new()
    {
        /// <summary>
        /// Acción de lista normal de entidades
        /// </summary>
        /// <param name="listInfo">Información de la lista.</param>
        /// <returns>Una vista de la lista con los parámetros especificados.</returns>
        [IsVisible]
        [RequiresPermission("View")]
        public virtual ActionResult List(ListInfo listInfo)
        {
            var model = new TListModel
                            {
                                ListInfo = listInfo
                            };

            model.Filter = this.BindFilter();

            this.OnList(model);

            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        this.ApplyFilter(model);
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            this.OnOrderAndPaginationItems(model);

            // Igual podría estar en GetListResult
            if (this.ActionToRedirect != null)
            {
                return View(this.ActionToRedirect, model);
            }

            model.ButtonActions = this.GetButtonActions();
            model.DropDownActions = this.GetDropDownActions();
            model.LeftTabsActions = this.GetListLeftTabs(model);
            model.RigthTabsActions = this.GetListRightTabs(model);
            model.RelatedActions = this.GetListRelatedActions(model);

            model.PageInfo = this.GetListPageInfo(model);

            return this.GetListResult(model);
        }

        public virtual void ApplyFilter(TListModel model)
        {
            model.Items = model.Filter.Apply(model.Items);
        }

        private void OnOrderAndPaginationItems(TListModel model)
        {
            //Este metodo se usa para evitar que se pagine el listado cuando se va a exportar el listado.

            if (model.Export)
            {
                if (model is NhListViewModel<T>)
                {
                    var nhmodel = model as NhListViewModel<T>;

                    if (nhmodel.QueryItems !=null)
                    {
                        nhmodel.QueryItems.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

                        model = (nhmodel as ListViewModel<T>) as TListModel;
                    }
                }
                else
                {
                    model.Items = model.Items.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);
                }
            }
            else
            {
                OrderAndPaginationItems(model);
            }

        }

        public virtual void OrderAndPaginationItems(TListModel model)
        {            
            model.Items = model.Items.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);
        }

        /// <summary>
        /// Función que resetea el filtro de los listados.
        /// </summary>
        /// <param name="model">The model.</param>
        [RequiresPermission("View")]
        public ActionResult ResetFilter(TListModel model)
        {
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            model.Filter = BindFilter();

            if (model.Filter != null)
            {
                var sessionFilterName = model.Filter.GetType().Name;

                session.SetValue(sessionFilterName, null);
            }

            if (model.Render)
            {
                return GetResetRenderFilterResult(model);
            }

            return GetResetFilterResult(model);
        }


        /// <summary>
        /// Función que resetea el filtro de los listados.
        /// </summary>
        /// <param name="model">The model.</param>
        [RequiresPermission("Delete")]
        public ActionResult MultipleDelete(TListModel model)
        {
            var msgError = string.Empty;
            var msgType = string.Empty;

            var error = this.OnMultipleDelete(model, ref msgError, ref msgType);

            if (error)
            {
                if (string.IsNullOrEmpty(msgType))
                {
                    msgType = MessageType.Error;
                }

                TempData[msgType] = msgError;
            }
            else
            {
                TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");
            }


            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToAction("List", model.GetListRouteValues());
        }

        /// <summary>
        /// Llamado dentro de la acción List. Debe completarse porque aquí se carga la información en los
        /// listados para luego aplicar los filtros.
        /// </summary>
        /// <param name="model">The model.</param>
        protected virtual ActionResult GetResetFilterResult(TListModel model)
        {
            var routeValues = model.GetListRouteValues();

            routeValues.Add("pageSize", model.Filter.PageSize);

            return RedirectToAction("List", routeValues);
        }

        /// <summary>
        /// Llamado dentro de la acción List. Debe completarse porque aquí se carga la información en los renderizados de
        /// listados para luego aplicar los filtros.
        /// </summary>
        /// <param name="model">The model.</param>
        protected virtual ActionResult GetResetRenderFilterResult(TListModel model)
        {
            var routeValues = model.GetListRouteValues();

            routeValues.Add("pageSize", model.Filter.PageSize);

            return RedirectToAction("RenderList", routeValues);
        }

        /// <summary>
        /// Llamado dentro de la acción List. Debe completarse porque aquí se carga la información en los
        /// listados para luego aplicar los filtros.
        /// </summary>
        /// <param name="model">The model.</param>
        protected abstract void OnList(TListModel model);

        /// <summary>
        /// Llamado dentro de la acción MultipleDelete. Debe completarse porque aquí se borran los items seleccionados
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="message">Error message</param>
        /// <param name="messageType">Type message </param>
        protected virtual bool OnMultipleDelete(TListModel model, ref string message, ref string messageType)
        {
            return false;
        }
       
        /// <summary>
        /// Carga los datos del filtro a partir de lo que se recoge en el formulario de filtro.
        /// </summary>
        /// <returns>Devuelve el filtro para aplicar o null si no hay filtro.</returns>
        protected abstract IViewFilter<T> BindFilter();

        /// <summary>
        /// Obtiene las acciones de los botones de la lista.
        /// </summary>
        /// <returns>Listado de acciones múltiples.</returns>
        protected abstract IList<ListAction> GetButtonActions();

        /// <summary>
        /// Obtiene los elementos del combo de acciones de la lista.
        /// </summary>
        /// <returns>Listado de acciones múltiples.</returns>
        protected abstract IList<ListAction> GetDropDownActions();

        /// <summary>
        /// Obtiene las acciones relacionadas con el listado de entidades.
        /// </summary>
        /// <returns>Listado de acciones relacionadas.</returns>
        protected virtual IList<RelatedActionsGroup> GetListRelatedActions(TListModel model)
        {
            var actions = this.GetCommonListAction();

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        /// <summary>
        /// Establece las pestañas de la derecha de un listado
        /// </summary>
        protected abstract IList<RelatedAction> GetListRightTabs(TListModel model);


        /// <summary>
        /// Establece las pestañas de la izquierda de un listado
        /// </summary>
        protected abstract IList<RelatedAction> GetListLeftTabs(TListModel model);

        /// <summary>
        /// Establece la información de los listados. Se sobrescribe en el caso de tener un listado dentro de una pestaña.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected virtual PageInfo GetListPageInfo(TListModel model)
        {
            return null;
        }

        /// <summary>
        /// Obtiene el resultado de la lista. Se sobreescribe en el caso de que haya varios formatos de
        /// resultados.
        /// </summary>
        /// <param name="model">El modelo a pasar a la vista.</param>
        /// <returns>Resultado de una acción.</returns>
        protected virtual ActionResult GetListResult(TListModel model)
        {
            return View("List", model);
        }

        /// <summary>
        /// Crea las acciones relacionadas comunes en los listados. Imprimir, exportar a csv,xml y pdf
        /// <seealso  cref="GetCommonListAction(List{string})"/>
        /// </summary>
        /// <returns></returns>
        public virtual IList<RelatedAction> GetCommonListAction()
        {
            return GetCommonListAction(new List<string>());
        }

        /// <summary>
        /// Crea las acciones relacionadas comunes en los listados. Imprimir, exportar a csv,xml y pdf
        /// </summary>
        /// <param name="excludeFormatResults"> Listado de resultados a excluir <see cref="ListFormat"/> </param>
        /// <returns></returns>
        public virtual IList<RelatedAction> GetCommonListAction(List<string> excludeFormatResults)
        {
            if (excludeFormatResults == null)
            {
                throw new ArgumentNullException(nameof(excludeFormatResults));
            }

            var actions = new List<RelatedAction>();            

            RelatedAction action;

            if (this.CanCreateCommonListAction(excludeFormatResults, ListFormat.Print, this.Resource("Core, Print"), "print", out action))
            {
                actions.Add(action);
            }

            if (this.CanCreateCommonListAction(excludeFormatResults, ListFormat.Pdf, this.Resource("Core, ExportPdf"), "exportpdf", out action))
            {
                actions.Add(action);
            }

            if (this.CanCreateCommonListAction(excludeFormatResults, ListFormat.Csv, this.Resource("Core, ExportCsv"), "exportcsv", out action))
            {
                actions.Add(action);
            }

            if (this.CanCreateCommonListAction(excludeFormatResults, ListFormat.Xml, this.Resource("Core, ExportXml"), "exportXml", out action))
            {
                actions.Add(action);
            }
            return actions;
        }

        private bool CanCreateCommonListAction(List<string> excludeFormatResults, string format, string label, string icon, out  RelatedAction action)
        {
            action = null;
            var isExcludedFormat = excludeFormatResults.Contains(format);

            var parameters = this.Request.ToRouteValueDictionary();

            if (!isExcludedFormat)
            {
                if (!parameters.ContainsKey("format"))
                {
                    parameters.Add("format", format);
                }

               //Si contiene parámetros con valores True,False deja solo el True para evitar errores
               var paramTf = parameters.Where(x => x.Value.Equals("true,false")).Select(x=>x.Key) ;
               for (var i = 0; i < paramTf.Count(); i++)
                    parameters[paramTf.ElementAt(i)] = "true";
               
                action = new RelatedAction(label, Url.Action("List", parameters), new { rel = "external" }, icon);
            }

            return !isExcludedFormat;
        }
    }

    /// <summary>
    /// Nuevo CommonController.
    /// </summary>
    /// <typeparam name="T">Tipo de la entidad que se maneja</typeparam>
    /// <typeparam name="TId">Tipo del id de la entidad manejada</typeparam>
    /// <typeparam name="TListModel">Tipo del modelo de lista</typeparam>
    /// <typeparam name="TFormModel">Tipo del modelo de formulario</typeparam>

    public abstract class CommonController<T, TId, TListModel, TFormModel> : CommonController<T, TId, TListModel>
        where T : PersistentObjectWithTypedId<TId>, new()
        where TListModel : ListViewModel<T>, new()
        where TFormModel : FormViewModel<T, TId>, new()
    {
        private Func<T, StaticContent> _entityToValidatePermissions;

        protected void SetEntityToValidatePermissions(Func<T, StaticContent> entityToValidatePermissions)
        {
            _entityToValidatePermissions = entityToValidatePermissions;
        }

        /// <summary>
        /// Muestra el modelo especificado
        /// </summary>
        /// <param name="model">El modelo. Típicamente solamente tendrá especificado el Id.</param>
        /// <returns>Una vista del modelo.</returns>
        [IsVisible]
        [RequiresPermission("View")]
        public virtual ActionResult Show(TFormModel model)
        {
            model.Item = this.LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(T), !string.IsNullOrEmpty(model.Code) ? model.Code : model.Id.ToString());
            }

            this.ValidateRecycleBin(model.Item);

            this.CheckPermission(model.Item, ContentPermissionType.View);

            this.LoadFormModelData(model);

            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);
            model.RelatedActions = this.GetFormRelatedActions(model);
            model.ButtonActions = this.GetFormActions(model);
            model.CancelAction = this.GetCancelAction(model);

            this.OnShow(model);

            model.PageInfo = this.GetPageInfo(model);


            return View("View", model);
        }

        /// <summary>
        /// Acción que se llama para crear una entidad
        /// </summary>
        /// <returns>Muestra la vista de edición con un modelo predeterminado.</returns>
        [IsVisible]
        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [RequiresPermission("New")]
        public virtual ActionResult New()
        {
            var model = new TFormModel { Item = new T() };

            this.LoadFormModelData(model);

            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);
            model.PageInfo = this.GetPageInfo(model);

            this.OnNew(model);                        

            if (!string.IsNullOrEmpty(model.ActionToRedirect))
            {
                return Redirect(model.ActionToRedirect);
            }

            return View("Edit", model);
        }

        /// <summary>
        /// Edita el modelo especificado.
        /// </summary>
        /// <param name="model">El modelo. Típicamente solamente tendrá especificado el Id.</param>
        /// <returns>Una vista de edición del modelo correspondiente a la Id.</returns>
        [IsVisible]
        [AcceptVerbs("GET")]
        [RequiresPermission("Edit")]
        public virtual ActionResult Edit(TFormModel model)
        {
            model.Item = this.LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(T), !string.IsNullOrEmpty(model.Code) ? model.Code : model.Id.ToString());
            }

            this.ValidateRecycleBin(model.Item);

            this.CheckPermission(model.Item, ContentPermissionType.Edit);
            
            this.LoadFormModelData(model);
            
            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);
            model.RelatedActions = this.GetFormRelatedActions(model);
            model.ButtonActions = this.GetFormActions(model);
            model.CancelAction = this.GetCancelAction(model);

            this.OnEdit(model);

            model.PageInfo = this.GetPageInfo(model);

            return View("Edit", model);
        }

        /// <summary>
        /// Acción que se llama para guardar una nueva tarea
        /// </summary>
        /// <returns></returns>
        [IsVisible]
        [AcceptVerbs("POST")]
        [RequiresPermission("New")]
        public virtual ActionResult SaveNew(TFormModel model)
        {          
            if (!model.IsNew())
            {
                TempData[MessageType.Error] = this.Resource("Messages, DeniedPermission");
                return this.RedirectToAction("Authorization", "Errors", new { area = string.Empty });
            }
            return this.Save(model);
        }

        /// <summary>
        /// Acción que almacena el elemento especificado. Se usa tanto para nuevo como para editar, con la
        /// diferencia de que uno tendrá Id y el otro no.
        /// </summary>
        /// <param name="model">El modelo con los datos del fomulario.</param>
        /// <returns></returns>
        [ExceptionHandler(typeof(HttpAntiForgeryException))]
        [ActionName("Save"), AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public virtual ActionResult Save(TFormModel model)
        {
            T item;

            if (model.IsNew())
            {
                item = new T();
            }
            else
            {
                item = this.LoadItem(model);

                var result = this.ValidateLastUpdate(model, item);

                if (!result)
                {
                    TempData[MessageType.Error] = this.Resource("Messages, WasModified");
                    var redireccion = HttpContext.Request.UrlReferrer;
                    model.Item = item;
                    return Redirect(string.Format("{0}", redireccion));
                }
            }

            model.Validate(this);

            var friendlyItem = item as IHasFriendlyUrl;

            if (friendlyItem != null)
            {
                model.ValidateFriendlyUrl(this, item);
            }

            var errormessage = "";

            if (ModelState.IsValid)
            {
                try
                {
                    model.UpdateItem(item);

                    this.OnSave(model, item);

                    if (!TempData.Any())
                    {
                        TempData[MessageType.Success] = model.IsNew()
                                              ? this.Resource("Messages, NewOK")
                                              : this.Resource("Messages, EditOK");
                    }                    

                    model.Item = item;

                    if (!string.IsNullOrEmpty(model.ActionToRedirect))
                    {
                        return Redirect(model.ActionToRedirect);
                    }

                    return RedirectToAction("Edit", model.GetFormRouteValues());
                }
                catch (InvalidContentCodeGenerationException e)
                {
                    errormessage = e.Message;
                }
            }

            List<KeyValuePair<string, string>> emptyMetadataMsg = new List<KeyValuePair<string, string>>();

            //agregamos los errores de la lista
            if (this.ModelState.Any())
            {
                foreach (var state in this.ModelState.Where(x=> x.Value.Errors.Any()))
                {
                    foreach (var error in state.Value.Errors)
                    {
                        emptyMetadataMsg.Add(new KeyValuePair<string, string>(state.Key, error.ErrorMessage));
                        errormessage = errormessage + "<br>" + error.ErrorMessage;   
                    }
                }
            }

            var properties = item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var entityName = GetPropertyValue(properties, item, "EntityDiscriminator");

            if (entityName != null && !model.IsNew())
            {
                if (entityName.ToString().ToLower() == "document" || entityName.ToString().ToLower() == "casefolder" || entityName.ToString().ToLower() == "folder")
                {
                    if (emptyMetadataMsg.All(m => m.Value.ToLower().StartsWith("el campo es obligatorio") && m.Key.ToLower().Contains("field")))
                    {
                        model.UpdateItem(item);

                        this.OnSave(model, item);
                    }
                }

            }
          


            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas") + (string.IsNullOrWhiteSpace(errormessage) ? "" : " : " + errormessage);

            this.LoadFormModelData(model);

            model.PageInfo = this.GetPageInfo(model);
            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);
            if (!model.IsNew())
            {
                model.Item = item;
                model.RelatedActions = this.GetFormRelatedActions(model);
            }
            

            if (model.IsQuickNew)
            {
                return View("QuickNew", model);
            }

            return View("Edit", model);
        }


        private object GetPropertyValue(PropertyInfo[] properties, object item, string propertyName)
        {
            var property = properties.FirstOrDefault(x => x.Name == propertyName);

            if (property != null)
            {
                return property.GetValue(item, null);
            }

            return null;
        }


        /// <summary>
        /// Elimina la entidad especificada.
        /// </summary>
        /// <param name="model">El modelo. Típicamente solamente tendrá especificado el Id.</param>
        /// <returns>El listado de entidades.</returns>
        [RequiresPermission("Delete")]
        public virtual ActionResult Delete(TFormModel model)
        {
            var item = this.LoadItem(model);

            if (item == null)
            {
                throw new ResourceNotFoundException(typeof(T), model.Id);
            }

            this.CheckPermission(item, ContentPermissionType.Delete);

            this.OnDelete(model, item);

            if (ViewData.ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(model.ActionToRedirect))
                {
                    return Redirect(model.ActionToRedirect);
                }

                return RedirectToAction("List", model.GetListRouteValues());
            }

            TempData[MessageType.Error] = "La entidad no se puede borrar";

            model.Item = item;

            return RedirectToAction("Show", model.GetFormRouteValues());
        }

        /// <summary>
        /// Carga el item con los datos básicos especificados.
        /// </summary>
        /// <param name="model">The model. Debería tener por lo menos el Id establecido.</param>
        /// <returns>Una objeto del tipo de la entidad manejada.</returns>
        protected abstract T LoadItem(TFormModel model);

        /// <summary>
        /// Carga los datos necesarios para mostrar el formulario de vista o edición.
        /// </summary>
        /// <param name="model">El modelo a completar.</param>
        protected abstract void LoadFormModelData(TFormModel model);

        /// <summary>
        /// Llamado dentro de la acción New. En general puede estar en blanco salvo que se necesite
        /// precargar datos del elemento específicos como valores por defecto.
        /// </summary>
        /// <param name="model">El modelo nuevo.</param>
        protected abstract void OnNew(TFormModel model);

        /// <summary>
        /// Llamado dentro de la acción Edit. En general puede estar en blanco salvo que haya que realizar
        /// alguna operación específica al editar una entidad.
        /// </summary>
        /// <param name="model">El modelo a editar.</param>
        protected abstract void OnEdit(TFormModel model);

        /// <summary>
        /// Llamado dentro de la acción Save. No debe dejarse en blanco ya que es el único punto donde se
        /// puede persistir el objeto creado/editado. Generalmente contendrá una llamada al servicio para
        /// hacer un Save de la entidad, como mínimo.
        /// </summary>
        /// <param name="model">El modelo cargado.</param>
        /// <param name="item">La entidad a guardar.</param>
        protected abstract void OnSave(TFormModel model, T item);

        /// <summary>
        /// Llamado dentro de la acción Delete. No debe dejarse en blanco y contendrá los métodos específicos
        /// para eliminar la entidad indicada, típicamente una llamada al método Delete del servicio.
        /// </summary>
        /// <param name="model">El modelo cargado.</param>
        /// <param name="item">La entidad a eliminar.</param>
        protected abstract void OnDelete(TFormModel model, T item);

        /// <summary>
        /// Llamado dentro de la acción Show. Puede dejarse en blanco si no hay nada especial que cargar
        /// a la hora de mostrar la entidad.
        /// </summary>
        /// <param name="model">The model.</param>
        protected abstract void OnShow(TFormModel model);

        protected virtual PageInfo GetPageInfo(TFormModel model)
        {
            return null;
        }
        
        protected virtual bool ValidateLastUpdate(TFormModel model, T item)
        {
            return true;
        }

        /// <summary>
        /// Obtiene las acciones que aparecen al pie del formulario.
        /// </summary>
        /// <param name="model">El modelo, para recoger el Id.</param>
        /// <returns>Listado de acciones.</returns>
        protected abstract IList<ListAction> GetFormActions(TFormModel model);

        /// <summary>
        /// Obtiene la accion de cancelar del formulario.
        /// </summary>
        /// <returns>Acción de cancelar.</returns>
        protected abstract ListAction GetCancelAction(TFormModel model);

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected abstract IList<RelatedAction> GetFormRightTabs(TFormModel model);

        /// <summary>
        /// Establece las pestañas de la izquierda de una ficha
        /// </summary>
        protected abstract IList<RelatedAction> GetFormLeftTabs(TFormModel model);

        /// <summary>
        /// Obtiene las acciones relacionadas con la entidad.
        /// </summary>
        /// <returns>Listado de acciones relacionadas.</returns>
        protected abstract IList<RelatedActionsGroup> GetFormRelatedActions(TFormModel model);

        /// <summary>
        /// Comprueba los permisos de acceso de un usuario a un contenido estático concreto.
        /// 
        /// Si no se tienen permisos se lanza una excepción UnauthorizedContentException que se puede
        /// capturar en un controlador con el atributo HandleUnauthorizedContent.
        /// </summary>
        /// <param name="item">Elemento a comprobar el acceso</param>
        /// <param name="permission">Código del permiso a comprobar</param>
        /// <returns></returns>
        [NonAction]
        protected void CheckPermission(T item, ContentPermissionType permission)
        {
            var hasAccess = this.CheckCustomPermissions(item, permission);
            var msnException = "Messages, UnauthorizedContent_Documents";

            if (item.GetType().Name == "CaseFolder")
            {
                msnException = "Messages, UnauthorizedContent_CaseFolders";
            }

            if (!hasAccess)
            {
                AuditService.RegisterAccessDenied(this.User, item as INode, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource(msnException));
            }

            StaticContent content;
            if(_entityToValidatePermissions!=null)
            {
                content = _entityToValidatePermissions(item);
            }
            else
            {
                content = item as StaticContent;
            }
           
            if (content == null)
            {
                var contentPermission = item as StaticContentPermission;
                if (contentPermission != null)
                {
                    content = contentPermission.StaticContent;
                }

                if (content == null)
                {
                    return;
                }
                
            }

            hasAccess = this.AuthorizationService.CheckStaticAccess(permission.ToString(), this.User, content ,out bool IsAuthor);

            if (!hasAccess && IsAuthor)
            {
                AuditService.RegisterAccessDenied(this.User, content, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                msnException = "Messages, UnauthorizedContent_User";
                throw new UnauthorizedContentException(this.Resource(msnException));
            }else if (!hasAccess)
            {
                AuditService.RegisterAccessDenied(this.User, content, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource(msnException));
            }


        }

        [NonAction]
        protected virtual bool CheckCustomPermissions(T item, ContentPermissionType permission)
        {
            if (permission == ContentPermissionType.View)
            {
                return true;
            }

            // Comprobamos si la entidad es protegible
            var itemProtected = item as IProtected;

            if (itemProtected != null)
            {
                if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
                {
                    return true;
                }

                if (permission == ContentPermissionType.Edit || permission == ContentPermissionType.Delete)
                {
                    return !itemProtected.IsProtected;
                }
            }
            return true;
        }

        protected virtual bool ValidateRecycleBin(T item)
        {
            var content = item as StaticContent;
            if (GlobalSettings.Current.UseRecycleBin && content != null && content.IsRemoved)
            {
                throw new UnauthorizedContentException(this.Resource("Messages, DeletedContent"));
            }
            else
            {
                return true;
            }
        }

        protected HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }
    }
}