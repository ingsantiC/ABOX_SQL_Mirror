namespace Adapting.Core.Web.Tags
{
    using System.Collections.Generic;
    using System.Web.Mvc;

    public interface IFilterTag
    {
        /// <summary>
        /// Hace el binding del Filtro de etiquetado
        /// </summary>
        /// <param name="controllerContext"></param>
        /// <param name="bindingContext"></param>
        void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext);

        /// <summary>
        /// Aplica el filtro recogido en el Binding
        /// </summary>
        /// <param name="collection">Listado sin filtrar</param>
        /// <returns>Listado filtrado</returns>
        IEnumerable<object> Apply(IEnumerable<object> collection);

        /// <summary>
        /// Crea la etiqueta de la entidad
        /// </summary>
        /// <param name="tempFile">Fichero temporal donde se va a guardar la etiqueta</param>
        /// <param name="code">Código de la entidad</param>
        void CreateLabel(string tempFile, string code);


        /// <summary>
        /// Crea las etiquetas de las entidades seleccionadas
        /// </summary>
        /// <param name="tempFile">Fichero temporal donde se van a guardar las etiquetas</param>
        /// <param name="entities">Listado de entidades a etiquetar</param>
        void CreateLabels(string tempFile, object entities);


        /// <summary>
        /// Marca la entidad como no etiquetada
        /// </summary>
        /// <param name="code">Código de la entidad</param>
        void UndoLabel(string code);


        /// <summary>
        /// Marca las entidades como no etiquetadas
        /// </summary>
        /// <param name="entities">Listado de entidades a etiquetar</param>
        void UndoLabels(object entities);
    }
}
