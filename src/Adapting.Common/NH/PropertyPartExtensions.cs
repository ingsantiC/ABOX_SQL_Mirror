namespace Adapting.Common.NH
{
    using FluentNHibernate.Mapping;

    /// <summary>
    /// Métodos de extensión para los mappings de Fluent NHibernate
    /// </summary>
    public static class PropertyPartExtensions
    {
        /// <summary>
        /// Establece la longitud máxima de un campo de texto al máximo para que genere los
        /// campos con tipo nvarchar(MAX) y no nvarchar(255) en SQL Server.
        /// </summary>
        /// <param name="map">Propiedad mapeada.</param>
        /// <returns>La propiedad mapeada modificada.</returns>
        public static PropertyPart WithMaxLength(this PropertyPart map)
        {
            return map.Length(4001);
        }
    }
}
