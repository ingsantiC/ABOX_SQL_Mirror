namespace Adapting.Core.Web.Extensions
{
    using System;
    using System.Collections.Generic;
    using Core.Contents;

    /// <summary>
    /// Representa un selector de contenidos generico para crear una relación con otro contenido.
    /// </summary>
    public class ContentsCollector
    {
        private IList<StaticContent> contents;


        /// <summary>
        /// Obtiene o establece el controlador desde donde se creó el selector.
        /// </summary>
        public string SourceController { get; private set; }

        /// <summary>
        /// Obtiene o establece el Area desde donde se creó el selector.
        /// </summary>
        public string SourceArea { get; private set; }

        /// <summary>
        /// Obtiene o establece la acción desde donde se creó el selector.
        /// </summary>
        public string SourceAction { get; private set; }

        /// <summary>
        /// Obtiene o establece la acción donde se confirmarán las relaciones con los contenidos del selector.
        /// </summary>
        public string ConfirmationAction { get; private set; }
        public bool Hide { get; set; }

        public IHasRelatedContents SourceEntity { get; set; }

        public ContentsCollector(string sourceController, string sourceArea, string sourceAction, string confirmationAction)
        {
            this.SourceController = sourceController;
            this.SourceArea = sourceArea;
            this.SourceAction = sourceAction;
            this.ConfirmationAction = confirmationAction;

            contents = new List<StaticContent>();
        }

        /// <summary>
        /// Añade un contenido al selector.
        /// </summary>
        /// <param name="content">Contenido a añadir</param>
        public void AddContent(StaticContent content)
        {
            if (!this.Contains(content))
            {
                contents.Add(content);
            }
        }

        /// <summary>
        /// Elimina un contenido del selector.
        /// </summary>
        /// <param name="content">Contenido a eliminar</param>
        public void RemoveContent(StaticContent content)
        {
            if (this.Contains(content))
            {
                contents.Remove(content);
            }

        }

        /// <summary>
        /// Evalua si el contenido ya esta dentro del selector.
        /// </summary>
        /// <param name="content">Contenido a evaluar</param>
        /// <returns></returns>
        public bool Contains(StaticContent content)
        {
            return this.contents.Contains(content);
        }

        /// <summary>
        /// Obtiene todos los contenidos incluidos en el selector.
        /// </summary>
        /// <returns></returns>
        public IList<StaticContent> GetContents()
        {
            return contents;
        }
    }
}
