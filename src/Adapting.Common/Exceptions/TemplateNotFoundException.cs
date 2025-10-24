namespace Adapting.Common.Exceptions
{
    /// <summary>
    /// Registra la excepción que se da lugar al no encontrarse una plantilla
    /// </summary>
    public sealed class TemplateNotFoundException : CommonException
    {
        /// <summary>
        /// Lanza la excepción
        /// </summary>
        public TemplateNotFoundException() : base("No se ha podido encontrar la plantilla")
        {
            
        }
        
    }
}
