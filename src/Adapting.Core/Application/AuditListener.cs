// <copyright file="AuditListener.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2009-04-16</date>
// <summary>NHibernate listener for Auditing</summary>
namespace Adapting.Core.Application
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Web;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.NH;
    using Contents;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using NHibernate.Collection;
    using NHibernate.Event;
    using NHibernate.Proxy;
    using Metadata;
    using Common.Util;
    using Adapting.Core.Membership;
    using NHibernate.Burrow;
    using Adapting.Common.Data;

    public class AuditListener : IPostUpdateEventListener, IPostInsertEventListener, IPostDeleteEventListener
    {
      

        public static string WebServiceKey = "webServiceUser";
        //Tuple: SessionID, ContentID, Reason, -EventId-
        private static List<KeyValuePair<DateTime, Tuple<Guid, Guid, string, Guid>>> _eventLogIdContentBySession;


        public void OnPostUpdate(PostUpdateEvent @event)
        {
            if (@event.Entity is IAuditable)
            {
                LogEvent(EventAction.Update, @event.Entity, @event.Session, @event.Id, GetUpdatedData(@event.Entity, @event.Persister.PropertyNames, @event.OldState, @event.State));
            }

            if (@event.Entity is IReferenceAuditable)
            {
                ReferenceLogEvent(EventAction.Update, @event.Entity, @event.Session, @event.Session.SessionId, GetUpdatedData(@event.Entity, @event.Persister.PropertyNames, @event.OldState, @event.State));
            }
        }

        public void OnPostInsert(PostInsertEvent @event)
        {
            if (@event.Entity is IAuditable)
            {
                LogEvent(EventAction.Create, @event.Entity, @event.Session, @event.Id);
            }
        }

        public void OnPostDelete(PostDeleteEvent @event)
        {
            if (@event.Entity is IAuditable)
            {
                LogEvent(EventAction.Delete, @event.Entity, @event.Session, @event.Id);
            }
        }

        private static void LogEvent(EventAction action, object entity, ISession session, object id)
        {
            LogEvent(action, entity, session, id, null);
        }

        private static void LogEvent(EventAction action, object entity, ISession session, object id, IDictionary<string, KeyValuePair<object, object>> changedProperties)
        {
            // Si realmente no cambia nada, no hace falta guardar la acción
            if (action == EventAction.Update && changedProperties.Count == 0)
            {
                return;
            }
            if (action == EventAction.Update && changedProperties.ContainsKey("MainFile"))
            {
                return;
            }

            var parameters = changedProperties == null ? new Dictionary<string, KeyValuePair<object, object>>() : changedProperties;

            string entityName = entity.ToString();

            if (entityName.Length > 255)
            {
                entityName = entityName.Substring(0, 255);
            }

            if (entityName.Contains("Adapting.Core.Membership."))
            {
                return; 
            }

            if (entityName.Contains("Adapting.Core.Contents."))
            {
                entityName = entityName.Remove(0, 23);
            }

            if (entityName == "Adapting.Document.Domain.TrdVersion")
            {
                entityName = "Versión de TRD/TVD";
            }

            if (entity is Contents.File)
            {
                Contents.File ent = (Contents.File)entity;
                if(ent.RepositoryName == "Temp") { return; }

                if (changedProperties != null && changedProperties.ContainsKey("Position"))
                {
                    return;
                }

                id = ent.Parent?.Id ?? Guid.Empty;
            }

            string moduleName = entity.GetType().Assembly.GetName().Name;

            // Quitar adapting del principio
            if (moduleName.StartsWith("Adapting.", StringComparison.Ordinal))
            {
                moduleName = moduleName.Substring("Adapting.".Length, moduleName.Length - "Adapting.".Length);
            }

            if (entity is Field)
            {
                Field metadata = (Field)entity;
                moduleName = "Core";
				string schema = metadata.Schema == null ? string.Empty : metadata.Schema.Entity;
                entityName = metadata.Name.SingleString + "|" + id + "|" + schema;
            }

            if(entity is ContentPermission)
            {
                ContentPermission ent = (ContentPermission)entity;
                StaticContent sc = ent.StaticContent;
                if (sc.GetType().Name == "File" && ((Contents.File)sc).RepositoryName == "Temp") { return; }
                entityName = sc.GetType().Name != "File" ? sc.Name + "|" + sc.Id + "|" + sc.GetType().Name : sc.Name;
                id = sc.Id;
                if(entityName.Length > 254)
                {
                    entityName = entityName.Shorten(249);
                }
                if(action == EventAction.Delete)
                {
                    parameters.Add("InheritPermission", new KeyValuePair<object, object>(false,true));
                }
                if (action == EventAction.Create)
                {
                    if (ent.ViewPermission) { parameters.Add("ViewPermission", new KeyValuePair<object, object>(false, true)); }
                    if (ent.EditPermission) { parameters.Add("EditPermission", new KeyValuePair<object, object>(false, true)); }
                    if (ent.DeletePermission) { parameters.Add("DeletePermission", new KeyValuePair<object, object>(false, true)); }
                }
            }

            if(entity is StaticContent)
            {
                if(action == EventAction.Delete)
                {
                    parameters.Add("Code", new KeyValuePair<object, object>(GetCode(entity), ""));
                }
            }

            moduleName = moduleName.ToLowerInvariant();
            string username = "Web Service";
            if (HttpContext.Current != null && HttpContext.Current.User != null && !string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name))
            {
                username = HttpContext.Current.User.Identity.Name;
            }

            string ip = "127.0.0.1";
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
                string description = "";
                PropertyInfo userCodeProperty = entity.GetType().GetProperty("UserName");
                if (userCodeProperty != null)
                {
                    var propertyValue = userCodeProperty.GetValue(entity, null);
                    if (propertyValue != null)
                    {                       
                        description += string.Format("Código: {0} - ", propertyValue.ToString());
                    }
                }

                PropertyInfo emailProperty = entity.GetType().GetProperty("Email");
                if (emailProperty != null)
                {
                    var propertyValue = emailProperty.GetValue(entity, null);
                    if (propertyValue != null)
                    {                     
                        description += string.Format("Email: {0} - ", propertyValue.ToString());
                    }
                }

                PropertyInfo dateCreatedProperty = entity.GetType().GetProperty("DateCreated");
                if (dateCreatedProperty != null)
                {
                    var propertyValue = dateCreatedProperty.GetValue(entity, null);
                    if (propertyValue != null)
                    {
                        description += string.Format("Fecha de alta: {0} - ", propertyValue.ToString());
                    }
                }

                PropertyInfo rolesProperty = entity.GetType().GetProperty("Roles");              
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
                    Description = description,
                    Parameters = new EventData(parameters)
                };
            }
            else
            {
                if (username.ToLower() == "web service")
                {
                    if (parameters.TryGetValue("WorkflowStateDate", out KeyValuePair<object, object> kvp))
                    {
                        var diccionaryKey = kvp.Key;
                        var diccionaryValue = kvp.Value;
                        DateTime.TryParse(diccionaryKey.ToString(), out DateTime newDiccionaryKey);
                        newDiccionaryKey = newDiccionaryKey.ToLocalTime();
                        DateTime.TryParse(diccionaryValue.ToString(), out DateTime newDiccionaryValue);
                        newDiccionaryValue = newDiccionaryValue.ToLocalTime();
                        KeyValuePair<object, object> nuevaKeyValuePair = new KeyValuePair<object, object>(newDiccionaryKey, newDiccionaryValue);
                        parameters["WorkflowStateDate"] = nuevaKeyValuePair;
                    }
                }


                var typeEntity = entity.GetType();
                if (typeEntity != null)
                {
                    string nameEntity = typeEntity.Name.ToLower();
                    bool editValueInitial = false;
                    if (nameEntity == "trdversion")
                    {
                        foreach (var prop in parameters)
                        {
                            if (prop.Key == "XmlTrdInitialValue")
                                editValueInitial = true;
                        }
                    }

                    if (!editValueInitial) {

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
                            Description = GetReason(entity),
                            Parameters = new EventData(parameters)
                        };

                        
                        var newSession = session.GetSession(EntityMode.Poco);
                        newSession.Save(log);
                        newSession.Flush();
                        

                    } 
                }
            }
        }

        public static string GetTargetByEntity(object entity)
        {
            string assenblyQualifiedName = string.Empty;
            if(entity!=null)
            {
                assenblyQualifiedName = GetTargetByType(entity.GetType());
            }
            return assenblyQualifiedName;
        }

        public static string GetTargetByType(Type type)
        {
            string assenblyQualifiedName = string.Empty;
            if (type!=null)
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

        private static string GetCode(object entity)
        {
            PropertyInfo codeProperty = entity.GetType().GetProperty("Code");
            if (codeProperty != null)
            {
                var propertyValue = codeProperty.GetValue(entity, null);
                return propertyValue != null ? propertyValue.ToString() : string.Empty;
            }
            return string.Empty;
        }

        private static Guid GetId(object objectId)
        {
            return objectId is Guid ? (Guid)objectId : Guid.Empty;
        }

        /// <summary>
        /// Obtiene el nombre del usuario actual
        /// </summary>
        /// <param name="code">Código de la entidad sobre la que el usuario actual ha realizado la acción</param>
        /// <returns></returns>
        private static string GetCurrentUserName(string code)
        {
            string webServiceUserName = "Web service";
            var principal = System.Threading.Thread.CurrentPrincipal;
            if (!string.IsNullOrEmpty(principal.Identity.Name))
            {
                return principal.Identity.Name;
            }
            // FIXME :: solución de emergencia para obtener el usuario cuando éste se ha logeado a través de un webservice (no ha habido forma de que el usuario se registre como IPrincipal)
            // Obtenemos el nombre del repositorio temporal
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
            FileRepository tempRepository = repositoryService.GetRepository(FileRepository.TempRepository);
            using (var stream = tempRepository.GetContent(string.Format("ws-{0}.txt", code)))
            {
                if (stream == null)
                {
                    return webServiceUserName;
                }

                using (var streamReader = new StreamReader(stream))
                {
                    string content = streamReader.ReadToEnd();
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
            IAuditable auditable = entity as IAuditable;
            if(entity is ContentPermission)
            {
                return "[Related role: " + ((ContentPermission)entity).Role.Id +"] "+ (!string.IsNullOrEmpty(auditable.Reason) ? auditable.Reason : "");
            }

            if(entity is Contents.File)
            {
                Contents.File ent = (Contents.File)entity;
                return "[Size: " + ParseSize(ent.Size) + " - Path: " + (ent.Path.LastIndexOf("\\") > 0 ? ent.Path.Remove(ent.Path.LastIndexOf("\\")) : "") + "] " + (!string.IsNullOrEmpty(auditable.Reason) ? auditable.Reason : "");
            }
            
            if (auditable == null) return string.Empty;

            if (!string.IsNullOrWhiteSpace(auditable.Reason) && auditable.Reason.ToLower().StartsWith("w_"))
            {
                return auditable.Reason.Substring(2);
            }
            return auditable.Reason;
        }

        private static IDictionary<string, KeyValuePair<object, object>> GetUpdatedData(object entity, string[] propertyNames, object[] oldState, object[] newState)
        {
            var deniedProperties = GetDeniedProperties(entity);
            Dictionary<string, KeyValuePair<object, object>> changes = new Dictionary<string, KeyValuePair<object, object>>();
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
                        if(propertyNames[i].ToLower() != "class")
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
                            
                            string propName = propertyNames[i];
                            if (entity is IReferenceAuditable referenceAuditable)
                            {
                                FieldValue fieldTest = (FieldValue)entity;
                                propName = string.Format("id_{0}:{1} - {2}", fieldTest.Field.Id, referenceAuditable.AuditParamName, propName);
                            }

                            if (oldState[i] is IList)
                            {
                                if (!CompareCollections(oldState[i] as IList, newState[i] as IList))
                                {
                                    KeyValuePair<object, object> oldAndNew = new KeyValuePair<object, object>(oldState[i], newState[i]);
                                    changes.Add(propName, oldAndNew);
                                }
                            }
                            else
                            {
                                bool isEntityAuditable = false;
                                if (propertyNames[i] == "WorkflowState" && entity is IAuditable audEntity && !string.IsNullOrWhiteSpace(audEntity.Reason) && audEntity.Reason.ToLower().StartsWith("w_"))
                                {
                                    isEntityAuditable = true;
                                    audEntity.Reason = audEntity.Reason.Substring(2);
                                }

                                if (isEntityAuditable || !oldState[i].Equals(newState[i]))
                                {
                                    KeyValuePair<object, object> oldAndNew = new KeyValuePair<object, object>(oldState[i], newState[i]);
                                    if (!changes.ContainsKey(propName))
                                    {
                                        changes.Add(propName, oldAndNew);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerProvider.LoggerFor(typeof(AuditListener)).Error(string.Format("Error auditando una colección de {0}", oldState[i]), ex);
                    }
                }
            }
            return changes;
        }

        private static IList<string> GetDeniedProperties(object entity)
        {
            IList<string> deniedProperties = new List<string>();
            PropertyInfo[] properties = entity.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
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

        private static void ReferenceLogEvent(EventAction action, object entity, ISession session, Guid sessionId, IDictionary<string, KeyValuePair<object, object>> changedProperties)
        {
            if (action == EventAction.Update && changedProperties.Count == 0)
            {
                return;
            }

            CleanSessionByContents();

            if (entity is IReferenceAuditable referenceAuditable && referenceAuditable.TargetTypeReference != null && referenceAuditable.TargetIdReference != Guid.Empty && referenceAuditable.TargetNameReference != null)
            {
                var newSession = session.GetSession(EntityMode.Poco);
                Guid eventLogId = GetEventLogIdBySession(sessionId, referenceAuditable.TargetIdReference, referenceAuditable.Reason);
                EventLog eventLog = null;
                if (eventLogId != Guid.Empty)
                {
                    eventLog = newSession.Get<EventLog>(eventLogId);
                }

                if (eventLog == null)
                {
                    //Getting IP
                    string ip;
                    try
                    {
                        if (System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext.Current != null)
                            ip = HttpContext.Current.Request.UserHostAddress;
                        else
                            ip = "127.0.0.1";
                    }
                    catch (Exception)
                    {
                        ip = "127.0.0.1";
                    }
                    //Getting USERNAME
                    var username = "Web Service";
                    if (HttpContext.Current != null && HttpContext.Current.User != null && !string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name))
                    {
                        username = HttpContext.Current.User.Identity.Name;
                    }
                    if (string.IsNullOrWhiteSpace(username))
                    {
                        username = GetCurrentUserName(GetCode(entity));
                    }
                    //Getting MODULENAME
                    string moduleName = referenceAuditable.TargetTypeReference.Assembly.GetName().Name;
                    // Quitar adapting del principio
                    if (moduleName.StartsWith("Adapting.", StringComparison.Ordinal))
                    {
                        moduleName = moduleName.Substring("Adapting.".Length, moduleName.Length - "Adapting.".Length);
                    }

                    var typeEntity = referenceAuditable.TargetTypeReference.Name;
                   
                    if (typeEntity != null)
                    {
                        string nameEntity = typeEntity.ToLower();

                        eventLog = new EventLog
                        {
                            Action = action,
                            Date = DateTime.Now.ToUniversalTime(),
                            Ip = ip,
                            Target = GetTargetByType(referenceAuditable.TargetTypeReference),
                            TargetName = referenceAuditable.TargetNameReference,
                            TargetId = referenceAuditable.TargetIdReference,
                            Module = moduleName,
                            UserName = username,
                            Description = referenceAuditable.Reason,
                            Parameters = new EventData(changedProperties)
                        };

                        var eventLogResult = newSession.Save(eventLog);
                        newSession.Flush();
                        if (eventLogResult is Guid eventLogResultId)
                        {
                            _eventLogIdContentBySession.Add(new KeyValuePair<DateTime, Tuple<Guid, Guid, string, Guid>>(DateTime.UtcNow, Tuple.Create(sessionId, referenceAuditable.TargetIdReference, referenceAuditable.Reason, eventLogResultId)));
                        }

                    }
                }
                else
                {
                    if (eventLog.Parameters is EventData eventData)
                    {
                        eventData.AddData(changedProperties);
                        eventLog.Parameters = eventData;
                        newSession.SaveOrUpdate(eventLog);
                        newSession.Flush();
                    }
                }
            }
        }

        private static void CleanSessionByContents()
        {
            if (_eventLogIdContentBySession == null)
            {
                _eventLogIdContentBySession = new List<KeyValuePair<DateTime, Tuple<Guid, Guid, string, Guid>>>();
                return;
            }
            _eventLogIdContentBySession.RemoveAll(x => x.Key.AddHours(1) < DateTime.UtcNow);
        }

        private static Guid GetEventLogIdBySession(Guid sessionId, Guid contentId, string reason)
        {
            foreach (var eventLogSession in _eventLogIdContentBySession)
            {
                if (eventLogSession.Value.Item1 == sessionId && eventLogSession.Value.Item2 == contentId && string.Equals(eventLogSession.Value.Item3, reason, StringComparison.CurrentCultureIgnoreCase))
                {
                    return eventLogSession.Value.Item4;
                }
            }
            return Guid.Empty;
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
    }
}