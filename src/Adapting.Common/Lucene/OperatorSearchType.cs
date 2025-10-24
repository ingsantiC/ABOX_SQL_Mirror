namespace Adapting.Common.Lucene
{
    /// <summary>
    /// Tipo de operador de búsqueda en Lucene
    /// </summary>
    public enum OperatorSearchType
    {
        /// <summary>
        /// Ninguno
        /// </summary>
        None,
        /// <summary>
        /// Mayor que
        /// </summary>
        Greater,
        /// <summary>
        /// Mayor o igual que
        /// </summary>
        GreaterOrEqual,
        /// <summary>
        /// Menor o igual que
        /// </summary>
        LessOrEqual,
        /// <summary>
        /// Menor que
        /// </summary>
        Less,
        /// <summary>
        /// Entre
        /// </summary>
        Between,
        /// <summary>
        /// Igual
        /// </summary>
        Equal,
        /// <summary>
        /// Distinto
        /// </summary>
        NotEqual,
        /// <summary>
        /// Contiene
        /// </summary>
        Contains,
        /// <summary>
        /// Contiene
        /// </summary>
        NotContains,
        /// <summary>
        /// Pefijo
        /// </summary>
        Prefix,
        /// <summary>
        /// Rango
        /// </summary>
        Range,
        /// <summary>
        /// Completo
        /// </summary>
        All,
        /// <summary>
        /// Alguien
        /// </summary>
        Someone,
        /// <summary>
        /// Relativa
        /// </summary>
        Relative,
        /// <summary>
        /// Actual
        /// </summary>
        Current
    }
}
