namespace Adapting.Common.Util
{
    /// <summary>
    /// Representa los diferenctes tipos de mensajes que se pueden mostrar por pantalla
    /// </summary>
    public static class MessageType
    {
        /// <summary>
        /// Para mensajes de error
        /// </summary>
        public static string Error = "error";

        /// <summary>
        /// Para mensajes informativos sobre acciones realizadas correctamente
        /// </summary>
        public static string Success = "success";

        /// <summary>
        /// Para mensajes informativos
        /// </summary>
        public static string Info = "info";

        /// <summary>
        /// Para advertir al usuario sobre algo
        /// </summary>
        public static string Warning = "warning";

        /// <summary>
        /// Para indicar un error de validación
        /// </summary>
        public static string Validation = "validation";
    }
}
