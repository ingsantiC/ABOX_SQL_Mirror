namespace Adapting.Core.Portal
{
    using System;
    using Common;
    using Contents;

    /// <summary>
    /// Representa una entrada para enrutar dinamicamente urls amigables a acciones de controladores.
    /// ver http://www.kindblad.com/Search-engine-friendly-URLs-in-ASP_NET-MVC
    /// </summary>
    public class FriendlyRoute : PersistentObjectWithTypedId<Guid>
    {
        /// <summary>
        /// Contenido relacionado con la ruta
        /// </summary>
        public virtual StaticContent Content { get; set; }

        public virtual  MenuEntry MenuEntry { get; set; }
        /// <summary>
        /// Idioma de la Url
        /// </summary>
        public virtual string Culture { get; set; }
        /// <summary>
        /// Area que contiene el controlador que representa la Url.
        /// </summary>
        public virtual string Area { get; set; }
        /// <summary>
        /// Controlador que contiene la acción que representa la Url.
        /// </summary>
        public virtual string Controller { get; set; }
        /// <summary>
        /// Accion que se ejecura resolver la ruta de la Url
        /// </summary>
        public virtual string Action { get; set; }

        public virtual string RouteValues { get; set; }

        /// <summary>
        /// Url amigable. Esta ruta es la que van a ver los usuarios.
        /// </summary>
        public virtual string Url { get; set; }


    }
}
