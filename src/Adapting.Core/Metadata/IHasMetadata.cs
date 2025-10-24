namespace Adapting.Core.Metadata
{
    using System.Collections.Generic;
    using Contents;
    using Web.Contents;

    /// <summary>
    /// Interfaz usada para indicar que una entidad tiene metadatos. Se usa para la exportación
    /// de los metadatos a la hora de indexar.
    /// </summary>
    public interface IHasMetadata
    {
        /// <summary>
        /// Gets the schemas. Es decir, las secciones de metadatos.
        /// </summary>
        /// <value>The schemas.</value>
        IList<Schema> Schemas { get; }

        /// <summary>
        /// Gets the metadata. Un diccionario con los campos y los valores.
        /// </summary>
        /// <value>The metadata dictionary.</value>
        IDictionary<IProperty, IPropertyValue> Metadata { get; }
    }
}