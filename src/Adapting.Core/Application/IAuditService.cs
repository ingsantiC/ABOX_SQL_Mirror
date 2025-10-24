namespace Adapting.Core.Application
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using Common.Interfaces;
    using Common.NH;
    using Contents;
    using Membership;
    using NHibernate;

    public interface IAuditService : IService
    {
        void RegisterEntityAction(EventLog log);

        /// <summary>
        /// Registra en auditoria una acción en abox
        /// </summary>
        /// <param name="principal">Usuario actual</param>
        /// <param name="action">Tipo de acción realizada</param>
        /// <param name="target">Tipo de la clase sobre la que se audita</param>
        /// <param name="module">Módulo de abox donde se realiza la acción</param>
        /// <param name="description">Descripción de la acción</param>
        /// <param name="parameters"></param>
        EventLog RegisterAction(IPrincipal principal, EventAction action, Type target, string module, string description, params object[] parameters);

        /// <summary>
        /// Registra en auditoria una acción que se ha realizado sobre un contenido en abox
        /// </summary>
        /// <param name="principal">Usuario actual</param>
        /// <param name="action">Tipo de acción realizada</param>
        /// <param name="entity">Entitdad sobre la que se ha realizado la acción</param>
        /// <param name="entityId">Id de la entitdad sobre la que se ha realizado la acción</param>
        /// <param name="description">Descripción de la acción</param>
        /// <param name="parameters"></param>
        void RegisterEntityAction(EventAction action, IPrincipal principal, object entity, object entityId, string description, params object[] parameters);

        void RegisterAccess(User user, AccessAction action, bool isSuccess, string ip, string reason);
        AccessLog RegisterAndGetAccess(User user, AccessAction action, bool isSuccess, string ip, string reason);

        EventLog GetEventLog(int id);

        /// <summary>
        /// Obtiene todos los eventos del sistema.
        /// </summary>
        /// <returns></returns>
        IQueryable<EventLog> FindAllEventLogEntries();
        IQueryOver<EventLog, EventLog> FindAllEventLogEntriesQueryOver();

        /// <summary>
        /// Obtiene todas las entradas del log a filtrando por módulo
        /// </summary>
        /// <returns></returns>
        IEnumerable<EventLog> GetEventLogEntries(string module);

        /// <summary>
        /// Obtiene todas las entradas del log a filtrando por módulo y usuario
        /// </summary>
        /// <returns></returns>        
        IEnumerable<EventLog> GetEventLogEntries(string module, string userName);

        /// <summary>
        /// Obtiener las últimas entradas del log filtrando por módulo y usuario
        /// </summary>
        /// <returns></returns>
        IList<EventLog> GetLastEventLogEntries(int count, string module, string userName);

        /// <summary>
        /// Obtiene todas los entradas del log de mensajes.
        /// </summary>
        /// <returns></returns>
        IQueryOver<MessageLog, MessageLog> FindAllMessageLogEntriesQO();
        MessageLog GetMessageLog(Guid id);

        IQueryable<MessageLog> FindAllMessageLogEntries();

        IEnumerable<AccessLog> FindAllAccessLogEntries();

        IQueryOver<AccessLog, AccessLog> FindAllAccessLogEntriesQueryOver();

        IQueryable<AccessLog> FindAllQueryableAccessLogEntries();

        IQueryable<StaticContentLog> FindAllStaticContentLogs();

        IQueryOver<StaticContentLog, StaticContentLog> FindAllStaticContentLogsQO();

        IEnumerable<StaticContentLog> FindAllStaticContentLogsByUser(User user);

        void DeleteStaticContentLog(StaticContentLog staticContentLog);

        void DeleteStaticContentLogByUserAndInitDateAndEndDate(User user, DateTime? dateInit, DateTime? dateEnd);

        /// <summary>
        /// Obtiene el número de visitas de un contenido estático
        /// </summary>
        /// <param name="staticContent"></param>
        /// <returns></returns>
        int GetStaticContentTimesVisited(StaticContent staticContent);

        /// <summary>
        /// Obtiene el listado de usuarios diferentes que han visitado un contenido estático
        /// </summary>
        /// <param name="staticContent"></param>
        /// <returns></returns>
        IList<User> GetUsersHaveVisitStaticContent(StaticContent staticContent);

        IDictionary<DateTime, int> GetUserAccessNumberByDayInLastWeek();

        StaticContentLog GetStaticContentStatistic(StaticContent staticContent, User user);

        /// <summary>
        /// Si existe una entrada de estadísticas para este StaticContentLog, acualizo el contador, sino crearé una nueva entrada
        /// </summary>
        /// <param name="staticContentStatistic"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        StaticContentLog SaveOrUpdateStaticContentStatistic(StaticContent staticContentStatistic, string userName);

        void DeleteEvenLogs(DateTime? startDate, DateTime? endDate);
        void DeleteMessageLogs(DateTime? startDate, DateTime? endDate);

        void DeleteMesssageLog(MessageLog messageLog);
        void DeleteAccessLogs(DateTime? startDate, DateTime? endDate);
        void DeleteStaticContentLogs(DateTime? startDate, DateTime? endDate);

        void RegisterAccessDenied(IPrincipal principal, INode node, string messageAudit);

        void RegisterAccionWithMotive(IPrincipal principal, StaticContent staticContent, EventAction action, string description);

        #region TrdVersionLog

        /// <summary>
        /// Obtiene el numero de veces que han visitado TrdVersion
        /// </summary>
        /// <param name="entityId"></param>
        int CountTrdVersionTimesVisited(Guid entityId);
        /// <summary>
        /// Obtiene la veces que han visitado TrdVersion
        /// </summary>
        /// <param name="entityId"></param>
        IQueryable<TrdVersionLog> GetTrdVersionTimesVisited(Guid entityId);
        /// <summary>
        /// Registra la visita de un usuario a la TrdVersion
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="userName"></param>
        /// <param name="target"></param>
        TrdVersionLog RegisterVisitTrdVersion(Guid entityId, string userName, object target);

        #endregion

    }
}