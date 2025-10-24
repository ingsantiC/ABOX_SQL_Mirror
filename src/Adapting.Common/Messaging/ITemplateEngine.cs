namespace Adapting.Common.Messaging
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Interfaz para los sistemas de plantillas
    /// </summary>
    public interface ITemplateEngine
    {
        /// <summary>
        /// Extensión de los ficheros de entrada que se aceptan
        /// </summary>
        string InputExtension { get; }
        
        /// <summary>
        /// Extensión de los ficheros de salida que se aceptan
        /// </summary>
        string OutputExtension { get; }
        
        /// <summary>
        /// Aplicar los valores especificados a la plantilla indicada
        /// </summary>
        /// <param name="templateFile">Ruta del fichero con la plantilla.</param>
        /// <param name="outputFile">Ruta del fichero de salida con la plantilla completada.</param>
        /// <param name="fieldValues">Listado de valores a usar en la plantilla</param>
        void ApplyTemplate(string templateFile, string outputFile, IList<TemplateFieldValue> fieldValues);

        /// <summary>
        /// Aplicar los valores especificados a la plantilla indicada
        /// </summary>
        /// <param name="templateFile">Ruta del fichero con la plantilla.</param>
        /// <param name="outputFile">Ruta del fichero de salida con la plantilla completada.</param>
        /// <param name="fieldValues">Listado de valores a usar en la plantilla</param>
        [Obsolete("El tercer parámetro de tipo diccionario solo se utiliza en FormEntryFormViewModel")]
        void ApplyTemplate(string templateFile, string outputFile, IDictionary<Guid, TemplateFieldValue> fieldValues);

        /// <summary>
        /// Trae la lista de codigos de metadatos insertados en la plantilla.
        /// </summary>
        string[] GetMetadataCodes(string templateFile);
    }
}
