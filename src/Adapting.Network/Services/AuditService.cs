namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.Contracts;
    using System.Linq;
    using System.Security.Principal;
    using Common.Data;
    using Common.NH;
    using Common.Attributes;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;   
    using Core.Web.Extensions;
    using NHibernate;
    using Microsoft.Practices.ServiceLocation;

    [Service]
    public class AuditService : IAuditService
    {
        private readonly IRepository<EventLog> EventLogRepository;
        private readonly IRepository<MessageLog> MessageLogRepository;
        private readonly IRepository<AccessLog> AccessLogRepository;
        private readonly IRepository<User> UserRepository;
        private readonly IRepository<StaticContentLog> StaticContentLogRepository;
        private IRepository<TrdVersionLog> _TrdVersionLogRepository;
        private IRepository<TrdVersionLog> TrdVersionLogRepository
        {
            get { return this._TrdVersionLogRepository ?? (this._TrdVersionLogRepository = ServiceLocator.Current.GetInstance<IRepository<TrdVersionLog>>()); }
        }

        public AuditService(IRepository<EventLog> eventLogRepository, IRepository<MessageLog> messageLogRepository, IRepository<AccessLog> accessLogRepository, IRepository<User> userRepository, IRepository<StaticContentLog> staticContentStatisticRepository)
        {
            this.EventLogRepository = eventLogRepository;
            this.MessageLogRepository = messageLogRepository;
            this.AccessLogRepository = accessLogRepository;
            this.UserRepository = userRepository;
            this.StaticContentLogRepository = staticContentStatisticRepository;
        }

        public void RegisterAccionWithMotive(IPrincipal principal, StaticContent staticContent,EventAction action, string description)
        {
            if (string.IsNullOrEmpty(principal.Identity.Name) || staticContent == null)
            {
                return;
            }

            var currentUser = this.GetUserFromPrincipal(principal);
            var userName = "Web service";
            if (currentUser != null)
            {
                Contract.Assert(currentUser.Id != Guid.Empty);
                userName = currentUser.UserName;
            }

            var moduleName = staticContent.GetType().Assembly.GetName().Name;

            // Quitar adapting del principio
            if (moduleName.StartsWith("Adapting.", StringComparison.Ordinal))
            {
                moduleName = moduleName.Substring("Adapting.".Length, moduleName.Length - "Adapting.".Length);
            }

            moduleName = moduleName.ToLowerInvariant();

            // Get IP
            var currentIP = "127.0.0.1"; // Localhost, if not hosted

            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                currentIP = System.Web.HttpContext.Current.Request.UserHostAddress;
            }


            var fullName = staticContent.GetType().FullName;

            var typeEntity = staticContent.GetType();
            if (typeEntity != null)
            {
                var logEntry = new EventLog
                {
                    UserName = userName,
                    Action = action,
                    Date = DateTime.Now.ToUniversalTime(),
                    Ip = currentIP,
                    Target = fullName != null && fullName.Contains(",") ? fullName : string.Format("{0}, {1}", fullName, staticContent.GetType().Assembly.GetName().Name),
                    TargetName = staticContent.Name,
                    TargetId = staticContent.Id,
                    Description = description,
                    Module = moduleName,
                    Parameters = new XmlData(string.Empty)
                };

                this.EventLogRepository.SaveOrUpdate(logEntry);
            }
        }

        public void RegisterAccessDenied(IPrincipal principal, INode node, string description)
        {
            if (string.IsNullOrEmpty(principal.Identity.Name) || node == null)
            {
                return;
            }
            var idProperty = node.GetType().GetProperty("Id");
            Guid guid = Guid.Empty;
            if (idProperty != null)
            {
                Guid.TryParse(idProperty.GetValue(node, null).ToString(), out guid);
            }
            var currentUser = this.GetUserFromPrincipal(principal);
            var userName = "Web service";
            if (currentUser != null)
            {
                Contract.Assert(currentUser.Id != Guid.Empty);
                userName = currentUser.UserName;
            }
            var entity = (object) node;

            var entityName = entity.ToString();

            if (entityName.Length > 255)
            {
                entityName = entityName.Substring(0, 255);
            }

            var moduleName = entity.GetType().Assembly.GetName().Name;

            // Quitar adapting del principio
            if (moduleName.StartsWith("Adapting.", StringComparison.Ordinal))
            {
                moduleName = moduleName.Substring("Adapting.".Length, moduleName.Length - "Adapting.".Length);
            }

            moduleName = moduleName.ToLowerInvariant();

            // Get IP
            var currentIP = "127.0.0.1"; // Localhost, if not hosted

            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                currentIP = System.Web.HttpContext.Current.Request.UserHostAddress;
            }

            var logEntry = new EventLog
            {
                UserName = userName,
                Action = EventAction.AccessDenied,
                Date = DateTime.Now.ToUniversalTime(),
                Ip = currentIP,
                Target = string.Format("{0}, {1}", entity.GetType().FullName, entity.GetType().Assembly.GetName().Name),
                TargetName = entityName,
                TargetId = guid,
                Description = description,
                Module = moduleName,
                Parameters = new XmlData(string.Empty)
            };

            this.EventLogRepository.SaveOrUpdate(logEntry);
        }
        public void RegisterEntityAction(EventLog log)
        {
            this.EventLogRepository.SaveOrUpdate (log);
        }

        public void RegisterEntityAction(EventAction action, IPrincipal principal, object entity, object entityId, string description, params object[] parameters)
        {
            if (entity is ContentRelation)
            {
                var relation = ((ContentRelation)entity);

                if (action == EventAction.Create)
                {
                    entity = relation.Source;
                    entityId = relation.Source.Id;
                }

                if (action == EventAction.Delete)
                {
                    entity = relation.Source;
                    entityId = relation.Source.Id;
                }
            }           

            var currentUser = this.GetUserFromPrincipal(principal);
            var userName = "Web service";
            if (currentUser != null)
            {
                Contract.Assert(currentUser.Id != Guid.Empty);
                userName = currentUser.UserName;
            }
            

            // TODO :: Aun no funciona poner la accion
            Contract.Assert(!string.IsNullOrEmpty(description));
            Contract.Assert(parameters != null);

            var entityName = entity.ToString();

            if (entityName.Length > 255)
            {
                entityName = entityName.Substring(0, 255);
            }

            if (entityName.Contains("AboxReport"))
            {
                var nameProperty = entity.GetType().GetProperty("Name").GetValue(entity, null);
                if(nameProperty != null)
                {
                    var name = nameProperty.ToString();
                    if (!string.IsNullOrEmpty(name))
                    {
                        entityName = name;
                    }                                    
                }              
            }

            var moduleName = entity.GetType().Assembly.GetName().Name;

            // Quitar adapting del principio
            if (moduleName.StartsWith("Adapting.", StringComparison.Ordinal))
            {
                moduleName = moduleName.Substring("Adapting.".Length, moduleName.Length - "Adapting.".Length);
            }

            moduleName = moduleName.ToLowerInvariant();


            // Get IP
            var currentIP = "127.0.0.1"; // Localhost, if not hosted

            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                currentIP = System.Web.HttpContext.Current.Request.UserHostAddress;
            }


            var fullName = entity.GetType().FullName;

            if (entity.ToString() == "Adapting.Document.Domain.TrdVersion")
            {
                fullName = "Versión de TRD/TVD";
            }


            var logEntry = new EventLog
            {
                UserName = userName,
                Action = action,
                Date = DateTime.Now.ToUniversalTime(),
                Ip = currentIP,
                Target = fullName != null && fullName.Contains(",") ? fullName : string.Format("{0}, {1}", fullName, entity.GetType().Assembly.GetName().Name),
                TargetName = fullName,
                TargetId = entityId is Guid ? (Guid)entityId : Guid.Empty,
                Description = description,
                Module = moduleName,
                Parameters = parameters.Length > 0 ? new XmlData(parameters.ToArray()) : new XmlData(string.Empty)
            };

            this.EventLogRepository.SaveOrUpdate(logEntry);
        }
       
        public EventLog RegisterAction(IPrincipal principal, EventAction action, Type target, string module, string description, params object[] parameters)
        {
            var currentUser = this.GetUserFromPrincipal(principal);

            Contract.Assert(currentUser.Id != Guid.Empty);

            // TODO :: Aun no funciona poner la accion
            Contract.Assert(!string.IsNullOrEmpty(description));
            Contract.Assert(parameters != null);

            // Get IP
            var currentIP = "127.0.0.1"; // Localhost, if not hosted

            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                currentIP = System.Web.HttpContext.Current.Request.UserHostAddress;
            }

            var logEntry = new EventLog
                               {
                                   UserName = currentUser.UserName,
                                   Action = action,
                                   Date = DateTime.Now.ToUniversalTime(),
                                   Ip = currentIP,
                                   Target = AuditListener.GetTargetByType(target),
                                   TargetName =
                                       target.ToString().StartsWith("Adapting.") ? string.Empty : target.ToString(),
                                   TargetId = Guid.Empty,
                                   Description = description,
                                   Module = module,
                                   Parameters =
                                       parameters.Length > 0 ? new XmlData(parameters) : new XmlData(string.Empty)
                               };
            

            return this.EventLogRepository.SaveOrUpdate(logEntry);
        }

        public void RegisterAccess(User user, AccessAction action, bool isSuccess, string ip, string reason)
        {
            RegisterAndGetAccess(user, action, isSuccess, ip, reason);
        }

        public AccessLog RegisterAndGetAccess(User user, AccessAction action, bool isSuccess, string ip, string reason)
        {
            Contract.Assert(user != null);
            Contract.Assert(!string.IsNullOrEmpty(ip));

            var entry = new AccessLog
            {
                User = user,
                Action = action,
                Date = DateTime.Now.ToUniversalTime(),
                IsSuccess = isSuccess,
                IP = ip,
                Reason = reason
            };

            this.AccessLogRepository.SaveOrUpdate(entry);
            return entry;
        }

        public EventLog GetEventLog(int id)
        {
            return this.EventLogRepository.Get(id);
        }

        public IQueryable<EventLog> FindAllEventLogEntries()
        {
            return this.EventLogRepository.FindAll();
        }

        public IQueryOver<EventLog, EventLog> FindAllEventLogEntriesQueryOver()
        {
            return this.EventLogRepository.FindAllQueryOver();
        }


        public IQueryable<MessageLog> FindAllMessageLogEntries()
        {
            return this.MessageLogRepository.FindAll();
        }

        public IQueryOver<MessageLog, MessageLog> FindAllMessageLogEntriesQO()
        {
            return this.MessageLogRepository.FindAllQueryOver();
        }

        public MessageLog GetMessageLog(Guid id)
        {
            return this.MessageLogRepository.Get(id);
        }

        public IEnumerable<EventLog> GetEventLogEntries(string module)
        {
            return this.EventLogRepository.FindAll().Where(x => x.Module == module);
        }

        public IEnumerable<EventLog> GetEventLogEntries(string module, string userName)
        {
            return this.EventLogRepository.FindAll().Where(x => x.Module == module && x.UserName == userName);
        }

        public IList<EventLog> GetLastEventLogEntries(int count, string module, string userName)
        {
            var events = this.EventLogRepository.FindAll().OrderByDescending(x => x.Date).Take(count);

            return events.ToList();
        }

        public IEnumerable<AccessLog> FindAllAccessLogEntries()
        {
            return this.AccessLogRepository.FindAll();
        }

        public IQueryOver<AccessLog, AccessLog> FindAllAccessLogEntriesQueryOver()
        {
            return this.AccessLogRepository.FindAllQueryOver();
        }

        public IQueryable<AccessLog> FindAllQueryableAccessLogEntries()
        {
            return this.AccessLogRepository.FindAll();
        }

        public IQueryable<StaticContentLog> FindAllStaticContentLogs()
        {
            return this.StaticContentLogRepository.FindAll();
        }

        public IQueryOver<StaticContentLog, StaticContentLog> FindAllStaticContentLogsQO()
        {
            return this.StaticContentLogRepository.FindAllQueryOver();
        }

        public IEnumerable<StaticContentLog> FindAllStaticContentLogsByUser(User user)
        {
            return this.StaticContentLogRepository.FindAll().Where(x=>x.User==user);
        }

        public void DeleteStaticContentLog(StaticContentLog staticContentLog)
        {
            this.StaticContentLogRepository.Delete(staticContentLog);
        }

        public void DeleteMesssageLog(MessageLog messageLog)
        {
            this.MessageLogRepository.Delete(messageLog);
        }

        public void DeleteStaticContentLogByUserAndInitDateAndEndDate(User user, DateTime? dateInit, DateTime? dateEnd)
        {
            var userStaticContentLogs = FindAllStaticContentLogsByUser(user);

            var staticContentLogsToDelete = dateInit == null ? userStaticContentLogs.Where(x => x.Date <= dateEnd) : userStaticContentLogs.Where(x => x.Date >= dateInit && x.Date <= dateEnd);

            foreach (var staticContentLog in staticContentLogsToDelete)
            {
                this.StaticContentLogRepository.Delete(staticContentLog);
            }
        }

        public int GetStaticContentTimesVisited(StaticContent staticContent)
        {
            return this.StaticContentLogRepository.FindAll().Where(x => x.StaticContent == staticContent).Count();
        }

        public IList<User> GetUsersHaveVisitStaticContent(StaticContent staticContent)
        {
            var logs = this.StaticContentLogRepository.FindAll().Where(x => x.StaticContent == staticContent).ToList();

            var users = new List<User>();
            foreach (var log in logs)
            {
                if (!users.Contains(log.User))
                {
                    users.Add(log.User);
                }
            }          

            //return this.StaticContentLogRepository.FindAll().Where(x => x.StaticContent == staticContent).GroupBy(x => x.User).Count()
            return users;
        }

        public IDictionary<DateTime, int> GetUserAccessNumberByDayInLastWeek()
        {
            var result = (from x in this.AccessLogRepository.FindAll()
                          where
                              x.Date > DateTime.Today.ToUniversalTime().AddDays(-7) &&
                              x.Date <= DateTime.Today.ToUniversalTime().AddDays(1) &&
                              x.Action == AccessAction.LogOn
                          select x).ToList();
            
            var group = from x in result                         
                        group x by x.Date.ToLocalTime().Date
                        into g 
                            select new { g.Key, Total = g.Count() };
            
            return group.ToDictionary(g => g.Key, g => g.Total);            
        }

        public StaticContentLog GetStaticContentStatistic(StaticContent staticContent, User user)
        {
            return this.StaticContentLogRepository.FindOne(x => x.StaticContent == staticContent && x.User == user);
        }

        public StaticContentLog SaveOrUpdateStaticContentStatistic(StaticContent staticContent, string userName)
        {
            var user = this.UserRepository.FindOne(x => x.UserName == userName);

            var currentIp = "127.0.0.1"; // Localhost, if not hosted

            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                currentIp = System.Web.HttpContext.Current.Request.RealUserHostAddress();
            }

            var moduleName = staticContent.GetType().Assembly.GetName().Name;

            // Quitar adapting del principio
            if (moduleName.StartsWith("Adapting.", StringComparison.Ordinal))
            {
                moduleName = moduleName.Substring("Adapting.".Length, moduleName.Length - "Adapting.".Length);
            }

            moduleName = moduleName.ToLowerInvariant();

            var log = new StaticContentLog
                          {
                              Date = DateTime.Now.ToUniversalTime(),
                              Ip = currentIp,
                              StaticContent = staticContent,
                              Target = staticContent.GetType(),
                              Module = moduleName,
                              User = user
                          };

            return this.StaticContentLogRepository.SaveOrUpdate(log);          
        }

        public void DeleteEvenLogs(DateTime? startDate, DateTime? endDate)
        {
            if (endDate == null)
                return;

            var eventLogsToDelete = startDate == null ? EventLogRepository.FindAll().Where(x => x.Date <= endDate.Value.ToUniversalTime()) : EventLogRepository.FindAll().Where(x => x.Date >= startDate.Value.ToUniversalTime() && x.Date <= endDate.Value.ToUniversalTime());
            
            foreach (var eventLog in eventLogsToDelete)
            {
                EventLogRepository.Delete(eventLog);
            }
        }

        public void DeleteMessageLogs(DateTime? startDate, DateTime? endDate)
        {
            if (endDate == null)
                return;

            var messageLogsToDelete = startDate == null ? MessageLogRepository.FindAll().Where(x => x.SentDate <= endDate.Value.ToUniversalTime()) : MessageLogRepository.FindAll().Where(x => x.SentDate >= startDate.Value.ToUniversalTime() && x.SentDate <= endDate.Value.ToUniversalTime());

            foreach (var messageLog in messageLogsToDelete)
            {
                MessageLogRepository.Delete(messageLog);
            }
        }

        public void DeleteAccessLogs(DateTime? startDate, DateTime? endDate)
        {
            if (endDate == null)
                return;

            var accessLogsToDelete = startDate == null ? AccessLogRepository.FindAll().Where(x => x.Date <= endDate.Value.ToUniversalTime()) : AccessLogRepository.FindAll().Where(x => x.Date >= startDate.Value.ToUniversalTime() && x.Date <= endDate.Value.ToUniversalTime());

            foreach (var accessLog in accessLogsToDelete)
            {
                AccessLogRepository.Delete(accessLog);
            }
        }

        public void DeleteStaticContentLogs(DateTime? startDate, DateTime? endDate)
        {
            if (endDate == null)
                return;

            var staticContentLogsToDelete = startDate == null ? StaticContentLogRepository.FindAll().Where(x => x.Date <= endDate.Value.ToUniversalTime()) : StaticContentLogRepository.FindAll().Where(x => x.Date >= startDate.Value.ToUniversalTime() && x.Date <= endDate.Value.ToUniversalTime());

            foreach (var staticContentLog in staticContentLogsToDelete)
            {
                StaticContentLogRepository.Delete(staticContentLog);
            }
        }

        public void Initialize()
        {
            throw new System.NotImplementedException();
        }

        private User GetUserFromPrincipal(IPrincipal principal)
        {
            if (principal.Identity != null)
            {
                if (!string.IsNullOrEmpty(principal.Identity.Name))
                {
                    return this.UserRepository.FindOne(u => u.UserName == principal.Identity.Name);
                }
            }

            return null;
        }

        #region TrdVersionLog

        public int CountTrdVersionTimesVisited(Guid entityId)
        {
            return this.TrdVersionLogRepository.FindAll().Where(x => x.EntityId == entityId).Count();
        }

        public IQueryable<TrdVersionLog> GetTrdVersionTimesVisited(Guid entityId)
        {
            return this.TrdVersionLogRepository.FindAll().Where(x => x.EntityId == entityId);
        }

        public TrdVersionLog RegisterVisitTrdVersion(Guid entityId, string userName, object target)
        {
            if (Guid.Empty == entityId || string.IsNullOrEmpty(userName) || target == null)
                return null;

            var user = this.UserRepository.FindOne(x => x.UserName == userName);
            if (user == null)
                return null;

            TrdVersionLog trdVersionLog = new TrdVersionLog().BuildTrdVersionLog(user, entityId, target);
            return this.TrdVersionLogRepository.SaveOrUpdate(trdVersionLog);
        }


        #endregion

    }
}