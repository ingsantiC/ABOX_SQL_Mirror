namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Un parser se encarga de generar un string con sentido a partir de un objeto dado.
    /// Se usa en la capa de presentación para formatear datos.
    /// </summary>
    /// <typeparam name="T">Tipo del dato a formatear</typeparam>
    public interface IParser<T>
    {
        /// <summary>
        /// Interpreta el objeto especificado.
        /// </summary>
        /// <param name="data">El dato a interpretar.</param>
        /// <returns>Una cadena con el resultado.</returns>
        string Parse(T data);
    }
}