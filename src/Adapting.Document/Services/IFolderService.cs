namespace Adapting.Document.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using Common.Interfaces;
    using Core.Contents;
    using Domain;
    using NHibernate;

    public interface IFolderService : IService
    {
        /// <summary>
        /// Cierra una carpeta, por lo que se congela su contenido (record state)
        /// </summary>
        /// <param name="folder"></param>
        void CloseFolder(Folder folder);

        /// <summary>
        /// Cierra una carpeta, por lo que se congela su contenido (record state), excepto sus subcarpetas
        /// </summary>
        /// <param name="folder"></param>
        void CloseFolderWithOutFolder(Folder folder);

        /// <summary>
        /// Valida que un expediente/carpeta se pueda cerrar
        /// </summary>
        /// <returns>Mensaje de error, en el caso que lo haya</returns>
        string CloseFolderValidation(Folder folder);

        /// <summary>
        /// Abre una carpeta y su contenido, su contenido deja de ser record
        /// </summary>
        /// <param name="folder"></param>
        void OpenFolder(Folder folder);

        /// <summary>
        /// Abre una carpeta y sus expedientes, su contenido deja de ser record, excepto las subcarpetas
        /// </summary>
        /// <param name="folder"></param>
        void OpenFolderWithOutFolders(Folder folder);
        
        /// <summary>
        /// Devuelve la ruta a un fichero comprimido con todos los documentos
        /// de la carpeta especificada.
        /// </summary>
        /// <param name="folder">Carpeta a exportar.</param>
        /// <param name="parentPath">Ruta raíz del sistema de ficheros a usar.</param>
        /// <returns>Ruta al fichero creado.</returns>
        string GenerateFolderWithAnnexes(Folder folder, string parentPath);

        /// <summary>
        /// Devuelve la ruta a un fichero comprimido con todos los documentos de la carpeta especificada, filtrando por el tipos documentales enviados
        /// </summary>
        /// <param name="folder">Carpeta a exportar.</param>
        /// <param name="parentPath">Ruta raíz del sistema de ficheros a usar.</param>
        /// <param name="documentTypesCodes"></param>
        /// <returns>Ruta al fichero creado.</returns>
        string GenerateFolderWithAnnexes(Folder folder, string parentPath, string documentTypesCodes);

        /// <summary>
        /// Guarda auditoria del zip creado
        /// </summary>
        /// <param name="staticContent">contendido desde donde se ejecuto la accion</param>
        /// <param name="pathLog">ruta del log con los nombres de los ficheros</param>
        void CreateAnnexesZipLog(StaticContent staticContent, string pathLog);

        /// <summary>
        /// Devuelve la ruta a un fichero comprimido con todos los documentos envaidos
        /// </summary>
        /// <param name="documents">documentos a comprimir</param>
        /// <param name="parentPath">Ruta raíz del sistema de ficheros a usar.</param>
        /// <returns></returns>
        string GenerateFolderWithAnnexes(List<Document> documents, string parentPath);

        /// <summary>
        /// Devuelve la ruta a un fichero comprimido con todos los documentos entre las fechas indicadas
        /// </summary>
        /// <param name="documents">documentos a comprimir</param>
        /// <param name="parentPath">Ruta raíz del sistema de ficheros a usar.</param>
        /// /// <param name="FromDate">Fecha inicial</param>
        /// <param name="ToDate">Fecha final</param>
        /// <returns></returns>
        string GenerateFolderWithAnnexesByDates(Folder folder, string parentPath, DateTime? FromDate, DateTime? ToDate, bool WithAnnex = false);

        /// <summary>
        /// Valida la cantidad de documentos y tamaños de archivo, antes de crear el zip 
        /// </summary>
        /// <param name="documents">Validar documentos a comprimir</param>
        /// <param name="parentPath">Ruta raíz del sistema de ficheros a usar.</param>
        /// <param name="FromDate">Fecha inicial</param>
        /// <param name="ToDate">Fecha final</param>
        /// <returns></returns>
        bool ValidateAnnexesInFolder(Folder folder, DateTime? FromDate, DateTime? ToDate, long totalSize, int totalDocuments, bool WithAnnex = false);

        /// <summary>
        /// Devuelve todas las carpetas que son padre de la carpeta actual.
        /// </summary>
        /// <param name="folder">Carpeta actual.</param>
        /// <returns>Listado de carpetas.</returns>
        IList<Folder> CalculateAllParentFolders(Folder folder);

        [Obsolete("Usar la función específica CalculateAllParentFolders")]
        IList<INode> CalculateAllParentNodes(INode folder);

        /// <summary>
        /// Archiva todos los documentos de la carpeta especificada y sus subcarpetas
        /// </summary>   
        /// <param name="folder">Carpeta a restaurar</param>
        void Restore(Folder folder);

        /// <summary>
        /// Archiva todos los documentos de la carpeta especificada y sus subcarpetas
        /// </summary>   
        /// <param name="folder">Carpeta a archivar</param>
        void Archive(Folder folder);

        /// <summary>
        /// Archiva todos los documentos y expedientes de la carpeta especificada sin incluir las subcarpetas
        /// </summary>
        /// <param name="folder"></param>
        void ArchiveWithOutFolders(Folder folder);

        /// <summary>
        /// Desarchiva todos los documentos de la carpeta especificada y sus subcarpetas
        /// </summary>   
        /// <param name="folder">Carpeta a archivar</param>
        void UnArchive(Folder folder);

        /// <summary>
        /// Desarchiva todos los documentos y expedientes de la carpeta especificada sin incluir las subcarpetas
        /// </summary>
        /// <param name="folder"></param>
        void UnArchiveWithOutFolders(Folder folder);

        /// <summary>
        /// Determina si la carpeta second es hija de la carpeta first, porque en ese caso no se podrá mover
        /// dado que crearía un blucle.
        /// </summary>
        /// <param name="first">Carpeta a comprobar.</param>
        /// <param name="second">Carpeta a comprobar si es hija de la primera.</param>
        /// <returns>True si la carpeta second es hija de first.</returns>
        bool IsChildFolder(Folder first, Folder second);

        /// <summary>
        /// Obtiene las carpetas hijas, para que no se tengan en cuenta los documentos.
        /// </summary>
        /// <param name="folder">Carpeta padre.</param>
        /// <returns>Colección con las subcarpetas</returns>
        IEnumerable<Folder> FindChildFolders(Folder folder);

        /// <summary>
        /// Obtiene los expedientes hijos, para que no se tengan en cuenta los documentos.
        /// </summary>
        /// <param name="folder">Carpeta padre.</param>
        /// <returns>Colección con los subexpedientes.</returns>
        IEnumerable<Folder> FindChildCaseFolders(Folder folder);

        /// <summary>
        /// Obtiene las carpetas y expedientes hijos, para que no se tengan en cuenta los documentos.
        /// </summary>
        /// <param name="folder">Carpeta padre.</param>
        /// <returns>Colección con las subcarpetas y subexpedientes</returns>
        IQueryable<Folder> FindChildFoldersAndCaseFolders(Folder folder);

        /// <summary>
        /// Obtiene un queryOver de todas las carpetas
        /// </summary>
        IQueryOver<Folder, Folder> FindAllFolderQueryOver();

        /// <summary>
        /// Obtiene todas las carpetas y expedientes a los que tiene permiso el usuario.
        /// </summary>
        /// <param name="folder">Contenido Padre</param>
        /// <param name="principal">Usuario</param>
        /// <param name="permission">Permiso</param>
        /// <returns></returns>
        IQueryOver<Folder, Folder> FindAllowedChildFoldersAndCaseFolders(Folder folder, IPrincipal principal, string permission);

        IEnumerable<Folder> FindAllowedChildFoldersAndCaseFoldersPaged(Folder folder, IPrincipal principal, string permission, int? page, int? size, out int count);

        /// <summary>
        /// Ordena el listado de carpetas por un atributo del contenido, si no se puede ordenar por ese atributo se ordena por defecto por código.
        /// </summary>
        /// <param name="c"></param>
        /// <param name="column"></param>
        /// <param name="descending"></param>
        /// <returns></returns>
        IQueryOver<Folder, Folder> OrderFoldersQuery(IQueryOver<Folder, Folder> c, string column, bool @descending);

        /// <summary>
        /// Establece el valor por el que se va a ordenar la consulta sobre los expedientes.
        /// </summary>
        /// <param name="c"></param>
        /// <param name="column"></param>
        /// <param name="descending"></param>
        /// <returns></returns>
        IQueryOver<CaseFolder, CaseFolder> OrderCaseFoldersQuery(IQueryOver<CaseFolder, CaseFolder> c, string column,bool @descending); 
        /// <summary>
        /// Obtiene el numero de subcarpetas de una carpeta evaluando los permisos del usuarios.
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="principal"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        int CountAllowChidFolders(Folder folder, IPrincipal principal, string permission);

        /// <summary>
        /// Obtiene el numero de subcarpetas y expedientes de una carpeta evaluando los permisos del usuarios.
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="principal"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        int CountAllowedChildFoldersAndCaseFolders(Folder folder, IPrincipal principal, string permission);


        /// <summary>
        /// Obtiene las subcarpetas de una carpeta evaluando los permisos del usuarios.
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="principal"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        IQueryOver<Folder, Folder> FindAllowedChidFolders(Folder folder, IPrincipal principal, string permission);
        
        /// <summary>
        /// Obtiene las subcarpetas páginados de una carpeta evaluando los permisos del usuarios.
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="principal"></param>
        /// <param name="permission"></param>
        /// <param name="page"></param>
        /// <param name="size"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        IEnumerable<Folder> FindAllowedChidFoldersPaged(Folder folder, IPrincipal principal, string permission, int? page, int? size,  out int count );
        
        /// <summary>
        /// Obtiene todas las carpetas raiz evaluando los permisos del usuario
        /// </summary>
        /// <param name="principal"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        IEnumerable<Folder> FindAllowedRootFolders(IPrincipal principal, string permission);
        /// <summary>
        /// Obtiene los documentos hijos de una carpeta, sin importar los permisos
        /// </summary>
        /// <param name="folder">Carpeta contenedora.</param>
        /// <returns>Colección de documentos.</returns>
        IQueryable<Document> FindChildDocuments(Folder folder);

        /// <summary>
        /// Obtiene todos los documentos de una carpeta evaluando los permisos del usuario.
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="principal"></param>
        /// <param name="permission"></param>
        /// <returns>IQueryOver para continuar añadiendo criterios de Nhibernate</returns>
        IQueryOver<Document,Document> FindAllowedChildDocuments(Folder folder, IPrincipal principal, string permission);

        /// <summary>
        /// Devuelve el número de documentos que tiene una carpeta, sin importar los permisos.
        /// </summary>
        /// <param name="folder">Carpeta padre.</param>
        /// <returns>Recuento de documentos.</returns>
        int CountDocuments(Folder folder);

        /// <summary>
        /// Crea la jerarquía de carpetas a partir de la jerarquía de organizaciones. 
        /// </summary>
        /// <returns>Indica si se ha creado la jerarquía</returns>
        bool CreateFolderHierarchyFromOrganization(Guid organizationId);

        void GenerateOrganizationsFoldersHierarchy();

        /// <summary>
        /// Obtiene la carpeta relacionada con la organización.
        /// </summary>
        /// <param name="organizationId"></param>
        /// <returns></returns>
        Folder FindFolderByOrganization(Guid organizationId);

        IQueryOver<CaseFolder, CaseFolder> FindAllFiltered(IPrincipal principal, string permission);

        /// <summary>
        /// Asigna Record a los Folders
        /// </summary>
        /// <param Folder="folder"></param>
        /// <returns></returns>
        void FolderToRecord(Folder folder);
        /// <summary>
        /// Elimina Record a los Folders
        /// </summary>
        /// <param Folder="folder"></param>
        /// <returns></returns>
        void RecordToFolder(Folder folder);
        /// <summary>
        /// Recalclar Record a los Folders
        /// </summary>
        /// <param Folder="folder"></param>
        /// <returns></returns>
        bool CheckRecord(Folder folder);
        /// <summary>
        /// Elimina Record a los Hijo del Folder
        /// </summary>
        /// <param Folder="folder"></param>
        /// <returns></returns>
        void RecordToFolderChildrens(Folder folder);

    }
}
