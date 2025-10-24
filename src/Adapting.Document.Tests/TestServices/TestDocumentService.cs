using Adapting.Document.Services.CodeGenerators.Context;

namespace Adapting.Document.Tests.TestServices
{
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Common.Messaging;
    using Core.Forms;
    using Core.Membership;
    using Core.Template;
    using Document.Domain;
    using Document.Services;
    using Common.Culture;
    using Core.Contents;
    using Core.Metadata;
    using Core.Web.Models;
    using Core.Workflow;
    using System;
    using System.Collections.Generic;
    using NHibernate;
    using Core.Application;
    using Document.Utils;
    using Adapting.Document.Serializers;
    using Adapting.Document.Helpers;
    using Document.Domain.Compress;

    public class TestDocumentService : IDocumentService
    {
        private readonly Document doc1;
        private readonly Document doc2;
        private readonly Document doc3;

        private readonly DocumentType rootDocumentType;
        private readonly DocumentType documentType1;

        private readonly Folder folder1;

        private readonly CaseFolder caseFolder1;
        private readonly CaseFolder caseFolder2;

        private readonly CaseFolderType caseFolderType1;
        private readonly CaseFolderElement caseFolderElement1;
        private readonly CaseFolderHolder caseFolderHolder2;

        private readonly FolderType folderType;
        private readonly IList<FolderType> folderTypes;

        private readonly IList<DocumentType> documentTypes;
        private readonly List<Document> documents;
        private readonly IList<Folder> folders;
        private readonly IList<CaseFolder> caseFolders;
        private readonly IList<CaseFolderElement> caseFolderElements;
        private readonly IList<CaseFolderType> caseFolderTypes;
        private readonly IList<Form> forms;
        private readonly IList<FormField> formFields;
        private readonly IList<Keyword> keywords;
        private readonly IList<Template> templates;

        private readonly Folder inbox;
        private readonly Folder finanzas;
        private readonly Folder contabilidad;
        private readonly Folder empleados;
        private readonly Folder administracion;
        private readonly Folder facturacion;
        private readonly Folder anyo2008;
        private readonly Folder anyo2009;
        private readonly Folder primerSemestre;
        private readonly Folder segundoSemestre;

        private readonly Form formulario1;
        private readonly Form formulario2;

        private readonly FormField formField1;
        private readonly FormField formField2;

        private readonly Keyword keyWord1;
        private readonly Keyword keyWord2;

        private readonly Template template1;
        private readonly Template template2;

        public Document ConvertToActiveCcompressDocument(DocumentCompressed documentCompressed, string InactiveFileRootPath, string AnnexesRootPath, string ActiveFileRootPath,
            IList<DocumentFieldValueCompressed> fieldValueCompresseds, IList<AnnexedCompressed> annexeds, List<CompressedDocumentRelation> documentRelations, Controller controller, ref string message)
        {
            Document document = new Document { };
            return document;
        }
        public TestDocumentService()
        {
            formulario1 = new Form { Code = "c1", Name = new CultureString("es", "formulario1") };
            formulario2 = new Form { Code = "c2", Name = new CultureString("es", "formulario2") };
            formField1 = new FormField { Code = "c1", Name = new CultureString("es", "formField1"), Form = formulario1, Type = "text" };
            formField2 = new FormField { Code = "c2", Name = new CultureString("es", "formField2"), Form = formulario1, Type = "text" };

            keyWord1 = new Keyword
            {
                Name = "es",
                Code = "Palabra",
                Word = new CultureString("es", "Palabra"),
                Definition = new CultureString("es", "Definición palabra")
            };

            keyWord2 = new Keyword
            {
                Name = "es",
                Code = "Palabra dos",
                Word = new CultureString("es", "Palabra dos"),
                Definition = new CultureString("es", "Definición palabra dos")
            };
            template1 = new Template
            {
                Name = "template 1",
                Entity = TemplateEntity.Form,
            };

            template2 = new Template
            {
                Name = "template 2",
                Entity = TemplateEntity.Form
            };

            inbox = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Inbox</value></string>"), Author = "super", Code = Folder.InboxCode, IsProtected = true };
            finanzas = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Finanzas</value></string>"), Author = "super", Code = Folder.RootCode, IsProtected = false };
            contabilidad = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Contabilidad</value></string>"), Author = "super", Code = "1.1", IsProtected = false };
            empleados = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Empleados</value></string>"), Author = "super", Code = "1.2", IsProtected = false };
            administracion = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Administración</value></string>"), Author = "super", Code = "1.3", IsProtected = false };
            facturacion = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Facturación</value></string>"), Author = "super", Code = "1.1.1", IsProtected = false };
            anyo2008 = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Año 2008</value></string>"), Author = "super", Code = "1.1.1.1", IsProtected = false };
            anyo2009 = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Año 2009</value></string>"), Author = "super", Code = "1.1.1.2", IsProtected = false };
            primerSemestre = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Primer semestre</value></string>"), Author = "super", Code = "1.1.1.2.1", IsProtected = false };
            segundoSemestre = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Segundo semestre</value></string>"), Author = "super", Code = "1.1.1.2.2", IsProtected = false };

            forms = new List<Form>
                       {
                           formulario1,
                           formulario2
                       };

            formFields = new List<FormField>
                             {
                                 formField1,
                                 formField2
                             };

            keywords = new List<Keyword>
                          {
                              keyWord1,
                              keyWord2
                          };

            templates = new List<Template>
                            {
                                template1,
                                template2
                            };

            finanzas.AddChildren(contabilidad);
            finanzas.AddChildren(empleados);
            finanzas.AddChildren(administracion);

            contabilidad.AddChildren(facturacion);

            facturacion.AddChildren(anyo2008);
            facturacion.AddChildren(anyo2009);

            anyo2009.AddChildren(primerSemestre);
            anyo2009.AddChildren(segundoSemestre);

            var workflowFile = new File { Name = "workflowTest", Path = "workflowTest.xml", MimeType = "text/xml" };

            rootDocumentType = new DocumentType
            {
                Code = "rootDocumentType",
                Name = new CultureString("es", "Root DocumentType 1"),
                Workflow = new Workflow { WorkflowFile = workflowFile }
            };


            documentType1 = new DocumentType
            {
                Code = "01",
                Name = new CultureString("es", "Document Type 1"),
                Workflow = new Workflow { WorkflowFile = workflowFile },
                Parent = rootDocumentType
            };

            folder1 = new Folder
            {
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder 1</value></string>"),
                Code = "01.01",
                IsProtected = false,
                Author = "super"
            };

            var versionSerieId = Guid.NewGuid();

            doc1 = new Document
            {
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Documento 1</value></string>"),
                Author = "carlos millán",
                Code = "01.02.23432",
                EntityType = documentType1,
                Folder = folder1,
                VersionSerieId = versionSerieId,
                IsActiveVersion = false,
                VersionLabel = "1.0",
                HasRelations = false
            };


            doc2 = new Document
            {
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Documento para copiar</value></string>"),
                Author = "Diego Hernandez",
                Code = "01.02.22548",
                EntityType = documentType1,
                Folder = segundoSemestre,
                VersionSerieId = versionSerieId,
                IsActiveVersion = false,
                VersionLabel = "2.0",
                HasRelations = false
            };

            doc3 = new Document
            {
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Documento para copiar 1</value></string>"),
                Author = "Diego Hernandez",
                Code = "01.02.22549",
                EntityType = documentType1,
                Folder = segundoSemestre,
                VersionSerieId = versionSerieId,
                IsActiveVersion = true,
                VersionLabel = "2.1",
                HasRelations = false
            };

            segundoSemestre.AddChildren(doc2);
            segundoSemestre.AddChildren(doc3);

            caseFolderType1 = new CaseFolderType { Name = new CultureString("es", "tipo expediente 1"), Code = "type1" };
            caseFolderElement1 = new CaseFolderElement { Name = "DNI", Code = "DNI", Mandatory = false, CaseFolderType = caseFolderType1, DocumentType = documentType1 };
            caseFolder1 = new CaseFolder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">expediente1</value></string>"), Author = "super", Code = "exp 01", EntityType = caseFolderType1, Parent = finanzas };


            caseFolder2 = new CaseFolder
            {
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Jose Camacho</value></string>"),
                Code = "exp 02",
                EntityType = caseFolderType1,
                Parent = finanzas,
                Author = "super"
            };

            caseFolderHolder2 = new CaseFolderHolder { CaseFolderElement = caseFolderElement1 };
            caseFolder2.CaseFolderHolders = new List<CaseFolderHolder> { caseFolderHolder2 };

            folderType = new FolderType { Name = new CultureString("es", "tipo carpeta 1"), Code = "foldertype1" };

            folderTypes = new List<FolderType> { folderType };


            documentTypes = new List<DocumentType> { documentType1 };

            folders = new List<Folder>
                          {
                              inbox,
                              folder1,
                              finanzas,
                              contabilidad,
                              empleados,
                              administracion,
                              facturacion,
                              anyo2008,
                              anyo2009,
                              primerSemestre,
                              segundoSemestre
                          };

            documents = new List<Document> { doc1, doc2, doc3 };

            caseFolders = new List<CaseFolder> { caseFolder1, caseFolder2 };

            caseFolderElements = new List<CaseFolderElement> { caseFolderElement1 };

            caseFolderTypes = new List<CaseFolderType> { caseFolderType1 };
        }

        public DocumentType GetDocumentType(Guid id)
        {
            return documentType1;
        }
        public Class GetClass(string Code)
        {
            throw new NotImplementedException();
        }
        public List<Class> GetClass()
        {
            throw new NotImplementedException();
        }
        public Class GetClass(Guid id)
        {
            throw new NotImplementedException();
        }
        public DocumentType GetDocumentType(string code)
        {
            return documentType1;
        }

        public DocumentType SaveDocumentType(DocumentType documentType)
        {
            documentTypes.Add(documentType);

            return documentType;
        }

        public DocumentType UpdateDocumentType(DocumentType documentType)
        {
            return documentType;
        }

        public ChangeEntityTypeResult ChangeDocumentType(Document document, DocumentType documentType, bool generateChangeDocumentTypeLog = true)
        {
            return new ChangeEntityTypeResult();
        }

        public DocumentType SetDefaultDocumentType()
        {
            return documentType1;
        }

        public bool DeleteDocumentType(DocumentType documentType)
        {
            documentTypes.Remove(documentType);

            return true;
        }

        public bool DeleteDocumentType(Guid id)
        {
            return true;
        }

        public IQueryable<DocumentType> FindAllDocumentTypes()
        {
            return documentTypes.AsQueryable().Where(x => !x.Inactive);
        }

        public IQueryable<DocumentType> FindAllDocumentTypesWithInactive()
        {
            return documentTypes.AsQueryable();
        }

        public IQueryable<DocumentType> FindAllDocumentTypesWithImage(Guid imageGuid)
        {
            return documentTypes.AsQueryable().Where(x => x.Image == imageGuid);
        }

        public string FindAllDocumentTypesInCasefolderFormatted(CaseFolder caseFolder)
        {
            return "";
        }

        public IEnumerable<DocumentType> FindAllDocumentTypesFiltered(string substring, string regularExpression)
        {
            return documentTypes.AsQueryable().Where(x => x.Code.ToLower().Contains(substring) || x.Name.SingleString.ToLower().Contains(substring));
        }

        public IEnumerable<DocumentType> FindAllDocumentTypesFiltered(DocumentType documentTypeParent, string substring, bool includeChildren, string regularExpression)
        {
            return documentTypes.AsQueryable().Where(x => x.Code.ToLower().Contains(substring) || x.Name.SingleString.ToLower().Contains(substring));
        }

        /// <summary>
        /// Obtiene todos los tipos documentales usando QueryOver
        /// </summary>
        /// <returns></returns>
        public IQueryOver<DocumentType, DocumentType> FindAllQueryDocumentTypes()
        {
            throw new NotImplementedException();
        }

        public IQueryOver<DocumentType, DocumentType> FindAllQueryDocumentTypesWithInactive()
        {
            throw new NotImplementedException();
        }

        public IList<DocumentType> FindAllRootDocumentTypes()
        {
            return documentTypes;
        }

        public IList<DocumentType> FindPossibleParentDocumentTypes(DocumentType documentType)
        {
            return new List<DocumentType>();
        }

        public IList<DocumentType> FindDocumentTypesByCode(string code)
        {
            return new List<DocumentType>();
        }

        public bool ExistDocumentType(string code)
        {
            return false;
        }

        public IList<DocumentType> FindDocumentTypesByCodeExceptActual(string code, Guid id)
        {
            return new List<DocumentType>();
        }

        public IList<DocumentType> FindAllDocumentTypeByParent(DocumentType parentDocumentType)
        {
            return new List<DocumentType>();
        }

        public IList<DocumentType> FindAllDocumentTypeWithInactiveByParent(DocumentType parentDocumentType)
        {
            return new List<DocumentType>();
        }

        public IEnumerable<DocumentType> FindAllDocumentTypeByParentAndCode(DocumentType parentDocumentType, string regularExpression)
        {
            return new List<DocumentType>();
        }

        public IList<DocumentType> CalculateAllParentsDocumentsTypes(DocumentType documentType)
        {
            return new List<DocumentType>();
        }

        public IList<DocumentType> GetAllLockedDocumentTypes()
        {
            return new List<DocumentType>();
        }

        public Document GetDocument(Guid id)
        {
            return doc1;
        }

        public Document GetDocument(string code)
        {
            return documents.Where(x => x.Code == code).FirstOrDefault();
        }

        public Document GetDocument(string code, string versionLabel)
        {
            return doc1;
        }

        public Document SaveDocument(Document document)
        {
            documents.Add(document);

            return document;
        }

        public Document SaveDocument(Document document, bool rebuildHierachie)
        {
            documents.Add(document);

            return document;
        }

        public Document SaveDocument(Document document, bool rebuildHierachie, bool withEvents, bool changeDateModified = true)
        {
            documents.Add(document);

            return document;
        }

        public Document SaveDocument(Document document, bool hasParentChange, bool withEvents)
        {
            documents.Add(document);

            return document;
        }

        public Document SaveAboxStep1Document(Document document, bool rebuildHierachie)
        {
            return document;
        }

        public Document SaveAboxStep2Document(Document document)
        {
            return document;
        }

        public virtual Document UpdateDocument(Document document)
        {
            return document;

        }

        public Document GetActiveDocumentVersionByCode(string code)
        {
            return doc1;
        }

        public Document GetDocumentByCodeAndVersion(string code, string version)
        {
            return doc1;
        }

        public IEnumerable<Document> GetAllDocumentVersions(string code)
        {
            throw new NotImplementedException();
        }

        public Workflow GetDocumentWorkflow(Document document, out string workflowName)
        {
            throw new NotImplementedException();
        }

        public DocumentMainFileType ShowViewAndEditButton(Document document)
        {
            return DocumentMainFileType.None;
        }

        public DocumentMainFileType ShowViewAndEditButton(File file)
        {
            throw new NotImplementedException();
        }

        public ErrorResult DeleteDocument(Document document)
        {
            documents.Remove(document);
            return new ErrorResult();
        }

        public void DeleteDocument(Document document, IPrincipal user)
        {
            documents.Remove(document);
        }

        public ErrorResult DeleteDocument(Guid id)
        {
            return new ErrorResult();
        }

        public ErrorResult DeleteDocument(Document document, CaseFolder currentCaseFolder)
        {
            return new ErrorResult();
        }

        public IQueryable<Document> FindAllDocuments()
        {
            return documents.AsQueryable();
        }

        public IQueryOver<Document, Document> FindAllDocumentsQueryOver()
        {
            throw new NotImplementedException();
        }

        public bool HasBidirectionalRelation(StaticContent source, StaticContent target)
        {
            return true;
        }

        /// <summary>
        /// Busca todos los documentos evaluando el permiso que tiene el usuario sobre el contenido
        /// </summary>
        /// <param name="user"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        public IQueryOver<Document, Document> FindAllAllowedDocuments(IPrincipal user, string permission)
        {
            return null;
        }

        public IQueryable<Document> FindAllAllowedDocumentsQueryable(IPrincipal user, string permission)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<Document, Document> FindAllDocumentsByFieldAndValue(Field field, string value)
        {
            return null;
        }



        public IQueryOver<Document, Document> FindAllAllowedDocuments(IPrincipal user, string permission, IEnumerable<Guid> guids)
        {
            return null;
        }

        public IQueryOver<Document, Document> OrderDocumentsBy(IQueryOver<Document, Document> c, string column, bool @descending)
        {
            throw new NotImplementedException();
        }

        public bool ExistDocument(string code)
        {
            return false;
        }

        public void UnArchiveDocument(Document document)
        {
            throw new NotImplementedException();
        }

        public void LabelDocument(Document document)
        {
            throw new NotImplementedException();
        }

        public void UndoLabelDocument(Document document)
        {
            throw new NotImplementedException();
        }

        public string GenerateDocumentCode(EntityTypeBase entityType, Folder folder)
        {
            return string.Empty;
        }

        public string GenerateDocumentCode(EntityTypeBase entityType, Folder folder, DocumentRegistryMode mode)
        {
            return string.Empty;
        }

        public string GenerateDocumentCode(EntityTypeBase entityType, Folder folder, DocumentRegistryMode mode, bool commit)
        {
            return string.Empty;
        }

        public string GenerateDocumentCode(EntityTypeBase entityType, Folder folder, DocumentRegistryMode mode, bool commit, bool withProtection)
        {
            return string.Empty;
        }
        public string GenerateDocumentCode(EntityTypeBase entityType, Folder folder, DocumentRegistryMode mode, bool commit, Class clase)
        {
            return string.Empty;
        }

        public string GenerateDocumentCode(EntityTypeBase entityType, Folder folder, DocumentRegistryMode mode, bool commit, bool withProtection, Class clase)
        {
            return string.Empty;
        }

        public string GenerateDocumentCode(DocumentCodeGenerationContext context, bool commit)
        {
            throw new NotImplementedException();
        }

        public string GenerateDocumentCode(DocumentCodeGenerationContext context, bool commit, bool withProtection)
        {
            throw new NotImplementedException();
        }


        public string GenerateDocumentTypeCode(EntityTypeBase parentEntityType)
        {
            return string.Empty;
        }

        public void UnlockDocument(Document document)
        {
            throw new NotImplementedException();
        }

        public void ArchiveDocument(Document document)
        {
            throw new NotImplementedException();
        }

        public bool LockDocument(Document document)
        {
            return true;
        }

        public string GenerateCaseFolderElementCode(CaseFolderType caseFolderType)
        {
            return "01";
        }

        public bool IsCodeEditable()
        {
            return true;
        }

        public string GetNextChildStaticContentCode<T>(T staticContent) where T : StaticContent
        {
            return string.Empty;
        }

        public int GetChildDocumentsCount(Folder folder, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public ErrorResult ValidateExistingVersion(string code, string version)
        {
            throw new NotImplementedException();
        }

        public Document GetNewVersion(Guid versionSerieId, bool majorVersion, string description)
        {
            return new Document();
        }

        public Document GetNewVersion(Guid versionSerieId, bool majorVersion, string description, bool createAnnex)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Document> GetVersionDocuments(Guid versionSerieId)
        {
            return documents;
        }

        public Document GetActiveVersion(Guid versionSerieId)
        {
            return doc3;
        }

        public void ActivateVersion(Document doc)
        {
            throw new NotImplementedException();
        }

        public void CreateUserFolder(string folderDescription, string username)
        {
            throw new NotImplementedException();
        }

        public Folder CreateAndSaveFolderCopy(Folder original, Folder folderParent, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public Folder CreateAndSaveFolderCopy(Folder original, Folder folderParent, string action, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public Document GetLatestDocumentVersion(Guid versionSerieId)
        {
            return doc1;
        }

        public string GetNextVersionLabel(Guid versionSerieId, bool isMajor)
        {
            var version = GetActiveVersion(versionSerieId);

            var numbers = version.VersionLabel.Split('.');

            var newVersion = version.VersionLabel;

            if (numbers.Count() == 2)
            {
                int majorNumber;
                if (int.TryParse(numbers[0], out majorNumber) && isMajor)
                {
                    majorNumber++;
                }

                int minorNumber;
                if (int.TryParse(numbers[1], out minorNumber) && !isMajor)
                {
                    minorNumber++;
                }

                newVersion = majorNumber + "." + minorNumber;
            }

            return newVersion;
        }

        public void ChangeRelations(Document oldVersion, Document newVersion)
        {
            throw new NotImplementedException();
        }

        public void AddRelationsToVersion(Document oldVersion, Document newVersion)
        {
            throw new NotImplementedException();
        }

        public void DuplicateRelations(Document source, Document target)
        {
            throw new NotImplementedException();
        }

        public void DuplicateKeywords(Document source, Document target)
        {
            throw new NotImplementedException();
        }

        public void DuplicateAnnexes(Document source, Document target)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString RenderDocument(Document document, string url, Controller controller, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString RenderDocument(Document document, string url, Controller controller)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString RenderListDocument(RenderListViewModel<Document> model, Controller controller)
        {
            throw new NotImplementedException();
        }

        public Schema GetScheme(Guid id)
        {
            throw new System.NotImplementedException();
        }

        public Schema SaveScheme(Schema schema)
        {
            throw new System.NotImplementedException();
        }

        public Schema UpdateScheme(Schema schema)
        {
            throw new System.NotImplementedException();
        }

        public void DeleteScheme(Schema schema)
        {
            throw new System.NotImplementedException();
        }

        public void DeleteScheme(Guid id)
        {
            throw new System.NotImplementedException();
        }

        public IList<Schema> FindAllSchemes()
        {
            throw new System.NotImplementedException();
        }

        public Folder GetFolder(Guid id)
        {
            return folder1;
        }

        public Folder GetFolder(string code)
        {
            return folders.Where(x => x.Code == code).SingleOrDefault();
        }

        public Folder SaveFolder(Folder c, bool rebuildHierachie, bool withEvents)
        {
            var folder = GetFolder(c.Code);

            if (folder == null)
            {
                folders.Add(c);
            }
            else
            {
                UpdateFolder(c);
            }

            return c;
        }

        public Folder SaveFolder(Folder c, bool rebuildHierachie)
        {
            var folder = GetFolder(c.Code);

            if (folder == null)
            {
                folders.Add(c);
            }
            else
            {
                UpdateFolder(c);
            }

            return c;
        }

        public Folder SaveFolder(Folder c)
        {
            var folder = GetFolder(c.Code);

            if (folder == null)
            {
                folders.Add(c);
            }
            else
            {
                UpdateFolder(c);
            }

            return c;
        }

        public Folder MoveDocumentToFolder(Folder folder, IEnumerable<Document> documents, string moved)
        {
            if (folder == null)
            {
                folders.Add(folder);
            }
            else
            {
                UpdateFolder(folder);
                foreach (var document in documents)
                {
                    folder.AddChildren(document);
                }
            }

            return folder;
        }

        public TempDataDictionary MoveDocumentToFolderWithTranstions(Folder folder, IEnumerable<Document> documents, string moved, string codeTransition, IPrincipal user)
        {
            return new TempDataDictionary();
        }

        public TransitionInfo GetNextTransitionInCode(Folder caseFolder, string[] transitionsInCode)
        {
            return new TransitionInfo();
        }


        public Folder MoveFolderToFolder(Folder folder)
        {
            if (folder == null)
            {
                folders.Add(folder);
            }
            else
            {
                UpdateFolder(folder);
            }

            return folder;
        }

        public Folder UpdateFolder(Folder c)
        {
            for (int i = 0; i < folders.Count; i++)
            {
                if (folders[i].Code == c.Code)
                {
                    folders[i] = c;
                }
            }
            return c;

        }

        public void DeleteFolder(Folder c)
        {
            folders.Remove(c);
        }

        public void DeleteFolder(Guid id)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Folder> FindAllFolders()
        {
            return folders.AsQueryable();
        }

        public IQueryable<Folder> FindAllRootFolders()
        {
            return folders.AsQueryable();
        }

        public IList<Folder> FindPossibleParentFolders(Folder folder)
        {
            return new List<Folder>();
        }

        public IList<Folder> FindNotPossibleFiscalClosureFolders(StateInfo state)
        {
            throw new System.NotImplementedException();
        }

        public IList<Folder> FindAllClosedFolders()
        {
            throw new NotImplementedException();
        }

        public void ArchiveFolder(Folder folder)
        {
            throw new NotImplementedException();
        }

        public void UnArchiveFolder(Folder folder)
        {
            throw new NotImplementedException();
        }

        public string GenerateFolderCode(Folder parentFolder, bool commit)
        {
            return string.Empty;
        }

        public string GenerateFolderCode(FolderCodeGenerationContext context, bool commit)
        {
            throw new NotImplementedException();
        }

        public void RenameFolder(Folder source, Folder folderCopy, string actionName)
        {
            throw new NotImplementedException();
        }

        public void RenameDocument(Document original, Folder folderCopy, string action)
        {
            throw new NotImplementedException();
        }

        public IList<Folder> FindAllRootFolders(Guid schemeId)
        {
            return folders;
        }

        public string GenerateCaseFolderTypeCode(EntityTypeBase entityType)
        {
            return string.Empty;
        }

        public string GenerateFolderCode(Folder parentId)
        {
            return "01.01.01";
        }

        public string GenerateFolderCode()
        {
            return "01.01.01";
        }

        public CaseFolder GetCaseFolder(Guid id)
        {
            return caseFolder1;
        }

        public CaseFolder GetCaseFolder(string code)
        {
            return caseFolders.Where(x => x.Code == code).FirstOrDefault();
        }

        public CaseFolder SaveCaseFolder(CaseFolder c, bool rebuildHierachie)
        {
            return caseFolder1;
        }

        public CaseFolder MoveDocumentToCaseFolderLight(CaseFolder caseFolder, IEnumerable<Document> documents)
        {
            throw new NotImplementedException();
        }

        public CaseFolder SaveCaseFolder(CaseFolder c)
        {
            return caseFolder1;
        }

        public CaseFolder MoveDocumentToCaseFolder(CaseFolder caseFolder, IEnumerable<Document> documents, string moved)
        {
            throw new NotImplementedException();
        }


        public CaseFolder MoveFolderToCaseFolder(CaseFolder caseFolder)
        {
            throw new NotImplementedException();
        }

        public CaseFolder UpdateCaseFolder(CaseFolder c)
        {
            return caseFolder1;
        }

        public void DeleteCaseFolder(CaseFolder c)
        {

        }

        public void DeleteCaseFolder(Guid id)
        {

        }

        public IQueryable<CaseFolder> FindAllCaseFolders()
        {
            return caseFolders.AsQueryable();
        }

        public IQueryOver<CaseFolder, CaseFolder> FindAllCaseFoldersQueryOver()
        {
            throw new NotImplementedException();
        }

        public IList<CaseFolderType> FindAllRootCaseFolderTypes()
        {
            return caseFolderTypes;
        }

        public bool ExistCaseFolderType(string code)
        {
            return false;
        }

        public bool ExistFolder(string code)
        {
            return false;
        }

        public void UndoLabelCaseFolder(CaseFolder caseFolder)
        {
            throw new NotImplementedException();
        }

        public string GenerateCaseFolderCode(EntityTypeBase type, Folder folder)
        {
            return "Exp-09-00001";
        }

        public string GenerateCaseFolderCode(EntityTypeBase entityType, Folder folder, bool commit)
        {
            return "Exp-09-00001";
        }

        public string GenerateCaseFolderCode(CaseFolderCodeGenerationContext context, Folder folder, bool commit)
        {
            throw new NotImplementedException();
        }

        public CaseFolder CreateAndSaveCaseFolderCopy(CaseFolder original, Folder folderParent, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public CaseFolder CreateAndSaveCaseFolderCopy(CaseFolder original, Folder folderParent, string action, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public bool IsCaseFolderCodeEditable()
        {
            return false;
        }

        public void LabelCaseFolder(CaseFolder caseFolder)
        {
            throw new NotImplementedException();
        }

        public IList<CaseFolder> GetRelatedCaseFolders(CaseFolder caseFolder)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<CaseFolder, CaseFolder> FindAllAllowedCaseFolders(IPrincipal user, string permission)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<CaseFolder, CaseFolder> FindAllAllowedCaseFolders(IPrincipal user, string permission, IEnumerable<Guid> guids)
        {
            throw new NotImplementedException();
        }

        public IQueryable<CaseFolder> FindAllAllowedCaseFoldersQueryable(IPrincipal user, string permission)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Determina si el id de un contenido representa un expediente
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool IsCaseFolder(Guid id)
        {
            throw new NotImplementedException();
        }

        public Form GetForm(int id)
        {
            return formulario1;
        }

        public Form GetForm(string code)
        {
            return formulario1;
        }

        public Form SaveForm(Form form)
        {
            return formulario1;
        }

        public Form UpdateForm(Form form)
        {
            return formulario1;
        }

        public void DeleteForm(Form form)
        {
            throw new NotImplementedException();
        }

        public void DeleteForm(int id)
        {
            throw new NotImplementedException();
        }

        public IList<Form> FindAllForm()
        {
            return forms;
        }

        public IList<Form> FindAllFormsByCode(string code)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Form> FindAllFormsByTemplate(Template template)
        {
            throw new NotImplementedException();
        }

        public FormField GetFormField(int id)
        {
            return formField1;
        }

        public FormField GetFormField(string code)
        {
            return formField1;
        }

        public FormField SaveFormField(FormField formField)
        {
            return formField1;
        }

        public FormField UpdateFormField(FormField formField)
        {
            return formField1;
        }

        public void DeleteFormField(FormField formField)
        {
            throw new NotImplementedException();
        }

        public void DeleteFormField(int id)
        {
            throw new NotImplementedException();
        }

        public IList<FormField> FindAllFormField()
        {
            return formFields;
        }

        public IList<FormField> FindAllFormFieldByForm(Form form)
        {
            return formFields;
        }

        public IList<FormField> FindAllFormFieldByFormAndCode(Form form, string code)
        {
            return formFields;
        }

        public IList<FormField> FindAllFormFieldsByCode(string code)
        {
            throw new NotImplementedException();
        }

        public FormField GetPreviusFormField(FormField element)
        {
            throw new NotImplementedException();
        }

        public FormField GetNextFormField(FormField element)
        {
            throw new NotImplementedException();
        }

        public FormField GetFirstFormField(FormField formField)
        {
            throw new NotImplementedException();
        }

        public FormField GetLastFormField(FormField formField)
        {
            throw new NotImplementedException();
        }

        public void ToogleFormFieldElementPosition(FormField fromElementPosition, FormField toElementPosition)
        {
            throw new NotImplementedException();
        }


        public Keyword GetKeyword(Guid id)
        {
            return keyWord1;
        }

        public Keyword GetKeyword(string key)
        {
            return keyWord1;
        }

        public Keyword SaveKeyword(Keyword keyword)
        {
            return keyWord1;
        }

        public Keyword UpdateKeyword(Keyword keyword)
        {
            return keyWord1;
        }

        public bool DeleteKeyword(Keyword keyword)
        {
            return true;
        }

        public bool DeleteKeyword(Guid id)
        {
            return true;
        }

        public IList<Keyword> FindAllKeywords()
        {
            return keywords;
        }

        public Template GetTemplate(Guid id)
        {
            return template1;
        }

        public Template SaveTemplate(Template template)
        {
            return template1;
        }

        public Template UpdateTemplate(Template template)
        {
            return template1;
        }

        public bool DeleteTemplate(Template template)
        {
            throw new NotImplementedException();
        }

        public bool DeleteTemplate(Guid id)
        {
            throw new NotImplementedException();
        }

        public IList<Template> FindAllTemplates()
        {
            return templates;
        }

        public CaseFolderType GetCaseFolderType(Guid id)
        {
            return caseFolderType1;
        }

        public CaseFolderType GetCaseFolderType(string code)
        {
            return caseFolderType1;
        }

        public CaseFolderType SaveCaseFolderType(CaseFolderType c)
        {
            return caseFolderType1;
        }

        public CaseFolderType UpdateCaseFolderType(CaseFolderType c)
        {
            return caseFolderType1;
        }

        public void DeleteCaseFolderType(CaseFolderType c)
        {

        }

        public void DeleteCaseFolderType(Guid id)
        {

        }

        public IQueryable<CaseFolderType> FindAllCaseFolderTypes()
        {
            return caseFolderTypes.AsQueryable().Where(x => !x.Inactive);
        }

        public IQueryable<CaseFolderType> FindAllCaseFolderTypesWithInactive()
        {
            return caseFolderTypes.AsQueryable();
        }

        public IList<CaseFolderType> FindCaseFolderTypesByCode(string code)
        {
            return new List<CaseFolderType>();
        }

        public IList<CaseFolderType> FindCaseFolderByCodeExceptActual(string code, Guid id)
        {
            return new List<CaseFolderType>();
        }

        public ChangeEntityTypeResult ChangeCaseFolderType(CaseFolder casefolder, CaseFolderType caseFolderType, Controller controller)
        {
            return new ChangeEntityTypeResult();
        }

        public ChangeEntityTypeResult ChangeFolderType(Folder folder, FolderType folderType, Controller controller)
        {
            return new ChangeEntityTypeResult();
        }

        public IList<CaseFolderType> CalculateAllParentsCaseFolderTypes(CaseFolderType caseFolderType)
        {
            throw new NotImplementedException();
        }

        public IList<CaseFolderType> GetAllLockedCaseFolderTypes()
        {
            throw new NotImplementedException();
        }

        public IList<CaseFolderType> FindAllCaseFolderTypeByParent(CaseFolderType parentcaseFolderType)
        {
            throw new NotImplementedException();
        }

        public IList<CaseFolderType> FindAllCaseFolderTypeWithInactiveByParent(CaseFolderType parentcaseFolderType)
        {
            throw new NotImplementedException();
        }

        public FolderType GetFolderType(Guid id)
        {
            return folderType;
        }

        public FolderType GetFolderType(string code)
        {
            return folderType;
        }

        public FolderType SaveFolderType(FolderType c)
        {
            return folderType;
        }

        public FolderType UpdateFolderType(FolderType c)
        {
            return folderType;
        }

        public void DeleteFolderType(FolderType c)
        {

        }

        public void DeleteFolderType(Guid id)
        {

        }

        public IQueryable<FolderType> FindAllFolderTypes()
        {
            return folderTypes.AsQueryable();
        }

        public IList<FolderType> FindFolderTypesByCode(string code)
        {
            return folderTypes;
        }

        public IList<FolderType> FindFolderTypeByCodeExceptActual(string code, Guid id)
        {
            return new List<FolderType>();
        }

        public string GenerateFolderTypeCode(EntityTypeBase entityType)
        {
            return string.Empty;
        }

        public CaseFolderElement GetCaseFolderElement(int id)
        {
            return caseFolderElement1;
        }

        public CaseFolderElement GetCaseFolderElement(string code)
        {
            return caseFolderElement1;
        }

        public bool HasPendingPrerequisites(CaseFolder caseFolder, CaseFolderElement caseFolderElement)
        {
            return false;
        }

        public CaseFolderElement SaveCaseFolderElement(CaseFolderElement c)
        {
            return caseFolderElement1;
        }

        public CaseFolderElement UpdateCaseFolderElement(CaseFolderElement c)
        {
            return caseFolderElement1;
        }

        public void DeleteCaseFolderElement(CaseFolderElement c)
        {

        }

        public void DeleteCaseFolderElement(int id)
        {

        }

        public IQueryable<CaseFolderElement> FindAllCaseFolderElements()
        {
            return caseFolderElements.AsQueryable();
        }

        public IQueryable<CaseFolderElement> FindAllCaseFolderElementsByCode(string code)
        {
            return caseFolderElements.AsQueryable();
        }

        public Schema FindSchemeByCode(string code)
        {
            throw new NotImplementedException();
        }

        public void Initialize()
        {

        }


        public IList<CaseFolderElement> FindCaseFolderElementsByType(CaseFolderType caseFolderType)
        {
            return caseFolderElements;
        }

        public bool IsCaseFolderElementCodeEditable()
        {
            return false;
        }

        public IList<CaseFolderElement> FindCaseFolderElementsByCodeExceptActual(string code, int id)
        {
            return new List<CaseFolderElement>();
        }


        public CaseFolderElement GetPreviusCaseFolderElement(CaseFolderElement element)
        {
            throw new NotImplementedException();
        }

        public void ToogleCaseFolderElementPosition(CaseFolderElement fromElementPosition, CaseFolderElement toElementPosition)
        {
            throw new NotImplementedException();
        }



        public CaseFolderElement GetNextCaseFolderElement(CaseFolderElement element)
        {
            throw new NotImplementedException();
        }


        public CaseFolderElement GetFirstCaseFolderElement(CaseFolderType caseFolderType)
        {
            throw new NotImplementedException();
        }

        public CaseFolderElement GetLastCaseFolderElement(CaseFolderType caseFolderType)
        {
            throw new NotImplementedException();
        }


        #region Miembros de IDocumentService


        public CaseFolderHolder GetCaseFolderHolder(Guid id)
        {
            throw new NotImplementedException();
        }

        public CaseFolderHolder GetCaseFolderHolderByDocumentAndCaseFolder(Document document, CaseFolder caseFolder)
        {
            throw new NotImplementedException();
        }

        public IQueryable<CaseFolderHolder> FindAllCaseFolderHolderByDocument(Document document)
        {
            return Enumerable.Empty<CaseFolderHolder>().AsQueryable();
        }

        public CaseFolderHolder SaveCaseFolderHolder(CaseFolderHolder caseFolderHolder)
        {
            return caseFolderHolder;
        }

        public void DeleteCaseFolderHolder(CaseFolderHolder holder)
        {
            throw new NotImplementedException();
        }

        public CaseFolder AssignDocumentToHolder(CaseFolder caseFolder, Document document, string holderCode)
        {
            throw new NotImplementedException();
        }

        public CaseFolder AssignDocumentToHolder(CaseFolder caseFolder, Document document, string holderCode, bool overwrite)
        {
            return new CaseFolder();
        }

        public CaseFolder AssignDocumentToHolderFromDocumentType(CaseFolder caseFolder, Document document)
        {
            throw new NotImplementedException();
        }

        public CaseFolder AssignDocumentToHolderFromDocumentType(CaseFolder caseFolder, Document document, string docTypeCode)
        {
            throw new NotImplementedException();
        }

        public IQueryable<CaseFolderHolder> FindAllCaseFoldeHolders()
        {
            throw new NotImplementedException();
        }

        public IQueryOver<CaseFolderHolder, CaseFolderHolder> FindAllCaseFolderHoldersQueryOver()
        {
            throw new NotImplementedException();
        }

        public void MoveToCaseFolderHolder(Document document, CaseFolderHolder holder, StaticContent currentFolder, bool isreference)
        {

        }

        public IList<RelatedAction> GetDocumentFormRightTabs(Document document, string selectedTab)
        {
            return new List<RelatedAction>();
        }

        public IList<RelatedAction> GetCaseFolderFormRightTabs(CaseFolder caseFolder, string selectedTab)
        {
            return new List<RelatedAction>();
        }

        public IList<RelatedAction> GetDocumentCommonOperations(Document document)
        {
            return new List<RelatedAction>();
        }

        public IList<RelatedAction> GetCaseFolderCommonOperations(CaseFolder caseFolder)
        {
            return new List<RelatedAction>();
        }

        public RelatedAction GetWorkflowRelatedAction(TransitionInfo transitionInfo, StaticContent item, string entityName, string controller, string action, string linkParameters)
        {
            return new RelatedAction();
        }

        public void DocumentToRecord(Document document)
        {

        }

        public void RecordToDocument(Document document)
        {

        }

        public void DocumentToDraft(Document document)
        {

        }

        public void SetCaptureValues(Document document, string deviceCode, string deviceName)
        {

        }

        public void SetRegistryCaptureValues(Document document, string deviceCode, string previousDocumentCode)
        {

        }

        public void SaveNotificationLog(IEnumerable<StaticContent> staticContent, IMultipleAddress multipleAddress, IList<UserGroup> listUserGroup, string message)
        {

        }

        public void SaveSendByMailLog(IEnumerable<StaticContent> contents, IMultipleAddress multipleAddress, IList<UserGroup> listUserGroup, string message, bool annexSecondary, List<string> listEmail)
        {
            throw new NotImplementedException();
        }

        public void UpdateDocumentCodeInConfig(string code)
        {
            throw new NotImplementedException();
        }

        public void AfterDocumentNotification(Document document, IList<User> recipients, User sender)
        {

        }

        public void AfterCaseFolderNotification(CaseFolder caseFolder, IList<User> recipients, User sender)
        {

        }

        public Document CreateFileToTemplate(Document doc, File templateFile, string formMetadata, string nameTemplate, string annextype, bool isDynamicTemplate = false, string codeTemplate = "", string body = "")
        {
            throw new NotImplementedException();
        }

        public Document CreateFileToTemplate(Document doc, File templateFile, string formMetadata, string nameTemplate)
        {
            throw new NotImplementedException();
        }

        public void CloseFolder(Folder folder)
        {

        }

        public void OpenFolder(Folder folder)
        {

        }

        /// <summary>
        /// Cierre fiscal de carpetas
        /// </summary>
        /// <param name="folders">Carpetas a cerrar</param>
        public void FiscalClosure(IEnumerable<Folder> folders)
        {

        }

        #endregion



        public Document CreateAndSaveDocumentCopy(Document original, Folder folder, IPrincipal user)
        {
            return original;
        }

        public Document CreateAndSaveDocumentCopy(Document original, Folder folder, IPrincipal user, bool createAnnex)
        {
            throw new NotImplementedException();
        }

        public Document CreateAndSaveDocumentCopyWithRegistryMode(Document original, Folder folder, IPrincipal user, DocumentRegistryMode mode)
        {
            return original;
        }

        public Document CreateAndSaveDocumentCopyWithRegistryMode(Document original, Folder folder, IPrincipal user, Guid versionSerieId, DocumentRegistryMode mode)
        {
            return original;
        }

        public Document CreateAndSaveDocumentCopyWithRegistryMode(Document original, Folder folder, IPrincipal user, Guid versionSerieId, DocumentRegistryMode mode, bool createAnnex)
        {
            throw new NotImplementedException();
        }

        public Document CreateAndSaveDocumentCopyWithRegistryMode(Document original, Folder folder, IPrincipal user, Guid versionSerieId, DocumentRegistryMode mode, bool createAnnex, bool duplicateRelations)
        {
            throw new NotImplementedException();
        }

        public ErrorResult ValidateVersion(string version)
        {
            return new ErrorResult();
        }

        public ErrorResult ValidateExistingVersion(Guid versionSerieId, string version)
        {
            return new ErrorResult();
        }

        public IList<Document> GetRelatedDocuments(Document document)
        {
            return documents;
        }

        public void ResetWorkflowCasefolder(CaseFolder caseFolder, Guid targetId)
        {
            throw new NotImplementedException();
        }

        public void ResetWorkflow(StaticContent content, Guid targetId)
        {
            throw new NotImplementedException();
        }

        public void ResetWorkflow(StaticContent content, Guid targetId, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public Folder GetDefaultFolderFromFolder(Folder folder)
        {
            throw new NotImplementedException();
        }

        public Folder GetFolderDefaultToPopupFolder(Guid id)
        {
            throw new NotImplementedException();
        }

        public List<Document> GetDocumentsToCaseFolderOrderByExplored(CaseFolder caseFolder, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public void CountPagesAnnexe(Document doc)
        {
            throw new NotImplementedException();
        }

        

        public void CountPagesAnnexesSecondary(Document doc, File file, bool sum)
        {
            throw new NotImplementedException();
        }

        public DocumentType DuplicateDocumentType(DocumentType docType, DocumentType parent)
        {
            throw new NotImplementedException();
        }

        public CaseFolderType DuplicateCaseFolderType(CaseFolderType cfType, CaseFolderType parent)
        {
            throw new NotImplementedException();
        }

        public bool GetCaseFolderContentReport(CaseFolder caseFolder, Controller controller, string templatePath, string outputPath)
        {
            throw new NotImplementedException();
        }

        public bool GetCaseFolderContentReportSpreadSheet(CaseFolder caseFolder, Controller controller, string templatePath, string outputPath)
        {
            throw new NotImplementedException();
        }

        public string GetSignInfoJson(Guid FileId)
        {
            throw new NotImplementedException();
        }

        public EventLog SaveEventLog(EventLog eventLog)
        {
            return new EventLog();
        }

        public void SetAccumulatorOrSubstractionValue(Document doc, Field field, int count, bool sum)
        {
            throw new NotImplementedException();
        }

        public int GetNumPagesToFile(string path, string mimeType)
        {
            throw new NotImplementedException();
        }

        public string GenerateCaseFolderCode(EntityTypeBase entityType, Folder folder, bool commit, bool withProtection)
        {
            throw new NotImplementedException();
        }

        public string GenerateCaseFolderCode(CaseFolderCodeGenerationContext context, Folder folder, bool commit, bool withProtection)
        {
            throw new NotImplementedException();
        }

        public Folder CreateAutomaticSubFolder(StaticContent content, Folder destinationFolder)
        {
            throw new NotImplementedException();
        }

        public void UnlockDocumentType(DocumentType documentType)
        {
            throw new NotImplementedException();
        }

        public void LockDocumentType(DocumentType documentType)
        {
            throw new NotImplementedException();
        }

        public void UnlockCaseFolderType(CaseFolderType caseFolderType)
        {
            throw new NotImplementedException();
        }

        public void LockCaseFolderType(CaseFolderType caseFolderType)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<ContentRelation, ContentRelation> GetRelationsQueryOver(StaticContent content)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Keyword> FindAllKeywordsQueryable()
        {
            throw new NotImplementedException();
        }
        public Document GetNewVersion(Guid versionSerieId, bool majorVersion, string description, bool createAnnex, bool anonimoVersion = false)
        {
            throw new NotImplementedException();
        }

        public string GetNextVersionLabel(Guid versionSerieId, bool isMajor, bool isAnonimo = false)
        {
            throw new NotImplementedException();
        }

        public bool AssignCaseFolderToContainer(Guid containerId, Guid caseFolderId)
        {
            throw new NotImplementedException();
        }

        public bool RemoveCaseFolderToContainer(Guid caseFolderId)
        {
            throw new NotImplementedException();
        }

        public ContainerCaseFolder GetContainerByCaseFolder(Guid caseFolderId)
        {
            throw new NotImplementedException();
        }

        public ServiceCasefolderState GetServiceByCaseFolder(Guid caseFolderId)
        {
            throw new NotImplementedException();
        }

        public int GetNumberOfPagesOfAnnex(File file)
        {
            return 0;
        }

        public CaseFolderHolder GetCaseFolderHolderByDocumentAndCaseFolderById(Guid documentId, Guid caseFolderId)
        {
            throw new NotImplementedException();
        }

        public bool GetCaseFolderContentReportSpreadSheet(XmlFoliationSerializer caseFolderFoliation, Controller controller, string templatePath, string outputPath, CaseFolder caseFolder)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Valida si el número es mayor al número límite de configuración.
        /// </summary>
        /// <param name="content">numero a validar</param>
        /// <returns></returns>
        public bool IsGreaterThanLimit(int numero)
        {
            throw new NotImplementedException();
        }

        public Document CreateAndSaveDocumentCopyWithClass(Document original, Folder folder, IPrincipal user, Guid versionSerieId, DocumentRegistryMode mode, bool createAnnex, bool duplicateRelations, Class _class, EntityTypeBase entityTypeBase = null)
        {
            throw new NotImplementedException();
        }
        public IQueryOver<CaseFolder, CaseFolder> FindAllCaseFoldersByFieldAndValue(Field field, string value)
        {
            throw new NotImplementedException();
        }

        public string KeywordsCodeGenerator()
        {
            throw new NotImplementedException();
        }

        public IQueryOver<CaseFolder, CaseFolder> OrderCaseFoldersBy(IQueryOver<CaseFolder, CaseFolder> c, string column, bool descending)
        {
            throw new NotImplementedException();
        }

        public bool GetGenerateStickert(string templatePath, string outputPath, CaseFolder caseFolder, XmlFoliationSerializer caseFolderFoliation)
        {
            throw new NotImplementedException();
        }

        public Tuple<int, int> GetDocumentCodeMultiple(string Entity, string Class, string Mode, int Increment)
        {
            throw new NotImplementedException();
        }

        public bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New)
        {
            throw new NotImplementedException();
        }

        public bool GetCaseFolderContentReportControlSheet(XmlFoliationSerializer documents, Controller controller, string templatePath, string outputPath, CaseFolder caseFolder)
        {
            throw new NotImplementedException();
        }

        public Document CreateFileToTemplate(Document doc, File templateFile, string formMetadata, string nameTemplate, string annextype, bool isDynamicTemplate = false, string codeTemplate = "", string body = "", bool withEvents = true)
        {
            throw new NotImplementedException();
        }

        public ErrorResult DeleteDocumentReference(Document document, CaseFolder currentCaseFolder)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<Folder, Folder> FindAllFoldersQO()
        {
            throw new NotImplementedException();
        }
    }
}
