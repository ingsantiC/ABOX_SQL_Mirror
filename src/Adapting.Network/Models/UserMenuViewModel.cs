namespace Adapting.Network.Models
{
    using Core.Search;
    using System.Linq;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Adapting.Core.Metadata;
    using Microsoft.Practices.ServiceLocation;

    public class UserMenuViewModel
    {
        private ICustomFieldService _customFieldService;
        private ICustomFieldService CustomFieldService { get { return this._customFieldService ?? (this._customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }
        /// <summary>
        /// Obtiene o establece el número de tareas pendientes asociadas al usuario
        /// </summary>
        public int PendingTasks { get; set; }

        /// <summary>
        /// Obtiene o establece el número de tareas realizadas para el usuario actual
        /// </summary>
        public int CompletedTasks { get; set; }

        /// <summary>
        /// Obtiene o establece el número de tareas creadas por el usuario actual
        /// </summary>
        public int CreatedTasks { get; set; }

        /// <summary>
        /// Obtiene o establece el número de tareas pendientes de todos los usuarios
        /// </summary>
        public int AllPendingTasks { get; set; }

        /// <summary>
        /// Indica si el usuario actual es gestor de tareas (puede ver la suyas y las de los demás)
        /// </summary>
        public bool IsTaskManager { get; set; }

        /// <summary>
        /// Marcadores creados por el usuario
        /// </summary>
        public IQueryable<SavedSearch> Bookmarks { get; set; }

        /// <summary>
        /// Categorias de marcadores
        /// </summary>
        public IList<SavedSearchCategory> BookmarkCategories { get; set; }

        public bool ContentMetadata()
        {
            var metadataField = CustomFieldService.GetField("fileExplorerNew");
            if (metadataField != null) {
                return true;
            }
            return false;
        }
    }
}
