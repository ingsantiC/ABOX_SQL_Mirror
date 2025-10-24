namespace Adapting.Core.Interfaces
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Metadata;
    using Workflow;

    public interface IMultipleTransitionFilter
    {
        /// <summary>
        /// Tipo de la entidad
        /// </summary>
        EntityTypeBase EntityType { get; set; }

        /// <summary>
        /// Indica qué tipo de filtrado vamos a obtener con las transiciones masivas (Por ahora: tipo y workflow)
        /// </summary>
        MultipleTransitionFilterType MultipleTransitionFilterType { get; set; }

        /// <summary>
        /// Nombre de la transición a ejecutar
        /// </summary>
        string Transition { get; set; }

        /// <summary>
        /// Hace el binding del filtro de las transiciones masivas
        /// </summary>
        /// <param name="controllerContext"></param>
        /// <param name="bindingContext"></param>
        void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext);


        /// <summary>
        /// Realiza la validación del filtro introducido
        /// </summary>
        /// <param name="controller"></param>
        void Validate(Controller controller);

        /// <summary>
        /// Aplica el filtro recogido en el Binding
        /// </summary>
        /// <param name="collection">Listado sin filtrar</param>
        /// <returns>Listado filtrado</returns>
        IEnumerable<object> Apply(IEnumerable<object> collection);
    }
}
