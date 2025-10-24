namespace Adapting.Common.Exceptions
{
    /// <summary>
    /// Registra la excepción que se da lugar al no pasar correctamente el modelo
    /// </summary>
    public sealed class IncorrectModelException : CommonException
    {
        /// <summary>
        /// Lanza la excepción
        /// </summary>
        public IncorrectModelException(): base("No se ha pasado correctamente el parámetro model")
        {
            
        }
    }
}
