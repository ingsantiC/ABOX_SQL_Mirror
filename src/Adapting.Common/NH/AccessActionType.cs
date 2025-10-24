namespace Adapting.Common.NH
{
    using NHibernate.Type;

    /// <summary>
    /// Tipos de acciones de los accesos
    /// </summary>
    public enum AccessAction
    {
        /// <summary>
        /// Entrada al sistema
        /// </summary>
        LogOn,

        /// <summary>
        /// Salida del sistema
        /// </summary>
        LogOff
    }

    /// <summary>
    /// Tipo de datos para persistir el tipo de acción en NHibernate
    /// </summary>
    public class AccessActionType : EnumStringType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessActionType"/> class.
        /// </summary>
        public AccessActionType() : base(typeof(AccessAction), 255)
        {
        }
    }
}