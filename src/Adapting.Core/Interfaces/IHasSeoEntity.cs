namespace Adapting.Core.Interfaces
{
    using System.Collections.Generic;
    using Common.Culture;
    using Portal;

    /// <summary>
    /// Representa las entidades con propiedades especificas para la gestión de SEO
    /// </summary>
    public interface IHasSeoEntity
    {
        /// <summary>
        /// Obtiene o establece el titulo por defecto de las paginas que se muestran en el sitio web
        /// </summary>
        CultureString MetaTitle { get; set; }

        /// <summary>
        /// Obtiene o estable la metaetiqueta description por defecto de las páginas del sitio web
        /// </summary>
        CultureString MetaDescription { get; set; }

        /// <summary>
        /// Obtiene o establece las palabras claves por defecto del sitio web
        /// </summary>
        IList<MetaTagListElement> MetaKeyWords { get; set; }
    }
}
