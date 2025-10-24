namespace Adapting.Core.Tags
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Interfaces;

    /// <summary>
    /// Funcionalidades básicas para la gestión de tareas
    /// </summary>
    public interface ITagsService : IService
    {
        /// <summary>
        /// Método para obtener las entidades que pueden ser etiquetadas
        /// </summary>
        /// <returns>Un diccionario con las entidades que pueden ser etiquetadas, y su traducción al idioma de la interfaz</returns>
        IDictionary<string, string> LoadLabelableEntities(Controller controller);
    }
}
