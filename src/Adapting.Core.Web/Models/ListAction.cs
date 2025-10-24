namespace Adapting.Core.Web.Models
{
    using System.Web.Routing;


    /// <summary>
    /// Representa una acción en la vista, normalmente del mismo controlador
    /// </summary>
    public class ListAction : IViewAction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ListAction"/> class.
        /// </summary>
        /// <param name="action">Nombre de la acción del controlador.</param>
        /// <param name="actionName">Texto con el nombre de la acción que se le mostrará al usuario final </param>
        public ListAction(string action, string actionName)
        {
            this.Action = action;
            this.ActionName = actionName;
            this.Message = string.Empty;
        }

        /// <summary >
        /// References <see cref="ListAction(string,string)"/>.
        /// </summary>
        /// <param name="action">Nombre de la acción del controlador.</param>
        /// <param name="actionName">Texto con el nombre de la acción que se le mostrará al usuario final </param>
        /// <param name="isNotMultiple">Indica si la acción es multiple</param>
        /// <param name="routeValues">Parametros para construir la ruta de la acción</param>
        public ListAction(string action, string actionName, bool isNotMultiple, object routeValues)
        {
            this.Action = action;
            this.ActionName = actionName;

            this.Message = string.Empty;
            this.RouteValues = new RouteValueDictionary(routeValues);

            if (isNotMultiple)
            {
                this.RouteValues.Add("isNotMultiple", true);
            }

        }
        /// <summary>
        /// References <see cref="ListAction(string,string)"/>.
        /// </summary>
        /// <param name="action">Nombre de la acción del controlador</param>
        /// <param name="actionName">Texto con el nombre de la acción que se le mostrará al usuario final </param>
        /// <param name="routeValues">Parametros para construir la ruta de la acción</param>
        public ListAction(string action, string actionName, object routeValues)
        {
            this.Action = action;
            this.ActionName = actionName;
            this.Message = string.Empty;
            this.RouteValues = new RouteValueDictionary(routeValues);
        }

        /// <summary >
        /// References <see cref="ListAction(string,string)"/>.
        /// </summary>
        /// <param name="action">Nombre de la acción del controlador</param>
        /// <param name="actionName">Texto con el nombre de la acción que se le mostrará al usuario final </param>
        /// <param name="message">Texto con el mensaje que se mostrará antes de ejecutar la acción</param>
        public ListAction(string action, string actionName, string message)
        {
            this.Action = action;
            this.ActionName = actionName;
            this.Message = message;
        }

        /// <summary>
        /// References <see cref="ListAction(string,string)"/>.
        /// </summary>
        /// <param name="action">Nombre de la acción del controlador</param>
        /// <param name="actionName">Texto con el nombre de la acción que se le mostrará al usuario final</param>
        /// <param name="message">Texto con el mensaje que se mostrará antes de ejecutar la acción</param>
        /// <param name="routeValues">Parametros para construir la ruta de la acción</param>
        public ListAction(string action, string actionName, string message, object routeValues)
        {
            this.Action = action;
            this.ActionName = actionName;
            this.Message = message;
            this.RouteValues = new RouteValueDictionary(routeValues);
        }

        /// <summary>
        /// Texto con el nombre de la acción que se le mostrará al usuario final
        /// </summary>
        public string ActionName { get; set; }

        /// <summary>
        /// Nombre de la acción en el controlador
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// Parametros para construir la acción.
        /// </summary>
        public RouteValueDictionary RouteValues { get; set; }

        public string Message { get; set; }

        public bool HasMessage { get { return string.IsNullOrEmpty(this.Message); } }


    }
}