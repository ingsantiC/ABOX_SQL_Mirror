namespace Adapting.Core.Web.Models
{
    using System.Collections.Generic;
    using System.Web;

    public class BaseViewModel
    {
        public BaseViewModel()
        {
            this.Files = new Dictionary<string, HttpPostedFileBase>();
        }


        public PageInfo PageInfo { get; set; }

        /// <summary>
        /// Lista de acciones relacionadas, que se muestra en la zona derecha de la pantalla
        /// </summary>
        public IList<RelatedActionsGroup> RelatedActions { get; set; }

        /// <summary>
        /// Lista de botones. Aparecen en los listados, y en las fichas de ver de las entidades
        /// </summary>
        public IList<ListAction> ButtonActions { get; set; }

        /// <summary>
        /// Lista de acciones del combo de más acciones. Aparecen en los listados,
        /// y en las fichas de ver de las entidades.
        /// </summary>
        public IList<ListAction> DropDownActions { get; set; }

        /// <summary>
        /// Lista de botones de una ficha cuando la pestaña seleccionada contiene una entidad 
        /// diferente a la de la ficha.
        /// </summary>
        public IList<ListAction> EntitySuperiorButtonActions { get; set; }

        /// <summary>
        /// Lista de acciones del combo de una ficha cuando la pestaña seleccionada contiene
        /// una entidad diferente a la de la ficha.
        /// </summary>
        public IList<ListAction> EntitySuperiorDropDownActions { get; set; }

        /// <summary>
        /// Lista de las acciones que realizan las pestañas de la izquierda de una ficha.
        /// </summary>
        public IList<RelatedAction> LeftTabsActions { get; set; }

        /// <summary>
        /// Lista de las acciones que realizan las pestañas de la derecha de una ficha.
        /// </summary>
        public IList<RelatedAction> RigthTabsActions { get; set; }

        /// <summary>
        /// Acción a la cual redirige el Botón de Cancelar de una ficha o listado
        /// </summary>
        public ListAction CancelAction { get; set; }

        /// <summary>
        /// Acción a la cual redirige el Botón de Guardar.
        /// </summary>
        public string ActionToRedirect { get; set; }

        /// <summary>
        /// Nombre de la pestaña que se muestra al cargar el formulario de edición.
        /// </summary>
        public string SelectedTab { get; set; }

        public IDictionary<string, HttpPostedFileBase> Files { get; set; }
    }
}