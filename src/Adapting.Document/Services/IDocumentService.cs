namespace Adapting.Document.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Core.Web.Models;
    using Common.Interfaces;
    using Common.Messaging;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Domain;
    using Core.Workflow;
    using NHibernate;
    using Utils;
    using Core.Application;
    using CodeGenerators.Context;
    using Adapting.Document.Serializers;
    using Adapting.Document.Helpers;
    using Adapting.Document.Domain.Compress;

    public interface IDocumentService : IService
    {

        #region DocumentType
        DocumentType GetDocumentType(Guid id);
        DocumentType GetDocumentType(string code);
        DocumentType SaveDocumentType(DocumentType documentType);
        DocumentType UpdateDocumentType(DocumentType documentType);
        ChangeEntityTypeResult ChangeDocumentType(Document document, DocumentType documentType, bool generateChangeDocumentTypeLog = true);
        bool DeleteDocumentType(DocumentType documentType);
        bool DeleteDocumentType(Guid id);
        IQueryable<DocumentType> FindAllDocumentTypes();
        IQueryable<DocumentType> FindAllDocumentTypesWithInactive();

        /// <summary>
        /// Devuelve los tipos documentales que tienen la imagen indicada
        /// </summary>
        /// <param name="imageGuid"></param>
        /// <returns></returns>
        IQueryable<DocumentType> FindAllDocumentTypesWithImage(Guid imageGuid);

        /// <summary>
        /// Devuelve un string con los códigos de los tipos docs del expediente separados por coma ","
        /// </summary>
        /// <param name="caseFolder"></param>
        /// <returns></returns>
        string FindAllDocumentTypesInCasefolderFormatted(CaseFolder caseFolder);
        /// <summary>
        /// Obtiene todos los tipos documentales usando QueryOver
        /// </summary>
        /// <returns></returns>
        IQueryOver<DocumentType, DocumentType> FindAllQueryDocumentTypes();
        IQueryOver<DocumentType, DocumentType> FindAllQueryDocumentTypesWithInactive();

        IList<DocumentType> FindAllRootDocumentTypes();
        IList<DocumentType> FindPossibleParentDocumentTypes(DocumentType documentType);
        bool ExistDocumentType(string code);
        IList<DocumentType> FindDocumentTypesByCodeExceptActual(string code, Guid id);
        IList<DocumentType> FindAllDocumentTypeByParent(DocumentType parentDocumentType);
        IList<DocumentType> FindAllDocumentTypeWithInactiveByParent(DocumentType parentDocumentType);

        /// <summary>
        /// Tipos documentales hijos cuyo código cumpla con la expresión regular.
        /// </summary>
        /// <param name="parentDocumentType"></param>
        /// <param name="regularExpression"></param>
        /// <returns></returns>
        IEnumerable<DocumentType> FindAllDocumentTypeByParentAndCode(DocumentType parentDocumentType, string regularExpression);
        IList<DocumentType> CalculateAllParentsDocumentsTypes(DocumentType documentType);
        IList<DocumentType> GetAllLockedDocumentTypes();
        string GenerateDocumentTypeCode(EntityTypeBase parentEntityType);
        #endregion

        #region Document
        Document GetDocument(Guid id);
        /// <summary>
        /// Obtiene la última verisión del documento con el código especificado
        /// </summary>        
        Document GetDocument(string code);
        /// <summary>
        /// Obtiene el documento de la versión indicada
        /// </summary>        
        Document GetDocument(string code, string versionLabel);

        [Obsolete("OJO: Este método NO tiene en cuenta si el padre ha sido cambiado, y no reconstruirá la caché de permisos en el caso de que así sea. Utilizar SaveDocument(Document document, bool rebuildHierachie) indicando si se ha cambiado el padre del Document (y por tanto hay que reconstruir la jerarquía)")]
        Document SaveDocument(Document document);
        Document SaveDocument(Document document, bool rebuildHierachie);
        Document SaveDocument(Document document, bool rebuildHierachie, bool withEvents, bool changeDateModified = true);
        Document SaveAboxStep1Document(Document document, bool rebuildHierachie);
        Document SaveAboxStep2Document(Document document);
        [Obsolete("Usar SaveDocument")]
        Document UpdateDocument(Document document);
        Document GetActiveDocumentVersionByCode(string code);
        Document GetDocumentByCodeAndVersion(string code, string version);
        IEnumerable<Document> GetAllDocumentVersions(string code);

        Workflow GetDocumentWorkflow(Document document, out string workflowName);
        DocumentMainFileType ShowViewAndEditButton(Document document);
        DocumentMainFileType ShowViewAndEditButton(File file);

        ErrorResult DeleteDocument(Guid id);
        ErrorResult DeleteDocument(Document document);
        ErrorResult DeleteDocument(Document document, CaseFolder currentCaseFolder);
        ErrorResult DeleteDocumentReference(Document document, CaseFolder currentCaseFolder);
        void DeleteDocument(Document document, IPrincipal user);

        IQueryable<Document> FindAllDocuments();
        IQueryOver<Document, Document> FindAllDocumentsQueryOver();
        IList<Document> GetRelatedDocuments(Document document);

        IQueryOver<ContentRelation, ContentRelation> GetRelationsQueryOver(StaticContent content);

        /// <summary>
        /// Busca todos los documentos evaluando el permiso que tiene el usuario sobre el contenido
        /// </summary>
        /// <param name="user"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        IQueryOver<Document, Document> FindAllAllowedDocuments(IPrincipal user, string permission);
        IQueryable<Document> FindAllAllowedDocumentsQueryable(IPrincipal user, string permission);
        IQueryOver<Document, Document> FindAllDocumentsByFieldAndValue(Field field, string value);
        IQueryOver<CaseFolder, CaseFolder> FindAllCaseFoldersByFieldAndValue(Field field, string value);

        /// <summary>
        /// Obtiene todos los documentos para los que el usuario tiene permiso <paramref name="permission"/> y que se encuentra dentro de
        /// los Guids definidos por el parametro <paramref name="guids"/>
        /// </summary>
        /// <param name="user">Usuario al cual validar permiso</param>
        /// <param name="permission">Permiso a validar</param>
        /// <param name="guids">Listado de guids a filtrar dentro del resutado, en el caso que sea nula o vacia
        /// se retorna todos los documentos permitidos</param>
        /// <returns>listado filtrado de documentos</returns>
        IQueryOver<Document, Document> FindAllAllowedDocuments(IPrincipal user, string permission, IEnumerable<Guid> guids);

        /// <summary>
        /// Ordena el listado de documentos por un atributo del contenido, si no se puede ordenar por ese atributo se ordena por defecto por código.
        /// </summary>
        /// <param name="c"></param>
        /// <param name="column"></param>
        /// <param name="descending"></param>
        /// <returns></returns>
        IQueryOver<Document, Document> OrderDocumentsBy(IQueryOver<Document, Document> c, string column,
                                                        bool @descending);

        IQueryOver<CaseFolder, CaseFolder> OrderCaseFoldersBy(IQueryOver<CaseFolder, CaseFolder> c, string column,
                                                    bool @descending);


        bool ExistDocument(string code);
        bool LockDocument(Document document);
        void UnlockDocument(Document document);
        void ArchiveDocument(Document document);
        void UnArchiveDocument(Document document);
        void LabelDocument(Document document);
        void UndoLabelDocument(Document document);
        string GenerateDocumentCode(EntityTypeBase entityType, Folder folder);
        string GenerateDocumentCode(EntityTypeBase entityType, Folder folder, DocumentRegistryMode mode);
        string GenerateDocumentCode(EntityTypeBase entityType, Folder folder, DocumentRegistryMode mode, bool commit);
        string GenerateDocumentCode(EntityTypeBase entityType, Folder folder, DocumentRegistryMode mode, bool commit, Class clase);
        string GenerateDocumentCode(EntityTypeBase entityType, Folder folder, DocumentRegistryMode mode, bool commit, bool withProtection);
        string GenerateDocumentCode(EntityTypeBase entityType, Folder folder, DocumentRegistryMode mode, bool commit, bool withProtection, Class clase);
        string GenerateDocumentCode(DocumentCodeGenerationContext context, bool commit);
        string GenerateDocumentCode(DocumentCodeGenerationContext context, bool commit, bool withProtection);


        /// <summary>
        /// Indica si el código del documento es editable en el alta (nunca en edición)
        /// </summary>        
        bool IsCodeEditable();
        /// <summary>
        /// Obtiene el número de documentos que contiene una carpeta, teniendo en cuenta las subcarpetas y los permisos del usuario actual
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        int GetChildDocumentsCount(Folder folder, IPrincipal user);

        Document CreateAndSaveDocumentCopy(Document original, Folder folder, IPrincipal user);
        Document CreateAndSaveDocumentCopy(Document original, Folder folder, IPrincipal user, bool createAnnex);

        Document CreateAndSaveDocumentCopyWithRegistryMode(Document original, Folder folder, IPrincipal user, DocumentRegistryMode mode);
        Document CreateAndSaveDocumentCopyWithRegistryMode(Document original, Folder folder, IPrincipal user, Guid versionSerieId, DocumentRegistryMode mode);
        Document CreateAndSaveDocumentCopyWithRegistryMode(Document original, Folder folder, IPrincipal user, Guid versionSerieId, DocumentRegistryMode mode, bool createAnnex);
        Document CreateAndSaveDocumentCopyWithRegistryMode(Document original, Folder folder, IPrincipal user, Guid versionSerieId, DocumentRegistryMode mode, bool createAnnex, bool duplicateRelations);
        Document CreateAndSaveDocumentCopyWithClass(Document original, Folder folder, IPrincipal user, Guid versionSerieId, DocumentRegistryMode mode, bool createAnnex, bool duplicateRelations, Class _class, EntityTypeBase entityTypeBase = null);



        ErrorResult ValidateVersion(string version);
        ErrorResult ValidateExistingVersion(Guid versionSerieId, string version);
        ErrorResult ValidateExistingVersion(string code, string version);

        /// <summary>
        /// Obtiene una nueva versión del documento pasado como parámetro
        /// </summary>
        /// <param name="versionSerieId">Id de la serie de la que se creará una nueva versión</param>
        /// <param name="majorVersion">Indica si la versión será mayor (1.0, 2.0) o menor (0.1, 0.2)</param>
        /// <param name="description">Comentarios del cambio de versión</param>        
        /// <returns></returns>
        Document GetNewVersion(Guid versionSerieId, bool majorVersion, string description, bool anonimoVersion = false);

        /// <summary>
        /// Obtiene una nueva versión del documento pasado como parámetro
        /// </summary>
        /// <param name="versionSerieId">Id de la serie de la que se creará una nueva versión</param>
        /// <param name="majorVersion">Indica si la versión será mayor (1.0, 2.0) o menor (0.1, 0.2)</param>
        /// <param name="description">Comentarios del cambio de versión</param>
        /// <param name="createAnnex">se copia el anexo principal?</param>
        /// <returns></returns>
        Document GetNewVersion(Guid versionSerieId, bool majorVersion, string description, bool createAnnex, bool anonimoVersion = false);

        IEnumerable<Document> GetVersionDocuments(Guid versionSerieId);
        Document GetActiveVersion(Guid versionSerieId);

        void ActivateVersion(Document doc);

        void RenameDocument(Document source, Folder folderCopy, string actionName);

        Document GetLatestDocumentVersion(Guid versionSerieId);
        string GetNextVersionLabel(Guid versionSerieId, bool isMajor, bool isAnonimo = false);
        void DuplicateRelations(Document source, Document target);
        void DuplicateKeywords(Document source, Document target);
        void DuplicateAnnexes(Document source, Document target);

        MvcHtmlString RenderDocument(Document document, string url, Controller controller, IPrincipal user);

        MvcHtmlString RenderDocument(Document document, string url, Controller controller);

        MvcHtmlString RenderListDocument(RenderListViewModel<Document> model, Controller controller);
        #endregion

        #region Folder
        Folder GetFolder(Guid id);
        Folder GetFolder(string code);
        [Obsolete("OJO: Este método NO tiene en cuenta si el padre ha sido cambiado, y no reconstruirá la caché de permisos en el caso de que así sea. Utilizar SaveFolder(Folder c, bool rebuildHierachie) indicando si se ha cambiado el padre de la carpeta (y por tanto hay que reconstruir la jerarquía)")]
        Folder SaveFolder(Folder c);
        Folder SaveFolder(Folder c, bool rebuildHierachie);
        Folder SaveFolder(Folder c, bool rebuildHierachie, bool withEvents);
        Folder MoveDocumentToFolder(Folder folder, IEnumerable<Document> documents, string moved);

        /// <summary>
        /// Mueve los documentos ejecutando la transición especificada
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="documents"></param>
        /// <param name="moved"></param>
        /// <param name="codeTransition"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        TempDataDictionary MoveDocumentToFolderWithTranstions(Folder folder, IEnumerable<Document> documents, string moved, string codeTransition, IPrincipal user);

        /// <summary>
        /// Dentro de las transiciones enviadas, devuelve la que el expediente pueda ejecutar.
        /// </summary>
        /// <param name="caseFolder"></param>
        /// <param name="transitionsInCode"></param>
        /// <returns></returns>
        TransitionInfo GetNextTransitionInCode(Folder caseFolder, string[] transitionsInCode);

        Folder MoveFolderToFolder(Folder folder);
        Folder UpdateFolder(Folder c);
        void DeleteFolder(Folder c);
        void DeleteFolder(Guid id);
        IQueryable<Folder> FindAllFolders();
        IQueryOver<Folder, Folder> FindAllFoldersQO();
        IQueryable<Folder> FindAllRootFolders();
        IList<Folder> FindPossibleParentFolders(Folder folder);
        IList<Folder> FindAllClosedFolders();
        string GenerateFolderCode(Folder parentFolder);
        string GenerateFolderCode(Folder parentFolder, bool commit);
        string GenerateFolderCode(FolderCodeGenerationContext context, bool commit);

        void RenameFolder(Folder source, Folder folderCopy, string actionName);

        /// <summary>
        /// Genera una carpeta protegida para el usuario actual
        /// </summary>
        void CreateUserFolder(string folderDescription, string username);

        /// <summary>
        /// Genera una nueva carpeta que es una copia de la pasada como parámetro
        /// </summary>        
        Folder CreateAndSaveFolderCopy(Folder original, Folder folderParent, IPrincipal user);
        Folder CreateAndSaveFolderCopy(Folder original, Folder folderParent, string action, IPrincipal user);
        #endregion


        string GenerateCaseFolderTypeCode(EntityTypeBase entityType);

        string GenerateCaseFolderElementCode(CaseFolderType caseFolderType);



        /// <summary>
        /// Obtiene el código del siguiente contenido a partir del contenido padre
        /// </summary>
        string GetNextChildStaticContentCode<T>(T staticContent) where T : StaticContent;


        #region CaseFolder
        CaseFolder GetCaseFolder(Guid id);
        CaseFolder GetCaseFolder(string code);
        //[Obsolete("OJO: Este método NO tiene en cuenta si el padre ha sido cambiado, y no reconstruirá la caché de permisos en el caso de que así sea. Utilizar SaveFolder(Folder c, bool rebuildHierachie) indicando si se ha cambiado el padre del expediente (y por tanto hay que reconstruir la jerarquía)")]
        CaseFolder SaveCaseFolder(CaseFolder c, bool rebuildHierachie);
        CaseFolder MoveDocumentToCaseFolderLight(CaseFolder caseFolder, IEnumerable<Document> documents);
        CaseFolder MoveDocumentToCaseFolder(CaseFolder caseFolder, IEnumerable<Document> documents, string moved);
        CaseFolder MoveFolderToCaseFolder(CaseFolder caseFolder);
        CaseFolder UpdateCaseFolder(CaseFolder c);
        void DeleteCaseFolder(CaseFolder c);
        void DeleteCaseFolder(Guid id);
        IQueryable<CaseFolder> FindAllCaseFolders();

        IQueryOver<CaseFolder, CaseFolder> FindAllCaseFoldersQueryOver();
        IList<CaseFolderType> FindAllRootCaseFolderTypes();
        bool ExistCaseFolderType(string code);
        bool ExistFolder(string code);
        CaseFolder CreateAndSaveCaseFolderCopy(CaseFolder original, Folder folderParent, IPrincipal user);
        CaseFolder CreateAndSaveCaseFolderCopy(CaseFolder original, Folder folderParent, string action, IPrincipal user);
        bool IsCaseFolderCodeEditable();
        void LabelCaseFolder(CaseFolder caseFolder);
        void UndoLabelCaseFolder(CaseFolder caseFolder);
        string GenerateCaseFolderCode(EntityTypeBase entityType, Folder folder);
        string GenerateCaseFolderCode(EntityTypeBase entityType, Folder folder, bool commit);
        string GenerateCaseFolderCode(EntityTypeBase entityType, Folder folder, bool commit, bool withProtection);
        string GenerateCaseFolderCode(CaseFolderCodeGenerationContext context, Folder folder, bool commit);
        string GenerateCaseFolderCode(CaseFolderCodeGenerationContext context, Folder folder, bool commit, bool withProtection);
        IList<CaseFolder> GetRelatedCaseFolders(CaseFolder caseFolder);

        /// <summary>
        /// Obtiene todos los expedientes para los que el usuario tiene permiso
        /// </summary>
        /// <param name="user"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        IQueryOver<CaseFolder, CaseFolder> FindAllAllowedCaseFolders(IPrincipal user, string permission);

        /// <summary>
        /// Obtiene todos los expedientes para los que el usuario tiene permiso <paramref name="permission"/> y que se encuentra dentro de
        /// los Guids definidos por el parametro <paramref name="guids"/>
        /// </summary>
        /// <param name="user">Usuario al cual validar permiso</param>
        /// <param name="permission">Permiso a validar</param>
        /// <param name="guids">Listado de guids a filtrar dentro del resutado, en el caso que sea nula o vacia
        /// se retorna todos los expedientes permitidos</param>
        /// <returns>listado filtrado de expedientes</returns>
        IQueryOver<CaseFolder, CaseFolder> FindAllAllowedCaseFolders(IPrincipal user, string permission, IEnumerable<Guid> guids);

        IQueryable<CaseFolder> FindAllAllowedCaseFoldersQueryable(IPrincipal user, string permission);

        /// <summary>
        /// Determina si el id de un contenido representa un expediente
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool IsCaseFolder(Guid id);

        #endregion

        Keyword GetKeyword(Guid id);
        Keyword GetKeyword(string code);
        Keyword SaveKeyword(Keyword keyword);
        Keyword UpdateKeyword(Keyword keyword);
        bool DeleteKeyword(Keyword keyword);
        bool DeleteKeyword(Guid id);
        IList<Keyword> FindAllKeywords();
        IQueryable<Keyword> FindAllKeywordsQueryable();
        Document ConvertToActiveCcompressDocument(DocumentCompressed documentCompressed, string InactiveFileRootPath, string AnnexesRootPath, string ActiveFileRootPath, IList<DocumentFieldValueCompressed> fieldValueCompresseds, IList<AnnexedCompressed> annexeds,
            List<CompressedDocumentRelation> documentRelations, Controller controller, ref string messages);

        CaseFolderType GetCaseFolderType(Guid id);
        CaseFolderType GetCaseFolderType(string code);
        CaseFolderType SaveCaseFolderType(CaseFolderType caseFolderType);
        CaseFolderType UpdateCaseFolderType(CaseFolderType c);
        void DeleteCaseFolderType(CaseFolderType c);
        void DeleteCaseFolderType(Guid id);
        IQueryable<CaseFolderType> FindAllCaseFolderTypes();
        IQueryable<CaseFolderType> FindAllCaseFolderTypesWithInactive();

        bool AssignCaseFolderToContainer(Guid containerId, Guid caseFolderId);
        bool RemoveCaseFolderToContainer(Guid caseFolderId);

        ContainerCaseFolder GetContainerByCaseFolder(Guid caseFolderId);
        ServiceCasefolderState GetServiceByCaseFolder(Guid caseFolderId);

        /// <summary>
        /// Devuelve todos los tipos documentales que contengan dentro del código o del nombre la subcadena enviada
        /// </summary>
        /// <param name="substring"></param>
        /// <param name="regularExpression"></param>
        /// <returns></returns>
        IEnumerable<DocumentType> FindAllDocumentTypesFiltered(string substring, string regularExpression);

        /// <summary>
        /// Devuelve todos los tipos documentales que contengan dentro del código o del nombre la subcadena enviada
        /// y hagan parte de la rama del tipo recibido, especificando si se incluirán sus hijos o no
        /// </summary>
        /// <param name="documentTypeParent"></param>
        /// <param name="substring"></param>
        /// <param name="includeChildren"></param>
        /// <param name="regularExpression"></param>
        /// <returns></returns>
        IEnumerable<DocumentType> FindAllDocumentTypesFiltered(DocumentType documentTypeParent, string substring, bool includeChildren, string regularExpression);
        IList<CaseFolderType> FindCaseFolderTypesByCode(string code);
        IList<CaseFolderType> FindCaseFolderByCodeExceptActual(string code, Guid id);
        ChangeEntityTypeResult ChangeCaseFolderType(CaseFolder casefolder, CaseFolderType caseFolderType, Controller controller);
        ChangeEntityTypeResult ChangeFolderType(Folder folder, FolderType folderType, Controller controller);
        IList<CaseFolderType> CalculateAllParentsCaseFolderTypes(CaseFolderType caseFolderType);
        IList<CaseFolderType> GetAllLockedCaseFolderTypes();
        IList<CaseFolderType> FindAllCaseFolderTypeByParent(CaseFolderType parentcaseFolderType);
        IList<CaseFolderType> FindAllCaseFolderTypeWithInactiveByParent(CaseFolderType parentcaseFolderType);

        FolderType GetFolderType(Guid id);
        FolderType GetFolderType(string code);
        FolderType SaveFolderType(FolderType folderType);
        FolderType UpdateFolderType(FolderType c);
        void DeleteFolderType(FolderType c);
        void DeleteFolderType(Guid id);
        IQueryable<FolderType> FindAllFolderTypes();
        IList<FolderType> FindFolderTypesByCode(string code);
        IList<FolderType> FindFolderTypeByCodeExceptActual(string code, Guid id);
        string GenerateFolderTypeCode(EntityTypeBase entityType);


        /// <summary>
        /// Obtiene un documento esperado de un expediente a partir de su id
        /// </summary>        
        CaseFolderElement GetCaseFolderElement(int id);

        /// <summary>
        /// Obtiene un documento esperado de un expediente a partir de su código
        /// </summary>        
        CaseFolderElement GetCaseFolderElement(string code);
        CaseFolderElement GetPreviusCaseFolderElement(CaseFolderElement element);
        CaseFolderElement GetNextCaseFolderElement(CaseFolderElement element);
        CaseFolderElement GetFirstCaseFolderElement(CaseFolderType caseFolderType);
        CaseFolderElement GetLastCaseFolderElement(CaseFolderType caseFolderType);

        CaseFolderElement SaveCaseFolderElement(CaseFolderElement c);
        CaseFolderElement UpdateCaseFolderElement(CaseFolderElement c);
        void DeleteCaseFolderElement(CaseFolderElement c);
        void DeleteCaseFolderElement(int id);
        void ToogleCaseFolderElementPosition(CaseFolderElement fromElementPosition, CaseFolderElement toElementPosition);
        IQueryable<CaseFolderElement> FindAllCaseFolderElements();
        IQueryable<CaseFolderElement> FindAllCaseFolderElementsByCode(string code);
        IList<CaseFolderElement> FindCaseFolderElementsByType(CaseFolderType caseFolderType);
        bool IsCaseFolderElementCodeEditable();
        IList<CaseFolderElement> FindCaseFolderElementsByCodeExceptActual(string code, int id);

        CaseFolderHolder GetCaseFolderHolder(Guid id);

        /// <summary>
        /// Obtiene un hueco para de un expediente concreto y que contiene el documento indicado
        /// </summary>
        /// <param name="document"> </param>
        /// <param name="caseFolder">Necesario indicarlo porque no tiene porque coincidir con document.Parent (puede que solo esté referenciado)</param>
        CaseFolderHolder GetCaseFolderHolderByDocumentAndCaseFolder(Document document, CaseFolder caseFolder);
        CaseFolderHolder GetCaseFolderHolderByDocumentAndCaseFolderById(Guid documentId, Guid caseFolderId);


        IQueryable<CaseFolderHolder> FindAllCaseFolderHolderByDocument(Document document);
        CaseFolderHolder SaveCaseFolderHolder(CaseFolderHolder caseFolderHolder);
        void DeleteCaseFolderHolder(CaseFolderHolder holder);

        CaseFolder AssignDocumentToHolder(CaseFolder caseFolder, Document document, string holderCode);
        /// <summary>
        /// Asigna un documento al holder indicado. En caso de overwrite sobreescribe el hueco con el documento más viejo
        /// </summary>
        /// <param name="caseFolder"></param>
        /// <param name="document"></param>
        /// <param name="holderCode"></param>
        /// <param name="overwrite"></param>
        /// <returns></returns>
        CaseFolder AssignDocumentToHolder(CaseFolder caseFolder, Document document, string holderCode, bool overwrite);

        CaseFolder AssignDocumentToHolderFromDocumentType(CaseFolder caseFolder, Document document);

        IQueryable<CaseFolderHolder> FindAllCaseFoldeHolders();

        IQueryOver<CaseFolderHolder, CaseFolderHolder> FindAllCaseFolderHoldersQueryOver();

        void MoveToCaseFolderHolder(Document document, CaseFolderHolder holder, StaticContent currentFolder,
                                    bool isreference);


        /// <summary>
        /// Convierte un documento a record, realizando las operaciones necesarias
        /// </summary>
        /// <param name="document"></param>
        void DocumentToRecord(Document document);

        /// <summary>
        /// Anula el record de un documento, realizando las operaciones necesarias
        /// </summary>
        /// <param name="document"></param>
        void RecordToDocument(Document document);

        /// <summary>
        /// Conviert el documento a borrador, lo que implica eliminar el anexo principal
        /// </summary>
        /// <param name="document"></param>
        void DocumentToDraft(Document document);

        /// <summary>
        /// Establece los datos de captura en el alta de un nuevo documento. 
        /// Además de los indicados como parámetro establece automáticamente: version, captureDate, IP, MAC, codeGenerator y originalFormat
        /// </summary>
        /// <param name="document">Documento al que asignar los metadatos</param>
        /// <param name="deviceCode">Código del dispositivo</param>
        /// <param name="deviceName">Nombre del dispositivo</param>
        void SetCaptureValues(Document document, string deviceCode, string deviceName);

        /// <summary>
        /// Establece los metadatos de captura para el modo de registro de E/S: autor, fecha, dispositivo de captura y código del documento previo al registro
        /// </summary>
        /// <param name="document">Documento a pasar por el registro de E/S</param>
        /// <param name="deviceCode">Código del dispositivo que ha realizado el registro</param>
        /// <param name="previousDocumentCode">Código del documento previo al registro</param>
        void SetRegistryCaptureValues(Document document, string deviceCode, string previousDocumentCode);


        /// <summary>
        /// Registra en auditoria información sobre las funciones de Envío y Notificación de documento
        /// </summary>
        /// <param name="staticContent"></param>
        /// <param name="multipleAddress"></param>
        /// <param name="listUserGroup">grupos de usuarios enviados</param>
        /// <param name="message">mensaje que se envia</param>
        void SaveNotificationLog(IEnumerable<StaticContent> staticContent, IMultipleAddress multipleAddress, IList<UserGroup> listUserGroup, string message);

        /// <summary>
        /// Registra en auditoria información sobre las funciones de Envío y Notificación de documento
        /// </summary>
        /// <param name="contents">Lista de contenidos</param>
        /// <param name="multipleAddress">Lista de correos a los que se envia</param>
        /// <param name="listUserGroup">grupos de usuarios enviados</param>
        /// <param name="message">mensaje que se envia</param>
        /// <param name="annexSecondary">se envia anexo secundario</param>
        /// <param name="listEmail">lista de correos externos </param>
        void SaveSendByMailLog(IEnumerable<StaticContent> contents, IMultipleAddress multipleAddress, IList<UserGroup> listUserGroup, string message, Boolean annexSecondary, List<String> listEmail);

        /// <summary>
        /// Guarda el evento enviado
        /// </summary>
        /// <param name="eventLog"></param>
        /// <returns></returns>
        EventLog SaveEventLog(EventLog eventLog);

        /// <summary>
        /// Actualiza en la tabla de configuración el último código de documento insertado
        /// </summary>
        /// <param name="code"></param>
        void UpdateDocumentCodeInConfig(string code);


        /// <summary>
        /// Este método sólo llama al evento de después de la notificación, para poder suscribirse a él traas enviar una notificación
        /// </summary>
        /// <param name="document">Documento que se ha notificado</param>
        /// <param name="recipients">Usuarios a los que se ha realizado el envio</param>
        /// <param name="sender">Usuario que ha realizado la notificación</param>
        void AfterDocumentNotification(Document document, IList<User> recipients, User sender);

        /// <summary>
        /// Este método sólo llama al evento de después de la notificación, para poder suscribirse a él tras enviar una notificación
        /// </summary>
        /// <param name="caseFolder">Expdiente que se ha notificado</param>
        /// <param name="recipients">Usuarios a los que se ha realizado el envio</param>
        /// <param name="sender">Usuario que ha realizado la notificación</param>
        void AfterCaseFolderNotification(CaseFolder caseFolder, IList<User> recipients, User sender);

        Document CreateFileToTemplate(Document doc, File templateFile, string formMetadata, string nameTemplate, string annextype, bool isDynamicTemplate = false, string codeTemplate = "", string body = "", bool withEvents = true);

        Document CreateFileToTemplate(Document doc, File templateFile, string formMetadata, string nameTemplate);


        /// <summary>
        /// Reinicia el workflow de un casefolder
        /// </summary>
        /// <param name="caseFolder"></param>
        /// <param name="targetId"></param>
        void ResetWorkflowCasefolder(CaseFolder caseFolder, Guid targetId);

        /// <summary>
        /// Reinicia el workflow de un casefolder
        /// </summary>
        /// <param name="content"></param>
        /// <param name="targetId"></param>
        void ResetWorkflow(StaticContent content, Guid targetId);

        /// <summary>
        /// Reinicia el workflow de un casefolder
        /// </summary>
        /// <param name="content"></param>
        /// <param name="targetId"></param>
        /// <param name="user"></param>
        void ResetWorkflow(StaticContent content, Guid targetId, IPrincipal user);

        Folder GetDefaultFolderFromFolder(Folder folder);

        Folder GetFolderDefaultToPopupFolder(Guid id);
        /// <summary>
        /// obtiene los documentos de un expediente en el mismo orden que los muestra en el explroador
        /// </summary>
        /// /// <param name="caseFolder">expediente a consultar</param>
        /// <param name="user">el usuario actual para verificacion de permisos</param>
        /// <returns>listado de documentos ordenados igual que en el explorador de expedientes</returns>
        List<Document> GetDocumentsToCaseFolderOrderByExplored(CaseFolder caseFolder, IPrincipal user);

        /// <summary>
        /// Carga un metadato con el numero de paginas del documento, extensiones soportadas(docx,ppt,pdf,tiff)
        /// en caso que la extension no sea soportada el metadato sera 1 por defecto
        /// </summary>
        /// <param name="doc">documento con su fichero</param>
        void CountPagesAnnexe(Document doc);

        /// <summary>
        /// Carga un metadato con el numero de paginas de los anexos secundarios del documento,
        ///  extensiones soportadas(docx,ppt,pdf,tiff) en caso que la extension no sea soportada el metadato sera 1 por defecto
        /// </summary>
        /// <param name="doc">Documento a realizar la operación</param>
        /// <param name="file">Anexo secundario al que se van contar las paginas</param>
        /// <param name="sum">Indica si se suma o se resta la cantidad de paginas al metadato</param>
        void CountPagesAnnexesSecondary(Document doc, File file, bool sum);

        /// <summary>
        /// suma o resta el valor de un metadato segun los parametros 
        /// </summary>
        /// <param name="doc">documento a actualizar</param>
        /// <param name="field">metadato a actualizar</param>
        /// <param name="count">valor a sumar o restar</param>
        /// <param name="sum">true = suma, false = resta</param>
        void SetAccumulatorOrSubstractionValue(Document doc, Field field, int count, bool sum);
        /// <summary>
        /// Cuenta el numero de paginas de un documento, extensiones soportadas(docx,ppt,pdf,tiff)
        /// NOTA: si no reconoce la extencion contara como 1 pagina
        /// </summary>
        /// <param name="path">ruta del archivo a leer</param>
        /// <param name="mimeType">mimetype del archivo</param>
        /// <returns></returns>
        int GetNumPagesToFile(string path, string mimeType);



        /// <summary>
        /// Obtiene el numero de paginas de un anexo
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        int GetNumberOfPagesOfAnnex(File file);

        /// <summary>
        /// crea una copia del tipo documental
        /// </summary>
        /// <param name="docType">tipo documental a copiar</param>
        /// <param name="parent">padre del tipo actual</param>
        /// <returns></returns>
        DocumentType DuplicateDocumentType(DocumentType docType, DocumentType parent);

        /// <summary>
        /// crea una copia de la serie documental
        /// </summary>
        /// <param name="cfType">serie documental a copiar</param>
        /// <param name="parent">padre de la serie a copiar</param>
        /// <returns></returns>
        CaseFolderType DuplicateCaseFolderType(CaseFolderType cfType, CaseFolderType parent);

        bool GetCaseFolderContentReport(CaseFolder caseFolder, Controller controller, string templatePath, string outputPath);

        bool GetCaseFolderContentReportSpreadSheet(XmlFoliationSerializer caseFolderFoliation, Controller controller, string templatePath, string outputPath, CaseFolder caseFolder);
        bool GetCaseFolderContentReportControlSheet(XmlFoliationSerializer caseFolderFoliation, Controller controller, string templatePath, string outputPath, CaseFolder caseFolder);
        bool GetGenerateStickert(string templatePath, string outputPath, CaseFolder caseFolder, XmlFoliationSerializer caseFolderFoliation);


        string GetSignInfoJson(Guid FileId);

        /// <summary>
        /// crea una estructura autómatica de subcarpetas al mover un documento o expediente a una carpeta
        /// </summary>
        /// <param name="content">documento/expediente a mover</param>
        /// <param name="destinationFolder">carpeta destino</param>
        /// <returns></returns>
        Folder CreateAutomaticSubFolder(StaticContent content, Folder destinationFolder);

        void UnlockDocumentType(DocumentType documentType);
        void LockDocumentType(DocumentType documentType);
        void UnlockCaseFolderType(CaseFolderType caseFolderType);
        void LockCaseFolderType(CaseFolderType caseFolderType);
        Class GetClass(Guid id);
        List<Class> GetClass();
        Class GetClass(string Code);

        /// <summary>
        /// Valida si el número es mayor al número límite de configuración.
        /// </summary>
        /// <param name="content">numero a validar</param>
        /// <returns></returns>
        Boolean IsGreaterThanLimit(int numero);

        string KeywordsCodeGenerator();
        Tuple<int, int> GetDocumentCodeMultiple(string Entity, string Class, string Mode, int Increment);
        bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New);


    }
}