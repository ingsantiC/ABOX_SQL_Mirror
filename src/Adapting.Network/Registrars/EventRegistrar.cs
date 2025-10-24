namespace Adapting.Network.Registrars
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Web;

    using Adapting.Core.Web.Helpers;

    using Common.Attributes;
    using Common.Configuration;
    using Common.Events;
    using Common.Messaging;
    using Core.Application;
    using Core.Banners;
    using Core.Contents;
    using Core.Forms;
    using Core.Membership;
    using Core.Metadata;
    using Core.Portal;
    using Core.Tasks;
    using Core.Web.Settings;
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;
    using Services;
    using Controllers;

    [Registrar]
    public class EventRegistrar : IRegistrar
    {
        public void Register()
        {
            UserService.DeletingUserValidation += UserService_DeletingUserValidation;
            UserService.BeforeDeletingUser += UserService_BeforeDeletingUser;
            UserService.AfterSavingUser += UserService_AfterSavingUser;

            UserService.BeforeDeletingRole += UserService_BeforeDeletingRole;

            UserService.DeletingOrganizationValidation += UserService_DeletingOrganizationValidation;
            UserService.BeforeDeletingOrganization += UserService_BeforeDeletingOrganization;
            UserService.AfterSavingOrganization += UserService_AfterSavingOrganization;

            UserService.DeletingUserTypeValidation += UserService_DeletingUserTypeValidation;
            UserService.DeletingOrganizationTypeValidation += UserService_DeletingOrganizationTypeValidation;

            UserService.DeletingContactValidation += UserService_DeletingContactValidation;

            WorkflowService.BeforeDeletingWorkflow += WorkflowService_BeforeDeletingWorkflow;

            CustomFieldService.BeforeDeletingField += CustomFieldService_BeforeDeletingField;
            CustomFieldService.BeforeDeletingSchema += CustomFieldService_BeforeDeletingSchema;
            CustomFieldService.DeletingSchemaValidation += CustomFieldService_DeletingSchemaValidation;

            FileService.DeletingDownloadFileCategoryValidation += FileService_DeletingDownloadFileCategoryValidation;
            FileService.DeletingDownloadFileValidation += FileService_DeletingDownloadFileValidation;

            ConfigurationController.AfterConfigurationUpdate += ConfigurationController_AfterConfigurationUpdate;

            SiteService.BeforeDeletingMenu += SiteService_BeforeDeletingMenu;
            SiteService.BeforeDeletingMenuEntry += SiteService_BeforeDeletingMenuEntry;

            FormService.BeforeDeletingFormField += FormService_BeforeDeletingFormField;
        }

        internal void FormService_BeforeDeletingFormField(object sender, DeleteEventArgs e)
        {
            var formField = sender as FormField;

            var formService = ServiceLocator.Current.GetInstance<IFormService>();

            if (formField != null)
            {
                // Reordenamos los campos posteriores
                var formFields = formService.FindAllFormFieldByForm(formField.Form).Where(x => x.Position > formField.Position);

                foreach (var ff in formFields)
                {
                    ff.Position--;
                    formService.SaveFormField(ff);
                }
            }
        }

        internal void SiteService_BeforeDeletingMenuEntry(object sender, DeleteEventArgs e)
        {
            var menuEntry = sender as MenuEntry;
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

            if (menuEntry != null)
            {
                siteService.DeleteFriendlyUrls(menuEntry);
            }
        }


        internal void SiteService_BeforeDeletingMenu(object sender, DeleteEventArgs e)
        {
            var menu = sender as Menu;
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

            if (menu != null)
            {
                // Reordenamos los menús posteriores
                var menus = siteService.GetMenusBySiteView(menu.SiteView).Where(x => x.Position > menu.Position);

                foreach (var m in menus)
                {
                    m.Position--;
                    siteService.UpdateMenu(m);
                }

                //Desvinculamos la entrada de menu raíz del menú
                var rootEntry = menu.RootEntry;
                menu.RootEntry = null;
                siteService.UpdateMenu(menu);

                //Borramos la ruta amigable:
                siteService.DeleteFriendlyUrls(rootEntry);

                var menusEntries = siteService.FindAllMenuEntriesByParent(rootEntry);

                foreach (var menuEntry in menusEntries)
                {
                    var menusEntriesN2 = siteService.FindAllMenuEntriesByParent(menuEntry);

                    foreach (var menuEntryN2 in menusEntriesN2)
                    {
                        var menusEntriesN3 = siteService.FindAllMenuEntriesByParent(menuEntryN2);

                        foreach (var menuEntryN3 in menusEntriesN3)
                        {
                            //Borramos la ruta amigable:
                            siteService.DeleteFriendlyUrls(menuEntryN3);
                        }

                        //Borramos la ruta amigable:
                        siteService.DeleteFriendlyUrls(menuEntryN2);
                    }

                    //Borramos la ruta amigable:
                    siteService.DeleteFriendlyUrls(menuEntry);
                }

                // Borramos la entrada de menu raíz
                siteService.DeleteMenuEntry(rootEntry);
            }
        }


        internal void FileService_DeletingDownloadFileValidation(object sender, DeleteEventArgs e)
        {
            var downloadFile = sender as DownloadFile;

            if (downloadFile != null)
            {
                var bannerService = ServiceLocator.Current.GetInstance<IBannerService>();

                var banners = bannerService.FindAllBannersByFile(downloadFile);

                if (banners.Count() > 0)
                {
                    e.Message = string.Format("{1} {0}, {2}", downloadFile.Name, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteImage"), HttpContext.GetGlobalResourceObject("Messages", "BelongsToBanner"));
                    e.Cancel = true;
                }
            }
        }

        internal void FileService_DeletingDownloadFileCategoryValidation(object sender, DeleteEventArgs e)
        {
            var category = sender as StaticContentCategory;
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if (category != null)
            {
                var downloads = category.GetContents<DownloadFile>();

                if (downloads.Count > 0)
                {
                    e.Message = string.Format("{1} {0},{2}", category.Title.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteCategory"), HttpContext.GetGlobalResourceObject("Messages", "IsRelatedFiles"));
                    e.Cancel = true;

                    return;
                }

                // Si es una categoría raíz
                if (category.Parent == null)
                {
                    e.Message = string.Format("{1} {0}.", category.Title.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteRootCategory"));
                    e.Cancel = true;

                    return;
                }

                if (!authorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.Current.User, category))
                {
                    e.Message = string.Format("{1} {0}", category.Title.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotAuthorizedDelete"));
                    e.Cancel = true;
                }
            }
        }

        internal void WorkflowService_BeforeDeletingWorkflow(object sender, DeleteEventArgs e)
        {
            var workflow = sender as Workflow;

            if (workflow != null)
            {
                var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

                var entitytypes = customFieldService.FindAllEntitiesTypesByWorkflow(workflow);

                // Desvinculamos el workflow de los tipos asociados)
                foreach (var entityType in entitytypes)
                {
                    entityType.Workflow = null;

                    customFieldService.SaveEntityType(entityType);
                }
            }
        }

        internal void UserService_DeletingUserValidation(object sender, DeleteEventArgs e)
        {
            var user = sender as User;

            if (user != null && (user.UserName == "super" || user.UserName == "partner" || user.UserName == "admin"))
            {
                e.Message = string.Format("{1} {0} {2}.", user.UserName, HttpContext.GetGlobalResourceObject("Messages", "TheUser"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedProtected"));
                e.Cancel = true;
            }
        }

        internal void UserService_BeforeDeletingUser(object sender, DeleteEventArgs e)
        {
            var user = sender as User;

            if (user == null) return;

            var searchService = ServiceLocator.Current.GetInstance<ISearchService>();
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var taskService = ServiceLocator.Current.GetInstance<ITaskService>();

            //Borramos las búsquedas que tenga asociadas el usuario
            var searchs = searchService.FindAllSavedSearchesByUser(user);

            foreach (var search in searchs)
            {
                searchService.DeleteSavedSearch(search);
            }

            //Borramos los logs que tenga asociado el usuario
            var auditService = ServiceLocator.Current.GetInstance<IAuditService>();

            var staticContentLogs = auditService.FindAllStaticContentLogsByUser(user);

            foreach (var staticContentLog in staticContentLogs)
            {
                auditService.DeleteStaticContentLog(staticContentLog);
            }

            //Rol asociado
            var roleId = string.Format("u{0}", user.Id);

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            // PERMISOS DE CONTENIDOS: esto no debería pasar nunca, pues a un usuario no se le asignan permisos, 
            // se asignan a su rol oculto, pero ha ocurrido en algunos clientes,
            // posiblemente xq se han asignado mal permisos desde algún plugin
            authorizationService.DeletePermissionCache(user.Content);

            var userRole = userService.GetRole(roleId);

            if (userRole != null)
            {
                // Borramos caché del rol
                authorizationService.DeletePermissionCache(userRole);

                // PERMISOS DE ACCIONES: borramos si tiene asignados permisos de acciones
                authorizationService.DeleteAllActionPermissions(userRole);

                authorizationService.DeleteAllStaticPermissionsByRole(userRole);

                //Borramos las tareas que tenga el rol asociado al usuario
                var roleTasks = taskService.FindAllTasksByRole(userRole);

                foreach (var roleTask in roleTasks)
                {
                    if (roleTask.Roles.Count > 1)
                    {
                        roleTask.Roles.Remove(userRole);
                        taskService.SaveTask(roleTask);
                    }
                    else
                    {
                        taskService.DeleteTask(roleTask);
                    }
                }

                //Borramos su rol asociado
                userService.DeleteRole(userRole);

                user.Roles.Clear();
            }
        }

        internal void UserService_AfterSavingUser(object sender, SaveEventArgs e)
        {
            var user = sender as User;

            if (user == null) return;

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var roleId = string.Format("u{0}", user.Id);

            var userRole = userService.GetRole(roleId);

            if (userRole != null && userRole.Name != user.FullName)
            {
                userRole.Name = user.FullName;
                userService.UpdateRole(userRole);
            }
        }

        internal void UserService_BeforeDeletingRole(object sender, DeleteEventArgs e)
        {
            var role = sender as Role;

            if (role == null) return;

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();
            var searchService = ServiceLocator.Current.GetInstance<ISearchService>();

            authorizationService.DeleteAllStaticPermissionsByRole(role);

            // Borramos caché del rol
            authorizationService.DeletePermissionCache(role);

            // Quitamos roles de la edición de búsquedas guardadas
            var savedSearchesWithEditPermission = searchService.FindAllSavedSearches().Where(x => x.EditRoles.Contains(role)).ToList().Where(x => x.IsSearch()).ToList();

            foreach (var savedSearch in savedSearchesWithEditPermission)
            {
                savedSearch.EditRoles.Remove(role);

                searchService.SaveSavedSearch(savedSearch);
            }

            // Quitamos roles de ver de búsquedas guardadas
            var savedSearchesWithViewPermission = searchService.FindAllSavedSearches().Where(x => x.ViewRoles.Contains(role)).ToList().Where(x => x.IsSearch()).ToList();

            foreach (var savedSearch in savedSearchesWithViewPermission)
            {
                savedSearch.ViewRoles.Remove(role);

                searchService.SaveSavedSearch(savedSearch);
            }

            // Quitamos roles de los sitios web
            var siteViews = siteService.FindSiteViewByRole(role);

            foreach (var siteView in siteViews)
            {
                siteView.Roles.Remove(role);

                siteService.SaveSiteView(siteView);
            }
        }

        internal void UserService_DeletingOrganizationValidation(object sender, DeleteEventArgs e)
        {
            var organization = sender as Organization;

            if (organization == null)
            {
                e.Cancel = true;

                return;
            }

            if (organization.Code == Organization.RootCode)
            {
                e.Message = HttpContext.GetGlobalResourceObject("Messages", "NotDeleteRootOrganization").ToString();
                e.Cancel = true;

                return;
            }

            if (organization.Children.Count > 0)
            {
                e.Message = string.Format("{1} {0} {2}.", organization.Name, HttpContext.GetGlobalResourceObject("Messages", "TheOrganization"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedDaughtersOrganizations"));
                e.Cancel = true;

                return;
            }

            if (organization.Users.Count > 0)
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();

                var hiddenrole = userService.GetRole("o" + organization.Id);

                foreach (var user in organization.Users)
                {
                    user.Organizations.Remove(organization);
                    if (hiddenrole != null)
                    {
                        if (user.Roles.Contains(hiddenrole))
                        {
                            user.Roles.Remove(hiddenrole);
                        }
                    }
                    userService.SaveUser(user);
                }
            }
        }

        internal void UserService_BeforeDeletingOrganization(object sender, DeleteEventArgs e)
        {
            var organization = sender as Organization;

            if (organization == null) return;

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var roleId = string.Format("o{0}", organization.Id);

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            // PERMISOS DE CONTENIDOS: esto no debería pasar nunca, pues a una organización no se le asignan permisos, 
            // se asignan a su rol oculto, pero ha ocurrido en algunas implantaciones,            
            // posiblemente xq se han asignado mal permisos desde algún plugin
            authorizationService.DeletePermissionCache(organization.Content);

            var organizationRole = userService.GetRole(roleId);

            if (organizationRole != null)
            {
                // PERMISOS DE ACCIONES: borramos si tiene asignados permisos de acciones
                authorizationService.DeleteAllActionPermissions(organizationRole);

                authorizationService.DeleteAllStaticPermissionsByRole(organizationRole);

                // Borramos caché del rol
                authorizationService.DeletePermissionCache(organizationRole);

                //Borramos las tareas que tenga el rol asociado a la organización
                var taskService = ServiceLocator.Current.GetInstance<ITaskService>();

                var roleTasks = taskService.FindAllTasksByRole(organizationRole);

                foreach (var roleTask in roleTasks)
                {
                    if (roleTask.Roles.Count > 1)
                    {
                        roleTask.Roles.Remove(organizationRole);
                        taskService.SaveTask(roleTask);
                    }
                    else
                    {
                        taskService.DeleteTask(roleTask);
                    }
                }

                userService.DeleteRole(organizationRole);

                organization.Roles.Clear();
            }
        }

        internal void UserService_AfterSavingOrganization(object sender, SaveEventArgs e)
        {
            var organization = sender as Organization;

            if (organization != null)
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();

                var roleId = string.Format("o{0}", organization.Id);

                var organizationRole = userService.GetRole(roleId);

                if (organizationRole != null && organizationRole.Name != organization.Name)
                {
                    organizationRole.Name = organization.Name;
                    userService.UpdateRole(organizationRole);
                }
            }
        }

        internal void UserService_DeletingUserTypeValidation(object sender, DeleteEventArgs e)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            // No permitimos borrar los tipos de usuarios que tengan usuarios o esquemas de metadatos asociados
            var userType = sender as UserType;
            if (userType == null) return;


            if (userType.Schemas.Count > 0)
            {
                e.Message = string.Format("{1} {0} {2}.", userType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "TheUserType"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedAssociatedUsers"));
                e.Cancel = true;

                return;
            }

            var users = from u in userService.FindAllUsers()
                        where u.UserType == userType
                        select u;

            if (users.Count() > 0)
            {
                e.Message = string.Format("{1} {0} {2}", userType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "TheUserType"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedAssociatedUsers"));
                e.Cancel = true;
            }

            if (userType.Roles.Any())
            {
                e.Message = string.Format("{1} {0} {2}", userType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "TheUserType"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedRolesAssociated"));
                e.Cancel = true;
            }

        }

        internal void UserService_DeletingOrganizationTypeValidation(object sender, DeleteEventArgs e)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            // No permitimos borrar los tipos de organizaciones que tengan organizaciones o esquemas de metadatos asociados
            var organizationType = sender as OrganizationType;
            if (organizationType != null)
            {
                if (organizationType.Schemas.Count > 0)
                {
                    e.Message = string.Format("{1} {0} {2}.", organizationType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "TheOrganizationType"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedSchemas"));
                    e.Cancel = true;

                    return;
                }

                var organizations = from o in userService.FindAllOrganizations()
                                    where o.OrganizationType == organizationType
                                    select o;

                if (organizations.Count() > 0)
                {
                    e.Message = string.Format("{1} {0} {2}.", organizationType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "TheOrganizationType"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedAssociatedOrganizations"));
                    e.Cancel = true;
                }
            }
        }

        internal void CustomFieldService_BeforeDeletingField(object sender, DeleteEventArgs e)
        {
            var field = sender as Field;

            // No permitimos eliminar los campos de un esquema protegido
            if (field != null && (field.Schema.IsProtected))
            {
                e.Message = string.Format("{1} {0} {2}.", field.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "TheField"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedSchemas"));
                e.Cancel = true;
            }
        }

        internal void CustomFieldService_DeletingSchemaValidation(object sender, DeleteEventArgs e)
        {
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            var schema = sender as Schema;

            if (schema != null)
            {
                if (schema.IsProtected)
                {
                    e.Cancel = true;
                    e.Message = string.Format("{1} {0} {2}.", schema.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteSchema"), HttpContext.GetGlobalResourceObject("Messages", "NotDeleteRootOrganization"));
                    return;
                }

                // No permitimos borrar si tiene tipos vinculados
                var linkedTypes = customFieldService.FindAllEntitiesTypesBySchema(schema);

                if (linkedTypes.Count() > 0)
                {
                    e.Cancel = true;
                    e.Message = string.Format(" {1} {0} {2}.", schema.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteSchema"), HttpContext.GetGlobalResourceObject("Messages", "AssociatedSomeType"));
                }
            }
        }

        internal void CustomFieldService_BeforeDeletingSchema(object sender, DeleteEventArgs e)
        {
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            var schema = sender as Schema;

            if (schema != null)
            {
                DeleteDependencies(schema);

                // Reordenamos los campos posteriores
                var schemas = customFieldService.FindSchemasByEntityName(schema.Entity).Where(x => x.Position > schema.Position);

                foreach (var s in schemas)
                {
                    s.Position--;
                    customFieldService.SaveSchema(s);
                }
            }
        }

        internal void ConfigurationController_AfterConfigurationUpdate(object sender, System.EventArgs e)
        {
            GlobalSettings.Current.UpdateSettings();


            var messagingService = ServiceLocator.Current.GetInstance<IMessagingService>();

            if (messagingService != null)
            {
                messagingService.ResetConfiguration();
            }


            // Validamos que no se hayan quedado usuarios sin ninguna cultura de las indicadas en configuración
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var aboxCultures = GlobalSettings.Current.AvailableCultures;

            var users = userService.FindAllUsers();

            foreach (string culture in aboxCultures)
            {
                users = users.Where(u => u.DefaultLanguage != culture);
            }

            // users contendrá a los usuarios cuya cultura no está especificada en configuración            
            foreach (var user in users)
            {
                user.DefaultLanguage = aboxCultures[0];
                userService.UpdateUser(user);
            }

            // TODO :: habría que reiniciar sesión para que se reiniciara el idioma del usuario actual que hay en el contexto (puede que no esté en configuración)
        }


        private static void DeleteDependencies(Schema schema)
        {
            var entityTypes = schema.Types.ToList();

            // Desvinculamos el esquema de los tipos
            foreach (var entityType in entityTypes)
            {
                entityType.RemoveSchema(schema);
            }
        }

        internal void UserService_DeletingContactValidation(object sender, DeleteEventArgs e)
        {
            var contact = sender as Contact;

            if (contact != null)
            {
                if (contact.Code == Contact.RootCode)
                {
                    e.Cancel = true;
                    e.Message = string.Format("{1} {0} {2}.", contact.Name, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteRootContact"), HttpContext.GetGlobalResourceObject("Messages", "ProtectedContact"));

                    return;
                }
            }
        }
    }
}
