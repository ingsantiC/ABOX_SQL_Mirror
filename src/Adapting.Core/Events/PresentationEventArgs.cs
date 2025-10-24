namespace Adapting.Core.Events
{
    using Core.Contents;
    using Adapting.Common.Messaging;
    using System.Collections.Generic;
    using Adapting.Core.Template;

    public class PresentationEventArgs : System.ComponentModel.CancelEventArgs
    {
        /// <summary>
        /// Contenido que se va a presentar
        /// </summary>
        public StaticContent Content { get; set; }

        /// <summary>
        /// Listado de etiquetas que se van a usar para la presentación del contenido
        /// </summary>
        public IList<TemplateFieldValue> TemplateFieldValues { get; set; }

        /// <summary>
        /// Plantilla que se va a aplicar para la presentación del contenido
        /// </summary>
        public Template Template { get; set; }

        /// <summary>
        /// Mensaje de resultado a la aplicación de la plantilla
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Url base de la aplicación en la que se va a presentar el contenido. 
        /// <remarks>Comprobar si tiene valor</remarks>
        /// </summary>
        public string AppUrl { get; set; }

    }
}
