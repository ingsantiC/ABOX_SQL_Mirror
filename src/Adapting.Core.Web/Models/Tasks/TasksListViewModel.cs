namespace Adapting.Core.Web.Models.Tasks
{
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Tasks;
    using System;
    using Membership;

    public class TasksListViewModel : NhListViewModel<Task>
    {
        public string Title { get; set; }

        public StaticContent Source { get; set; }

        /// <summary>
        /// En caso que el usuario sea administrador de tareas, esta colección servirá para diferenciar las propias de las de los demás
        /// </summary>
        public IEnumerable<Task> OwnTasks { get; set; }

        /// <summary>
        /// Indica si el usuario actual tiene permiso de supervisor de tareas
        /// </summary>
        public bool IsSupervisor { get; set; }

        /// <summary>
        /// Indica si el usuario actual tiene permiso para editar tareas
        /// </summary>
        public bool CanEdit { get; set; }

        /// <summary>
        /// Indica si el usuario actual tiene permiso para crear tareas
        /// </summary>
        public bool CanNew { get; set; }

        /// <summary>
        /// Indicará si mostrar todas las tareas o solo las propias
        /// </summary>
        public bool ShowAll { get; set; }

        /// <summary>
        /// Indicará si mostrar todas las tareas que supervisa o solo las propias
        /// </summary>
        public bool Supervise { get; set; }

        /// <summary>
        /// Contiene el estado actual del filtro
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// Indica si el usuario actual tiene permiso para supervisar las tareas
        /// </summary>
        public bool HasSupervisePermission { get; set; }

        /// <summary>
        /// Indica el sufijo de la transición a ejecutar
        /// </summary>
        public string SuffixOfTransition { get; set; }

        /// <summary>
        /// Obtiene o establece los usuarios seleccionados para la asignación de permisos
        /// </summary>
        public IList<User> SelectedUsers { get; set; }

        /// <summary>
        /// Obtiene o establece las organizaciones seleccionadas para la asignación de permisos
        /// </summary>
        public IList<Organization> SelectedOrganizations { get; set; }

        /// <summary>
        /// Obtiene o establece los roles seleccionados para la asignación de permisos
        /// </summary>
        public IList<Role> SelectedRoles { get; set; }

        public string SelectedTaskCodes { get; set; }

        public IList<String> NotificationResults { get; set; } 

        public bool Notify { get; set; }

        public string CategoriesForFilter { get; set; }

        public string TaskAdvanced { get; set; }

        public string ListMetadataForTask { get; set; }

        public string IndexTaskMass { get; set; }

        public IList<KeywordNetwork> Keywords { get; set; }
        public bool DeleteKeywordsTask { get; set; }

        public bool CaptureUrl { get; set; }

        public bool SkipCurrentUser { get; set; }
        public string UrlBack { get; set; }

    }
}
