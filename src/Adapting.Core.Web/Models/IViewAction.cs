namespace Adapting.Core.Web.Models
{
    using System.Web.Routing;

    /// <summary>
    /// Define una acción que se va a usar en las vistas, normalmente para crear un ActionLink
    /// </summary>
    public interface IViewAction
    {
        /// <summary>
        /// Texto con el nombre de la acción que se le mostrará al usuario final
        /// </summary>
        string ActionName { get; set; }

        /// <summary>
        /// Nombre de la acción en el controlador
        /// </summary>
        string Action { get; set; }

        /// <summary>
        /// Parametros para construir la acción.
        /// </summary>
        RouteValueDictionary RouteValues { get; set; }
    }
}
