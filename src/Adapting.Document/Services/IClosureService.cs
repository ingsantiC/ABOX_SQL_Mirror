namespace Adapting.Document.Services
{
    using System.Collections.Generic;
    using System.IO;
    using Common.Interfaces;
    using Core.Membership;
    using Domain;
    using Domain.FiscalClosure;

    public interface IClosureService : IService
    {
        /// <summary>
        /// Genera el XML de cierre de un listado de carpetas en un string
        /// </summary>
        /// <param name="fiscalClosure">Fiscal Closure con los datos de la carpeta a cerrar</param>
        string GenerateFiscalClosureString(FiscalClosure fiscalClosure);

        /// <summary>
        /// Genera el XML de cierre de un listado de carpetas
        /// </summary>
        /// <param name="fiscalClosure">Fiscal Closure con los datos de la carpeta a cerrar</param>
        /// <param name="fileName">Nombre del xml que se genera</param>
        FileStream GenerateFiscalClosureXml(FiscalClosure fiscalClosure, string fileName);

        /// <summary>
        /// Genera el FiscalClosure con los datos de las carpetas a cerrar
        /// </summary>
        /// <param name="folders">Listado de carpetas a cerrar</param>
        FiscalClosure GenerateFiscalClosure(IList<Folder> folders);

        /// <summary>
        /// Cierre fiscal de carpetas
        /// </summary>
        /// <param name="folders">Listado de carpetas a cerrar (se comprobará que efectivamente se puede).</param>
        /// <param name="user">Usuario que realiza el cierre.</param>
        /// <param name="pathCertificate">Ruta del certificado</param>
        /// <param name="privateKey">Clave privada</param>
        /// <param name="description">Texto descriptivo del cierre</param>
        /// <param name="message">Mensaje del resultado</param>
        /// <param name="fiscalClosureXml">Documento actualizado con el XML de cierre</param>
        bool FiscalClosure(IList<Folder> folders, User user, string pathCertificate, string privateKey, string description, out string message, out Document fiscalClosureXml);

        /// <summary>
        /// Determina si la carpeta puede ser cerrada
        /// </summary>
        /// <param name="folder">Carpeta que se quiere analizar si se puede cerrar</param>
        bool CanCloseFolder(Folder folder, string stateName);

        /// <summary>
        /// Devuelve todas las carpetas sobre las que no se puede hacer cierre fiscal:
        /// * No deben estar cerradas.
        /// * Deben tener todos los documentos en el estado correcto.
        /// </summary>
        /// <param name="stateName">Nombre del estado del workflow necesario.</param>
        /// <returns>Listado de carpetas.</returns>
        IList<Folder> FindNotPossibleFiscalClosureFolders(string stateName);
    }
}
