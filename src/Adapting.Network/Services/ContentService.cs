using System.IO;
using System.Web;
using System.Web.Helpers;
using Adapting.Core.Web.Settings;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Web.Mvc;
    using NHibernate;

    using Adapting.Core.Web.Events;
    using Adapting.Core.Web.Models;

    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Core.Application;
    using Core.Data;
    using Core.Membership;
    using Common.Attributes;
    using Common.Util;
    using Core.Contents;
    using File = Core.Contents.File;
    using Adapting.Common.NH;
    using System.Text;
    using System.Xml.Linq;
    using Adapting.Network.Providers;
    using Adapting.Common.Interfaces;
    using NHibernate.Burrow;
    using iTextSharp.text.pdf;
    using Syncfusion.DocIO.DLS;
    using Syncfusion.DocToPDFConverter;

    [Service]
    public class ContentService : IContentService
    {
        private IRepository<StaticContent> StaticContentRepository { get; set; }

        private IRepository<StaticContentLog> StaticContentLogRepository { get; set; }

        private IRepository<ContentPermission> StaticPermissionRepository { get; set; }

        private IContentRepository<File> FileRepository { get; set; }

        private IRepository<ContentRelation> ContentRelationRepository { get; set; }

        private IRepository<RelationType> ContentRelationTypeRepository { get; set; }
        private IRepository<RelationTypeGroup> ContentRelationTypeGroupRepository { get; set; }

        private IRepository<Role> RoleRepository { get; set; }

        private IRepositoryService RepositoryService { get; set; }

        private IRepository<Comment> CommentRepository { get; set; }

        public IAuditService AuditService { get; set; }

        public ContentService(IRepository<StaticContent> staticContentRepository, IRepository<ContentPermission> staticPermissionRepository, IContentRepository<File> fileRepository, IRepository<ContentRelation> contentRelationRepository, IRepository<RelationType> contentRelationTypeRepository, IRepository<RelationTypeGroup> contentRelationTypeGroupRepository, IRepository<StaticContentLog> staticContentLogRepository, IRepositoryService repositoryService, IRepository<Role> roleRepository,IRepository<Comment> commentRepository)
        {
            this.StaticContentRepository = staticContentRepository;
            this.StaticPermissionRepository = staticPermissionRepository;
            this.FileRepository = fileRepository;
            this.ContentRelationRepository = contentRelationRepository;
            this.ContentRelationTypeRepository = contentRelationTypeRepository;
            this.ContentRelationTypeGroupRepository = contentRelationTypeGroupRepository;
            this.StaticContentLogRepository = staticContentLogRepository;
            this.RepositoryService = repositoryService;
            this.RoleRepository = roleRepository;
            this.CommentRepository = commentRepository;
            this.Initialize();
        }

        public void Initialize()
        {
        }

        public IQueryable<StaticContent> FindAllContents()
        {
            return this.StaticContentRepository.FindAll();
        }

        public IQueryOver<StaticContent, StaticContent> FindAllContentsQueryOver()
        {
            return this.StaticContentRepository.FindAllQueryOver();
        }

        public StaticContent GetContent(Guid id)
        {
            return this.StaticContentRepository.Get(id);
        }

        public StaticContent GetContent(string reference)
        {
            return this.StaticContentRepository.FirstOrDefault(content => content.Reference == reference);
        }

        public BaseContactProvider BaseContactProvider { get; set; }
        public Type GetBaseContactType(string type)
        {
            return BaseContactProvider.GetContactType(type);
        }
        public StaticContent GetContentByCode(string code)
        {
            return this.StaticContentRepository.FirstOrDefault(content => content.Code == code);
        }

        public IList<StaticContent> FindContentsByCodeExceptActualContent(string code, Guid id)
        {
            return this.StaticContentRepository.FindAll().Where(content => content.Code == code && content.Id != id).ToList();
        }

        public IList<StaticContent> FindContentsByCode(string code)
        {
            return this.StaticContentRepository.FindAll().Where(content => content.Code.Trim () == code.Trim ()).ToList();
        }
        public IList<RelationType> FindAllRelationsTypes()
        {
            return this.ContentRelationTypeRepository.FindAll().ToList();
        }
        public IList<RelationTypeGroup> FindAllRelationsTypesGroup()
        {
            return this.ContentRelationTypeGroupRepository.FindAll().ToList();
        }

        public StaticContent SaveContent(StaticContent staticContent)
        {
            return this.StaticContentRepository.SaveOrUpdate(staticContent);
        }

        public StaticContent SaveContent(StaticContent staticContent, bool changeDateModified)
        {
            if(changeDateModified)
                staticContent.DateModified = DateTime.Now.ToUniversalTime();
            return this.StaticContentRepository.SaveOrUpdate(staticContent);
        }

        public StaticContent NotInheritPermissionsStaticContent(StaticContent staticContent)
        {
            staticContent.NoInheritPermissions = true;

            return this.StaticContentRepository.SaveOrUpdate(staticContent);
        }

        public StaticContent InheritPermissionsStaticContent(StaticContent staticContent)
        {
            staticContent.NoInheritPermissions = false;

            return this.StaticContentRepository.SaveOrUpdate(staticContent);
        }

        public StaticContentLog GetContentLog(Guid id)
        {
            return StaticContentLogRepository.Get(id);
        }

        public IEnumerable<StaticContentLog> GetContentLogs(StaticContent content)
        {
            return this.StaticContentLogRepository.FindAll().Where(x => x.StaticContent == content).OrderByDescending(x => x.Date);
        }

        public IEnumerable<StaticContentLog> GetContentsLogsByUser(User user)
        {
            return this.StaticContentLogRepository.FindAll().Where(x => x.User == user);
        }

        public IQueryable<StaticContentLog> FindAllContentLogs()
        {
            return StaticContentLogRepository.FindAll();
        }

        public IQueryOver<StaticContentLog, StaticContentLog> FindAllContentLogsQO()
        {
            return this.StaticContentLogRepository.FindAllQueryOver();
        }


        public Annex GetAnnex(Guid id)
        {
            return this.FileRepository.Get(id) as Annex;
        }

        public virtual string CalculateFileHash(File file)
        {
            HashAlgorithm hash = new SHA1Managed();
            var repository = RepositoryService.GetRepository(file.RepositoryName);
            var stream =repository !=null? repository .GetContent(file.Path):null;

            if (stream == null)
            {
                return string.Empty;
            }

            string result = hash.ComputeHash(stream).ToByteString();

            stream.Close();

            return result;
        }

        public virtual string CalculateFileHash(Stream stream)
        {
            HashAlgorithm hash = new SHA1Managed();

            if (stream == null)
            {
                return string.Empty;
            }

            string result = hash.ComputeHash(stream).ToByteString();

            stream.Close();

            return result;
        }

        public File GetFile(Guid id)
        {
            return this.FileRepository.Get(id);
        }

        public File SaveFile(File file)
        {
            return this.SaveFile(file, false);

        }

        /// <summary>
        /// Guarda un fichero lógico en base de datos
        /// </summary>
        /// <param name="file">Fichero lógico</param>
        /// <param name="isChild">Indica si el fichero tiene un contenido padre (heredará los permisos de él)</param>
        /// <param name="rebuildHierarchie"> Indica si se debre reconstruir la cache y la jerarquía del file </param>
        /// <returns></returns>
        public File SaveFile(File file, bool isChild, bool rebuildHierarchie)
        {
            file.Hash = CalculateFileHash(file);
            this.FileRepository.SaveOrUpdateContent(file, rebuildHierarchie);

            if (!isChild)
            {
                this.CreateFilePermissions(file);
            }

            return file;
        }

        public File SaveFileWithoutHash(File file)
        {
            this.FileRepository.SaveOrUpdateContent(file, true);
            this.CreateFilePermissions(file);
            return file;
        }

        /// <summary>
        /// Guarda un fichero lógico en base de datos
        /// </summary>
        /// <param name="file">Fichero lógico</param>
        /// <param name="isChild">Indica si el fichero tiene un contenido padre (heredará los permisos de él)</param>
        /// <returns></returns>
        public File SaveFile(File file, bool isChild)
        {
            file.Hash = CalculateFileHash(file);
            this.FileRepository.SaveOrUpdateContent(file,true);

            if (!isChild)
            {
                this.CreateFilePermissions(file);
            }

            return file;
        }

        /// <summary>
        /// Asocia el permiso del rol todos al fichero
        /// </summary>
        /// <param name="file"></param>
        private void CreateFilePermissions(File file)
        {
            var contentPermissions = this.StaticPermissionRepository.FindAll();

            var permission = (from p in contentPermissions where p.StaticContent == file select p).SingleOrDefault();

            if (permission == null)
            {
                var allRole = this.RoleRepository.FindOne(x => x.Code == Role.All);

                var viewPermissions = new ContentPermission
                {
                    ViewPermission = true,
                    EditPermission = false,
                    DeletePermission = false,
                    Role = allRole,
                    StaticContent = file
                };

                this.StaticPermissionRepository.SaveOrUpdate(viewPermissions);
            }


        }

        public File UpdateFile(File file)
        {
            return this.FileRepository.SaveOrUpdate(file);
        }

        public File GetFile(string code)
        {   
            return this.FileRepository.FindOne(x => x.Code == code);
        }

        public void DeleteFile(File file)
        {
            if (file == null) return;

            foreach (var staticPermission in this.StaticPermissionRepository.FindAll()
                .Where(x => x.StaticContent == file))
            {
                this.StaticPermissionRepository.Delete(staticPermission);
            }

            // Borrado físico
            if (RepositoryService.ExistFile(file.RepositoryName, file.Id))
            {
                RepositoryService.DeleteFile(file.RepositoryName, file.Id);
            }

            // Borrado lógico
            this.FileRepository.Delete(file);
        }

        public void DeleteFile(Guid id)
        {
            DeleteFile(this.FileRepository.Get(id));
        }

        public IQueryable<File> FindAllFiles()
        {
            return this.FileRepository.FindAll();
        }

        public IQueryOver<File, File> FindAllFilesQueryOver()
        {
            return this.FileRepository.FindAllQueryOver();
        }

        public IList<File> FindFilesByName(string search)
        {
            throw new NotImplementedException();
        }

        public ContentRelation GetContentRelation(int id)
        {
            return ContentRelationRepository.Get(id);
        }

        public ContentRelation SaveContentRelation(ContentRelation relation)
        {
            var oldRelations = FindAllContentRelations(relation.Source).ToList();

            var contentRelation = ContentRelationRepository.SaveOrUpdate(relation);

            if (contentRelation != null)
            {
                var currentRelations = FindAllContentRelations(relation.Source).ToList();

                AuditService.RegisterEntityAction(EventAction.Create, HttpContext.Current.User, relation, relation.Id, "Creación de relaciones.", FormatAuditContentRelation(currentRelations,oldRelations));
            }

            return contentRelation;

        }

        public void DeleteContentRelation(int id)
        {
            ContentRelationRepository.Delete(ContentRelationRepository.Get(id));
        }

        public void DeleteContentRelation(Guid source, Guid target)
        {
            var relation = (from rel in ContentRelationRepository.FindAll()
                            where rel.Source.Id == source && rel.Target.Id == target
                            select rel).SingleOrDefault();

            if (relation != null)
            {
                var oldRelations = FindAllContentRelations(relation.Source).ToList();

                ContentRelationRepository.Delete(relation);

                var currentRelations = FindAllContentRelations(relation.Source).ToList();

                AuditService.RegisterEntityAction(EventAction.Delete, HttpContext.Current.User, relation, relation.Id, "Eliminación de relaciones.", FormatAuditContentRelation(currentRelations, oldRelations));
            }
        }

        private XDocument FormatAuditContentRelation(List<ContentRelation> valueRelations, List<ContentRelation> oldRelations)
        {
            var dataElement = new XElement("data");

            var valueR = string.Join(",", valueRelations.Select(x => string.Format("{0} : {1}", x.Target!=null ?x.Target .Code :x.Code, x.RelationType?.Code)).ToArray());
            var oldR = string.Join(",", oldRelations.Select(x => string.Format("{0} : {1}", x.Target != null ? x.Target.Code :x.Code, x.RelationType?.Code)).ToArray());

            var itemType = new XElement(XName.Get("type"), "System.String");
            var itemFieldId = new XElement(XName.Get("fieldId"), "relations");
            var itemValue = new XElement(XName.Get("value"), valueR);
            var itemName = new XElement(XName.Get("name"), "Relations");
            var itemOldValue = new XElement(XName.Get("oldValue"), oldR);

            dataElement.Add(new XElement(XName.Get("item"), itemType, itemValue, itemName, itemOldValue, itemFieldId));

            return new XDocument(dataElement);
        }

        public bool HasBidirectionalRelation(StaticContent source, StaticContent target)
        {
            var relation = ContentRelationRepository.FindOne(x => x.Source == source && x.Target == target);

            return relation != null;
        }

        public RelationType GetRelationType(StaticContent source, StaticContent target)
        {
            var relation = ContentRelationRepository.FindOne(x => x.Source == source && x.Target == target);

            return relation != null ? relation.RelationType : null;
        }

        /// <summary>
        /// Borra todas las realciones en las que aparece el contenido estático especificado
        /// </summary>
        public void DeleteAllContentRelations(StaticContent content)
        {
            var relations = (from rel in ContentRelationRepository.FindAll()
                             where rel.Source.Id == content.Id || rel.Target.Id == content.Id
                             select rel).ToList();

            foreach (var relation in relations)
            {
                ContentRelationRepository.Delete(relation);
            }
        }

        public IList<ContentRelation> FindAllContentRelations(StaticContent source)
        {
            return (from relation in this.ContentRelationRepository.FindAll()
                    where relation.Source == source
                    orderby relation.Target.Name
                    select relation).ToList();
        }

        public IQueryable<ContentRelation> FindAllContentRelations()
        {
            return ContentRelationRepository.FindAll();
        }

        #region Mejoras de performance

        public IQueryable<StaticContent> GetChildren(Guid contentId)
        {
            return this.StaticContentRepository.FindAll().Where(x => x.Parent.Id == contentId);
        }
        public IList<StaticContent> GetChildren(StaticContent content, Type type)
        {
            var contents = this.StaticContentRepository.FindBySpec(
                new {Parent = content, @class = type},
                new {Code = true});

            return contents;
        }

        public int CountChildren(StaticContent content, Type type)
        {
            if (GlobalSettings.Current.UseRecycleBin)
            {
                return this.StaticContentRepository.CountBySpec(new { Parent = content, @class = type, IsRemoved = false });
            }
            return this.StaticContentRepository.CountBySpec(new { Parent = content, @class = type });
        }

        public int CountChildren(StaticContent content)
        {
            if (GlobalSettings.Current.UseRecycleBin)
            {
                return this.StaticContentRepository.CountBySpec(new { Parent = content, IsRemoved = false });
            }
            return this.StaticContentRepository.CountBySpec(new {Parent = content});
        }

        public int CountContentsByCode(string code)
        {
            if (GlobalSettings.Current.UseRecycleBin)
            {
                return this.StaticContentRepository.CountBySpec(new { Code = code, IsRemoved = false });
            }
            return this.StaticContentRepository.CountBySpec(new { Code = code });
        }

        #endregion

        /// <summary>
        /// Gets the fileName from the path
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public string GetFileNameFromPath(string filePath)
        {
            var fileName = string.Empty;

            if (!string.IsNullOrEmpty(filePath) && filePath.Contains("/"))
            {
                fileName = filePath.Substring(filePath.LastIndexOf("/") + 1, filePath.Length - filePath.LastIndexOf("/") - 1);
            }

            return fileName;
        }


        public Comment SaveComment(Comment comment)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingComment(comment, e);

            if (!e.Cancel)
            {
                var savedEvent = CommentRepository.SaveOrUpdate(comment);

                OnAfterSavingComment(comment, e);

                return savedEvent;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public void DeleteComment(Comment comment)
        {
           CommentRepository.Delete(comment);
        }

        [Obsolete("Utilizar la otra función FindAllCommentsQueryable")]
        public IList<Comment> FindAllComments()
        {
            return CommentRepository.FindAll().ToList();
        }

        public Comment GetComment(Guid id)
        {
            return CommentRepository.Get(id);
        }
        public IQueryable<Comment> FindAllCommentsQueryable()
        {
            return CommentRepository.FindAll();
        }

        public IList<Comment> FindAllComments(StaticContent staticContent)
        {
            return (from comment in CommentRepository.FindAll()
                    where comment.Content == staticContent
                    select comment).ToList();
        }       

        public void BeforeShowFormRelatedActionsEvent(object sender, EventArgs args)
        {         
            this.OnBeforeShowFormRelatedActions(sender, args);
        }
        
        public void BeforeShowListDropDownActionsEvent(Type entityType, EventArgs args)
        {
            this.OnBeforeShowListDropDownActions(entityType, args);
        }

        public File UploadFileToTempRepository(HttpPostedFileBase rfile)
        {
            var guid = Guid.NewGuid();

            var requestFile = rfile;

            if (requestFile != null && requestFile.ContentLength > 0)
            {
                var contentLength = requestFile.ContentLength;

                // SE BUSCA EL MIMETYPE DESDE LOS BYTES CON LA DLL URLMON.DLL DE IE
                // POR EL MOMENTO SOLO RECONOCE 26 TIPOS DIFERENTES DE MIMETYPES DOCUMENTADOS AQUI:
                // http://msdn.microsoft.com/en-us/library/ms775147%28VS.85%29.aspx#Known_MimeTypes
                string mimetype = MimeHelper.getMimeFromFile(requestFile.InputStream);

                if (string.IsNullOrEmpty(mimetype))
                {
                    //SE BUSCA EL MIMETYPE DESDE EL .NET FRAMEWORK DESAFORTUNADAMENTE ES PRIVADA ANTES DE LA VERSION 4.5 POR ESO SE DEBE INVOCAR DESDE EL ENSAMBLADOR
                    // CUANDO SE ACTUALICE A LA VERSION 4.5 SERA PUBLICA Y SE USA DIRECTAMENTE MimeMapping
                    mimetype = MimeMappingStealer.GetMimeMapping(requestFile.FileName);
                    if (string.IsNullOrEmpty(mimetype))
                    {
                        // SE BUSCA EL MIMETYPE CON LA EXTENSION DEL ARCHIVO DESDE UNA MATRIZ ESTATICA QUE RELACIONA CADA EXTENSIÓN CON SU MIMETYPE
                        mimetype = MimeHelper.MimeType(requestFile.FileName);
                    }
                }

                if (!string.IsNullOrEmpty(mimetype))
                {
                    var conf = ServiceLocator.Current.GetInstance<IConfigurationService>();
                    var supportedExtensions = conf.GetStringValue("Document", "SupportedDocumentExtensions").Split(',');

                    // Validamos el tamaño del archivo
                    if (contentLength > GlobalSettings.Current.MaxFileSize)
                    {
                        throw new Exception("El tamaño del fichero es superior al permitido");
                    }
                    else
                    {
                        // Validamos extensión del archivo
                        if (!Common.Validation.ValidationHelpers.IsSupportedExtension(requestFile.FileName, supportedExtensions))
                        {
                            throw new Exception("Tipo de archivo no válido");
                        }

                        string[] notSupportedMimeTypes = GlobalSettings.Current.NotSupportedMimeTypes;

                        if (!Common.Validation.ValidationHelpers.IsSupportedMimeType(mimetype, notSupportedMimeTypes))
                        {
                            throw new Exception("Tipo de archivo no válido");
                        }
                    }

                    // Validamos nombre del fichero
                    if (!requestFile.FileName.IsValidFileName())
                    {
                        throw new Exception("Nombre de archivo no válido");
                    }
                    try
                    {
                        var extensionArchive = Path.GetExtension(requestFile.FileName);

                        using (var memoryStream = new MemoryStream())
                        {
                            // Copiar el InputStream al MemoryStream
                            requestFile.InputStream.CopyTo(memoryStream);
                            byte[] fileBytearray = memoryStream.ToArray();

                            // Validación de ficheros PDF y Word
                            if (fileBytearray.Length >= 4)
                            {
                                switch (extensionArchive.ToLower())
                                {
                                    case ".pdf":
                                        using (var stream = new MemoryStream(fileBytearray))
                                        {
                                            PdfReader pdfReader = new PdfReader(stream);
                                            int numberOfPages = pdfReader.NumberOfPages;
                                            string author = pdfReader.Info.ContainsKey("Author") ? pdfReader.Info["Author"] : "Desconocido";
                                            pdfReader.Close();
                                        }

                                        break;
                                    case ".docx":
                                        using (var stream = new MemoryStream(fileBytearray))
                                        {
                                            WordDocument wordDocx = new WordDocument(stream, Syncfusion.DocIO.FormatType.Docx);
                                            DocToPDFConverter converter = new DocToPDFConverter();
                                            Syncfusion.Pdf.PdfDocument pdfDoc = converter.ConvertToPDF(wordDocx);
                                            int numeroPaginas = pdfDoc.Pages.Count;
                                            pdfDoc.Close();
                                            wordDocx.Close();
                                        }
                                        break;

                                }
                            }
                        }
                    }
                    catch (Exception)
                    {
                        throw new Exception("No se ha podido crear el documento, posible archivo corrupto ");
                    }


                    //Guardamos el fichero en Temp hasta que finalice el alta 
                    var name = Path.GetFileName(requestFile.FileName);
                    var extension = Path.GetExtension(name);
                    name = name.Length > 100 ? name.Substring(0, 100) + extension : name;
                    var file = new Core.Contents.File
                    {
                        MimeType = MimeHelper.MimeType(requestFile.FileName),
                        Code = guid.ToString(),
                        Path = guid + "_" + name,
                        Size = contentLength,
                        Name = name.Shorten(250),
                        RepositoryName = Core.Contents.FileRepository.TempRepository
                    };
                    // Reiniciar la posición del InputStream para que pueda ser leído de nuevo
                    requestFile.InputStream.Position = 0;
                    RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).SaveContent(requestFile.InputStream, file);

                    return SaveFile(file);
                }
            }

            return null;
        }

        public void DeleteContentQueryInBD(IContent content)
        {
            var staticContent = content as StaticContent;

            if (staticContent == null)
            {
                throw new NullReferenceException("No se puede borrar los comentarios de un contenido que no es StaticContent");
            }

            var dbSession = new BurrowDbSession();

            dbSession.OpenDbSession();
            var hqlEntries = string.Format("delete from {1} where contentId = '{0}'", staticContent.Id, typeof(Comment).FullName);

            var session = (new BurrowFramework().GetSession(typeof(Comment)));

            if (!string.IsNullOrWhiteSpace(hqlEntries))
            {
                session.CreateQuery(hqlEntries).ExecuteUpdate();
            }

            session.Flush();


            var hqlAclCacheEntry = string.Format("delete from {1} where contentId = '{0}'", staticContent.Id, typeof(AclCacheEntry).FullName);

            var sessionAclCacheEntry = (new BurrowFramework().GetSession(typeof(AclCacheEntry)));

            if (!string.IsNullOrWhiteSpace(hqlAclCacheEntry))
            {
                sessionAclCacheEntry.CreateQuery(hqlAclCacheEntry).ExecuteUpdate();
            }

            sessionAclCacheEntry.Flush();


            var hqlAclCacheHierarchy = string.Format("delete from {1} where ChildId = '{0}' or ParentId = '{0}' ", staticContent.Id, typeof(AclCacheHierarchy).FullName);

            var sessionAclCacheHierarchy = (new BurrowFramework().GetSession(typeof(AclCacheHierarchy)));

            if (!string.IsNullOrWhiteSpace(hqlAclCacheHierarchy))
            {
                sessionAclCacheHierarchy.CreateQuery(hqlAclCacheHierarchy).ExecuteUpdate();
            }

            sessionAclCacheHierarchy.Flush();

            var hqlMessageLog = string.Format("delete from {1} where IdContent = '{0}'", staticContent.Id, typeof(MessageLog).FullName);

            var sessionMessageLog = (new BurrowFramework().GetSession(typeof(MessageLog)));

            if (!string.IsNullOrWhiteSpace(hqlMessageLog))
            {
                sessionMessageLog.CreateQuery(hqlMessageLog).ExecuteUpdate();
            }

            sessionMessageLog.Flush();



        }

        #region Eventos

        public static event EventHandler<SaveEventArgs> BeforeSavingComment;

            public void OnBeforeSavingComment(Comment comment, SaveEventArgs e)
            {
                if (BeforeSavingComment != null)
                {
                    BeforeSavingComment(comment, e);
                }
            }

            public static event EventHandler<SaveEventArgs> AfterSavingComment;

            public void OnAfterSavingComment(Comment comment, SaveEventArgs e)
            {
                if (AfterSavingComment != null)
                {
                    AfterSavingComment(comment, e);
                }
            }

            public static event EventHandler<EventArgs> BeforeShowFormRelatedActions;

            public void OnBeforeShowFormRelatedActions(object sender, EventArgs e)
            {
                if (BeforeShowFormRelatedActions != null)
                {
                    BeforeShowFormRelatedActions(sender, e);
                }
            }

            public static event EventHandler<EventArgs> BeforeShowListDropDownActions;

            public void OnBeforeShowListDropDownActions(Type entityType, EventArgs e)
            {
                if (BeforeShowListDropDownActions != null)
                {
                    BeforeShowListDropDownActions(entityType, e);
                }
            }

        #endregion
    }
}