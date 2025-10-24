namespace Adapting.Core.Workflow.Actions
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using Contents;
    using Membership;
    using Metadata;
    using Microsoft.Practices.ServiceLocation;
    using System.Linq;
    using System.Reflection;
    using Adapting.Common.Interfaces;
    using Adapting.Common.NH;
    using Adapting.Core.Application;
    using Adapting.Common.Data;
    using System.Data;
    using System.Threading.Tasks;
    using System.Threading;

    [Export(typeof(IWorkflowAction))]
    public class AssignPermissionsAction : IWorkflowAction
    {
        bool _hasFieldCodeParam = false;
        bool _hasPermissionParam = false;
        bool _hasInheritParam = false;
        bool _hasRoleParam = false;
        bool _hasDeleteRoles = false;

        private string _fieldCode = string.Empty;
        private string _permission = string.Empty;
        private bool _inherit;
        private string _role = string.Empty;
        private string _deleteRoles = string.Empty;
        private string _orgType = string.Empty;


        private IDbSession dbSession;
        public IDbSession DbSession
        {
            get { return dbSession ?? (dbSession = new BurrowDbSession()); }
            set { this.dbSession = value; }
        }


        private ICustomFieldService _customFieldService { get; set; }

        private ICustomFieldService CustomFieldService
        {
            get { return _customFieldService ?? ServiceLocator.Current.GetInstance<ICustomFieldService>(); }
        }

        private IUserService _userService { get; set; }

        private IUserService UserService
        {
            get { return _userService ?? ServiceLocator.Current.GetInstance<IUserService>(); }
        }

        private IAuthorizationService _authorizationService { get; set; }

        private IAuthorizationService AuthorizationService
        {
            get { return _authorizationService ?? ServiceLocator.Current.GetInstance<IAuthorizationService>(); }
        }

        private IContentService _contentService { get; set; }

        private IContentService ContentService
        {
            get { return _contentService ?? ServiceLocator.Current.GetInstance<IContentService>(); }
        }

        public IRepository<EventLog> EventLogRepository { get; set; }

        private IEnumerable<Role> GetRoles(string value)
        {
            var roles = new List<Role>();

            if (!string.IsNullOrEmpty(value))
            {
                string[] strings = value.Split(',');

                if (strings.Any(x => x.StartsWith("o_")) && strings.Any(x => x.StartsWith("r_")))
                {
                    var rolesm = strings.Where(x => x.StartsWith("r_"));
                    var organizaciones = strings.Where(x => x.StartsWith("o_"));

                    if (!string.IsNullOrEmpty(_orgType))
                    {
                        IEnumerable<string> filOrg = new string[] { };
                        foreach (var o in organizaciones)
                        {
                            var _o = UserService.GetOrganization(new Guid(o.Substring(2)));
                            if (_o.OrganizationType.Code == _orgType) filOrg = filOrg.Union(new string[] { o });
                        }
                        organizaciones = filOrg;
                    }

                    var firstOrg = UserService.GetOrganization(new Guid(organizaciones.FirstOrDefault().Substring(2)));
                    var posiblesUsers = UserService.FindUsersByOrganization(firstOrg);


                    foreach (var posiblesUser in posiblesUsers)
                    {
                        var ok = true;

                        if (organizaciones.Select(codeOrganizacion => UserService.GetOrganization(new Guid(codeOrganizacion.Substring(2)))).Where(org2 => org2 != firstOrg).Any(org2 => !posiblesUser.Organizations.Contains(org2)))
                        {
                            ok = false;
                        }

                        if (ok)
                        {
                            if (rolesm.Select(codeRol => UserService.GetRole(new Guid(codeRol.Substring(2)))).Any(rol => !posiblesUser.Roles.Contains(rol)))
                            {
                                ok = false;
                            }
                        }
                        if (ok) roles.Add(UserService.GetOrCreateHiddenRoleForUser(posiblesUser));

                    }

                    foreach (string[] split in strings.Select(s => s.Split('_')))
                    {
                        switch (split.FirstOrDefault())
                        {
                            case "u":
                                var us = UserService.GetUser(new Guid(split[1]));
                                roles.Add(UserService.GetOrCreateHiddenRoleForUser(us));
                                break;
                        }
                    }
                }
                else
                {
                    foreach (string[] split in strings.Select(s => s.Split('_')))
                    {
                        switch (split.FirstOrDefault())
                        {
                            case "r":
                                var role = UserService.GetRole(new Guid(split[1]));
                                roles.Add(role);
                                break;
                            case "o":
                                var org = UserService.GetOrganization(new Guid(split[1]));
                                if (!string.IsNullOrEmpty(_orgType) && org.OrganizationType.Code != _orgType) break;
                                roles.Add(UserService.GetOrCreateHiddenRoleForOrganization(org));
                                break;
                            case "u":
                                var us = UserService.GetUser(new Guid(split[1]));
                                roles.Add(UserService.GetOrCreateHiddenRoleForUser(us));
                                break;
                        }
                    }
                }
            }

            return roles;
        }

        private WorkflowResult SetStaticPermissions(IEnumerable<Role> roles, StaticContent staticContent)
        {
            foreach (var role in roles)
            {
                INodePermission staticPermission = AuthorizationService.GetStaticPermissionByNodeAndRole(staticContent, role);
                switch (_permission)
                {
                    case "none": //Si tiene cualquier permiso entonces se los quito todos
                        if (staticPermission == null || staticPermission.ViewPermission || staticPermission.EditPermission || staticPermission.DeletePermission)
                            AuthorizationService.SetStaticPermission(false, false, false, staticContent, role);
                        break;

                    case "access":
                        if (_inherit) //Asigno permisos
                        {
                            //Sólo en caso de que el rol no tenga ningún permiso sobre el contenido, se le asignará el permiso de Ver
                            if (staticPermission == null || (!staticPermission.ViewPermission && !staticPermission.EditPermission && !staticPermission.DeletePermission))
                                AuthorizationService.SetStaticPermission(true, false, false, staticContent, role);
                        }
                        else // Quito permisos y solo asigno o dejo el ver
                        {
                            //Solo cuando no puede ver o tiene algún permiso además del ver, entonces se los quito y solo dejo este
                            if (staticPermission == null || !staticPermission.ViewPermission || staticPermission.EditPermission || staticPermission.DeletePermission)
                                AuthorizationService.SetStaticPermission(true, false, false, staticContent, role);
                        }
                        break;

                    case "modify":
                        if (_inherit) //Asigno permisos
                        {
                            //Sólo en caso de que el rol tenga sólo el permiso de Ver o ninguno, se le asignarán los permisos de Ver y Editar
                            if (staticPermission == null || !staticPermission.ViewPermission || !staticPermission.EditPermission)
                                AuthorizationService.SetStaticPermission(true, true, false, staticContent, role);
                        }
                        else
                        {   //Si no puede ver y editar o tiene un permiso de más entonces se le asignan very editar y se quita el borrar
                            if (staticPermission == null || !staticPermission.ViewPermission || !staticPermission.EditPermission || staticPermission.DeletePermission)
                                AuthorizationService.SetStaticPermission(true, true, false, staticContent, role);
                        }
                        break;

                    case "total": //Si le falta cualquiera de los permisos entonces se los asigno todos
                        if (staticPermission == null || !staticPermission.ViewPermission || !staticPermission.EditPermission || !staticPermission.DeletePermission)
                            AuthorizationService.SetStaticPermission(true, true, true, staticContent, role);
                        break;

                    case "inherit":
                        AuthorizationService.DeleteLocalStaticPermissions(staticContent, role);
                        var inheritPermissions = AuthorizationService.GetInheritedStaticPermissions(staticContent, new[] { role.Code });

                        if (inheritPermissions.Count() == 0)
                        {
                            AuthorizationService.DeletePermissionCache(staticContent, role);
                        }
                        else
                        {
                            var inheritPermission = inheritPermissions.ToList()[0];

                            var contentPermission = new ContentPermission
                            {
                                StaticContent = staticContent,
                                Role = role,
                                EditPermission = inheritPermission.Edit,
                                ViewPermission = inheritPermission.View,
                                DeletePermission = inheritPermission.Delete
                            };

                            //Actualiza la cache del Content que estamos cambiando los permisos, para el rol que la estamos cambiando, y para sus hijos.
                            AuthorizationService.RebuildPermissionCacheNode(contentPermission);
                        }
                        break;
                }
            }

            try
            {
                AuthorizationService.RebuildPermissionCache(staticContent);
            }
            catch (Exception)
            {
                return new WorkflowResult(false, "Error en la acción: \"AssignPermissions\", no se pudo reconstruir la cache de permisos");
            }

            return new WorkflowResult(true);
        }

        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            try
            {
                var resutlWorkflow = ExecuteAction(context, actionParams);
                if (resutlWorkflow.IsSuccess)
                    return new WorkflowResult(true);
                else
                    return new WorkflowResult(resutlWorkflow.IsSuccess, resutlWorkflow.Message);


            }
            catch (Exception e)
            {
                Thread.Sleep(3000);

                DbSession.OpenDbSession();

                string entityName = context.Content?.Name;

                if (entityName.Length > 255)
                {
                    entityName = entityName.Substring(0, 255);
                }

                string moduleName = context.Content.GetType().Assembly.GetName().Name;

                // Quitar "Adapting." del principio del nombre del módulo si lo tiene
                if (moduleName.StartsWith("Adapting.", StringComparison.Ordinal))
                {
                    moduleName = moduleName.Substring("Adapting.".Length);
                }

                // Crear el log de eventos de reintento
                var log = new EventLog
                {
                    Action = EventAction.Update,
                    Date = DateTime.Now.ToUniversalTime(),
                    Ip = "127.0.0.1",
                    Target = GetTargetByEntity(context.Content),
                    TargetName = entityName,
                    TargetId = context.Content.Id,
                    Module = moduleName,
                    UserName = "AssigPermissionlsAction",
                    Description = $"Reintento de acción: AssigPermissionlsAction - Motivo: {e.Message}",
                    Parameters = new EventData(new Dictionary<string, KeyValuePair<object, object>>())
                };

                EventLogRepository.SaveOrUpdate(log);
                try
                {
                    var resutlWorkflow = ExecuteAction(context, actionParams);
                    if (resutlWorkflow.IsSuccess)
                        return new WorkflowResult(true);
                    else
                        return new WorkflowResult(resutlWorkflow.IsSuccess, resutlWorkflow.Message);
                }
                catch (Exception ex)
                {
                    Thread.Sleep(4000);

                    DbSession.OpenDbSession();
                    //Creacion de EventLog
                    var logEvent = new EventLog
                    {
                        Action = EventAction.Update,
                        Date = DateTime.Now.ToUniversalTime(),
                        Ip = "127.0.0.1",
                        Target = GetTargetByEntity(context.Content),
                        TargetName = entityName,
                        TargetId = context.Content.Id,
                        Module = moduleName,
                        UserName = "AssigPermissionlsAction",
                        Description = $"Reintento de accion numero #02 : AssigPermissionlsAction - Motivo: {ex.Message}",
                        Parameters = new EventData(new Dictionary<string, KeyValuePair<object, object>>())

                    };

                    EventLogRepository.SaveOrUpdate(logEvent);
                    return new WorkflowResult(true);
                }

            }

        }

        public static string GetTargetByEntity(object entity)
        {
            string assenblyQualifiedName = string.Empty;
            if (entity != null)
            {
                assenblyQualifiedName = GetTargetByType(entity.GetType());
            }
            return assenblyQualifiedName;
        }

        public static string GetTargetByType(Type type)
        {
            string assenblyQualifiedName = string.Empty;
            if (type != null)
            {
                assenblyQualifiedName = type.AssemblyQualifiedName;
                if (!string.IsNullOrEmpty(assenblyQualifiedName))
                {
                    string[] parts = assenblyQualifiedName.Split(',');
                    if (parts.Length > 1)
                    {
                        assenblyQualifiedName = string.Format("{0}, {1}", parts[0], parts[1]);
                    }
                }
            }
            return assenblyQualifiedName;
        }

        public WorkflowResult ExecuteAction(WorkflowContextBase context, IList<WorkflowActionParam> actionParams) 
        {

            _inherit = false;
            WorkflowResult workflowResult = Validate(new WorkflowAction
            {
                Name = "AssignPermissionsAction",
                StateName = "",
                Transition = "",
                WorkflowParams = (List<WorkflowActionParam>)actionParams
            });

            if (!workflowResult.IsSuccess)
            {
                return workflowResult;
            }

            var staticContent = context.Content as StaticContent;

            FieldValue fieldValue = null;

            if (_hasFieldCodeParam)
            {
                fieldValue = staticContent.GetFieldValue(_fieldCode);

                if (fieldValue == null)
                {
                    return new WorkflowResult(false,
                                              string.Format(
                                                  "Error en la acción: \"AssignPermissions\", el contenido no tiene un metadato con código \"{0}\".",
                                                  _fieldCode));
                }
            }

            //borrar los permisos propios del contenido
            if (_hasDeleteRoles)
            {
                try
                {
                    var staticContents = new List<StaticContent> { staticContent };
                    var roles = AuthorizationService.FindAllRolesWithPermissions(staticContents);
                    foreach (var role in roles)
                    {
                        AuthorizationService.DeleteLocalStaticPermissions(staticContent, role);
                    }

                }
                catch (Exception)
                {
                    return new WorkflowResult(false, "Error en la acción: \"AssignPermissions\", no se pudo eliminar los permisos propios del contenido");
                }

            }



            if (_hasFieldCodeParam && _hasPermissionParam)
            {
                string value = fieldValue.Field.GetFieldRawValue(fieldValue.Value, staticContent);

                switch (fieldValue.Field.GetFieldType(fieldValue.RawValue, staticContent).ToLower())
                {
                    case "rolelink":

                        var rolesEnumerable = GetRoles(value);

                        if (rolesEnumerable != null && rolesEnumerable.Count() > 0)
                        {
                            SetStaticPermissions(rolesEnumerable, staticContent);
                        }

                        break;

                    case "organization":
                    case "organizationdatabaselink":
                    case "customorganizationdatabaselink":

                        Guid guid;
                        Organization organization = null;
                        if (Guid.TryParse(value, out guid))
                        {
                            organization = UserService.GetOrganization(guid);
                        }

                        if (!string.IsNullOrEmpty(_orgType) && organization.OrganizationType.Code != _orgType) break;

                        if (organization != null)
                        {
                            var oRole = UserService.GetOrCreateHiddenRoleForOrganization(organization);
                            if (oRole != null)
                            {
                                SetStaticPermissions(new List<Role> { oRole }, staticContent);
                            }
                        }

                        break;
                    default:
                        break;
                }

            }

            if (_hasRoleParam && _hasPermissionParam)
            {
                var roles = new List<Role>();
                var rol = UserService.GetRole(_role);

                if (rol != null)
                {
                    roles.Add(rol);
                    SetStaticPermissions(roles, staticContent);


                }
            }

            if (_inherit && !staticContent.NoInheritPermissions)
            {
                if (_hasInheritParam && !_inherit)
                {
                    ContentService.NotInheritPermissionsStaticContent(staticContent);
                    AuthorizationService.DeleteInheritPermissionCache(staticContent);

                    try
                    {
                        AuthorizationService.RebuildPermissionCache(staticContent);
                    }
                    catch (Exception)
                    {
                        return new WorkflowResult(false, "Error en la acción: \"AssignPermissions\", no se pudo reconstruir la cache de permisos");
                    }

                    foreach (var sc in staticContent.Children)
                    {
                        var content = sc as StaticContent;
                        ContentService.NotInheritPermissionsStaticContent(content);
                        AuthorizationService.DeleteInheritPermissionCache(content);

                        try
                        {
                            AuthorizationService.RebuildPermissionCache(content);
                        }
                        catch (Exception)
                        {
                            return new WorkflowResult(false, "Error en la acción: \"AssignPermissions\", no se pudo reconstruir la cache de permisos");
                        }
                    }

                }
                else
                {

                    ContentService.InheritPermissionsStaticContent(staticContent);
                    AuthorizationService.DeleteInheritPermissionCache(staticContent);

                    try
                    {
                        AuthorizationService.RebuildPermissionCache(staticContent);
                    }
                    catch (Exception)
                    {
                        return new WorkflowResult(false, "Error en la acción: \"AssignPermissions\", no se pudo reconstruir la cache de permisos");
                    }

                    foreach (var sc in staticContent.Children)
                    {
                        var content = sc as StaticContent;
                        ContentService.InheritPermissionsStaticContent(content);
                        AuthorizationService.DeleteInheritPermissionCache(content);

                        try
                        {
                            AuthorizationService.RebuildPermissionCache(content);
                        }
                        catch (Exception)
                        {
                            return new WorkflowResult(false, "Error en la acción: \"AssignPermissions\", no se pudo reconstruir la cache de permisos");
                        }
                    }
                }
            }

            return new WorkflowResult(true);
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            _hasFieldCodeParam = false;
            _hasPermissionParam = false;
            _hasInheritParam = false;
            _hasRoleParam = false;
            _hasDeleteRoles = false;

            _fieldCode = string.Empty;
            _permission = string.Empty;
            _inherit = false;
            _role = string.Empty;
            _deleteRoles = string.Empty;

            var parameters = workflowAction.WorkflowParams;

            if (parameters == null || parameters.Count == 0)
            {
                return new WorkflowResult(false, string.Format("Error en la acción: \"AssignPermissions\", requiere parámetros (inherit) y/o (fieldCode y permission)."));
            }

            foreach (var param in parameters)
            {
                switch (param.Name.ToLower())
                {
                    case "fieldcode":

                        Field field = CustomFieldService.GetField(param.Value);

                        if (field == null)
                        {
                            return new WorkflowResult(false, string.Format("Error en la acción: \"AssignPermissions\", el metadato con código \"{0}\" no existe en abox", param.Value));
                        }

                        if (field.Type.ToLower() != "rolelink" && field.Type.ToLower() != "organization" && !field.Type.ToLower().Contains("organizationdatabaselink") && field.Type.ToLower() != "mirrorfield")
                        {
                            return new WorkflowResult(false, string.Format("Error en la acción: \"AssignPermissions\", el metadato con código \"{0}\" debe ser de tipo \"roleLink\", \"organizationDataBaseLink\" u \"customOrganizationDataBaseLink\".", param.Value));
                        }

                        _fieldCode = param.Value.ToLower();
                        _hasFieldCodeParam = true;

                        break;

                    case "permission":

                        if (param.Value.ToLower() != "none" &&
                           param.Value.ToLower() != "access" &&
                           param.Value.ToLower() != "modify" &&
                           param.Value.ToLower() != "total" &&
                           param.Value.ToLower() != "inherit"
                           )
                        {
                            return new WorkflowResult(false, string.Format("Error en la acción: \"AssignPermissions\", el parámetro \"permission\" no tiene un valor correcto."));
                        }

                        _permission = param.Value.ToLower();
                        _hasPermissionParam = true;

                        break;

                    case "inherit":

                        if (param.Value.ToLower() != "true" &&
                           param.Value.ToLower() != "false")
                        {
                            return new WorkflowResult(false, string.Format("Error en la acción: \"AssignPermissions\", el parámetro \"inherit\" no tiene un valor correcto \"{0}\".", param.Value));
                        }

                        _inherit = bool.Parse(param.Value);
                        _hasInheritParam = true;

                        break;
                    case "role":
                        if (string.IsNullOrEmpty(param.Value))
                        {
                            return new WorkflowResult(false, string.Format("Error en la acción: \"AssignPermissions\", el parámetro \"role\" no puede ser nulo."));
                        }
                        _role = param.Value;
                        _hasRoleParam = true;
                        break;
                    case "deleteroles":
                        if (string.IsNullOrEmpty(param.Value))
                        {
                            return new WorkflowResult(false, string.Format("Error en la acción: \"AssignPermissions\", el parámetro \"deleteroles\" no puede ser nulo."));
                        }

                        if (param.Value.ToLower() != "true" &&
                           param.Value.ToLower() != "false")
                        {
                            return new WorkflowResult(false, string.Format("Error en la acción: \"AssignPermissions\", el parámetro \"deleteroles\" no tiene un valor correcto \"{0}\".", param.Value));
                        }
                        _deleteRoles = param.Value.ToLower();
                        _hasDeleteRoles = true;
                        break;
                    case "orgtype":
                        if (string.IsNullOrEmpty(param.Value))
                        {
                            return new WorkflowResult(false, string.Format("Error en la acción: \"AssignPermissions\", el parámetro \"orgtype\" no puede ser nulo."));
                        }
                        _orgType = param.Value;
                        break;
                }
            }

            if (parameters.Count > 4)
            {
                return new WorkflowResult(false,
                                              string.Format(
                                                  "Error en la acción: \"AssignPermissions\", debe tener maximo 3 parámetros."));
            }

            return new WorkflowResult(true);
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

        public string GetDescription()
        {
            return "Asigna permisos a contenido";
        }

        public string GetDisplayName()
        {
            return "Asignar permisos a contenido";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>
                       {
                           new WorkflowArgumentInfo("deleteroles", "Borrar permisos propios del contenido", "Borrar/ No borrar", 1, 1, "bool"),
                           new WorkflowArgumentInfo("role", "Código del role", "Código del roleLink/organizationLink", 1, 1, "string"),
                           new WorkflowArgumentInfo("filedCode", "Código del metadato roleLink/organizationLink", "Código del roleLink/organizationLink", 1, 1, "metadata"),
                           new WorkflowArgumentInfo("permission", "Permiso", "Permiso a asignar al contenido", 1, -1, "string"),
                           new WorkflowArgumentInfo("inherit", "Heredar/No heredar", "Heredar/No heredar", 0, 1, "bool"),
                           new WorkflowArgumentInfo("orgType", "Código del tipo de organización", "Filtrar por tipo de organización", 0, 1, "string")
                       };
        }
    }
}