namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Events;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Attributes;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Web.Settings;
    using Models.Membership;
    using Common.Exceptions;
    using System.IO;
    using Adapting.Core.Metadata;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using MvcContrib.Pagination;
    using Adapting.Common.Data;
    using NHibernate.Burrow;
    using Adapting.Common.NH;
    using Adapting.Core.Application;

    [Area("Network")]
    [ManagesEntity("Organization")]
    public class OrganizationsController : CommonController<Organization, Guid, OrganizationListViewModel, OrganizationFormViewModel>
    {
        public IUserService UserService { get; set; }

        public IContentService ContentsService { get; set; }

        private ICustomFieldService _customFieldService;
        private ICustomFieldService CustomFieldService
        {
            get { return _customFieldService ?? ServiceLocator.Current.GetInstance<ICustomFieldService>(); }
        }

        public IRepository<EventLog> EventLogRepository { get; set; }

        [RequiresPermission("Edit")]
        public ActionResult EditOrganizationType(OrganizationFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(User), model.Id);
            }

            LoadFormModelData(model);

            model.PageInfo = new PageInfo
            {
                Title = string.Format("{0} : {1}",
                this.Resource("Core, ChangeEntity", new object[] { this.Resource("Core, OrganizationType").ToLower() }),
                model.Item.Name)
            };

            TempData[MessageType.Warning] = this.Resource("Messages, ChangeOrganizationTypeWarning");

            return View("ChangeCurrentOrganizationType", model);
        }


        [RequiresPermission("")]
        public ActionResult AllowEditTrdUpdateChildren(Guid id)
        {
            try
            {
                Organization organization = UserService.GetOrganization(id);
                Guid trdVersionId = organization.Content.TrdVersionId;
                UpdateContentWithTrdVersion(organization, trdVersionId);
                var oldAllowEditTrd = organization.AllowEditTrd;

                TempData[MessageType.Success] = this.Resource("Core, AllowEditTrdUpdateChildrenOk");

                if (!TempData.ContainsKey(MessageType.Error))
                {
                    var actionName = this.Resource("core, AllowEditTrdUpdateChildren");
                    var newAllowEditTrd = $"True|{actionName}|{id}";

                    var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                    var docTitle = organization.Name.ToString();
                    if (docTitle.Length > 255)
                    {
                        docTitle = docTitle.Substring(0, 255);
                    }

                    // Guardamos manualmente el log de auditoría
                    var eventLog = new EventLog
                    {
                        Action = EventAction.Update,
                        Date = DateTime.Now.ToUniversalTime(),
                        Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null ? HttpContext.Request.UserHostAddress : "127.0.0.1",
                        Target = organization.GetType().FullName,
                        TargetName = docTitle,
                        TargetId = organization.Id,
                        Module = "Core",
                        UserName = userName,
                        Description = string.Empty,
                        Parameters = new XmlData(string.Format("<data><item><name>AllowEditTrd</name><type>System.String</type><value>{0}</value><oldValue>{1}</oldValue></item></data>", newAllowEditTrd, oldAllowEditTrd))
                    };

                    EventLogRepository.SaveOrUpdate(eventLog);
                }
            }
            catch (Exception e)
            {

                TempData[MessageType.Error] = e.Message;
            }



            return RedirectToAction("Show", "Organizations", new { Id = id });
        }

        [RequiresPermission("")]
        public ActionResult DoNotAllowEditTrdUpdateChildren(Guid id)
        {
            try
            {
                Organization organization = UserService.GetOrganization(id);
                Guid trdVersionId = organization.Content.TrdVersionId;
                UpdateContentWithTrdVersion(organization, trdVersionId, true);
                var oldAllowEditTrd = organization.AllowEditTrd;

                TempData[MessageType.Success] = this.Resource("Core, AllowEditTrdUpdateChildrenOk");

                if (!TempData.ContainsKey(MessageType.Error))
                {
                    var actionName = this.Resource("core, DoNotAllowEditTrdUpdateChildren");
                    var newAllowEditTrd = $"False|{actionName}|{id}";

                    var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                    var docTitle = organization.Name.ToString();
                    if (docTitle.Length > 255)
                    {
                        docTitle = docTitle.Substring(0, 255);
                    }

                    // Guardamos manualmente el log de auditoría
                    var eventLog = new EventLog
                    {
                        Action = EventAction.Update,
                        Date = DateTime.Now.ToUniversalTime(),
                        Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null ? HttpContext.Request.UserHostAddress : "127.0.0.1",
                        Target = organization.GetType().FullName,
                        TargetName = docTitle,
                        TargetId = organization.Id,
                        Module = "core",
                        UserName = userName,
                        Description = string.Empty,
                        Parameters = new XmlData(string.Format("<data><item><name>AllowEditTrd</name><type>System.String</type><value>{0}</value><oldValue>{1}</oldValue></item></data>", newAllowEditTrd, oldAllowEditTrd))
                    };

                    EventLogRepository.SaveOrUpdate(eventLog);
                }

            }
            catch (Exception e)
            {

                TempData[MessageType.Error] = e.Message;
            }



            return RedirectToAction("Show", "Organizations", new { Id = id });
        }


        public void UpdateContentWithTrdVersion(Organization org, Guid trdVersion, bool removeStartTrdVersion = false)
        {
            if (trdVersion == Guid.Empty)
                throw new NullReferenceException("No se puede editar la BD debido a que la versión de TRD es null");

            var versionLabelTrd = sendq($"SELECT top(1) VersionLabel FROM TrdVersions WHERE Id='{trdVersion}'").List<string>();
            if (!versionLabelTrd.Any())
            {
                throw new NullReferenceException($"No existe una versionde trd con ese Guid {trdVersion}");
            }

            var actionName = removeStartTrdVersion ? this.Resource("core, DoNotAllowEditTrdUpdateChildren") : this.Resource("core, AllowEditTrdUpdateChildren");
            string versionLabel = versionLabelTrd.FirstOrDefault();
            var sufijo = $"{versionLabel}.";
            var orgId = org.Id;

            var executedSteps = new HashSet<string>();

            void ExecuteStep(string stepName, Action action)
            {
                if (executedSteps.Contains(stepName))
                {
                    return;
                }
                bool success = false;
                int retries = 1;

                while (!success && retries > 0)
                {
                    try
                    {
                        action();
                        executedSteps.Add(stepName);
                        success = true;
                    }
                    catch (Exception ex)
                    {
                        retries--;
                        if (retries == 0)
                        {
                            TempData[MessageType.Error] = $"Error persistente en '{stepName}': {ex.Message}";
                        }
                    }
                }
            }

            ExecuteStep("Organizations", () =>
            {
                string sql = string.Empty;
                if (removeStartTrdVersion)
                {
                    sql = @"
                            WITH RecursiveOrganizations AS (
                                SELECT Id
                                FROM Organizations
                                WHERE Id = :parentId

                                UNION ALL

                                SELECT o.Id
                                FROM Organizations o
                                INNER JOIN RecursiveOrganizations ro ON o.parentId = ro.Id
                            )
                            UPDATE o
                            SET 
                                   o.Code = CASE 
                                             WHEN o.Code LIKE :sufijo + '%' THEN STUFF(o.Code, 1, LEN(:sufijo), '')
                                             ELSE o.Code 
                                           END,
                               o.Name = CASE 
                                        WHEN o.Name LIKE :sufijo + '%' THEN STUFF(o.Name, 1, LEN(:sufijo), '')
                                             ELSE o.Name 
                                           END,
                                AllowEditTrd = 'False|' + CAST(:actionName AS VARCHAR(200)) + '|' + CAST(:parentId AS VARCHAR(40))
                            FROM Organizations o
                            INNER JOIN RecursiveOrganizations ro ON o.Id = ro.Id
                            WHERE o.Code NOT LIKE 'root%';";
                }
                else
                {
                    sql = @"WITH RecursiveOrganizations AS (
                                SELECT Id
                                FROM Organizations
                                WHERE Id = :parentId

                                UNION ALL

                                SELECT o.Id
                                FROM Organizations o
                                INNER JOIN RecursiveOrganizations ro ON o.parentId = ro.Id
                            )
                            UPDATE o
                            SET 
                                Code = :sufijo + Code,
                                Name = :sufijo + Name,
                                AllowEditTrd = 'True|' + CAST(:actionName AS VARCHAR(200)) + '|' + CAST(:parentId AS VARCHAR(40))
                            FROM Organizations o
                            INNER JOIN RecursiveOrganizations ro ON o.Id = ro.Id
                            WHERE o.Code NOT LIKE 'root%'";
                }

                var session = new BurrowFramework().GetSession(typeof(Organization));
                session.CreateSQLQuery(sql)
                    .SetParameter("sufijo", sufijo)
                    .SetParameter("parentId", orgId)
                    .SetParameter("actionName", actionName)
                    .ExecuteUpdate();
                session.Flush();
            });


            ExecuteStep("StaticContentsFromOrganizations", () =>
            {
                string sql = string.Empty;
                if (removeStartTrdVersion)
                {
                        sql = @"
                        WITH RecursiveOrganizations AS (
                            SELECT Id, ContentId
                            FROM Organizations
                            WHERE Id = :parentId

                            UNION ALL

                            SELECT o.Id, o.ContentId
                            FROM Organizations o
                            INNER JOIN RecursiveOrganizations ro ON o.parentId = ro.Id
                        )
                        UPDATE sc
                        SET 
                            sc.Code = CASE 
                                WHEN sc.Code LIKE :sufijo + '%' THEN STUFF(sc.Code, 1, LEN(:sufijo), '')
                                ELSE sc.Code 
                            END,
                            sc.Name = CASE 
                            WHEN sc.Name LIKE :sufijo + '%' THEN STUFF(sc.Name, 1, LEN(:sufijo), '')
                                    ELSE sc.Name 
                                END
                        FROM StaticContents sc
                        INNER JOIN RecursiveOrganizations ro ON sc.Id = ro.ContentId
                        INNER JOIN Organizations o ON o.Id = ro.Id
                        WHERE sc.Code NOT LIKE 'root%';";
                }
                else
                {
                    sql = @"
                     WITH RecursiveOrganizations AS (
                        SELECT Id, ContentId
                        FROM Organizations
                        WHERE Id = :parentId

                        UNION ALL

                        SELECT o.Id, o.ContentId
                        FROM Organizations o
                        INNER JOIN RecursiveOrganizations ro ON o.parentId = ro.Id
                    )
                    UPDATE sc
                    SET 
                        sc.Code = :sufijo + sc.Code,
                        sc.Name = :sufijo + sc.Name
                    FROM StaticContents sc
                    INNER JOIN RecursiveOrganizations ro ON sc.Id = ro.ContentId
                    INNER JOIN Organizations o ON o.Id = ro.Id
                    WHERE sc.Code NOT LIKE 'root%'";
                }

                var session = new BurrowFramework().GetSession(typeof(StaticContent));
                session.CreateSQLQuery(sql)
                    .SetParameter("sufijo", sufijo)
                    .SetParameter("parentId", orgId)
                    .ExecuteUpdate();
                session.Flush();
            });

        }

        private static IQuery sendq(string querystring)
        {
            var bf = CreateSession();
            var session = (bf.GetSession());
            IQuery query = session.CreateSQLQuery(querystring);
            return query;
        }
        private static BurrowFramework CreateSession()
        {
            var burrowFramework = new BurrowFramework();

            if (!burrowFramework.WorkSpaceIsReady)
            {
                burrowFramework.InitWorkSpace();
            }

            return burrowFramework;
        }


        protected override Organization LoadItem(OrganizationFormViewModel model)
        {
            Organization organization;

            if (!string.IsNullOrEmpty(model.Code))
            {
                organization = UserService.GetOrganization(model.Code);
                model.Id = organization.Id;
            }
            else
            {
                organization = UserService.GetOrganization(model.Id);
            }

            return organization;
        }

        protected override void LoadFormModelData(OrganizationFormViewModel model)
        {
            var result = ValueProvider.GetValue("parentId");

            if (result != null && result.ToString() != "0")
            {
                Guid parentTypeId;

                if (Guid.TryParse(result.AttemptedValue, out parentTypeId) && parentTypeId != model.Item.Id)
                {
                    model.Item.Parent = UserService.GetOrganization(parentTypeId);
                }
            }

            model.OrganizationTypes = UserService.FindAllOrganizationTypes().ToList();

            model.OrganizationGroups = UserService.FindAllOrganizationGroups();

            model.RootOrganization = UserService.GetOrganization(Organization.RootCode);
        }

        protected override void OnNew(OrganizationFormViewModel model)
        {
            if (!GlobalSettings.Current.HasOrganizationTypes || model.OrganizationTypes.Count() == 1)
            {
                model.Item.OrganizationType = model.OrganizationTypes.FirstOrDefault(x => x.Code == OrganizationType.RootCode);
            }
            else
            {
                // En el paso 1 del alta se selecciona el tipo de organización
                var organizationType = ValueProvider.GetValue("organizationType");

                if (organizationType != null)
                {
                    var organizationTypeId = new Guid(organizationType.AttemptedValue);

                    model.Item.OrganizationType = UserService.GetOrganizationType(organizationTypeId);
                }
            }

            //Y hay que recoger la organización padre
            var parentResult = ValueProvider.GetValue("parentId");

            if (parentResult != null)
            {
                Guid parentId;

                if (Guid.TryParse(parentResult.AttemptedValue, out parentId))
                {
                    model.Item.Parent = UserService.GetOrganization(parentId);
                }
            }
            else
            {
                model.Item.Parent = UserService.GetOrganization(Organization.RootCode);
            }

            model.IsCodeEditable = UserService.IsOrganizationCodeEditable();

            if (model.IsCodeEditable)
            {
                model.Item.Code = UserService.GenerateOrganizationCode(model.Item.Parent, model.Item.OrganizationType, false);
            }
            else 
            {
                model.Item.Code = this.Resource("Messages, PendingToAssign");
            }
            
        }

        [IsVisible]
        [AcceptVerbs("GET")]
        [RequiresPermission("New")]
        public ActionResult NewOrganizationWithParentAndTypeByDefault(OrganizationFormViewModel model)
        {
            LoadFormModelData(model);

            model.RigthTabsActions = GetFormRightTabs(model);
            model.LeftTabsActions = GetFormLeftTabs(model);
            model.PageInfo = GetPageInfo(model);

            var organizationTypeCode = ValueProvider.GetValue("organizationTypeCode");

            if (organizationTypeCode != null)
            {
                if (!string.IsNullOrEmpty(organizationTypeCode.AttemptedValue))
                {
                    var allOrganizationsType = UserService.FindAllOrganizationTypes().ToList();
                    model.Item.OrganizationType = allOrganizationsType.FirstOrDefault(x => x.Code == organizationTypeCode.AttemptedValue);

                }
            }
            else
            {
                var allOrganizationsType = UserService.FindAllOrganizationTypes().ToList();
                model.Item.OrganizationType = allOrganizationsType.FirstOrDefault(x => x.Code == OrganizationType.RootCode);
            }

            var parentCode = ValueProvider.GetValue("parentCode");

            if (parentCode != null)
            {
                if (!string.IsNullOrEmpty(parentCode.AttemptedValue))
                {
                    model.Item.Parent = UserService.GetOrganization(parentCode.AttemptedValue);
                }
            }
            else
            {
                model.Item.Parent = UserService.GetOrganization(Organization.RootCode);
            }

            model.Item.Code = model.Item.Parent != null ? model.Item.OrganizationType != null ? UserService.GenerateOrganizationCode(model.Item.Parent, model.Item.OrganizationType) : UserService.GenerateOrganizationCode(model.Item.Parent) : model.Item.OrganizationType != null ? UserService.GenerateOrganizationCode(model.Item.OrganizationType) : UserService.GenerateOrganizationCode();

            if (!string.IsNullOrEmpty(model.ActionToRedirect))
            {
                return Redirect(model.ActionToRedirect);
            }

            return View("Edit", model);
        }

        protected override void OnEdit(OrganizationFormViewModel model)
        {
            model.HiddenSave = false;
            var user = UserService.GetUser(HttpContext.User.Identity.Name);
            if (user != null)
            {
                if (user.UserType.IsPassive)
                {
                    model.HiddenSave = true;
                }
            }
            
        }

        protected override void OnSave(OrganizationFormViewModel model, Organization item)
        {
            //Se modifica a mano porque sino no se actualizaría al actualizar sólo los metadatos
            item.DateModified = DateTime.Now.ToUniversalTime();

            CustomFieldHelper.SaveCustomFields(item.Content, Request, model.Files, CustomFieldService);

            // Actualiza usuarios que pertenecen a la organización
            UserService.UpdateOrganizationUsers(item, model.Item.Users, model.IsNew());

            if (model.IsNew())
            {
                // Si el usuario no ha modificado el código en el alta, volvemos a calcularlo (evitamos posibles problemas de concurrencia y ademas se llama al generador con commit = true)
                if ((string.IsNullOrEmpty(model.GeneratedCode) || item.Code == model.GeneratedCode) || string.IsNullOrEmpty(item.Code))
                {
                    var newCodeFound = false;
                    var count = 0;

                    while (!newCodeFound && count < 6)
                    {
                        item.Code = UserService.GenerateOrganizationCode(model.Item.Parent, model.Item.OrganizationType, true);
                        newCodeFound = ContentsService.CountContentsByCode(item.Code) <= 0;

                        count++;
                    }

                    //Si el código existe en Abox genera un error
                    if (!newCodeFound)
                    {
                        throw new InvalidContentCodeGenerationException("Se ha producido un problema en el código propuesto, intente guardar nuevamente.");
                    }
                }
                else if (UserService.OrganizationCount(item.Code) > 0)
                {
                    throw new InvalidContentCodeGenerationException("El codigo ingresado ya existe.");
                }
                else
                {
                    //Para ningún caso.
                }

                item.Content.Code = item.Code + "_content";

                if (GlobalSettings.Current.HasOrganizationsHierarchy)
                {
                    item.Content.Parent = item.Parent.Content;
                }
            }

            

            //Actualizamos jerarquía de organizaciones
            if (item.Parent != null)
            {
                item.Parent.AddChildren(item);
            }

            UserService.SaveOrganization(item);

            if (item.Parent != null)
            {
                UserService.SaveOrganization(item.Parent);
            }

            // Actualizamos la relación inversa (Grupo de organización -> organizaciones)
            foreach (var organizationGroup in model.Item.OrganizationGroups)
            {
                if (!organizationGroup.Organizations.Contains(model.Item))
                {
                    organizationGroup.Organizations.Add(model.Item);
                    UserService.UpdateOrganizationGroup(organizationGroup);
                }
            }
        }

        protected override void OnDelete(OrganizationFormViewModel model, Organization item)
        {
            try
            {
                UserService.DeleteOrganization(item);
                TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(OrganizationFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(OrganizationFormViewModel model)
        {
            var buttonActions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Organization_Edit" }))
            {
                buttonActions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code }));
                buttonActions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            }

            return buttonActions;
        }

        protected override ListAction GetCancelAction(OrganizationFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(OrganizationFormViewModel model)
        {
            var listActions = new List<RelatedAction>();

            listActions.Add(new RelatedAction(this.Resource("Document, History"), this.Url.Action("Show", "OrganizationsHistory", new { Id = model.Id, version = "" }), new { Id = "UserHistory" }, string.Empty));

            return listActions;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(OrganizationFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(OrganizationFormViewModel model)
        {
            var actions = new List<RelatedAction>
                              {
                                  new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print"),
                                  new RelatedAction(this.Resource("Core, NewEntity", this.Resource("Core, User")), Url.Action("New", "Users", new { area = "Network", hOrganizations = model.Id}), "newUser"),
                                  new RelatedAction(this.Resource("Core, NewEntity", this.Resource("Core, OrganizationGroup")), this.Url.Action("New","OrganizationGroups",new {Id=model.Item.Id}),"newOrganizationGroup"),
                                  new RelatedAction(this.Resource("Core, ChangeEntity", new object[] { this.Resource("Core, OrganizationType").ToLower() }),
                                      this.Url.Action("EditOrganizationType","Organizations",new {Id=model.Item.Id}),"doctype")
                                  //new RelatedAction(this.Resource("Document, CreateFolderHierarchy"), this.Url.Action("CreateFoldersForOrganizatios", "Folders", new { area = "Document", organizationId = model.Id }),new {Class="CreateFolder"}, "folder_small")                                  
                                
                                
            };

            if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.Admin) || HttpContext.User.IsInRole(Role.Archivist))
            {
                actions.Add(new RelatedAction(this.Resource("Core, AllowEditTrdUpdateChildren"), this.Url.Action("AllowEditTrdUpdateChildren", "Organizations", new { area = "Network", id = model.Id}), this.Resource("Core, ImageAllowEditTrdUpdateChildren")));
                actions.Add(new RelatedAction(this.Resource("Core, DoNotAllowEditTrdUpdateChildren"), this.Url.Action("DoNotAllowEditTrdUpdateChildren", "Organizations", new { area = "Network", id = model.Id}), this.Resource("Core, ImageDoNotAllowEditTrdUpdateChildren")));
            }
            // Punto de extensión para añadir nuevas acciones
            ContentsService.BeforeShowFormRelatedActionsEvent(model.Item, new FormActionsEventArgs { Actions = actions, Controller = this });

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ExportToXml()
        {
            var organizations = new List<Organization>();

            organizations.BindCheckBoxList("Ids_check", ValueProvider, x => UserService.GetOrganization(x), this);

            var model = new OrganizationListViewModel
            {
                ListInfo = new ListInfo { Format = ListFormat.Xml },
                Items = organizations
            };

            return GetListResult(model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleEnable()
        {
            var organizations = new List<Organization>();

            organizations.BindCheckBoxList("Ids_check", ValueProvider, x => UserService.GetOrganization(x), this);

             try
            {
                foreach (var org in organizations.Where(x=> !x.Enabled))
                {
                    org.Enabled = true;
                    UserService.SaveOrganization(org);
                }

                TempData[MessageType.Success] = this.Resource("Messages,EnableOrganizations");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("Organizations/List");
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDisable()
        {
            var organizations = new List<Organization>();

            organizations.BindCheckBoxList("Ids_check", ValueProvider, x => UserService.GetOrganization(x), this);

            try
            {
                foreach (var org in organizations.Where(x => x.Enabled))
                {
                    org.Enabled = false;
                    UserService.SaveOrganization(org);
                }

                TempData[MessageType.Success] = this.Resource("Messages,DisableOrganizations");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("Organizations/List");
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var organizations = new List<Organization>();

            organizations.BindCheckBoxList("Ids_check", ValueProvider, x => UserService.GetOrganization(x), this);

            try
            {
                foreach (var org in organizations)
                {
                    UserService.DeleteOrganization(org);
                }

                TempData[MessageType.Success] = this.Resource("Messages,DeleteOK");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("Organizations/List");
        }


        [RequiresPermission("Edit")]
        public ActionResult ChangeCurrentOrganizationType(OrganizationFormViewModel model)
        {
            var organization = LoadItem(model);

            if (organization == null)
            {
                throw new ResourceNotFoundException(typeof(Organization), model.Id);
            }

            model.PageInfo = new PageInfo
            {
                Title = string.Format("{0} : {1}",
                this.Resource("Core, ChangeEntity", new object[] { this.Resource("Core, OrganizationType").ToLower() }),
                model.Item.Name)
            };

            var isValidAction = true;

            if (model.Item.OrganizationType == null)
            {
                TempData[MessageType.Error] = this.Resource("Messages, PleaseSelectEntity", new object[] { this.Resource("Core, OrganizationType").ToLower() });

                isValidAction = false;
            }


            if (organization.OrganizationType == model.Item.OrganizationType)
            {
                TempData[MessageType.Error] = this.Resource("Messages, PleaseSelectAnEntityDiferentToCurrent", new object[] { this.Resource("Core, OrganizationType").ToLower() });

                isValidAction = false;
            }

            if (!isValidAction)
            {
                model.Item = organization;
                LoadFormModelData(model);

                return View("ChangeCurrentOrganizationType", model);
            }

            UserService.ChangeOrganizationType(organization, model.Item.OrganizationType);
            TempData[MessageType.Success] = this.Resource("Messages, ChangeEntityOk", new object[] { this.Resource("Core, OrganizationType").ToLower() });

            return RedirectToAction("Show", new { Id = model.Id });
        }


        /// <summary>
        /// Recarga la página al cambiar el tipo actual a uno descendiente para recargar los metadatos del nuevo tipo
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [RequiresPermission("Edit")]
        public ActionResult ChangeOrganizationType(OrganizationFormViewModel model)
        {
            LoadFormModelData(model);
            model.Code = model.Item.Code = model.Item.Parent != null ? model.Item.OrganizationType != null ? UserService.GenerateOrganizationCode(model.Item.Parent, model.Item.OrganizationType, false) : UserService.GenerateOrganizationCode(model.Item.Parent) : model.Item.OrganizationType != null ? UserService.GenerateOrganizationCode(model.Item.OrganizationType) : UserService.GenerateOrganizationCode();

            return View("Edit", model);
        }

        protected override ActionResult GetListResult(OrganizationListViewModel model)
        {
            var title = this.Resource("Core, OrganizationsList");

            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id", "Content", "Reason", "Schemas", "AclCacheHierarchies" };

                int result = model.ListInfo.PageSize - (model.ListInfo.Page - 1);

                return model.QueryItems != null ? new CsvResult(model.QueryItems.List<Organization>().Skip(model.ListInfo.Page - 1).Take(result), excludedCsvProperties) : new CsvResult(model.Items.ToList(), excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                int result = model.ListInfo.PageSize - (model.ListInfo.Page - 1);
                var orglist = new XmlResult<Organization>(model.QueryItems.List<Organization>().Skip(model.ListInfo.Page - 1).Take(result));

                var a = orglist.XmlToString();
                MemoryStream stream = new MemoryStream();
                StreamWriter writer = new StreamWriter(stream);
                writer.Write(orglist.XmlToString());
                writer.Flush();
                stream.Position = 0;
                byte[] byteArray = stream.ToArray();
                // Send the XML file to the web browser for download.
                Response.Clear();
                Response.AppendHeader("Content-Disposition", "filename=Organizations.xml");
                Response.AppendHeader("Content-Length", byteArray.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(byteArray);
                return null;
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"DateCreated", this.Resource("Core, DateCreated")},
                                             {"DateModified", this.Resource("Core, DateModified")}
                                         };

                int result = model.ListInfo.PageSize - (model.ListInfo.Page - 1);
                return model.QueryItems != null ? new PdfResult(model.QueryItems.List<Organization>().Skip(model.ListInfo.Page - 1).Take(result), title, properties) : new PdfResult(model.Items.ToList(), title, properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"DateModified", this.Resource("Core, DateModified")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                int result = model.ListInfo.PageSize - (model.ListInfo.Page - 1);
                return model.QueryItems != null ? new PrintPreviewResult(model.QueryItems.List<Organization>().Skip(model.ListInfo.Page - 1).Take(result), title, printProperties) : new PrintPreviewResult(model.Items.ToList(), title, printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        protected override PageInfo GetPageInfo(OrganizationFormViewModel model)
        {
            return new PageInfo
                       {
                           Title = model.Item.Id == Guid.Empty
                                       ?
                                           string.Format("{0} : {1}", this.Resource("Core, Organization"), this.Resource("Core, New"))
                                       :
                                           string.Format("{0},{1}", this.Resource("Core, Organization"), model.Item.Name),
                           Header = this.Resource("Core, Network"),
                           SubHeader = this.Resource("Core, Organization")
                       };
        }

        [RequiresPermission("View")]
        public ActionResult ShowPopupOrganizations(OrganizationPopupViewModel model, ListInfo listInfo)
        {
            if (!model.LabelName.IsNullOrEmpty() && model.LabelName.Contains("SpecificMetadata"))
            {
                LoadBasicData(model, listInfo, true);
            }
            else
            {
                LoadBasicData(model, listInfo);
            }

            var rootOrganizations = UserService.FindAllRootOrganizations();

            model.RootParents = new List<Organization>();

            foreach (var rootOrganization in rootOrganizations.OrderBy(x => x.Name))
            {
                model.RootParents.Add(rootOrganization);
            }

            //
            var organizationsListFragViewModel = new OrganizationsListFragViewModel();
            organizationsListFragViewModel.Filter = model.Filter;
            organizationsListFragViewModel.ListInfo = model.ListInfo;
            organizationsListFragViewModel.LabelName = model.LabelName;
            organizationsListFragViewModel.Selected = model.Selected;
            organizationsListFragViewModel.All = model.All;
            organizationsListFragViewModel.SingleResult = model.SingleResult;

            model.OrganizationsListFragViewModel = organizationsListFragViewModel;
            //

            return View("PopupOrganizations", model);
        }

        [RequiresPermission("View")]
        public ActionResult ShowPopupOrganizationsCustom(OrganizationPopupViewModel model, ListInfo listInfo)
        {
            LoadBasicData(model, listInfo);

            Organization organization = null;

            var labelName = model.LabelName;

            if (!string.IsNullOrEmpty(labelName))
            {
                var ids = labelName.TrimStart("organizationIdfield".ToCharArray());
                var pos = ids.IndexOf("_");

                var orgId = pos > -1 ? ids.Substring(0, pos) : string.Empty;

                if (!string.IsNullOrEmpty(orgId) && int.TryParse(orgId, out int idOrg))
                {
                    var userService = ServiceLocator.Current.GetInstance<IUserService>();

                    var fieldOrg = CustomFieldService.GetField(idOrg);

                    if (fieldOrg != null && Guid.TryParse(fieldOrg.MaxValue, out Guid guidId))
                    {
                        var orgSelected = userService.GetOrganization(guidId);
                        organization = orgSelected;
                    }
                }
            }

            model.RootParents = new List<Organization>();

            if (organization != null)
            {
                model.RootParents.Add(organization);
            }
            else
            {
                var rootOrganizations = UserService.FindAllRootOrganizations();

                foreach (var rootOrganization in rootOrganizations.OrderBy(x => x.Name))
                {
                    model.RootParents.Add(rootOrganization);
                }
            }

            //
            var organizationsListFragViewModel = new OrganizationsListFragViewModel();
            organizationsListFragViewModel.Filter = model.Filter;
            organizationsListFragViewModel.ListInfo = model.ListInfo;
            organizationsListFragViewModel.LabelName = model.LabelName;
            organizationsListFragViewModel.Selected = model.Selected;
            organizationsListFragViewModel.All = model.All;
            organizationsListFragViewModel.SingleResult = model.SingleResult;

            model.OrganizationsListFragViewModel = organizationsListFragViewModel;
            //

            return View("PopupOrganizations", model);
        }

        [RequiresPermission("View")]
        public ActionResult ListFrag(OrganizationsListFragViewModel model, ListInfo listInfo)
        {
            LoadBasicData(model, listInfo);

            return PartialView("ListFrag", model);
        }

        private void LoadBasicData(IViewModelWithSelectableItems<Organization> model, ListInfo listInfo, bool isSearch = false)
        {

            IQueryable<Organization> all = null;

            if (isSearch)
            {
                all = UserService.FindAllOrganizations().Where(x => x.Code != Organization.RootCode && ((x.Parent == null) || x.Parent.Enabled));
            }
            else
            {
                var url = HttpContext.Request.UrlReferrer.ToString();

                if (url.Contains("Search/AdvancedSearch") || url.Contains("Core/SavedSearches"))
                    all = UserService.FindAllOrganizations().Where(x => x.Code != Organization.RootCode);
                else
                    all = UserService.FindAllOrganizations().Where(x => x.Code != Organization.RootCode && x.Enabled && ((x.Parent == null) || x.Parent.Enabled));
            }

            model.ListInfo = listInfo;

            if (string.IsNullOrEmpty(model.ListInfo.SortColumn))
            {
                model.ListInfo.SortColumn = "Name";
                model.ListInfo.SortAscending = false;
            }

            model.Filter = BindFilter();
            model.Filter.Validate();

            if (ModelState.IsValid)
            {
                if (model.Filter.IsActive)
                {
                    model.All = model.Filter.Apply(all);
                }
            }
            else
            {
                TempData["error"] = this.Resource("Messages, FilterError");
            }

            if (model.All == null)
            {
                model.All = all;
            }

            model.All = model.All.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

            model.Selected = new List<Organization>();

            foreach (var organizationId in model.SelectedIds.Split(','))
            {
                Guid organizationGuid;

                var organization = Guid.TryParse(organizationId, out organizationGuid)
                    ? this.UserService.GetOrganization(organizationGuid)
                    : this.UserService.GetOrganization(organizationId);

                if (organization != null)
                {
                    model.Selected.Add(organization);
                }
            }
        }

        protected override void OnList(OrganizationListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            var rootOrganizations = UserService.FindAllRootOrganizations();

            model.RootParents = new List<Organization>();

            foreach (var rootOrganization in rootOrganizations.OrderBy(x => x.Name))
            {
                model.RootParents.Add(rootOrganization);
            }

            if (model.Items == null)
            {
                model.Items = new List<Organization>();
            }

            if (!model.Filter.IsActive &&
                model.Filter is OrganizationsFilter organizationFilter && string.IsNullOrEmpty(organizationFilter.State))
            {
                model.QueryItems = UserService.FindAllQueryOverOrganizations().Where(x => x.Code != Organization.RootCode && x.Enabled);
            }
            else
            {
                model.QueryItems = UserService.FindAllQueryOverOrganizations().Where(x => x.Code != Organization.RootCode);
            }

            

        }

        public override void OrderAndPaginationItems(OrganizationListViewModel model)
        {
            if (model.QueryItems != null)
            {
                var total = model.QueryItems.TotalCount();

                model.PagedItems = model.QueryItems.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending)
                    .AsPagination(model.ListInfo.Page, model.ListInfo.PageSize, total);
            }
            else
            {
                base.OrderAndPaginationItems(model);
            }
        }

        public override void ApplyFilter(OrganizationListViewModel model)
        {
            model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
        }

        private IQueryOver<Organization, Organization> ApplyFilterToQueryOver(IViewFilter<Organization> filter, IQueryOver<Organization, Organization> items)
        {
            var organizationFilter = filter as INhViewFilter<Organization>;

            if (organizationFilter != null)
            {
                try
                {
                    items = organizationFilter.Apply(items);

                    var err = ((OrganizationsFilter)organizationFilter).ErrorMessage;
                    if (!err.IsNullOrEmpty()) TempData[MessageType.Error] = this.Resource(err);
                }
                catch (Exception ex)
                {
                    TempData[MessageType.Error] = this.Resource(ex.Message);
                }
            }

            return items;
        }

        protected override IViewFilter<Organization> BindFilter()
        {
            var filter = new OrganizationsFilter();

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

            //if (GlobalSettings.Current.ShowOrganizationsTreeDropDownList && !filter.HideParentOrganization)
            //{
            //    filter.Organizations = UserService.FindAllRootOrganizations();

            //    filter.SelectedParentsOrganizations = new List<Organization>();

            //    if (filter.Parent != null)
            //    {
            //        var parentsOrganizations = UserService.CalculateAllParentsOrganizations(filter.Parent);

            //        foreach (var parent in parentsOrganizations)
            //        {
            //            filter.SelectedParentsOrganizations.Add(parent);
            //        }

            //    }
            //}


            return filter;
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
                           new ListAction("ExportToXml", this.Resource("Core, ExportXml"), new { rel = "external" })
                       };

            // Registro a evento para acciones personalizadas
            ContentsService.BeforeShowListDropDownActionsEvent(typeof(Organization), new ListActionsEventArgs { Actions = actions, Controller = this });

            return actions;
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(OrganizationListViewModel model)
        {
            var actions = this.GetCommonListAction();

            var newUserAction = new RelatedAction(this.Resource("Core, New", this.Resource("Core, User")),
                                                      Url.Action("New", "Users", new { }), string.Empty,
                                                      "newUser");

            actions.Add(newUserAction);

            if (GlobalSettings.Current.HasOrganizationGroups)
            {
                var newOrganizationGroupAction = new RelatedAction(this.Resource("Core, New", this.Resource("Core, OrganizationGroup")),
                                                         Url.Action("New", "OrganizationGroups", new { }), string.Empty,
                                                         "newOrganizationGroup");
                actions.Add(newOrganizationGroupAction);    
            }

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        protected override IList<RelatedAction> GetListRightTabs(OrganizationListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(OrganizationListViewModel model)
        {
            return new List<RelatedAction>();
        }

        [PopupAction]
        [RequiresPermission("View")]
        [Obsolete("Reemplazado por la acción ShowPopupOrganizations")]
        public ActionResult ShowPopupOrganizationSelection(OrganizationFormViewModel model)
        {
            model.Item = LoadItem(model);

            model.RootOrganizations = UserService.FindAllRootOrganizations().OrderBy(x => x.Name).ToList();

            return View("PopupOrganizationSelector", model);
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code)
        {
            return Json(!UserService.ExistOrganization(code));
        }

        [RequiresPermission("View")]
        public JsonResult GetChildOrganizationBrowser(string root, string organizationId, string excludedOrganizationId)
        {
            var result = new List<object>();

            var currentOrganization = new Organization();
            var excludedOrganization = new Organization();

            Guid idOrganization;

            if (Guid.TryParse(organizationId, out idOrganization))
            {
                currentOrganization = UserService.GetOrganization(idOrganization);
            }

            Guid idExcludedOrganization;

            if (Guid.TryParse(excludedOrganizationId, out idExcludedOrganization))
            {
                excludedOrganization = UserService.GetOrganization(idExcludedOrganization);
            }

            Guid rootId;

            if (Guid.TryParse(root, out rootId))
            {
                var organization = UserService.GetOrganization(rootId);

                var subOrganization = UserService.FindOrganizationsByParent(organization);
                
                var childsCount = 0;
                foreach (var childOrganization in subOrganization.OrderBy(x => x.Name))
                {
                    if (excludedOrganization != null && childOrganization.Id == excludedOrganization.Id)
                    {
                        continue;
                    }


                    var numChildren = childOrganization.Children.Count;

                    result.Add(new
                    {
                        text = childOrganization.Name,
                        href =
                    Url.Action("List", "Organizations", new { parentId = childOrganization.Id }),
                        expanded = false,
                        hasChildren = numChildren > 0,
                        id = childOrganization.Id,
                        classes =
                    string.Format("{0} {1} Organization", "tipodoc",
                                  childOrganization == currentOrganization ? "selected" : ""),
                        linked = true
                    }
                        );

                    childsCount++;

                    if (childsCount > GlobalSettings.Current.NumSubfolderOnBrowser)
                    {
                        break;
                    }
                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult GetCode(string parentCode, string organizationTypeCode)
        {
            var parent = UserService.GetOrganization(parentCode);
            var organizationType = UserService.GetOrganizationType(organizationTypeCode);

            if (parent == null || organizationType == null)
            {
                return Json("");
            }

            var code = UserService.GenerateOrganizationCode(parent, organizationType, false);
            return Json(code);
        }
    }
}