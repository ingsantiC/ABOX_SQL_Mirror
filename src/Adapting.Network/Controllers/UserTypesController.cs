namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Models.Membership;
    using Web.Models.Contents;

    [Area("Network")]
    [ManagesEntity("UserType")]
    public class UserTypesController : CommonController<UserType, Guid, UserTypeListViewModel, UserTypeFormViewModel>
    {
        public IUserService UserService { get; set; }

        [RequiresPermission("View")]
        public ActionResult ShowPopupUserTypes(UserTypePopupViewModel model, ListInfo listInfo)
        {
            model.All = UserService.FindAllUserTypes();

            model.Selected = new List<UserType>();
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
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            foreach (var userId in model.SelectedIds.Split(','))
            {
                foreach (var userType in model.All)
                {
                    if (userId == userType.Id.ToString())
                    {
                        model.Selected.Add(userType);
                        break;
                    }
                }
            }

            return View("PopupUserTypes", model);
        }

        protected override void OnList(UserTypeListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            model.Items = UserService.FindAllUserTypes().Where(x => x.Code != UserType.RootCode);

            model.CanNewUserType = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "UserType_New" });
        }

        protected override IViewFilter<UserType> BindFilter()
        {
            var filter = new UserTypeFilter();

            UpdateModel(filter);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected IList<ListAction> GetMetadataButtonActions(string userTypeId)
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDeleteSchemasInType", this.Resource("Core, Remove"), this.Resource("Core, RemoveSchemaAlert"),new {userTypeId = userTypeId})
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }
        
        protected override IList<RelatedAction> GetListRightTabs(UserTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(UserTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override UserType LoadItem(UserTypeFormViewModel model)
        {
            return UserService.GetUserType(model.Id);
        }

        protected override void LoadFormModelData(UserTypeFormViewModel model)
        {
            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        protected override void OnNew(UserTypeFormViewModel model)
        {
            if (!GlobalSettings.Current.HasUserTypes)
            {
                TempData[MessageType.Warning] = this.Resource("Core, DisabledUserTypes");
            }

            model.Item.Code = UserService.GenerateUserTypeCode();
        }

        protected override void OnEdit(UserTypeFormViewModel model)
        {
            model.IsPassivePreviousMode = model.Item.IsPassive;
        }
        
        protected override void OnSave(UserTypeFormViewModel model, UserType item)
        {
            // Si no es un alta...
            if (model.Id != Guid.Empty)
            {
                // Si ha habido un cambio de tipo
                if (model.IsPassivePreviousMode != item.IsPassive)
                {
                    var passiveRole = UserService.GetRole(Role.Passive);

                    if (item.IsPassive)
                    {
                        // Si el tipo era Activo y ahora es Pasivo: asignar el rol pasivo a los usuarios del tipo
                        foreach (var user in item.Users)
                        {
                            user.Roles.Add(passiveRole);

                            UserService.UpdateUser(user);
                        }                        
                    }
                    else
                    {
                        // Si el tipo era Pasivo y ahora es Activo: quitarles el rol pasivo a los usuarios del tipo
                        item.Roles.Remove(passiveRole);

                        foreach (var user in item.Users)
                        {
                            user.Roles.Remove(passiveRole);

                            UserService.UpdateUser(user);
                        }
                    }
                }
            }

            UserService.SaveUserType(item);
        }

        protected override void OnDelete(UserTypeFormViewModel model, UserType item)
        {
            if (item.IsProtected)
            {
                TempData[MessageType.Error] = "No se puede borrar un tipo protegido";

                return;
            }

            try
            {                
                this.UserService.DeleteUserType(item);                

                TempData[MessageType.Success] = "Tipos de usuario borrados con éxito";
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(UserTypeFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(UserTypeFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "UserType_Edit" }))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                }
            }

            return actions;
        }

        protected override ListAction GetCancelAction(UserTypeFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { });
        }

        protected override IList<RelatedAction> GetFormRightTabs(UserTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, MetadataSchemas"),this.Url.Action("ListSchemas","UserTypes", new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                       };
        }

        protected IList<RelatedAction> GetMetadataFormRightTabs(UserTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, MetadataSchemas"),this.Url.Action("List","Schemas", new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                       };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(UserTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, BasicData"),this.Url.Action("Show","UserTypes", new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                       };
        }

        protected IList<RelatedAction> GetMetadataFormLeftTabs(UserTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, BasicData"),this.Url.Action("Show","UserTypes", new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                       };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(UserTypeFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                       {
                           new RelatedAction("Core, Print", "javascript:print();", "print")
                       };

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") } };

        }

        protected override PageInfo GetPageInfo(UserTypeFormViewModel model)
        {
            var title = model.Item.Name == null ? string.Empty : model.Item.Name.SingleString;

            return new PageInfo
            {
                Title = model.IsNew()
                                   ? string.Format("{0} : {1}", this.Resource("Core, UserType"), this.Resource("Core, New"))
                                   : this.Resource("Core, UserType") + "," + model.Item.Name.SingleString,
                Header = this.Resource("Core, UserType") + ": ",
                SubHeader = title
            };
        }

        [RequiresPermission("View")]
        public ActionResult SaveSchemas(UserTypeFormViewModel model, string hSelectedSchemasIds)
        {
            model.Item = LoadItem(model);

            if (!string.IsNullOrEmpty(hSelectedSchemasIds))
            {
                foreach (var selectedSchemaId in hSelectedSchemasIds.Split(','))
                {
                    int schemaId;

                    if (int.TryParse(selectedSchemaId, out schemaId))
                    {
                        var schema = CustomFieldService.GetSchema(schemaId);

                        if (!model.Item.Schemas.Contains(schema))
                        {

                            model.Item.AddSchema(schema);
                        }
                        
                        //Eliminamos el esquema si algún tipo hijo lo tiene. Así el item continua teniendo los metadatos
                        //pero no tiene dos veces el esquema
                        if (model.Item.Children!=null)
                        {
                            foreach (var childrenType in model.Item.Children)
                            {
                                if (childrenType.Schemas.Contains(schema))
                                {
                                    childrenType.Schemas.Remove(schema);
                                    UserService.SaveUserType((UserType)childrenType);
                                }
                            }
                        }
                        
                    }
                }

                UserService.SaveUserType(model.Item);
            }

            return RedirectToAction("ListSchemas", model);
        }


        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteSchemasInType(Guid userTypeId)
        {
            var userType = UserService.GetUserType(userTypeId);

            var schemasToDelete = new List<Schema>();

            schemasToDelete.BindCheckBoxList("ids_check", this.ValueProvider, x => this.CustomFieldService.GetSchema(x), this);

            foreach (var schema in schemasToDelete)
            {
                userType.RemoveSchema(schema);
            }

            UserService.SaveUserType(userType);

            TempData["success"] = this.Resource("Messages, SchemaDeleted");

            return RedirectToAction("ListSchemas", new { Id = userTypeId });
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var userTypes = new List<UserType>();

            userTypes.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.UserService.GetUserType(x), this);

            var error = false;
            var msgError = string.Empty;

            foreach (var userType in userTypes)
            {
                if (!userType.IsProtected)
                {
                    try
                    {
                        this.UserService.DeleteUserType(userType);
                    }
                    catch (OperationNotPossibleException ex)
                    {
                        msgError += ex.Message + "\n";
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
                TempData[MessageType.Success] = "Tipos de usuario borrados con éxito";
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            return RedirectToRoute("UserTypes/List");
        }

        protected override ActionResult GetListResult(UserTypeListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "Id", "Reference", "Reason" };

                return new XmlResult<UserType>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                return new PdfResult(model.Items, "Listado de tipos de usuario", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Core, userTypes"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        /// <summary>
        /// Comprueba si el código del tipo existe en la BD y no es el del tipo q se esta editando
        /// </summary>
        /// <param name="code">Código del tipo a comprobar</param>
        /// <param name="oldCode">Código del tipo que se esta editando</param>
        /// <returns>Resultado de la acción.</returns>
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            // Si el usuario editado ya tenía ese código, no hay problema.
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(true);
                }
            }

            var userType = this.UserService.FindAllUserTypes().Where(x => x.Code == code).ToList();

            return Json(userType.Count == 0);
        }

        /// <summary>
        /// Acción para mostrar la pestaña de esquemas de metadatos
        /// </summary>
        [RequiresPermission("View")]
        public ActionResult ListSchemas(UserTypeFormViewModel model, ListInfo listInfo)
        {
            model.Item = LoadItem(model);
            
            if (model.Item != null)
            {
                model.SchemaViewModel = new SchemaViewModel
                                            {
                                                ListInfo = listInfo,
                                                Schemas = CustomFieldService.FindAllSchemas(model.Item as EntityTypeBase),
                                                OwnSchemas = model.Item.Schemas
                                            };
            }

            model.ButtonActions = this.GetMetadataButtonActions(model.Item.Id.ToString());
            model.RelatedActions = this.GetFormRelatedActions(model);
            model.LeftTabsActions = this.GetMetadataFormLeftTabs(model);
            model.RigthTabsActions = this.GetMetadataFormRightTabs(model);
            model.PageInfo = this.GetPageInfo(model);

            return View("Metadata", model);
        }
    }
}
