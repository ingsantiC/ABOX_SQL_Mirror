using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Common.NH;
using Adapting.Common.Util;
using Adapting.Core.Application;
using Adapting.Core.Contents;
using Adapting.Core.Metadata;
using Microsoft.Practices.ServiceLocation;
using NHibernate.Collection;
using NHibernate.Proxy;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using File = Adapting.Core.Contents.File;

namespace Adapting.Core.Membership
{
   public  class AuditModule
    {
        public static string Description { get; set; }
        public static EventLog  LogEvent(EventAction action, object entity, object id, IDictionary<string, KeyValuePair<object, object>> changedProperties)
        {
            // Si realmente no cambia nada, no hace falta guardar la acción
            if (action == EventAction.Update && changedProperties.Count == 0)
            {
                return null;
            }
            if (action == EventAction.Update && changedProperties.ContainsKey("MainFile"))
            {
                return null;
            }

            var parameters = changedProperties?? new Dictionary<string, KeyValuePair<object, object>>();

            var entityName = entity.ToString();

            if (entityName.Length > 255)
            {
                entityName = entityName.Substring(0, 255);
            }

            if (entityName.Contains("Adapting.Core.Membership."))
            {
                return null;
            }

            if (entityName.Contains("Adapting.Core.Contents."))
            {
                entityName = entityName.Remove(0, 23);
            }

            if (entityName == "Adapting.Document.Domain.TrdVersion")
            {
                entityName = "Versión de TRD/TVD";
            }

            if (entity is File)
            {
                var ent = (File)entity;
                if (ent.RepositoryName == "Temp") { return null; }
                id = ent.Parent?.Id ?? Guid.Empty;
            }

            var moduleName = entity.GetType().Assembly.GetName().Name;

            // Quitar adapting del principio
            if (moduleName.StartsWith("Adapting.", StringComparison.Ordinal))
            {
                moduleName = moduleName.Substring("Adapting.".Length, moduleName.Length - "Adapting.".Length);
            }

            if (entity is Field)
            {
                var metadata = ((Field)entity);
                moduleName = "Core";
                entityName = metadata.Name.SingleString + "|" + id + "|" + metadata.Schema.Entity;
            }

            if (entity is ContentPermission)
            {
                var ent = ((ContentPermission)entity);
                var sc = ent.StaticContent;
                if (sc.GetType().Name == "File" && ((File)sc).RepositoryName == "Temp") { return null; }
                entityName = sc.GetType().Name != "File" ? sc.Name + "|" + sc.Id + "|" + sc.GetType().Name : sc.Name;
                id = sc.Id;
                if (entityName.Length > 254)
                {
                    entityName = entityName.Shorten(249);
                }
                if (action == EventAction.Delete)
                {
                    parameters.Add("InheritPermission", new KeyValuePair<object, object>(false, true));
                }
                if (action == EventAction.Create)
                {
                    if (ent.ViewPermission) { parameters.Add("ViewPermission", new KeyValuePair<object, object>(false, true)); }
                    if (ent.EditPermission) { parameters.Add("EditPermission", new KeyValuePair<object, object>(false, true)); }
                    if (ent.DeletePermission) { parameters.Add("DeletePermission", new KeyValuePair<object, object>(false, true)); }
                }
            }

            if (entity is StaticContent)
            {
                if (action == EventAction.Delete)
                {
                    parameters.Add("Code", new KeyValuePair<object, object>(GetCode(entity), ""));
                }
            }

            moduleName = moduleName.ToLowerInvariant();

            var username = "Web Service";

            if (HttpContext.Current != null && HttpContext.Current.User != null && !string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name))
            {
                username = HttpContext.Current.User.Identity.Name;
            }

            var ip = "127.0.0.1";

            try
            {
                if (System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext.Current != null)
                    ip = HttpContext.Current.Request.UserHostAddress;
            }
            catch (Exception)
            {
                //Código para capturar excepción
            }


            // FIXME :: problemas para mockear este método al ejecutar test, nos lo saltamos cuando estamos en debug...
#if !DEBUG
                username = GetCurrentUserName(GetCode(entity));
#endif

            EventLog log;

            if (entity is User && action == EventAction.Delete)
            {
                var description = "";

                var userCodeProperty = entity.GetType().GetProperty("UserName");
                if (userCodeProperty != null)
                {
                    var propertyValue = userCodeProperty.GetValue(entity, null);

                    if (propertyValue != null)
                    {
                        description += string.Format("Código: {0} - ", propertyValue.ToString());
                    }
                }

                var emailProperty = entity.GetType().GetProperty("Email");
                if (emailProperty != null)
                {
                    var propertyValue = emailProperty.GetValue(entity, null);

                    if (propertyValue != null)
                    {
                        description += string.Format("Email: {0} - ", propertyValue.ToString());
                    }
                }

                var dateCreatedProperty = entity.GetType().GetProperty("DateCreated");
                if (dateCreatedProperty != null)
                {
                    var propertyValue = dateCreatedProperty.GetValue(entity, null);

                    if (propertyValue != null)
                    {
                        description += string.Format("Fecha de alta: {0} - ", propertyValue.ToString());
                    }
                }

                var rolesProperty = entity.GetType().GetProperty("Roles");
                if (rolesProperty != null)
                {

                    var propertyValue = rolesProperty.GetValue(entity, null);

                    if (propertyValue != null)
                    {
                        description += string.Format("Roles: {0} - ", propertyValue.ToString());
                    }
                }

                description = description.Remove(description.Length - 2);

                log = new EventLog
                {
                    Action = action,
                    Date = DateTime.Now.ToUniversalTime(),
                    Ip = ip,
                    Target = GetTargetByEntity(entity),
                    TargetName = entityName,
                    TargetId = GetId(id),
                    Module = moduleName,
                    UserName = username,
                    Description =  description,
                    Parameters = new EventData(parameters)
                };
            }
            else
            {
              
                log = new EventLog
                {
                    Action = action,
                    Date = DateTime.Now.ToUniversalTime(),
                    Ip = ip,
                    Target = GetTargetByEntity(entity),
                    TargetName = entityName,
                    TargetId = GetId(id),
                    Module = moduleName,
                    UserName = username,
                    Description = !string.IsNullOrEmpty(GetReason(entity)) ? GetReason(entity) : Description,
                    Parameters = new EventData(parameters)
                };
            }
            return log;

        }
        /// <summary>
        /// Obtiene el nombre del usuario actual
        /// </summary>
        /// <param name="code">Código de la entidad sobre la que el usuario actual ha realizado la acción</param>
        /// <returns></returns>
        private static string GetCurrentUserName(string code)
        {
            var webServiceUserName = "Web service";
            var principal = System.Threading.Thread.CurrentPrincipal;

            if (!string.IsNullOrEmpty(principal.Identity.Name))
            {
                return principal.Identity.Name;
            }

            // FIXME :: solución de emergencia para obtener el usuario cuando éste se ha logeado a través de un webservice (no ha habido forma de que el usuario se registre como IPrincipal)

            // Obtenemos el nombre del repositorio temporal
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var tempRepository = repositoryService.GetRepository(FileRepository.TempRepository);

            using (var stream = tempRepository.GetContent(string.Format("ws-{0}.txt", code)))
            {
                if (stream == null)
                {
                    return webServiceUserName;
                }

                using (var streamReader = new StreamReader(stream))
                {
                    var content = streamReader.ReadToEnd();

                    if (!string.IsNullOrEmpty(content))
                    {
                        webServiceUserName = content;
                    }
                }
            }

            try
            {
                tempRepository.RemoveContent(string.Format("ws-{0}.txt", code));
            }
            catch (IOException)
            {
                //Código para capturar excepción
            }

            return webServiceUserName;
        }
        private static string GetReason(object entity)
        {
            var auditable = entity as IAuditable;

            if (entity is ContentPermission)
            {
                return "[Related role: " + ((ContentPermission)entity).Role.Id + "] " + (!string.IsNullOrEmpty(auditable.Reason) ? auditable.Reason : "");
            }

            if (entity is File)
            {
                var ent = (File)entity;
                return "[Size: " + ParseSize(ent.Size) + " - Path: " + (ent.Path.LastIndexOf("\\") > 0 ? ent.Path.Remove(ent.Path.LastIndexOf("\\")) : "") + "] " + (!string.IsNullOrEmpty(auditable.Reason) ? auditable.Reason : "");
            }

            if (auditable == null) return string.Empty;

            if (!string.IsNullOrWhiteSpace(auditable.Reason) && auditable.Reason.ToLower().StartsWith("w_"))
            {
                return auditable.Reason.Substring(2);
            }

            return auditable.Reason;
        }

        private static string GetCode(object entity)
        {
            var codeProperty = entity.GetType().GetProperty("Code");

            if (codeProperty != null)
            {
                var propertyValue = codeProperty.GetValue(entity, null);

                return propertyValue != null ? propertyValue.ToString() : string.Empty;
            }

            return string.Empty;
        }
        public static string GetTargetByType(Type type)
        {
            var assenblyQualifiedName = string.Empty;
            if (type != null)
            {
                assenblyQualifiedName = type.AssemblyQualifiedName;
                if (!string.IsNullOrEmpty(assenblyQualifiedName))
                {
                    var parts = assenblyQualifiedName.Split(',');
                    if (parts.Length > 1)
                    {
                        assenblyQualifiedName = string.Format("{0}, {1}", parts[0], parts[1]);
                    }
                }
            }

            return assenblyQualifiedName;
        }

        private static Guid GetId(object objectId)
        {
            return objectId is Guid ? (Guid)objectId : Guid.Empty;
        }

        public static string GetTargetByEntity(object entity)
        {
            var assenblyQualifiedName = string.Empty;
            if (entity != null)
            {
                assenblyQualifiedName = GetTargetByType(entity.GetType());
            }

            return assenblyQualifiedName;
        }

        private static IList<string> GetDeniedProperties(object entity)
        {
            IList<string> deniedProperties = new List<string>();

            var properties = entity.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var propertyInfo in properties)
            {
                var attributes = propertyInfo.GetCustomAttributes(typeof(AuditIgnoreAttribute), true);

                if (attributes.Any())
                {
                    deniedProperties.Add(propertyInfo.Name);
                }
            }

            // Esta es genérica de IEntity, como no se pueden heredar Atributos de una interfaz, se pone a mano
            // pero el efecto tiene que ser el mismo.
            deniedProperties.Add("DateModified");

            return deniedProperties;
        }
       public static IDictionary<string, KeyValuePair<object, object>> GetUpdatedData(object entity, string[] propertyNames, object[] oldState, object[] newState)
        {
            var deniedProperties = GetDeniedProperties(entity);

            var changes = new Dictionary<string, KeyValuePair<object, object>>();

            if (oldState != null)
            {
                for (var i = 0; i < oldState.Length; i++)
                {
                    if (deniedProperties.Contains(propertyNames[i]))
                    {
                        continue;
                    }

                    if (oldState[i] == null && newState[i] == null)
                    {
                        continue;
                    }

                    // Esto se hace porque si se inicializan los proxies, como puede que aun no estén
                    // persistidos, daría un "collection not processed by Flush()")
                    if (oldState[i] is INHibernateProxy || newState[i] is INHibernateProxy)
                    {
                        if (propertyNames[i].ToLower() != "class")
                        {
                            continue;
                        }

                    }

                    if (oldState[i] is IPersistentCollection)
                    {
                        //Aqui se pueden auditar los metadatos.                    
                        if (!entity.ToString().ToLower().Contains("contentpermission"))
                        {
                            continue;
                        }
                    }

                    try
                    {
                        if (oldState[i] != null && newState[i] != null)
                        {

                            if (oldState[i].ToString() == "0" && newState[i].ToString().ToLowerInvariant() == "false")
                            {
                                continue;
                            }

                            if (oldState[i].ToString() == "1" && newState[i].ToString().ToLowerInvariant() == "true")
                            {
                                continue;
                            }

                            var propName = propertyNames[i];

                            if (entity is IReferenceAuditable referenceAuditable)
                            {
                                var fieldTest = (FieldValue)entity;
                                propName = string.Format("id_{0}:{1} - {2}", fieldTest.Field.Id, referenceAuditable.AuditParamName, propName);
                            }

                            if (oldState[i] is IList)
                            {
                                if (!CompareCollections(oldState[i] as IList, newState[i] as IList))
                                {
                                    var oldAndNew = new KeyValuePair<object, object>(oldState[i], newState[i]);
                                    changes.Add(propName, oldAndNew);
                                }
                            }
                            else
                            {
                                var isEntityAuditable = false;
                                if (propertyNames[i] == "WorkflowState" && entity is IAuditable audEntity && !string.IsNullOrWhiteSpace(audEntity.Reason) && audEntity.Reason.ToLower().StartsWith("w_"))
                                {
                                    isEntityAuditable = true;
                                    audEntity.Reason = audEntity.Reason.Substring(2);
                                }

                                if (isEntityAuditable || !oldState[i].Equals(newState[i]))
                                {
                                    var oldAndNew = new KeyValuePair<object, object>(oldState[i], newState[i]);

                                    if (!changes.ContainsKey(propName))
                                    {
                                        changes.Add(propName, oldAndNew);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception)
                    {
                        /**Esta excepcion ocurre al momento de consultar el estado que se encuentra en variable oldState[i]**/
                    }

                }
            }

            return changes;
        }
        private static string ParseSize(long data)
        {
            if ((data > 1024) && (data < 1048576))
            {
                return (data / 1024) + " kB";
            }

            if ((data > 1048576) && (data < 1073741824))
            {
                return ((data / 1024) / 1024) + " MB";
            }

            if (data > 1073741824)
            {
                return (((data / 1024) / 1024) / 1024) + " Gb";
            }

            return data + " b";
        }
        private static bool CompareCollections(IList first, IList second)
        {
            if (first == null && second == null)
            {
                return true;
            }

            if (first == null || second == null)
            {
                return false;
            }

            if (first.Count != second.Count)
            {
                return false;
            }

            for (var i = 0; i < first.Count; i++)
            {
                if (!first[i].Equals(second[i]))
                {
                    return false;
                }
            }

            return true;
        }



    }
}
