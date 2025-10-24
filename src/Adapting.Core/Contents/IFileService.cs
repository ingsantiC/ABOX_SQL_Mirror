namespace Adapting.Core.Contents
{
    using System;
    using System.Linq;
    using System.Security.Principal;
    using Common.Interfaces;
    using NHibernate;

    public interface IFileService : IService
    {
        #region FileCategories

        [Obsolete("OJO: Este método NO tiene en cuenta si la categoría ha sido cambiado, y no reconstruirá la caché de permisos en el caso de que así sea. Utilizar SaveFileCategory(StaticContentCategory category, bool rebuildHierachie) indicando si se ha cambiado la categoría (y por tanto hay que reconstruir la jerarquía)")]
        FileCategory SaveFileCategory(StaticContentCategory category);

        /// <summary>
        /// Guardar una categoría de descargables
        /// </summary>
        /// <param name="category"></param>
        /// <param name="rebuildHierarchie">indica si se ha de reconstruir la jerarquía y los permisos</param>
        /// <returns></returns>
        FileCategory SaveFileCategory(StaticContentCategory category, bool rebuildHierarchie);

        /// <summary>
        /// Elimina una categoría de descargables.
        /// </summary>
        /// <param name="category"></param>
        void DeleteFileCategory(StaticContentCategory category);

        /// <summary>
        /// Genera el código para una categoría nueva.
        /// </summary>
        /// <returns></returns>
        string GenerateFileCategoryCode();

        #endregion

        #region Downloads

        /// <summary>
        /// Obtiene un <see cref="DownloadFile"> fichero descargable</see> por id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        DownloadFile GetDowloadFile(Guid id);
        /// <summary>
        /// Obtiene un <see cref="DownloadFile"> fichero descargable</see> por código
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        DownloadFile GetDownloadFile(string code);


        /// <summary>
        /// Guarda una instancia de un <see cref="DownloadFile"> fichero descargable</see>
        /// </summary>
        /// <param name="file"></param>
        /// <param name="rebuildHierarchie"></param>
        /// <returns></returns>
        DownloadFile SaveDownloadFile(DownloadFile file, bool rebuildHierarchie);

        /// <summary>
        /// Elimina una instancia de un <see cref="DownloadFile"> fichero descargable</see>
        /// </summary>
        /// <param name="file"></param>
        void DeleteDownloadFile(DownloadFile file);
        /// <summary>
        /// Obtiene todos los <see cref="DownloadFile"> ficheros descargables</see>
        /// </summary>
        /// <returns></returns>
        IQueryable<DownloadFile> FindAllDownloads();

        /// <summary>
        /// Obtiene todos los <see cref="DownloadFile"> ficheros descargables</see> por <see cref="FileCategory">categoría </see>
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        IQueryable<DownloadFile> FindAllDownloadsByCategory(FileCategory category);

        /// <summary>
        /// Obtiene todos los ficheros de los que se tienen permisos.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        IQueryOver<DownloadFile, DownloadFile> FindAllAllowedDownloadFiles(IPrincipal user, string permission);

        /// <summary>
        /// Genera el código para una instacia de <see cref="DownloadFile"/>
        /// </summary>
        /// <returns></returns>
        string GenerateDownloadFileCode();
        #endregion

        /// <summary>
        /// Obtiene un <see cref="FillDocxDocumentProperties">agregar propiedades de abox a documento de word </see> 
        /// </summary>
        /// <param name="file">fichero a actualizar</param>
        /// <param name="repository">fileRepository del fichero</param>
        /// <returns></returns>
        void FillDocxDocumentProperties(File file, FileRepository repository);

        /// <summary>
        /// Obtiene un <see cref="FillXlsxDocumentProperties">agregar propiedades de abox a documento de word </see> 
        /// </summary>
        /// <param name="file">fichero a actualizar</param>
        /// <param name="repository">fileRepository del fichero</param>
        /// <returns></returns>
        void FillXlsxDocumentProperties(File file, FileRepository repository);
        
        
    }
}
