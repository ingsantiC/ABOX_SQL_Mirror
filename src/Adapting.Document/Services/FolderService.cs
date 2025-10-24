using System.Text;
using Adapting.Common.NH;
using Adapting.Core.Application;

namespace Adapting.Document.Services
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using System.Web;
    using System.Text.RegularExpressions;

    using Common.Culture;
    using Common.Data;
    using Common.Events;
    using Core.Contents;
    using Core.Data;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Common.Util;
    using Core.Web.ActionResults;
    using Network.Utils;

    using NHibernate;
    using File = System.IO.File;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Document.Utils;
    using System.Xml;
    using System.Reflection;
    using Adapting.Core.Web.Util;
    using static Adapting.Core.Web.Util.DelegateUtils;
    using Adapting.Core.Web.Extensions;
    using NHibernate.Criterion;
    using MvcContrib.Pagination;
    using System.Web.Mvc;

    public class FolderService : IFolderService
    {
        private IContentRepository<Folder> FolderRepository { get; set; }
        private IContentRepository<Document> DocumentRepository { get; set; }
        private IContentRepository<CaseFolder> CaseFolderRepository { get; set; }
        private IRepository<CaseFolderHolder> CaseFolderHolderRepository { get; set; }
        public IRepository<EventLog> EventLogRepository { get; set; }

        public IRepositoryService RepositoryService { get; set; }
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentsService { get; set; }
        public IWorkflowService WorkflowService { get; set; }

        public IUserService _userService;
        public IUserService UserService
        {
            get
            {
                return _userService ?? (_userService = ServiceLocator.Current.GetInstance<IUserService>());
            }
        }

        public IAuthorizationService AuthorizationService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }

        public ITrdVersionService _trdVersionService;
        public ITrdVersionService TrdVersionService
        {
            get
            {
                return _trdVersionService ?? (_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }
        public IGlobalSettings GlobalSettings { get; set; }

        public void Initialize()
        {
        }

        public FolderService(IContentRepository<Folder> folderRepository, IContentRepository<CaseFolder> caseFolderRepository, IContentRepository<Document> documentRepository, IRepository<CaseFolderHolder> caseFolderHolderRepository)
        {
            FolderRepository = folderRepository;
            CaseFolderRepository = caseFolderRepository;
            DocumentRepository = documentRepository;
            CaseFolderHolderRepository = caseFolderHolderRepository;
        }

        public IList<Folder> CalculateAllParentFolders(Folder folder)
        {
            var list = new List<Folder>();

            if (folder.Parent != null)
            {
                list.Add(folder.Parent);
                list.AddRange(CalculateAllParentFolders(folder.Parent));
            }

            return list;
        }

        public IList<INode> CalculateAllParentNodes(INode folder)
        {
            var list = new List<INode>();

            if (folder.Parent != null)
            {
                list.Add(folder.Parent);
                list.AddRange(CalculateAllParentNodes(folder.Parent));
            }

            return list;
        }

        public bool IsChildFolder(Folder first, Folder second)
        {
            // Es hija si la carpeta actual está en la ruta de padres de la carpeta destino
            if (first == second)
            {
                return true;
            }
            if(second!=null)
            {
                var parent = second.Parent;

                while (parent != null)
                {
                    if (first.Equals(parent))
                    {
                        return true;
                    }

                    parent = parent.Parent;
                }
            }
            
            return false;
        }

        public IEnumerable<Folder> FindChildFolders(Folder folder)
        {
            var folders = from f in FolderRepository.FindBySpec(
                new { Parent = folder, @class = typeof(Folder) },
                new { Code = true })
                          select f;

            return folders;
        }

        public IEnumerable<Folder> FindChildCaseFolders(Folder folder)
        {
            var folders = from f in CaseFolderRepository.FindBySpec(
                new { Parent = folder, @class = typeof(CaseFolder) },
                new { Code = true })
                          select f as Folder;

            return folders;
        }

        public IQueryable<Folder> FindChildFoldersAndCaseFolders(Folder folder)
        {
            // Como casefolder heredan de folder no es necesario hacer el concat.

            var folders = this.FolderRepository.Where(x => x.Parent == folder).OrderBy(x => x.Code);

            return folders;
        }

        public IEnumerable<Folder> FindAllowedChildFoldersAndCaseFoldersPaged(Folder folder, IPrincipal principal, string permission)
        {
            int count;

            return FindAllowedChildFoldersAndCaseFoldersPaged(folder, principal, permission, null, null, out count);
        }

        public IEnumerable<Folder> FindAllowedChildFoldersAndCaseFoldersPaged(Folder folder, IPrincipal principal, string permission, int? page, int? size, out int count)
        {
            var folders = FindAllowedChildFoldersAndCaseFolders(folder,principal,permission);

            count = 200;

            if (page.HasValue && size.HasValue)
            {
                var firstResult = (page - 1) * size;

                folders.Skip(firstResult.Value).Take(size.Value);
            }

            folders = folders.OrderBy(x => x.Code).Asc;
            
            return folders.List<Folder>();
        }

        /// <summary>
        /// Ordena el listado de carpetas por un atributo del contenido, si no se puede ordenar por ese atributo se ordena por defecto por código.
        /// </summary>
        /// <param name="c"></param>
        /// <param name="column"></param>
        /// <param name="descending"></param>
        /// <returns></returns>
        public IQueryOver<Folder, Folder> OrderFoldersQuery(IQueryOver<Folder, Folder> c, string column, bool @descending)
        {
            return this.FolderRepository.OrderQueryBy(c, column, descending);
        }

        /// <summary>
        /// Establece el valor por el que se va a ordenar la consulta sobre los expedientes.
        /// </summary>
        /// <param name="c"></param>
        /// <param name="column"></param>
        /// <param name="descending"></param>
        /// <returns></returns>
        public IQueryOver<CaseFolder, CaseFolder> OrderCaseFoldersQuery(IQueryOver<CaseFolder, CaseFolder> c, string column, bool @descending)
        {
            return this.CaseFolderRepository.OrderQueryBy(c, column, descending);
        }

        public int CountAllowedChildFoldersAndCaseFolders(Folder folder, IPrincipal principal, string permission)
        {
            if (folder.Id == Guid.Empty)
            {
                return 0;
            }

            var folders = FindAllowedChildFoldersAndCaseFolders(folder, principal, permission);

            return folders.RowCount();
        }

        public IQueryOver<Folder, Folder> FindAllowedChildFoldersAndCaseFolders(Folder folder, IPrincipal principal, string permission)
        {
            return this.FolderRepository.FindAllFiltered(x => x.Parent.Id == folder.Id && x.IsRemoved == false, principal, permission);
        }



        public IQueryOver<Folder, Folder> FindAllowedChidFolders(Folder folder, IPrincipal principal, string permission)
        {
            return this.FolderRepository.FindAllFiltered(x => x.Parent == folder && x.GetType() == typeof(Folder),
                                                      principal, permission);
        }


        public int CountAllowChidFolders(Folder folder, IPrincipal principal, string permission)
        {
            if (folder.Id == Guid.Empty)
            {
                return 0;
            }

            var folders =
                this.FolderRepository.FindAllFiltered(x => x.Parent == folder && x.GetType() == typeof(Folder),
                                                      principal, permission);

            return folders.RowCount();
        }

        public IEnumerable<Folder> FindAllowedChidFoldersPaged(Folder folder, IPrincipal principal, string permission, int? page, int? size, out int count)
        {
            var folders =
                this.FolderRepository.FindAllFiltered(x => x.Parent == folder && x.GetType() == typeof (Folder),
                                                      principal, permission);

            count = 200;

            if (page.HasValue && size.HasValue)
            {
                var firstResult = (page - 1) * size;

                folders.Skip(firstResult.Value).Take(size.Value + 1);
            }

            folders = folders.OrderBy(x => x.Code).Asc;
            
            var folderList = folders.List<Folder>();

            folders.Cacheable();

            return folderList;
        }

        public IEnumerable<Folder> FindAllowedRootFolders(IPrincipal principal, string permission)
        {
            string sessionKey = TemporalDatasUtils.Sessions.ListOfGuids.AboxRootfolders;

            var username = principal.Identity.Name;

            var rootfolders = GetTemporalDataFolder(username, sessionKey);

            if (rootfolders != null && rootfolders.Any()) return rootfolders;

            var folders = this.FolderRepository.FindAllFiltered(x => x.Code == Folder.RootCode, principal, permission);

            folders = folders.OrderBy(x => x.Code).Desc;

            var folderList = folders.List<Folder>();

            folders.Cacheable();

            SetTemporalDataFolder(username, sessionKey, folderList, " FindAllowedRootFolders(FolderService)");

            return folderList;
        }

        private IEnumerable<Folder> GetTemporalDataFolder(string username, string key)
        {
            var guids =  TemporalDatasUtils.Sessions.ListOfGuids.Get(username, key);
            return guids == null ? null : guids.Select(guid => DocumentService.GetFolder(guid)).Where(folder => folder != null).ToList();
        }

        private void SetTemporalDataFolder(string username, string key, IEnumerable<Folder> folders, string description = "")
        {
            if(folders != null && folders.Any())
            TemporalDatasUtils.Sessions.ListOfGuids.Set(username, key, folders.Select(folder => folder.Id), description);
        }

        public IQueryable<Document> FindChildDocuments(Folder folder)
        {
            var documents =
                DocumentRepository.FindAll().Where(x => x.Parent == folder);

            return documents;
        }

        public IQueryOver<Document, Document> FindAllowedChildDocuments(Folder folder, IPrincipal principal, string permission)
        {
            return DocumentRepository.FindAllFiltered(x => x.Parent == folder, principal, permission);
        }

        public int CountDocuments(Folder folder)
        {
            if (folder.Id == Guid.Empty)
            {
                return 0;
            }

            var count = DocumentRepository.CountBySpec(new { Parent = folder });

            return count;
        }

        public string CloseFolderValidation(Folder folder)
        {
            if (folder.IsClosed)
            {
                return string.Empty;
            }

            var message = string.Empty;

            if (folder is CaseFolder)
            {
                // Comprobamos que no hay ningún hueco obligatorio libre
                var holders = this.CaseFolderHolderRepository.FindAll().Where(x => x.CaseFolder.Id == folder.Id && x.CaseFolderElement.Mandatory && x.Document == null);

                if (holders.Count() > 0) return "No se puede cerrar un expediente que tenga documentos obligatorios por adjuntar en él mismo o en alguno de sus hijos.";
            }

            var contents = folder.AllChildren.Where(f => f is Folder || f is CaseFolder);

            if (contents.Count() > 0)
            {
                foreach (var childrenFolder in contents)
            {
                if (childrenFolder.GetType() == typeof(Folder) || childrenFolder.GetType() == typeof(CaseFolder))
                {
                    message = CloseFolderValidation((Folder)childrenFolder);

                    if (!string.IsNullOrEmpty(message))
                    {
                        return message;
                    }
                }
            }
        }
            return message;
        }

        public void CloseFolder(Folder folder)
        {
            CloseFolder(folder, true);
        }

        public void CloseFolderWithOutFolder(Folder folder)
        {
            CloseFolder(folder, false);
        }

        public void CloseFolder(Folder folder, bool incluirSubcarpetas)
        {
            if (folder.IsClosed)
            {
                return;
            }

            var e = new SaveEventArgs();

            OnBeforeCloseFolder(folder, e);

            folder.IsClosed = true;

            var caseFolder = folder as CaseFolder;

            if (caseFolder != null)
            {
                CaseFolderRepository.SaveOrUpdate(caseFolder);
            }
            else
            {
                FolderRepository.SaveOrUpdate(folder);
            }

            var contents = folder.AllChildren.Where(f => f is Folder || f is CaseFolder);
            if (contents.Count() > 0)
            {
                foreach (var childrenFolder in contents)
                {
                    if ((incluirSubcarpetas && childrenFolder.GetType() == typeof(Folder)) || childrenFolder.GetType() == typeof(CaseFolder))
                    {
                        CloseFolder((Folder)childrenFolder);
                    }
                }
            }
            // Si dice incluir carpetas se cierran todas las carpetas hijas, sino solo los expedientes
            

            OnAfterCloseFolder(folder, e);
        }

        public void OpenFolder(Folder folder)
        {
            OpenFolder(folder, true);
        }

        public void OpenFolderWithOutFolders(Folder folder)
        {
            OpenFolder(folder, false);
        }

        public void OpenFolder(Folder folder, bool incluirSubcarpetas)
        {
            if (!folder.IsClosed)
            {
                return;
            }

            var e = new SaveEventArgs();

            OnBeforeOpenFolder(folder, e);

            folder.IsClosed = false;

            var caseFolder = folder as CaseFolder;

            if (caseFolder != null)
            {
                CaseFolderRepository.SaveOrUpdate(caseFolder);
            }
            else
            {
                FolderRepository.SaveOrUpdate(folder);
            }

            // Si dice incluir carpetas se abren todas las carpetas hijas, sino solo los expedientes
            var contents = folder.AllChildren.Where(f => f is Folder || f is CaseFolder);
            if (contents.Count() > 0)
            {
                foreach (var childrenFolder in contents)
                {
                    if ((incluirSubcarpetas && childrenFolder.GetType() == typeof(Folder)) || childrenFolder.GetType() == typeof(CaseFolder))
                    {
                        OpenFolder((Folder)childrenFolder);
                    }
                }
            }
            OnAfterOpenFolder(folder, e);
        }

        public void FolderToRecord(Folder folder)
        {
            if (folder != null && !folder.IsRecord)
            {
                var stream = GetStreamFolderRecord(folder);
                if (stream != null)
                {
                    var contentsService = ServiceLocator.Current.GetInstance<IContentService>();
                    if (folder.RecordFile != null)
                    {
                        contentsService.DeleteFile(folder.RecordFile);
                    }

                    if (folder.RecordFile == null)
                    {
                        var file = new Core.Contents.File
                        {
                            Size = stream.Length,
                            Name = folder.CodeAndName + "-FolderRecord",
                            MimeType = MimeHelper.MimeType("text/xml"),
                            Path = folder.Id + "_FolderRecord.xml",
                            RepositoryName = FileRepository.RecordRepository
                        };

                        file.DateCreated = DateTime.Now.ToUniversalTime();
                        // FIXME :: Está así para que no falle el alta rápida
                        file.RepositoryName = FileRepository.RecordRepository;
                        file.Code = folder.Code + "_" + DateTime.Now.Ticks;
                        file.Parent = null;

                        if (file.Code.Length > 60)
                        {
                            file.Code = file.Code.Shorten(60).Sanitize();
                        }
                        //Resuce el tamaño del Name ya que no se admite nombre de ficheros > 255
                        if (file.Name.Length > 254)
                        {
                            file.Name = file.Name.Shorten(254).Sanitize();
                        }

                        // Lo almacenamos en el directorio definitivo

                        RepositoryService.GetRepository(FileRepository.RecordRepository)
                            .SaveContent(stream, file);
                        stream.Close();

                        folder.RecordFile = file;

                        folder.IsRecord = true;
                        folder.RecordDateCreated = DateTime.Now.ToUniversalTime();
                        folder.RecordDateHashChecked = DateTime.Now.ToUniversalTime();

                        if (HttpContext.Current != null)
                        {
                            folder.RecordAuthor = HttpContext.Current.User.Identity.Name;
                        }

                        // Guardamos en BD
                        contentsService.SaveFile(file, true);
                    }
                }
            }
        }
        public void RecordToFolderChildrens(Folder folder)
        {
            RecordToFolder(folder);

            var contents = folder.AllChildren.Where(f => f.GetType() == typeof(Folder) || f.GetType() == typeof(CaseFolder));
            if (contents.Count() > 0)
            {
                foreach (var children in contents)
                {
                     RecordToFolder((Folder)children);
                }
            }
           
        }
        public void RecordToFolder(Folder folder)
        {
            if (folder != null && folder.IsRecord)
            {
                folder.IsRecord = false;
                if (folder.RecordFile != null)
                {
                    var contentsService = ServiceLocator.Current.GetInstance<IContentService>();
                    contentsService.DeleteFile(folder.RecordFile);
                    folder.RecordFile = null;
                }
            }
        }

        public bool CheckRecord(Folder folder)
        {
            if (folder != null && folder.IsRecord && folder.RecordFile != null)
            {
                var stream = GetStreamFolderRecord(folder, true);
                if (stream != null)
                {
                    var contentsService = ServiceLocator.Current.GetInstance<IContentService>();
                    var hashToEvaluate = contentsService.CalculateFileHash(stream);
                    var currentHash = contentsService.CalculateFileHash(folder.RecordFile);
                    if (hashToEvaluate == currentHash && hashToEvaluate == folder.RecordFile.Hash) return true;
                }
            }
            return false;
        }

        #region Foliation
        private MemoryStream GetStreamFolderRecord(Folder folder, bool isCheck = false)
        {
            if (folder == null) return null;
            var scList = new List<StaticContent>();
            var isCasefolder = folder is CaseFolder;
            var xmlString = new StringBuilder();

            if (!isCasefolder)
            {
                AddRangeToStaticContentList(scList, folder.Documents);
                AddRangeToStaticContentList(scList, folder.Folders);
            }
            else
            {
                AddRangeToStaticContentList(scList, folder.Documents);
                var holders = DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == folder && x.IsReference && !x.IsRemove);
                if (holders != null)
                {
                    AddRangeToStaticContentList(scList, holders.Select(x => x.Document));
                }
            }

            xmlString.Append(BuildFoliationXml(folder, scList, isCheck));
            if (xmlString.Length > 0)
            {
                byte[] bytes = Encoding.UTF8.GetBytes(xmlString.ToString());
                return new MemoryStream(bytes);
            }

            return null;
        }
      
        private void AddRangeToStaticContentList(List<StaticContent> targetList, IEnumerable<StaticContent> sourceList)
        {
            targetList.AddRange(sourceList);
        }


        public string BuildFoliationXml(Folder cf, IEnumerable<StaticContent> childrenList, bool isCheck = false)
        {
            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            var sb = new StringBuilder();
            int count = 0;
            var settings = new XmlWriterSettings
            {
                Indent = true,
                ConformanceLevel = ConformanceLevel.Fragment
            };
            bool iscaseFolder = cf is CaseFolder;
            XmlWriter writer = XmlWriter.Create(sb, settings);

            writer.WriteStartElement("xml");
            writer.WriteStartElement(helper.Resource("Document, IndexElectronic").Replace(" ", ""));

            BuildLabelFoliationFolderXml(cf, writer, isCheck, iscaseFolder);
            if (!iscaseFolder) writer.WriteEndElement();


            if (iscaseFolder) writer.WriteStartElement(helper.Resource("Document, Foliation").Replace(" ", ""));
            int totalPageMain = 0;
            foreach (var item in childrenList)
            {
                if (item is Document)
                {
                    count++;
                    BuildLabelFoliationDocumentXml(item as Document, writer, count, cf.Id, cf.Code, Tools.GetDateClassification, Tools.GetFileAnnxeInServer, ref totalPageMain, iscaseFolder);
                }
                else
                {
                    BuildLabelFoliationFolderXml(item as Folder, writer, isCheck, true);
                    writer.WriteEndElement();

                }
            }

            writer.WriteEndElement();

            writer.Flush();
            writer.Close();

            return sb.ToString();
        }

        private HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            System.IO.TextWriter writer = new System.IO.StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }

        private static void WriteXmlElement(XmlWriter writer, string tagName, string value)
        {
            WriteXmlElement(writer, tagName, value, new Dictionary<string, string>());
        }

        private static void WriteXmlElement(XmlWriter writer, string tagName, string value, Dictionary<string, string> attributes)
        {
            writer.WriteStartElement(tagName);

            foreach (var attr in attributes)
            {
                writer.WriteAttributeString(attr.Key, attr.Value);
            }

            if (!string.IsNullOrEmpty(value))
            {
                writer.WriteValue(value);
            }

            writer.WriteEndElement();
        }

        public void BuildLabelFoliationFolderXml(Folder cf, XmlWriter writer, bool isCheck = false, bool iscaseFolder = false)
        {
            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            var recordDateCreated = cf.RecordDateCreated?.ToLocalTime() ?? DateTime.MinValue;
            var dateCreated = cf.DateCreated.ToLocalTime();

            writer.WriteStartElement(iscaseFolder ? helper.Resource("Document, ElementCaseFolder").Replace(" ", "") : helper.Resource("Document, Folder").Replace(" ", ""));
            var expHibrido = cf.GetFieldValue("Exp.UbicFisica.Hibrido")?.Value;
            var elements = new Dictionary<string, string>
            {
                    { helper.Resource("Document, OfficeProduct").Replace(" ", ""),Guid.TryParse(cf.GetFieldValue("DatosRetDisp.OfProductora")?.Value, out var guid)? UserService.GetOrganization(guid)?.Name ?? string.Empty: string.Empty},
                    { helper.Resource("Document, Serie").Replace(" ", ""), cf.EntityType?.Parent?.Name.ToString() ?? string.Empty },
                    { helper.Resource("Document, CodeSerie").Replace(" ", ""), cf.EntityType?.Parent?.Code.ToString() ?? string.Empty },
                    { helper.Resource("Document, Subserie").Replace(" ", ""), cf.EntityType?.Name.ToString() ?? string.Empty },
                    { helper.Resource("Document, CodeSubserie").Replace(" ", ""), cf.EntityType?.Code.ToString() ?? string.Empty },
                    { helper.Resource("Core, Title").Replace(" ", ""), cf.Title.SingleString },
                    { helper.Resource("Document, Code").Replace(" ", ""), cf.Code },
                    { helper.Resource("Document, Create").Replace(" ", ""), dateCreated.ToString("dd/MM/yyyy HH:mm") },
                    { "Id", cf.Id.ToString() },
                    { helper.Resource("Document, AuthorIndex").Replace(" ", ""), cf.Author },
                    { helper.Resource("Document, DateIndex").Replace(" ", ""), isCheck ? recordDateCreated.ToString("dd/MM/yyyy HH:mm") : DateTime.Now.ToString("dd/MM/yyyy HH:mm") },
                    { helper.Resource("Document, NaturalezaExpediente").Replace(" ", ""), expHibrido == null ? string.Empty : expHibrido.ToLower() == "true" ? "Hibrido" : "Electronico" ?? string.Empty },

            };

            foreach (var element in elements)
            {
                WriteXmlElement(writer, element.Key, element.Value);
            }


            if (!string.IsNullOrEmpty(expHibrido) && expHibrido.ToLower() == "true")
            {

                writer.WriteStartElement(helper.Resource("Document, UbicFisic").Replace(" ", ""));
                //Metadata con mas de un metadato Expediente/Folder
                var deposito = "Exp.UbicFisica.Almacen/Exp.UbicFisica.Almacen";
                foreach (var item in deposito.Split('/'))
                {
                    var ubicFisicAlm = this.CustomFieldService.GetField(item.ToString());
                    if (ubicFisicAlm != null) { deposito = ubicFisicAlm.Code; break; }
                }
                var estante = "Exp.UbicFisica.Estante_1/Exp.UbicFisica.Estante";
                foreach (var item in estante.Split('/'))
                {
                    var ubicFisicEst = this.CustomFieldService.GetField(item.ToString());
                    if (ubicFisicEst != null) { estante = ubicFisicEst.Code; break; }
                }
                var bandeja = "Exp.UbicFisica.Band/DatosRetDisp.CarpDestino";
                foreach (var item in bandeja.Split('/'))
                {
                    var ubicFisicBan = this.CustomFieldService.GetField(item.ToString());
                    if (ubicFisicBan != null) { bandeja = ubicFisicBan.Code; break; }
                }
                var elementsUbiFisic = new Dictionary<string, string>
                {
                    { helper.Resource("Document, UbicFisicaAlmacen").Replace(" ", ""),cf.GetFieldValue(deposito)?.Value ?? string.Empty},
                    { helper.Resource("Document, UbicFisicaEstante").Replace(" ", ""),cf.GetFieldValue(estante)?.Value ?? string.Empty},
                    { helper.Resource("Document, UbicFisicaBand").Replace(" ", ""),cf.GetFieldValue(bandeja)?.Value ?? string.Empty},
                    { helper.Resource("Document, UbicFisicaCaja").Replace(" ", ""),cf.GetFieldValue("Exp.UbicFisica.Caja")?.Value ?? string.Empty},
                    { helper.Resource("Document, UbicFisicaCarpeta").Replace(" ", ""),cf.GetFieldValue("Exp.UbicFisica.NumCarpeta")?.Value ?? string.Empty},
                };

                foreach (var element in elementsUbiFisic)
                {
                    WriteXmlElement(writer, element.Key, element.Value);
                }
                writer.WriteEndElement();

            }
            var elementsrest = new Dictionary<string, string>
            {
                    { helper.Resource("Document, EntityDiscriminator").Replace(" ", ""), cf is CaseFolder ? "casefolder" : "folder" },
                    { helper.Resource("Core, ParentCode").Replace(" ", ""), cf.Parent?.Code ?? string.Empty },
                    { helper.Resource("Core, TrdVersion").Replace(" ", ""), TrdVersionService.GetTrdVersion(cf.TrdVersionId).VersionLabel ?? string.Empty }
            };

            foreach (var element in elementsrest)
            {
                WriteXmlElement(writer, element.Key, element.Value);
            }

        }

        public void BuildLabelFoliationDocumentXml(Document doc, XmlWriter writer, int position, Guid casefolderId, string casefolderCode, GetDateClassification func, GetFileAnnxeInServer funcAnn, ref int totalPageMain, bool isCaseFolder = false)
        {
            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            var (dateClassification, annexesInServer) = GetDateAndAnnexes(doc, casefolderId, func, funcAnn);

            string entityTypeName = doc.EntityType.Name.SingleString ?? string.Empty;
            string entityTypeCode = doc.EntityType.Code ?? string.Empty;

            int totalPage = 1;
            string numFolios = "1";
            string source = "0";
            string mark = "0";
            string extension = "N/A";
            string fileSize = "N/A";
            var objFiledValues = doc.FieldValues;

            if (doc.MainFile != null)
            {
                var mainFile = doc.MainFile;
                mark = mainFile.Hash;
                extension = Path.GetExtension(mainFile.Path)?.TrimStart('.')?.ToUpper() ?? "N/A";
                fileSize = mainFile.Size.ParseFileSize();
                source = GetFormat(objFiledValues);
                totalPage = mainFile.NumberOfPages ?? 1; 
                numFolios = GetFormat(objFiledValues, true);
                if (int.TryParse(numFolios, out int numFoliosValue) && numFoliosValue <= 0)
                {
                    numFolios = totalPage.ToString();
                }
            }
            else
            {
                source = GetFormat(objFiledValues);
            }

            var recordDateCreated = doc.RecordDateCreated?.ToLocalTime() ?? DateTime.MinValue;
            var dateCreated = doc.DateCreated.ToLocalTime();
            var officialDate = doc.OfficialDate ?? DateTime.MinValue;
            var parent = doc.Parent as StaticContent;
            writer.WriteStartElement(isCaseFolder ? helper.Resource("Core, Content").Replace(" ", "") : helper.Resource("Document, Document").Replace(" ", ""));

            WriteXmlElement(writer, helper.Resource("Document, FileDoc").Replace(" ", ""), doc.MainFile?.Name ?? string.Empty);
            WriteXmlElement(writer, helper.Resource("Document, TitleDoc").Replace(" ", ""), doc.Name ?? string.Empty);
            WriteXmlElement(writer, "Id", doc.Id.ToString());
            WriteXmlElement(writer, helper.Resource("Document, CodeAbox").Replace(" ", ""), doc.Code);
            WriteXmlElement(writer, helper.Resource("Document, DocumentType").Replace(" ", ""), entityTypeName);
            WriteXmlElement(writer, helper.Resource("Document, DocumentTypeCode").Replace(" ", ""), entityTypeCode);
            WriteXmlElement(writer, helper.Resource("Document, Create").Replace(" ", ""), dateCreated.ToString("dd/MM/yyyy HH:mm") ?? string.Empty);
            WriteXmlElement(writer, helper.Resource("Core, OfficialDate").Replace(" ", ""), officialDate.ToString("dd/MM/yyyy HH:mm") ?? string.Empty);
            if (DateTime.TryParse(dateClassification, out var parsedDate)) WriteXmlElement(writer, helper.Resource("Document, DateClassification").Replace(" ", ""), parsedDate.ToString("dd/MM/yyyy HH:mm"));
            WriteXmlElement(writer, helper.Resource("Document, RecordDate").Replace(" ", ""), recordDateCreated.ToString("dd/MM/yyyy HH:mm"));
            WriteXmlElement(writer, helper.Resource("Document, MainAnnexHashFoli").Replace(" ", ""), mark);
            WriteXmlElement(writer, helper.Resource("Document, Function").Replace(" ", ""), "SHA1");
            WriteXmlElement(writer, helper.Resource("Core, Order").Replace(" ", ""), position.ToString());
            WriteXmlElement(writer, helper.Resource("Document, StartPage").Replace(" ", ""), (totalPageMain + 1).ToString());
            totalPageMain += totalPage <= 0 ? 1 : totalPage;
            WriteXmlElement(writer, helper.Resource("Document, EndPage").Replace(" ", ""), totalPageMain.ToString());
            var page = totalPage <= 0 ? "1" : totalPage.ToString();
            WriteXmlElement(writer, helper.Resource("Document, PagesAuto").Replace(" ", ""), page);
            WriteXmlElement(writer, helper.Resource("Document, NumFolios").Replace(" ", ""), int.TryParse(numFolios, out int nFoliosValue) && nFoliosValue <= 0 ? "1" : page.ToString());
            WriteXmlElement(writer, helper.Resource("Core, Format").Replace(" ", ""), extension);
            WriteXmlElement(writer, helper.Resource("Core, Size").Replace(" ", ""), fileSize);
            WriteXmlElement(writer, helper.Resource("Core, Source").Replace(" ", ""), source);
            WriteXmlElement(writer, helper.Resource("Document, VersionLabel").Replace(" ", ""), doc.VersionLabel);
            WriteXmlElement(writer, helper.Resource("Document, Reference").Replace(" ", ""), casefolderCode == parent.Code ? "No" : "Si");
            WriteXmlElement(writer, helper.Resource("Core, Parent").Replace(" ", ""), casefolderCode == parent.Code ? casefolderId.ToString() : parent.Id.ToString());
            WriteXmlElement(writer, helper.Resource("Core, ParentCode").Replace(" ", ""), casefolderCode == parent.Code ? casefolderCode : parent.Code);
            WriteXmlElement(writer, helper.Resource("Core, TrdVersion").Replace(" ", ""), TrdVersionService.GetTrdVersion(doc.TrdVersionId).VersionLabel ?? string.Empty);

            writer.WriteEndElement(); 

            int positionFile = 1;
            IList<Core.Contents.File> fileAnnexes = doc.FileAnnexes;
            if (fileAnnexes != null)
            {
                foreach (Core.Contents.File annexe in fileAnnexes)
                {
                    numFolios = string.Empty;
                    var totalPageA = annexe.NumberOfPages ?? 1;
                    extension = Path.GetExtension(annexe.Path);

                    writer.WriteStartElement(helper.Resource("Core, Content").Replace(" ", ""));

                    WriteXmlElement(writer, "Id", annexe.Id.ToString());
                    WriteXmlElement(writer, helper.Resource("Document, Code").Replace(" ", ""), annexe.Code.ToString());
                    WriteXmlElement(writer, helper.Resource("Core, Name").Replace(" ", ""), annexe.Name); 
                    WriteXmlElement(writer, helper.Resource("Document, DocumentType").Replace(" ", ""), entityTypeCode);
                    WriteXmlElement(writer, $"{helper.Resource("Document, DocumentType").Replace(" ", "")}{helper.Resource("Core, Name").Replace(" ", "")}", entityTypeName);
                    WriteXmlElement(writer, helper.Resource("Document, RecordDateCreated").Replace(" ", ""), recordDateCreated.ToString("dd/MM/yyyy HH:mm"));
                    if (DateTime.TryParse(dateClassification, out var parsedDateanex)) WriteXmlElement(writer, helper.Resource("Document, DateClassification").Replace(" ", ""), parsedDateanex.ToString("dd/MM/yyyy HH:mm")); 
                    WriteXmlElement(writer, helper.Resource("Document, MainAnnexHash").Replace(" ", ""), annexe.Hash); 
                    WriteXmlElement(writer, helper.Resource("Document, Function").Replace(" ", ""), "SHA1");
                    WriteXmlElement(writer, helper.Resource("Core, Order").Replace(" ", ""), string.Format("{0}.{1}", position, positionFile));

                    WriteXmlElement(writer, helper.Resource("Document, StartPage").Replace(" ", ""), (totalPageMain + 1).ToString());
                    totalPageMain += totalPageA <= 0 ? 1 : totalPageA;
                    WriteXmlElement(writer, helper.Resource("Document, EndPage").Replace(" ", ""), totalPageMain.ToString());
                    WriteXmlElement(writer, helper.Resource("Core, Format").Replace(" ", ""), extension.TrimStart('.').ToUpper());
                    WriteXmlElement(writer, helper.Resource("Core, Size").Replace(" ", ""), annexe.Size.ParseFileSize());
                    WriteXmlElement(writer, helper.Resource("Core, Source").Replace(" ", ""), source);
                    WriteXmlElement(writer, helper.Resource("Document, AnnexeSecundary").Replace(" ", ""), "Si");
                    WriteXmlElement(writer, helper.Resource("Core, Parent").Replace(" ", ""), doc.Id.ToString());
                    WriteXmlElement(writer, helper.Resource("Core, ParentCode").Replace(" ", ""), doc.Code);
                    WriteXmlElement(writer, helper.Resource("Core, DateCreated").Replace(" ", ""), annexe.DateCreated.ToLocalTime().ToString("dd/MM/yyyy HH:mm"));
                    WriteXmlElement(writer, helper.Resource("Core, OfficialDate").Replace(" ", ""), annexe.DateCreated.ToString("dd/MM/yyyy HH:mm"));
                    var pageAnnex = totalPageA <= 0 ? "1" : totalPageA.ToString();
                    WriteXmlElement(writer, helper.Resource("Document, PagesAuto").Replace(" ", ""), pageAnnex);
                    WriteXmlElement(writer, helper.Resource("Document, NumFolios").Replace(" ", ""), pageAnnex);
                    WriteXmlElement(writer, helper.Resource("Document, VersionLabel").Replace(" ", ""), doc.VersionLabel);

                    positionFile++;
                    writer.WriteEndElement(); // entity tag
                }
            }

            
        }

        private string GetFormat(IList<FieldValue> fieldValues, bool searchNumFolio = false)
        {
            string result = searchNumFolio ? string.Empty : "N/A";

            foreach (FieldValue fieldValue in fieldValues)
            {
                var valueOfField = GetValueOfField(fieldValue);

                if (searchNumFolio && fieldValue.Field.Code == "Sop.Defecto.NumFolios")
                {
                    return valueOfField;
                }
                else if (valueOfField == "true")
                {
                    switch (fieldValue.Field.Code)
                    {
                        case "Sop.Defecto.P":
                            return "P";
                        case "Sop.Defecto.El":
                            return "EL";
                        case "Sop.Defecto.O":
                            return "O";
                    }
                }
            }

            return result;
        }

        private string GetValueOfField(FieldValue fieldValue)
        {
            if (fieldValue != null)
            {
                return fieldValue.Value;
            }

            return string.Empty;
        }

        private (string dateClassification, List<FoliationAnnexInServe> annexesInServer) GetDateAndAnnexes(Document doc, Guid casefolderId, GetDateClassification funcDate, GetFileAnnxeInServer funcAnn)
        {
            var objId = doc.Id;

            if (objId == Guid.Empty)
                return (string.Empty, new List<FoliationAnnexInServe>());

            var dateResult = funcDate(objId, casefolderId);
            var annexesResult = funcAnn(objId);

            return (dateResult != null ? dateResult.ToString() : string.Empty, annexesResult);

        }

        #endregion
        
        public string GenerateFolderWithAnnexes(Folder folder, string parentPath)
        {
            return GenerateFolderWithAnnexes(folder, parentPath, "");
        }

        private string CleanInvalidChars(string path)
        {
            var invalidChars = Path.GetInvalidPathChars();
            try
            {
                var pattern = string.Format("[:{0}]", new string(invalidChars));
                return Regex.Replace(path, pattern, string.Empty).Trim();
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private string CleanInvalidCharsName(string path)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            try
            {
                var pattern = string.Format("[:{0}]", new string(invalidChars));
                return Regex.Replace(path, pattern, string.Empty).Trim();
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        public string GenerateFolderWithAnnexes(Folder folder, string parentPath, string documentTypesCodes)
        {
             
            var folderName = DocumentSettings.Current.WriteFolderNameInCreateZipFolder ? string.Format("{0}-{1}",  folder.Code, folder.Name) : string.Format("{0}", folder.Code);

            if (folderName.Length > 47) folderName = folderName.Substring(0, 47)+"...";

            folderName = CleanInvalidChars(folderName);
            folderName = folderName.Replace("#", "");

            if (string.IsNullOrEmpty(folderName))
            {
                return string.Empty;
            }

            var rootPath = parentPath + "\\" + folderName;

            if (Directory.Exists(rootPath))
            {
                Directory.Delete(rootPath, true);
            }

            Directory.CreateDirectory(rootPath);

            if (string.IsNullOrEmpty(documentTypesCodes))
            {
                GenerarZip(folder.Documents, rootPath);
            }
            else
            {
                var codes = documentTypesCodes.Replace(" ", "").Split(',');
                foreach (var code in codes)
                {
                    var expReg = new Regex(@"^" + code + "$");
                    var documentsWithtype = folder.Documents.Where(x => x.MainFile != null && expReg.IsMatch(x.EntityType.Code)).ToList();
                    GenerarZip(documentsWithtype, rootPath);
                }
            }

            foreach (var childFolder in folder.Folders)
            {
                GenerateFolderWithAnnexes(childFolder, rootPath);
            }

            foreach (var caseFolder in folder.CaseFolders)
            {
                if (caseFolder != null)
                {
                    GenerateFolderWithAnnexes(caseFolder, rootPath);
                }
            }

            return rootPath;
        }

        public string GenerateFolderWithAnnexesByDates(Folder folder, string parentPath, DateTime? FromDate, DateTime? ToDate, bool WithAnnex =false)
        {

            var folderName = DocumentSettings.Current.WriteFolderNameInCreateZipFolder ? string.Format("{0}-{1}", folder.Code, folder.Name) : string.Format("{0}", folder.Code);

            if (folderName.Length > 47) folderName = folderName.Substring(0, 47) + "...";

            folderName = CleanInvalidChars(folderName);
            folderName = folderName.Replace("#", "");

            if (string.IsNullOrEmpty(folderName))
            {
                return string.Empty;
            }

            var rootPath = parentPath + "\\" + folderName;

            if (Directory.Exists(rootPath))
            {
                Directory.Delete(rootPath, true);
            }

            Directory.CreateDirectory(rootPath);
            var childDocuments = new List<Document>();
            var DocReference = DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == folder && x.IsReference).Select(z => z.Document);
            childDocuments.AddRange(folder.Documents);
            childDocuments.AddRange(DocReference);

            if (FromDate != null)
            {
                var fromDate = (DateTime) FromDate;
                childDocuments = childDocuments.Where(x => x.DateCreated >= fromDate.ToUniversalTime()).ToList();
            }

            if (ToDate != null)
            {
                var toDate = (DateTime) ToDate;
                childDocuments = childDocuments.Where(x => x.DateCreated <= toDate.ToUniversalTime()).ToList();
            }

            GenerarZip(childDocuments.ToList(), rootPath, WithAnnex);

            foreach (var childFolder in folder.Folders)
            {
                GenerateFolderWithAnnexesByDates(childFolder, rootPath, FromDate, ToDate);
            }

            foreach (var caseFolder in folder.CaseFolders)
            {
                if (caseFolder != null)
                {
                    GenerateFolderWithAnnexesByDates(caseFolder, rootPath, FromDate, ToDate);
                }
            }

            return rootPath;
        }

        public bool ValidateAnnexesInFolder(Folder folder, DateTime? FromDate, DateTime? ToDate, long totalSize, int totalDocuments,bool withAnnex = false)
        {
            const int MAXSIZE = 400000; //Tamaño máximo total en kilobytes de los documentos a exportar.
            const int MAXDOCUMENTS = 1000; //Cantidad máxima de documentos con anexos a exportar.
            bool success = true;

            CountAnnexesAndSizesInFolder(folder, FromDate, ToDate, ref totalSize, ref totalDocuments,withAnnex);

            if (totalDocuments >= MAXDOCUMENTS || totalSize >= MAXSIZE)
            {
                success = false;
            }

            return success;
        }

        private void CountAnnexesAndSizesInFolder(Folder folder, DateTime? FromDate, DateTime? ToDate, ref long totalSize, ref int totalDocuments, bool withAnnex = false)
        {
            var DocReference = DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == folder && x.IsReference).Select(z => z.Document).AsEnumerable();
            var childDocuments = folder.Documents.Where(x => x.MainFile != null);
            childDocuments = childDocuments.Concat(DocReference);

            if (FromDate != null)
            {
                var fromDate = (DateTime)FromDate;
                childDocuments = childDocuments.Where(x => x.DateCreated >= fromDate.ToUniversalTime());
            }

            if (ToDate != null)
            {
                var toDate = (DateTime)ToDate;
                childDocuments = childDocuments.Where(x => x.DateCreated <= toDate.ToUniversalTime());
            }

            childDocuments = childDocuments.Where(x => x.MainFile != null);
            totalDocuments = totalDocuments + childDocuments.Count();

            foreach (var childDocument in childDocuments)
            {
                long sizeKb = 0;
                if (childDocument.MainFile.Size > 0)
                {
                    sizeKb = childDocument.MainFile.Size / 1024;
                }
                totalSize = totalSize + sizeKb;
               
                if (DocumentSettings.Current.DownloadWithAnnexes && withAnnex)
                {
                    sizeKb = 0;
                    if (childDocument.FileAnnexes.Count() != 0)
                    {
                        totalDocuments = totalDocuments + childDocument.FileAnnexes.Count();
                        foreach (var fileAnnex in childDocument.FileAnnexes)
                        {
                            sizeKb += fileAnnex.Size / 1024;
                        }

                    }
                    totalSize = totalSize + sizeKb;

                }
                
            }

            foreach (var childFolder in folder.Folders)
            {
                CountAnnexesAndSizesInFolder(childFolder, FromDate, ToDate, ref totalSize, ref totalDocuments);
            }

            foreach (var childCaseFolder in folder.CaseFolders)
            {
                if (childCaseFolder != null)
                {
                    CountAnnexesAndSizesInFolder(childCaseFolder, FromDate, ToDate, ref totalSize, ref totalDocuments);
                }
            }
        }

        public string GenerateFolderWithAnnexes(List<Document> documents, string parentPath)
        {
            if (!documents.Any())
            {
                return string.Empty;
            }
            var folder = documents.FirstOrDefault().Folder;

            var folderName = DocumentSettings.Current.WriteFolderNameInCreateZipFolder ? string.Format("{0}-{1}", folder.Code, folder.Name) : string.Format("{0}", folder.Code);

            if (folderName.Length > 47) folderName = folderName.Substring(0, 47) + "...";

            folderName = CleanInvalidChars(folderName);
            folderName = folderName.Replace("#", "");

            if (string.IsNullOrEmpty(folderName))
            {
                return string.Empty;
            }

            var rootPath = parentPath + "\\" + folderName;

            if (Directory.Exists(rootPath))
            {
                Directory.Delete(rootPath, true);
            }

            Directory.CreateDirectory(rootPath);

            GenerarZip(documents, rootPath);

            return rootPath;
        }


        private void GenerarZip(IList<Document> documents, string rootPath,bool withAnnex=false)
        {
            foreach (var document in documents)
            {
                if (document.MainFile != null)
                {
                    var sourceFileName = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, document.MainFile.Path).Replace("\n", "");
                    sourceFileName = sourceFileName.Replace('/', '\\');
                    var shortName = string.Format("{0}{1}-{2}-{3}", document.Code, document.VersionLabel != "" ? "-" + document.VersionLabel : "", document.EntityType.Code, 
                        CleanInvalidCharsName(document.Name).Replace(" ", "").Length > 47 ? 
                        CleanInvalidCharsName(document.Name).Replace(" ", "").Substring(0, 47) + "..." : CleanInvalidCharsName(document.Name).Replace(" ", ""));
                    shortName = shortName.Replace("#", "");
                    var destFileName = string.Format("{0}\\{1}{2}", rootPath, CleanInvalidChars(shortName), Path.GetExtension(document.MainFile.Path)).Replace("\n", "");
                    destFileName = destFileName.Replace('/', '\\');
                    if (File.Exists(sourceFileName))
                    {
                        try
                        {
                            File.Copy(sourceFileName, destFileName);
                            using (StreamWriter file = new StreamWriter(string.Format(@"{0}\logZip.txt", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath), true))
                            {
                                file.WriteLine(string.Format("{0}({1})",document.MainFile.Name,document.Code));
                            }
                        }
                        catch (Exception)
                        {
                            //Como trabaja con expresiones regulares puede darse el caso de q un documento caiga en varios códigos, esa es la excepción que puede ocurrir
                            //cuando intente meter el anexo y ya esté, por eso no se maneja la excepción, porque si lo está incluyendo una vez.
                        }
                    }
                }
                if (DocumentSettings.Current.DownloadWithAnnexes  && withAnnex)
                {
                    if (document.FileAnnexes.Count() != 0)
                    {
                        foreach (var fileAnnex in document.FileAnnexes)
                        {
                            string fileAnnexName = string.IsNullOrEmpty(Path.GetExtension(fileAnnex.Name)) 
                                                    ? fileAnnex.Name 
                                                    : fileAnnex.Name.Replace(Path.GetExtension(fileAnnex.Name), "");

                            var sourceFileName = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, fileAnnex.Path).Replace("\n", "");
                            sourceFileName = sourceFileName.Replace('/', '\\');
                            var shortName = string.Format("{0}-{1}", fileAnnex.Code, fileAnnexName.Replace(" ", "").Length > 100 ? fileAnnexName.Replace(" ", "").Substring(0, 100) + "..." : fileAnnexName.Replace(" ", "")); ;
                            shortName = shortName.Replace("#", "");
                            var destFileName = string.Format("{0}\\{1}{2}", rootPath, CleanInvalidChars(shortName), Path.GetExtension(fileAnnex.Path)).Replace("\n", "");
                            destFileName = destFileName.Replace('/', '\\');
                            if (File.Exists(sourceFileName))
                            {
                                try
                                {
                                    File.Copy(sourceFileName, destFileName);
                                    using (StreamWriter file = new StreamWriter(string.Format(@"{0}\logZip.txt", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath), true))
                                    {
                                        file.WriteLine(string.Format("{0}({1})", fileAnnexName, fileAnnex.Code));
                                    }
                                }
                                catch (Exception)
                                {
                                    //Como trabaja con expresiones regulares puede darse el caso de q un documento caiga en varios códigos, esa es la excepción que puede ocurrir
                                    //cuando intente meter el anexo y ya esté, por eso no se maneja la excepción, porque si lo está incluyendo una vez.
                                }
                            }
                        }
                    }
                }
            }
        }

        public void CreateAnnexesZipLog(StaticContent staticContent,string pathLog)
        {
            // Get IP
            var currentIP = "127.0.0.1"; // Localhost, if not hosted

            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                currentIP = HttpContext.Current.Request.UserHostAddress;
            }
            
            var log = new EventLog
            {
                Action = EventAction.CreateZip,
                Date = DateTime.Now.ToUniversalTime(),
                Ip = currentIP,
                Target = staticContent.GetType().FullName,
                TargetName = staticContent.Name,
                TargetId = staticContent.Id,
                Module = DocumentModule.ModuleName,
                UserName = HttpContext.Current.User.Identity.Name,
                Description = string.Join(",",File.ReadAllLines(pathLog).ToList()),
                Parameters = new XmlData("<data><item><name></name><type>String</type><value></value><oldValue></oldValue></item></data>")
            };

            EventLogRepository.SaveOrUpdate(log);
            
        }

        public void Restore(Folder folder)
        {
            folder.IsRemoved = false;

            FolderRepository.SaveOrUpdate(folder);
        }

        public void Archive(Folder folder)
        {
            Archive(folder, true);
        }

        public void ArchiveWithOutFolders(Folder folder)
        {
            Archive(folder, false);
        }

        public void Archive(Folder folder, bool incluirSubCarpetas)
        {
            var e = new SaveEventArgs();

            OnBeforeArchiveFolder(folder, e);

            foreach (var content in folder.Contents)
            {
                // Si dice incluir carpetas se archivan todas las carpetas hijas, sino solo los expedientes
                var subFolder = incluirSubCarpetas? content as Folder: content as CaseFolder;
                if (subFolder != null)
                {
                    Archive(subFolder);
                }
                else
                {
                    var document = content as Document;
                    if (document != null)
                    {
                        DocumentService.ArchiveDocument(document);
                    }
                }
            }

            folder.IsArchived = true;

            FolderRepository.SaveOrUpdate(folder);

            OnAfterArchiveFolder(folder, e);
        }

        public void UnArchive(Folder folder)
        {
            UnArchive(folder, true);
        }

        public void UnArchiveWithOutFolders(Folder folder)
        {
            UnArchive(folder, false);
        }

        public void UnArchive(Folder folder, bool incluirSubcarpetas)
        {
            var e = new SaveEventArgs();

            OnBeforeUnArchiveFolder(folder, e);

            foreach (var content in folder.Contents)
            {
                // Si dice incluir carpetas se anula el archivo de todas las carpetas hijas, sino solo los expedientes
                var subFolder = incluirSubcarpetas? content as Folder: content as CaseFolder;
                if (subFolder != null)
                {
                    UnArchive(subFolder);
                }
                else
                {
                    var document = content as Document;
                    if (document != null)
                    {
                        DocumentService.UnArchiveDocument(document);
                    }
                }
            }

            folder.IsArchived = false;

            FolderRepository.SaveOrUpdate(folder);

            OnAfterUnArchiveFolder(folder, e);
        }

        /// <summary>
        /// Crea la jerarquía de carpetas a partir de la jerarquía de organizaciones. 
        /// </summary>
        /// <param name="organizationId">Organización a partir de la cual se generarán tantos niveles de carpetas hasta llegar a la organización raíz.</param>
        public bool CreateFolderHierarchyFromOrganization(Guid organizationId)
        {
            var organization = UserService.GetOrganization(organizationId);

            if (organization == null) return false;

            var foldersToCreate = new Stack();

            var currentOrganization = organization;

            foldersToCreate.Push(currentOrganization);

            while (currentOrganization.Parent != null)
            {
                currentOrganization = currentOrganization.Parent;

                foldersToCreate.Push(currentOrganization);
            }

            var currentUser = HttpContext.Current == null ? "anonymous" : HttpContext.Current.User.Identity.Name;

            Folder parent = null;
            while (foldersToCreate.Count > 0)
            {
                var organizationFolder = foldersToCreate.Pop() as Organization;
               

                if (organizationFolder == null) continue;

                // Comprobamos si ya existe una carpeta para esta organización
                Folder folder;

                if(organizationFolder.Code == "rootOrganization")
                {
                    folder = DocumentService.GetFolder("RootFolder");
                }
                else
                {
                    folder = DocumentService.GetFolder(organizationFolder.Code);
                }

                if (folder != null)
                {
                    parent = folder;
                    continue;
                }

                // Creamos carpeta
                var folderType = DocumentService.GetFolderType(FolderType.RootCode);

                folder = new Folder
                {
                    Code = organizationFolder.Code,
                    Language = Thread.CurrentThread.CurrentUICulture.Name,
                    Name = organizationFolder.Name,
                    IsProtected = false,
                    IsArchived = false,
                    IsClosed = false,
                    Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, organizationFolder.Name),
                    Author = currentUser,
                    EntityType = folderType,
                    Description = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, string.Empty)
                };

                //Añadimos la relación de la carpeta con la organización usando un metadato.
                var organizationFieldCode = DocumentSettings.Current.OrganizationFieldCode;
                var organizationField = this.CustomFieldService.GetField(organizationFieldCode);
                if (organizationField != null)
                {
                    folder.SetFieldValue(organizationField, organizationFolder.Id.ToString());
                }

                this.DocumentService.SaveFolder(folder, false);

                if (parent != null)
                {
                    parent.AddChildren(folder);
                }
                
                parent = folder;

                AssignPermissionsToFolder(organizationFolder, folder);
               
            }
            
            return true;
        }

        private void CreateOrganizationsChildrenFolders(Organization organization, Folder parent)
        {
            CreateOrganizationFolder(organization, parent);

            Folder folder = null;

            foreach (var child in organization.Children)
            {
                var orgFolder = DocumentService.GetFolder(child.Code);

                if (orgFolder == null)
                {
                    var currentUser = HttpContext.Current == null ? "anonymous" : HttpContext.Current.User.Identity.Name;
                        
                    var folderType = DocumentService.GetFolderType(FolderType.RootCode);

                    orgFolder = new Folder
                                {
                                    Code = child.Code,
                                    Language = Thread.CurrentThread.CurrentUICulture.Name,
                                    Name = child.Name,
                                    IsProtected = false,
                                    IsArchived = false,
                                    IsClosed = false,
                                    Title =
                                        new CultureString(
                                        Thread.CurrentThread.CurrentUICulture.Name,
                                        child.Name),
                                    Author = currentUser,
                                    EntityType = folderType,
                                    Description =
                                        new CultureString(
                                        Thread.CurrentThread.CurrentUICulture.Name,
                                        string.Empty)
                                };

                    //Añadimos la relación de la carpeta con la organización usando un metadato.
                    var organizationFieldCode = DocumentSettings.Current.OrganizationFieldCode;
                    var organizationField = this.CustomFieldService.GetField(organizationFieldCode);
                    if (organizationField != null)
                    {
                        orgFolder.SetFieldValue(organizationField, child.Id.ToString());
                    }

                    if (organization.Code == "rootOrganization")
                    {
                        folder = DocumentService.GetFolder("rootFolder");
                    }
                    else
                    {
                        folder = DocumentService.GetFolder(organization.Code);
                    }
                    
                    orgFolder.Parent = folder;
                    DocumentService.SaveFolder(orgFolder, false);
                    AssignPermissionsToFolder(child, orgFolder);

                    CreateOrganizationsChildrenFolders(child, folder);
                }
                else
                {
                    if (organization.Code == "rootOrganization")
                    {
                        folder = DocumentService.GetFolder("rootFolder");
                    }
                    else
                    {
                        folder = DocumentService.GetFolder(organization.Code);
                    }
                    
                    orgFolder.Parent = folder;
                    DocumentService.SaveFolder(orgFolder, false);
                    AssignPermissionsToFolder(child, orgFolder);

                    CreateOrganizationsChildrenFolders(child, folder);
                }
            } 
        }

        private void CreateOrganizationFolder(Organization org, Folder parent)
        {
            if(org.Code == "rootOrganization")
            {
                return;
            }

            var orgFolder = DocumentService.GetFolder(org.Code);

            if (orgFolder == null)
            {
                var currentUser = HttpContext.Current == null ? "anonymous" : HttpContext.Current.User.Identity.Name;

                var folderType = DocumentService.GetFolderType(FolderType.RootCode);

                orgFolder = new Folder
                {
                    Code = org.Code,
                    Language = Thread.CurrentThread.CurrentUICulture.Name,
                    Name = org.Name,
                    IsProtected = false,
                    IsArchived = false,
                    IsClosed = false,
                    Title =
                        new CultureString(
                        Thread.CurrentThread.CurrentUICulture.Name,
                        org.Name),
                    Author = currentUser,
                    EntityType = folderType,
                    Description =
                        new CultureString(
                        Thread.CurrentThread.CurrentUICulture.Name,
                        string.Empty)
                };

                //Añadimos la relación de la carpeta con la organización usando un metadato.
                var organizationFieldCode = DocumentSettings.Current.OrganizationFieldCode;
                var organizationField = this.CustomFieldService.GetField(organizationFieldCode);
                if (organizationField != null)
                {
                    orgFolder.SetFieldValue(organizationField, org.Id.ToString());
                }

                orgFolder.Parent = parent;
                DocumentService.SaveFolder(orgFolder, false);
                AssignPermissionsToFolder(org, orgFolder);
            }
            else
            {
                orgFolder.Parent = parent;
                DocumentService.SaveFolder(orgFolder, false);
                AssignPermissionsToFolder(org, orgFolder);
            }
        }

        public void GenerateOrganizationsFoldersHierarchy()
        {
            IQueryable<Organization> rootOrgs = UserService.FindAllOrganizations().Where(x => x.Parent == null);

            foreach (var rootOrg in rootOrgs)
            {
                CreateOrganizationsChildrenFolders(rootOrg, null);
            }
        }

        public Folder FindFolderByOrganization(Guid organizationId)
        {
            var organizationField = this.CustomFieldService.GetField(DocumentSettings.Current.OrganizationFieldCode);
            if (organizationField == null)
            {
                return null;
            }

            var folder = this.FolderRepository.FindByFieldValue(organizationField, organizationId.ToString());

            var folders = folder.List();

            return folders.Count == 1 ? folders[0] : null;
        }

        public IQueryOver<CaseFolder, CaseFolder> FindAllFiltered(IPrincipal principal, string permission)
        {
            return this.CaseFolderRepository.FindAllFiltered(principal, "View");
        }

        public IQueryOver<Folder, Folder> FindAllFolderQueryOver()
        {
            return this.FolderRepository.FindAllQueryOver();
        }

        /// <summary>
        /// Asigna a una carpeta permiso de control total para una organización en concreto
        /// </summary>
        private void AssignPermissionsToFolder(Organization organization, StaticContent folder)
        {
            // Comprobamos si existe el role de la organización para asignarle permisos
            var role = UserService.GetRole("o" + organization.Id);

            if (role == null)
            {
                role= new Role
                          {
                              Code = "o" + organization.Id,
                              Hidden = true,
                              Name = organization.Name,
                              DateCreated = DateTime.Now,
                              DateModified = DateTime.Now,
                              Description = string.Format("Internal Role for {0}.", "o" + organization.Id),
                          };

                UserService.SaveRole(role);

                organization.Roles.Add(role);
            }


            // Asignamos permisos a la carpeta para la organización
            var permission = new ContentPermission
            {
                
                ViewPermission = true,
                EditPermission =true,
                DeletePermission = true,
                Role = role,
                StaticContent = folder
            };

            AuthorizationService.SaveStaticPermission(permission);
            AuthorizationService.RebuildHierarchie(folder);
            AuthorizationService.RebuildPermissionCache(folder);
        }

        #region Eventos
        public static event EventHandler<SaveEventArgs> AfterCloseFolder;

        public void OnAfterCloseFolder(Folder folder, SaveEventArgs e)
        {
            if (AfterCloseFolder != null)
            {
                AfterCloseFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeCloseFolder;

        public void OnBeforeCloseFolder(Folder folder, SaveEventArgs e)
        {
            if (BeforeCloseFolder != null)
            {
                BeforeCloseFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterOpenFolder;

        public void OnAfterOpenFolder(Folder folder, SaveEventArgs e)
        {
            if (AfterOpenFolder != null)
            {
                AfterOpenFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeOpenFolder;

        public void OnBeforeOpenFolder(Folder folder, SaveEventArgs e)
        {
            if (BeforeOpenFolder != null)
            {
                BeforeOpenFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterUnArchiveFolder;

        public void OnAfterUnArchiveFolder(Folder folder, SaveEventArgs e)
        {
            if (AfterUnArchiveFolder != null)
            {
                AfterUnArchiveFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeUnArchiveFolder;

        public void OnBeforeUnArchiveFolder(Folder folder, SaveEventArgs e)
        {
            if (BeforeUnArchiveFolder != null)
            {
                BeforeUnArchiveFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterArchiveFolder;

        public void OnAfterArchiveFolder(Folder folder, SaveEventArgs e)
        {
            if (AfterArchiveFolder != null)
            {
                AfterArchiveFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeArchiveFolder;

        public void OnBeforeArchiveFolder(Folder folder, SaveEventArgs e)
        {
            if (BeforeArchiveFolder != null)
            {
                BeforeArchiveFolder(folder, e);
            }
        }

        #endregion
    }
}
