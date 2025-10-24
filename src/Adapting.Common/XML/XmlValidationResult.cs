namespace Adapting.Common.XML
{
    /// <summary>
    /// Resultado de valicación de un XML de workflow
    /// </summary>
    public enum XmlValidationResult
    {
        /// <summary>
        /// Ok, validación correcta
        /// </summary>
        Ok = 0,
        /// <summary>
        /// Documento XML inválido
        /// </summary>
        Invalid,
        /// <summary>
        /// Documento XSD no encontrado
        /// </summary>
        XsdFileNotFound,
        /// <summary>
        /// Documento XML no encontrado
        /// </summary>
        XmlFileNotFound,
        /// <summary>
        /// Nombre de estado no definido
        /// </summary>
        NameStateNotDefined,
        /// <summary>
        /// Nombre de rol no encontrado
        /// </summary>
        RoleNameNotFound,
    }
}
