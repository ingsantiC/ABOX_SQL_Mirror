namespace Adapting.Core.Contents
{
    public interface IProperty
    {
        /// <summary>
        /// Obtiene el código único de la propiedad.
        /// </summary>
        /// <value>Código único de la propiedad.</value>
        string Code { get; }

        /// <summary>
        /// Obtiene el nombre de la propiedad de forma únivoca, preferiblemente concatenando
        /// el código del esquema al código del metadato.
        /// </summary>
        /// <value>El nombre de la propiedad.</value>
        string Label { get;  }

        /// <summary>
        /// Obtiene el tipo de la propiedad.
        /// </summary>
        /// <value>El tipo de la propiedad.</value>
        string Type { get; }
    }
}