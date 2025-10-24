namespace Adapting.Document.Services
{
    using Common.Interfaces;
    using Domain;

    public interface IRegistryService : IService
    {
        /// <summary>
        /// Obtiene el siguiente código de registro
        /// </summary>
        /// <param name="mode">Modo de alta: normal, entrada o salida</param>
        /// <param name="commit">Indica si hay que persistir el código solicitado</param>
        /// <returns></returns>
        string GetRegistryCode(DocumentRegistryMode? mode, bool commit);
    }
}
