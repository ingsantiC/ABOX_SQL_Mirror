namespace Adapting.Core.Web.Providers
{
    using System;
    using System.Collections.Generic;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Contents;
    using Extensions.Presentations;
    using Presentation;

    /// <summary>
    /// Proveedor encargado de devolver una instacia de la clase que crea el HTML para mostrar un contenido.
    /// </summary>
    [Provider]
    public class ContentPresentationProvider : IProvider
    {
        private IList<IContentPresentation> contentPresentations;

        /// <summary>
        /// Obtiene la clase encargada de generar el Html para un contenido en concreto.
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public IContentPresentation GetContentPresentation(StaticContent content)
        {
            if (contentPresentations == null)
            {
                return new DefaultContentPresentation();

            }

            foreach (var contentPresentation in contentPresentations)
            {
                if (contentPresentation.IsMatch(content))
                {
                    return contentPresentation;
                }
            }

            return new DefaultContentPresentation();
            
        }

        /// <summary>
        /// Se va a usar para casos que no sean static content
        /// </summary>
        /// <param name="nameEntity"></param>
        /// <returns></returns>
        public IContentPresentation GetContentPresentation(string nameEntity)
        {
            if (contentPresentations == null)
            {
                return new DefaultContentPresentation();

            }

            foreach (var contentPresentation in contentPresentations)
            {
                if (contentPresentation.IsMatch(nameEntity))
                {
                    return contentPresentation;
                }
            }

            return new DefaultContentPresentation();
        }

        /// <summary>
        /// Registra un generador de Html de contenidos en el caso que no este registrado.
        /// </summary>
        /// <param name="contentPresentation"></param>
        public void RegisterContentPresentation(IContentPresentation contentPresentation)
        {
            if (contentPresentation == null)
            {
                throw new ArgumentNullException(nameof(contentPresentation));
            }

            if (this.contentPresentations == null)
            {
                this.contentPresentations = new List<IContentPresentation>();
            }

            if (!this.contentPresentations.Contains(contentPresentation))
            {
                this.contentPresentations.Add(contentPresentation);
            }
        }
    }
}
