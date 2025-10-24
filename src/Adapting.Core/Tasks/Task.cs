using Adapting.Core.Contents;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Core.Tasks
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using Common;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Validation;
    using Membership;
    using NHibernate.Validator.Constraints;

    public class Task : PersistentObjectWithTypedId<Guid>, ICultureStringEntity<Guid>, IAuditable
    {

        public virtual IList<KeywordNetwork> Keywords { get; set; }
        /// <summary>
        /// Obtiene o establece el nombre de la versión
        /// </summary>
        /// 
        public virtual string VersionLabel { get; set; }

        public virtual DateTime DateCreated { get; set; }

        public virtual DateTime DateModified { get; set; }
        
        /// <summary>
        /// Obtiene o establece el nombre de la tarea
        /// </summary>
        [NotNullNotEmpty]
        public virtual CultureString Name { get; set; }

        /// <summary>
        /// Estado en la que se encuentra la tarea
        /// </summary>
        public virtual TaskState State
        {
            get {
                return this.IsCompleted ? TaskState.Completed : TaskState.Pending;
            }            
        }

        /// <summary>
        /// Obtiene o establece el código del contenido vinculado a la tarea
        /// </summary>
        public virtual string SourceCode { get; set; }

        public virtual Guid SourceId { get; set; }

        /// <summary>
        /// Obtiene o estable el area del contenido vinculado a la tarea
        /// </summary>
        public virtual string SourceArea { get; set; }

        /// <summary>
        /// Obtiene o estable el nombre del contenido vinculado a la tarea
        /// </summary>
        public virtual string SourceName { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del controllador del elemento que generó la tarea (necesario para generar un link al elemento)
        /// </summary>
        public virtual string SourceController { get; set; }

        /// <summary>
        /// Fecha en la que la tarea caducará
        /// </summary>
        public virtual DateTime? ExpirationDate { get; set; }

        /// <summary>
        /// Fecha en la que se mostrará una alarma antes de que la tarea caduque
        /// </summary>
        public virtual DateTime? AlarmDate { get; set; }

        /// <summary>
        /// Obtiene o establece la prioridad de la tarea
        /// </summary>
        public virtual TaskPriority Priority { get; set; }

        /// <summary>
        /// Obtiene o establece los roles a los que la tarea esta asociada
        /// </summary>
        [NotEmptyList]
        public virtual IList<Role> Roles { get; set; }

        /// <summary>
        /// Obtiene o establece una descripción de la tarea u observaciones de la misma
        /// </summary>
        public virtual CultureString Description { get; set; }

        public virtual string AudiTask { get; set; }

        /// <summary>
        /// Indica si la tarea se ha realizado
        /// </summary>
        public virtual bool IsCompleted { get; set; }

        /// <summary>
        /// Hora en que se realizó la tarea
        /// </summary>
        public virtual DateTime? CompletedTime { get; set; }

        /// <summary>
        /// Indica si la tarea se ha archivado
        /// </summary>
        public virtual bool IsArchived { get; set; }

        /// <summary>
        /// Hora en que la tarea se archivó
        /// </summary>
        public virtual DateTime? ArchivedTime { get; set; }

        /// <summary>
        /// Obtiene o establece el código de usuario que creó la tarea
        /// </summary>
        public virtual string UserCreator { get; set; }

        /// <summary>
        /// Obtiene o establece el código de usuario que archivó la tarea
        /// </summary>
        public virtual string UserArchive { get; set; }

        /// <summary>
        /// Obtiene o establece el código de usuario que completó la tarea
        /// </summary>
        public virtual string UserComplete { get; set; }

        /// <summary>
        /// Obtiene o establece el código de usuario que archivó la tarea
        /// </summary>
        public virtual string User { get; set; }

        /// <summary>
        /// Obtiene o establece el workflow que generó la tarea
        /// </summary>
        public virtual Guid? WorkflowId { get; set; }

        /// <summary>
        /// En el caso que la tarea se creara a través del workflow, indica la transición que la originó
        /// </summary>
        public virtual string TransitionName { get; set; }

        /// <summary>
        /// Estado en el que se encontraba la entidad para la que se creó la tarea
        /// </summary>
        public virtual string SourceState { get; set; }

        /// <summary>
        /// Indicará el porcentaje de la tarea realizado
        /// </summary>
        public virtual string Progress { get; set; }

        public virtual TaskCategory Category { get; set; }

        /// <summary>
        /// Obtiene o establece un enlace definido por el usuario a una página (interna o externa) de modo que quede relacionada con la tarea
        /// </summary>
        public virtual string Link { get; set; }

        public virtual string Supervisor { get; set; }

        public virtual string ContactLink1 { get; set; }
        public virtual string ContactLinkTypes1 { get; set; }
        public virtual string ContactLink2 { get; set; }
        public virtual string ContactLinkTypes2 { get; set; }
        public virtual DateTime? SourceDateCreate { get; set; }

        /// <summary>
        /// Obtiene o establece Id Grupo de reparto
        /// </summary>
        public virtual Guid? CastGroup { get; set; }


        /// <summary>
        /// Obtiene o establece un estado de workflow que indica cuando la tarea se archivará
        /// Aparte del nombre del estado, permite dos palabras clave:
        /// "[Never]": indica que nunca se archivará por un cambio de estado
        /// "[OnChangeState]": indica que se archivará en el siguiente cambio de estado
        /// 
        /// En caso de nulo el valor por defecto será "[OnChangeState]"
        /// </summary>
        public virtual string SelfArchivedState { get; set; }

        string IEntity<Guid>.Name
        {
            get { return this.Name.SingleString; }
        }

        public virtual string Reason { get; set; }

        public override string ToString()
        {
            if (this.Name != null)
            {
                return this.Name.SingleString;
            }

            return string.Empty;
        }

        /// <summary>
        /// Valida si el usuario tiene algún rol asociado para la tarea actual
        /// </summary>                
        public virtual bool HasPermission(IPrincipal user)
        {
            if (this.Roles == null) return false;

            if (this.Roles.Any(x => x.Code == Role.All)) return true;

            if (this.Roles.Any(x => x.Code == Role.Registered) && user.Identity.IsAuthenticated) return true;

            return this.Roles.Any(role => user.IsInRole(role.Code));
        }

        public virtual StaticContent GetSource()
        {
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            return contentService.GetContent(SourceId);
        }

        public virtual StaticContent GetFolderSource()
        {
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
           var content = contentService.GetContent(SourceId);

            if (content != null)
            {
                var folder = content.Parent;
                if (folder != null && (folder.GetType().Name.Equals("Folder") || folder.GetType().Name.Equals("CaseFolder")))
                {
                    while (folder.GetType().Name.Equals("CaseFolder"))
                    {
                        folder = folder.Parent;
                    }
                    return contentService.GetContent(folder.Id);
                }
            }
            return null;
        }
        public virtual string GetNameCodeFolderSource()
        {
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var content = contentService.GetContent(SourceId);

            if (content != null)
            {
                var folder = content.Parent;
                if (folder != null && (folder.GetType().Name.Equals("Folder") || folder.GetType().Name.Equals("CaseFolder")))
                {
                    while (folder.GetType().Name.Equals("CaseFolder"))
                    {
                        folder = folder.Parent;
                    }
                    content = contentService.GetContent(folder.Id);
                    return content.Name + "&" + content.Code;
                }
            }
            return "";
        }
        /// <summary>
        /// Valida si la tarea ya esta creada y devuelve la lista de roles.
        /// </summary> 
        public virtual List<Role> IsCreatedTask(Guid id)
        {
            if (SourceId == Guid.Empty || !Roles.Any()) return new List<Role>();
            var taskService = ServiceLocator.Current.GetInstance<ITaskService>();
            var tasks = taskService.FindAllTasks();
            var users = new List<Role>(Roles.Where(x => x.RoleType.Name == "User"));
            var equalTasks = tasks.Where(x => x.Id != id &&
                                              x.SourceId == SourceId &&
                                              x.Category == Category &&
                                              !x.IsArchived);
            if (users.Any())
            {
                var equalUsers = new List<Role>();
                foreach (var user in users)
                {
                    if (equalTasks.Where(x => x.Roles.Contains(user)).Any()) equalUsers.Add(user);
                }
                return equalUsers;
            }
            else
            {
                equalTasks = equalTasks.Where(x => x.Roles.Count(r => Roles.Contains(r)) == Roles.Count);
                if (equalTasks.Any()) return Roles.ToList();
            }
            return new List<Role>();
        }
    }   
    public enum TaskAlertState
    {
        AlertLvl0,
        AlertLvl1,
        AlertLvl2,
        AlertLvl3
    };

    public enum TaskPriority
    {
        Low,
        Normal,
        High
    };

    public enum TaskState
    {      
        AllStates,
        Pending,
        Completed,
        Archived,
        PendingNotArchived,
        PendingArchived,
        CompletedNotArchived,
        CompletedArchived
    }

    /// <summary>
    /// Representa los tipos de auto-archivado de una tarea. Ver descripción de la propiedad Task.SelfArchiveState.
    /// </summary>
    public static class TaskSelfArchive
    {
        /// <summary>
        /// Nunca se arhiva
        /// </summary>
        public static string Never = "[Never]";

        /// <summary>
        /// Al cambiar el estado de la entidad asociada a la tarea
        /// </summary>
        public static string OnChangeState = "[OnChangeState]";

        /// <summary>
        /// Al cambiar a un estado concreto
        /// </summary>
        public static string OnSpecificState = "[SpecificState]";
    }
}
