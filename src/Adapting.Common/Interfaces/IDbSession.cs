namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Contiene las funciones para abrir y cerrar sesión
    /// </summary>
    public interface IDbSession
    {
        /// <summary>
        /// Inicializa la sesión con el framework de burrow
        /// </summary>
        void OpenDbSession();


        /// <summary>
        /// Cierra la sesión con el framework de burrow
        /// </summary>
        void CloseDbSession();
    }
}
