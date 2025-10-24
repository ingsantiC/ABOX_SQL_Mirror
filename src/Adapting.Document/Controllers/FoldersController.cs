namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Web.Events;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.NH;
    using Common.Util;
    using Common.Culture;
    using Core.Interfaces;
    using Core.Workflow;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Attributes;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Web.Syndication;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network.Controllers;
    using Network.Services.PdfGenerators;
    using Services;
    using Exceptions;
    using FluentNHibernate.Utils;
    using Adapting.Common.Data;
    using NHibernate.Burrow;
    using NHibernate;
    using Adapting.Core.Metadata;

    [Area("Document")]
    [ManagesEntity("Folder")]
    [HandlePathTooLongAttribute("Error", Order = 3)]
    public class FoldersController : CommonController<Folder, Guid, FolderListViewModel, FolderFormViewModel>
    {
        private readonly IDocumentService documentService;

        public IFolderService FolderService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public IAuditService AuditService { get; set; }
        public IContentService ContentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IUserService UserService { get; set; }

        public IDocumentSettings documentSettings { get; set; }

        public ITrdVersionService trdVersionService { get; set; }
        public FoldersController(IDocumentService documentService)
        {
            this.documentService = documentService;
        }

        public IRepository<EventLog> EventLogRepository { get; set; }

        protected override bool OnMultipleDelete(FolderListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var folder in model.Items)
            {
                if (folder != null && !folder.IsProtected && folder.Code != Folder.InboxCode && folder.Code != Folder.RootCode)
                {
                    foreach (var child in folder.Contents)
                    {
                        if (child.GetType() == typeof(Document) || child.GetType() == typeof(Folder) || child.GetType() == typeof(CaseFolder))
                        {
                            message += this.Resource("Messages, NotDeletedAssociatedEntitys") + "<br />";
                            messageType =  MessageType.Error;
                            return error = true;
                        }
                    }
                    var caseFolder = folder as CaseFolder;

                    try
                    {
                        //Borrar  AclCacheHierarchy relacionados al item
                        var AclCacheHierarchyRepository = ServiceLocator.Current.GetInstance<IRepository<AclCacheHierarchy>>();
                        var items = AclCacheHierarchyRepository.FindAll().Where(x => x.Parent.Id == folder.Id);

                        if (items.Count() >= 1 && folder.Children.Count == 0)
                        {
                            var sessionQuery = (new BurrowFramework().GetSession(typeof(AclCacheHierarchy)));

                            string hqlEntriesHierarchy = string.Format("delete from {1} where parentId = '{0}'", folder.Id, typeof(AclCacheHierarchy).FullName);

                            sessionQuery.CreateQuery(hqlEntriesHierarchy).ExecuteUpdate();

                            sessionQuery.Flush();
                        }

                        if (caseFolder != null)
                        {
                            documentService.DeleteCaseFolder(caseFolder);
                        }
                        else
                        {
                            documentService.DeleteFolder(folder);
                        }
                    }
                    catch (OperationNotPossibleException ex)
                    {
                        message += ex.Message + "<br />";
                        messageType = ex.MessageType != null ? ex.MessageType.ToString() : MessageType.Error;
                        error = true;
                    }
                }
            }

            return error;
        }

        [RequiresPermission("Edit")]
        [HttpPost]
        public ActionResult ChangeFolderType(FolderFormViewModel model)
        {
            var folder = LoadItem(model);

            if (folder == null)
            {
                throw new ResourceNotFoundException(typeof(Folder), model.Id);
            }

            model.PageInfo = GetChangeFolderTypePageInfo(model);

            var result = documentService.ChangeFolderType(folder, (FolderType)model.Item.EntityType, this);

            if (result.IsSuccess)
            {
                if (string.IsNullOrEmpty(result.Message))
                {
                    TempData[MessageType.Success] = this.Resource("Messages, ChangeEntityOk",new []{this.Resource("Document, FolderType")});
                }
                else
                {
                    TempData[MessageType.Success] = result.Message;
                }
            }
            else
            {
                TempData[MessageType.Error] = result.Message;
            }

            return RedirectToAction("Show", new { Id = model.Id });
        }

        [RequiresPermission("Copy")]
        public ActionResult CopyTo(FolderListViewModel model)
        {
            var user = HttpContext.User;

            foreach (var folder in model.Items.OrderBy(x=>x.Code))
            {
                //Comprobamos que la carpeta destino no sea una carpeta hija
                bool isChild = FolderService.IsChildFolder(folder, (Folder)model.DestinationFolder);
                
                //Comprobamos que la carpeta destino no esté cerrada
                bool isClosed = ((Folder)model.DestinationFolder).IsClosed;

                if (!isChild && !isClosed && folder != model.DestinationFolder)
                {

                    if (folder is CaseFolder)
                    {
                        documentService.CreateAndSaveCaseFolderCopy(folder as CaseFolder, (Folder)model.DestinationFolder,string.Format("({0})", this.Resource("Core, OneCopy")),user);
                    }
                    else
                    {
                        documentService.CreateAndSaveFolderCopy(folder, (Folder)model.DestinationFolder, string.Format("({0})", this.Resource("Core, OneCopy")), user);                 

                    }    
                    
                }
                else
                {
                    if (isChild || folder == model.DestinationFolder)
                    {
                        TempData[MessageType.Error] = this.Resource("Messages, InvalidDestinationFolder",
                                                                    this.Resource("Document, ToCopy").ToLower(),
                                                                    folder.Name, model.DestinationFolder.Name);
                    }

                    if (isClosed)
                    {
                        TempData[MessageType.Error] = this.Resource("Messages, ClosedDestinationFolder",
                                                                    this.Resource("Document, ToCopy").ToLower(),
                                                                    folder.Name, model.DestinationFolder.Name);
                    }

                    return RedirectToAction("Explore", "Browser", new { Id = folder.Id });
                }
            }

            TempData[MessageType.Success] = this.Resource("Messages, CopyOK");

            if (!string.IsNullOrEmpty(model.ActionToRedirect))
            {
                return Redirect(model.ActionToRedirect);
            }

            if (model.DestinationFolder as CaseFolder != null)
            {
                return RedirectToAction("CaseFolderExplore", "Browser", new { Id = model.DestinationFolder.Code });
            }

            return RedirectToAction("Explore", "Browser", new { Id = model.DestinationFolder.Code });
        }


        [RequiresPermission("")]
        public ActionResult AllowEditTrdUpdateChildren(Guid id)
        {
            try
            {
                var folderRepository = ServiceLocator.Current.GetInstance<IRepository<Folder>>();
                Folder folder = documentService.GetFolder(id);
                TrdVersion trdVersion = trdVersionService.GetTrdVersion(folder.TrdVersionId);
                var oldAllowEditTrd = folder.AllowEditTrd;

                UpdateContentWithTrdVersion(folder, trdVersion);

                TempData[MessageType.Success] = this.Resource("Core, AllowEditTrdUpdateChildrenOk");

                if (!TempData.ContainsKey(MessageType.Error))
                {
                    var actionName = this.Resource("core, AllowEditTrdUpdateChildren");
                    var newAllowEditTrd = $"True|{actionName}|{id}";

                    var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                    var docTitle = folder.Name.ToString();
                    if (docTitle.Length > 255)
                    {
                        docTitle = docTitle.Substring(0, 255);
                    }

                    // Guardamos manualmente el log de auditoría
                    var eventLog = new EventLog
                    {
                        Action = EventAction.Update,
                        Date = DateTime.Now.ToUniversalTime(),
                        Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null ? HttpContext.Request.UserHostAddress : "127.0.0.1",
                        Target = folder.GetType().FullName,
                        TargetName = docTitle,
                        TargetId = folder.Id,
                        Module = "document",
                        UserName = userName,
                        Description = string.Empty,
                        Parameters = new XmlData(string.Format("<data><item><name>AllowEditTrd</name><type>System.String</type><value>{0}</value><oldValue>{1}</oldValue></item></data>", newAllowEditTrd, oldAllowEditTrd))
                    };

                    EventLogRepository.SaveOrUpdate(eventLog);
                }
            }
            catch (Exception e)
            {

                TempData[MessageType.Error] = e.Message;
            }
      


            return RedirectToAction("Show", "Folders", new { Id = id });
        }


        public void UpdateContentWithTrdVersion(Folder folder, TrdVersion trdVersion, bool removeStartTrdVersion = false)
        {
            if (trdVersion == null)
                throw new NullReferenceException("No se puede editar la BD debido a que la versión de TRD es null");

            var actionName = removeStartTrdVersion ? this.Resource("core, DoNotAllowEditTrdUpdateChildren") : this.Resource("core, AllowEditTrdUpdateChildren");
            var trdVersionId = trdVersion.Id;
            var prefijo = $"{trdVersion.VersionLabel}.";
            var folderId = folder.Id;

            var metadata_one = CustomFieldService.GetField("relatedCaseFolderType");
            var metadata_two = CustomFieldService.GetField("relatedDocumentType");



            var executedSteps = new HashSet<string>();

            void ExecuteStep(string stepName, Action action)
            {
                if (executedSteps.Contains(stepName))
                {
                    return;
                }
                bool success = false;
                int retries = 1;

                while (!success && retries > 0)
                {
                    try
                    {
                        action();
                        executedSteps.Add(stepName);
                        success = true;
                    }
                    catch (Exception ex)
                    {
                        retries--;
                        if (retries == 0)
                        {
                            TempData[MessageType.Error] = $"Error persistente en '{stepName}': {ex.Message}";
                        }
                    }
                }
            }

            ExecuteStep("StaticContentsFromFolders", () =>
            {
                string sql = string.Empty;
                if (removeStartTrdVersion)
                {
                        sql = @"
                                WITH RecursiveChildren AS (
                                    SELECT Id, Code, Name
                                    FROM StaticContents
                                    WHERE Id = :parentId

                                    UNION ALL

                                    SELECT sc.Id, sc.Code, sc.Name
                                    FROM StaticContents sc
                                    INNER JOIN RecursiveChildren rc ON sc.parentId = rc.Id
                                )
                                UPDATE StaticContents
                                SET
                                    Code = CASE 
                                             WHEN Code LIKE :prefijo + '%' THEN STUFF(Code, 1, LEN(:prefijo), '')
                                             ELSE Code 
                                           END,
                                    Name = CASE 
                                             WHEN Name LIKE :prefijo + '%' THEN STUFF(Name, 1, LEN(:prefijo), '')
                                             ELSE Name 
                                           END
                                WHERE Id IN (SELECT Id FROM RecursiveChildren)
                                  AND Code NOT LIKE 'root%'
                                  AND Id NOT IN (SELECT caseFolderId FROM CaseFolders)
                                  AND Id IN (SELECT folderId FROM Folders)";
                }
                else
                {
                    sql = @"
                        WITH RecursiveChildren AS (
                            SELECT Id, Code, Name
                            FROM StaticContents
	                        WHERE Id = :parentId

                            UNION ALL

                            SELECT sc.Id, sc.Code, sc.Name
                            FROM StaticContents sc
                            INNER JOIN RecursiveChildren rc ON sc.parentId = rc.Id
                        )
                        UPDATE StaticContents
                        SET
                            Code = :prefijo + Code,
                            Name = :prefijo + Name

                        WHERE Id IN (SELECT Id FROM RecursiveChildren)
                          AND Code NOT LIKE 'root%'
                          AND Id NOT IN (SELECT caseFolderId FROM CaseFolders)
                          AND Id IN (SELECT folderId FROM Folders)";
                }
                

                var session = new BurrowFramework().GetSession(typeof(StaticContent));
                session.CreateSQLQuery(sql)
                    .SetParameter("prefijo", prefijo)
                    .SetParameter("parentId", folderId)
                    .ExecuteUpdate();
                session.Flush();
            });

            ExecuteStep("Folders", () =>
            {
                string sql = string.Empty;
                if (removeStartTrdVersion)
                {
                    sql = @"
                            WITH RecursiveChildren AS (
                                SELECT Id
                                FROM StaticContents
                                WHERE Id = :parentId

                                UNION ALL

                                SELECT sc.Id
                                FROM StaticContents sc
                                INNER JOIN RecursiveChildren rc ON sc.parentId = rc.Id
                            )
                            UPDATE f
                            SET f.Title = 
                                CASE 
                                    WHEN f.Title LIKE '<string default=""es-ES""><value lang=""es-ES"">' + :prefijo + '%'
                                        THEN REPLACE(f.Title, '<value lang=""es-ES"">' + :prefijo, '<value lang=""es-ES"">')
                                    ELSE f.Title
                                END,
                                f.AllowEditTrd = 'False|' + CAST(:actionName AS VARCHAR(200)) + '|' + CAST(:parentId AS VARCHAR(40))
                            FROM Folders f
                            INNER JOIN RecursiveChildren rc ON f.folderId = rc.Id
                            WHERE f.folderId NOT IN (SELECT caseFolderId FROM CaseFolders)
                              AND f.folderId IN (SELECT folderId FROM Folders);";

                }
                else
                {
                    sql = @"
                        WITH RecursiveChildren AS (
                                SELECT Id
                                FROM StaticContents
                                WHERE Id = :parentId

                                UNION ALL

                                SELECT sc.Id
                                FROM StaticContents sc
                                INNER JOIN RecursiveChildren rc ON sc.parentId = rc.Id
                            )
                            UPDATE f
                            SET f.Title = REPLACE(f.Title, '<value lang=""es-ES"">', '<value lang=""es-ES"">' + :prefijo),
                                f.AllowEditTrd = 'True|' + CAST(:actionName AS VARCHAR(255)) + '|' + CAST(:parentId AS VARCHAR(255))
                            FROM Folders f
                            INNER JOIN RecursiveChildren rc ON f.folderId = rc.Id
                            WHERE f.folderId NOT IN (SELECT caseFolderId FROM CaseFolders)
                              AND f.folderId IN (SELECT folderId FROM Folders);";
                }
                       

                var session = new BurrowFramework().GetSession(typeof(Folder));
                session.CreateSQLQuery(sql)
                    .SetParameter("prefijo", prefijo)
                    .SetParameter("parentId", folderId)
                    .SetParameter("actionName", actionName)
                    .ExecuteUpdate();
                session.Flush();
            });


            ExecuteStep("FieldValue", () =>
            {
                string sql = string.Empty;
                if (removeStartTrdVersion)
                {
                    sql = @"WITH RecursiveChildren AS 
                        (
                          SELECT Id, Code, Name
                          FROM StaticContents
                          WHERE Id = :parentId

                          UNION ALL

                          SELECT sc.Id, sc.Code, sc.Name
                          FROM StaticContents sc
                          INNER JOIN RecursiveChildren rc ON sc.parentId = rc.Id
                          WHERE NOT EXISTS (SELECT 1 FROM CaseFolders WHERE caseFolderId=sc.id) 
                        )

                        UPDATE fv SET
                        fv.value = CASE 
                          WHEN fv.value LIKE :prefijo + '%' THEN STUFF(fv.value, 1, LEN(:prefijo), '')
                          ELSE fv.value 
                        END
                        FROM FieldValues fv
                        INNER JOIN RecursiveChildren rc ON fv.contentId = rc.Id
                            WHERE  rc.Code NOT LIKE 'root%'
                            AND fv.fieldId IN (:fieldOne, :fieldTwo)
                            AND fv.value IS NOT NULL
                            AND fv.value NOT IN ('ABOX.STOP', 'RootCaseFolderType', 'RootDocumentType');";
                }
                else
                {

                    sql = @"WITH RecursiveChildren AS 
                                (
                                  SELECT Id, Code, Name
                                  FROM StaticContents
                                  WHERE Id = :parentId

                                  UNION ALL

                                  SELECT sc.Id, sc.Code, sc.Name
                                  FROM StaticContents sc
                                  INNER JOIN RecursiveChildren rc ON sc.parentId = rc.Id
                                  WHERE NOT EXISTS (SELECT 1 FROM CaseFolders WHERE caseFolderId=sc.id) -- Se sugiere validar cuando el registro sea un expediente lo descarte y evite una nueva iteración recursiva
                                )
                                UPDATE fv 
                                SET fv.value = :prefijo + fv.value 
                                FROM FieldValues fv
                                INNER JOIN RecursiveChildren rc ON fv.contentId = rc.Id
                                    WHERE  rc.Code NOT LIKE 'root%'
                                    AND fv.fieldId IN (:fieldOne, :fieldTwo)
                                    AND fv.value IS NOT NULL
                                    AND fv.value NOT IN ('ABOX.STOP', 'RootCaseFolderType', 'RootDocumentType');";
                }


                var session = new BurrowFramework().GetSession(typeof(FieldValue));
                session.CreateSQLQuery(sql)
                    .SetParameter("prefijo", prefijo)
                    .SetParameter("parentId", folderId)
                    .SetParameter("fieldOne", metadata_one != null ? metadata_one.Id : 0)
                    .SetParameter("fieldTwo", metadata_two != null ? metadata_two.Id : 0)
                    .ExecuteUpdate();
                session.Flush();
            });


        }

        [RequiresPermission("")]
        public ActionResult DoNotAllowEditTrdUpdateChildren(Guid id)
        {
            try
            {
                var folderRepository = ServiceLocator.Current.GetInstance<IRepository<Folder>>();
                Folder folder = documentService.GetFolder(id);
                TrdVersion trdVersion = trdVersionService.GetTrdVersion(folder.TrdVersionId);
                var oldAllowEditTrd = folder.AllowEditTrd;

                UpdateContentWithTrdVersion(folder, trdVersion, true);

                TempData[MessageType.Success] = this.Resource("Core, AllowEditTrdUpdateChildrenOk");

                if (!TempData.ContainsKey(MessageType.Error))
                {
                    var actionName = this.Resource("core, DoNotAllowEditTrdUpdateChildren");
                    var newAllowEditTrd = $"False|{actionName}|{id}";

                    var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                    var docTitle = folder.Name.ToString();
                    if (docTitle.Length > 255)
                    {
                        docTitle = docTitle.Substring(0, 255);
                    }

                    // Guardamos manualmente el log de auditoría
                    var eventLog = new EventLog
                    {
                        Action = EventAction.Update,
                        Date = DateTime.Now.ToUniversalTime(),
                        Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null ? HttpContext.Request.UserHostAddress : "127.0.0.1",
                        Target = folder.GetType().FullName,
                        TargetName = docTitle,
                        TargetId = folder.Id,
                        Module = "document",
                        UserName = userName,
                        Description = string.Empty,
                        Parameters = new XmlData(string.Format("<data><item><name>AllowEditTrd</name><type>System.String</type><value>{0}</value><oldValue>{1}</oldValue></item></data>", newAllowEditTrd, oldAllowEditTrd))
                    };

                    EventLogRepository.SaveOrUpdate(eventLog);
                }
            }
            catch (Exception e)
            {

                TempData[MessageType.Error] = e.Message;
            }



            return RedirectToAction("Show", "Folders", new { Id = id });
        }


        [RequiresPermission("")]
        public ActionResult AllowIsClosedFolderChildren(Guid id)
        {
            try
            {
                var folderRepository = ServiceLocator.Current.GetInstance<IRepository<Folder>>();
                Folder folder = documentService.GetFolder(id);


                string sqlCaseFolders = $@"
                            WITH RecursiveChildren AS (
                                SELECT Id, Code, Name
                                FROM StaticContents
                                WHERE Id = '{folder.Id}'

                                UNION ALL

                                SELECT sc.Id, sc.Code, sc.Name
                                FROM StaticContents sc
                                INNER JOIN RecursiveChildren rc ON sc.parentId = rc.Id
                            )
                            SELECT TOP 100 sc.Code
                            FROM RecursiveChildren sc
                            JOIN CaseFolders cf ON cf.caseFolderId = sc.Id
                            JOIN Folders fol ON  cf.caseFolderId = fol.folderId
                            WHERE sc.Code NOT LIKE 'root%'
                            AND fol.IsClosed = 0";

                IList<string> queryCaseFolders = sendq(sqlCaseFolders).List<string>();

                if (queryCaseFolders.Any())
                {
                    string stringCode = string.Join(", ", queryCaseFolders);
                    TempData[MessageType.Error] = $"No se pueden cerrar las carpetas debido a que existen procesos pendientes con los siguientes expedientes: {stringCode}";
                    return RedirectToAction("Show", "Folders", new { Id = id });
                }

                string sqlDocuments = $@"
                            WITH RecursiveChildren AS (
                                SELECT Id, Code, Name
                                FROM StaticContents
                                WHERE Id = '{folder.Id}'

                                UNION ALL

                                SELECT sc.Id, sc.Code, sc.Name
                                FROM StaticContents sc
                                INNER JOIN RecursiveChildren rc ON sc.parentId = rc.Id
                            )
                            SELECT TOP 100 sc.Code
                            FROM RecursiveChildren sc
                            JOIN Documents doc ON doc.documentId = sc.Id
                            WHERE sc.Code NOT LIKE 'root%'
                            AND doc.WorkflowState NOT Like '%published%'
                            AND doc.WorkflowState NOT Like '%rejected%'";

                IList<string> queryDocuments = sendq(sqlDocuments).List<string>();


                if (queryDocuments.Any())
                {
                    string stringCode = string.Join(", ", queryDocuments);
                    TempData[MessageType.Error] = $"No se pueden cerrar las carpetas debido a que existen procesos pendientes con los siguientes documentos: {stringCode}";
                    return RedirectToAction("Show", "Folders", new { Id = id });
                }

                UpdateContentWithIsClosed(folder);

                TempData[MessageType.Success] = this.Resource("Core, AllowIsClosedFolderChildrenOk");

                if (!TempData.ContainsKey(MessageType.Error))
                {
                    var newEditIsClosed = this.Resource("core, AllowIsClosedFolderChildren");

                    var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                    var docTitle = folder.Name.ToString();
                    if (docTitle.Length > 255)
                    {
                        docTitle = docTitle.Substring(0, 255);
                    }

                    // Guardamos manualmente el log de auditoría
                    var eventLog = new EventLog
                    {
                        Action = EventAction.Update,
                        Date = DateTime.Now.ToUniversalTime(),
                        Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null ? HttpContext.Request.UserHostAddress : "127.0.0.1",
                        Target = folder.GetType().FullName,
                        TargetName = docTitle,
                        TargetId = folder.Id,
                        Module = "document",
                        UserName = userName,
                        Description = string.Empty,
                        Parameters = new XmlData(string.Format("<data><item><name>IsClosed</name><type>System.String</type><value>{0}</value><oldValue>{1}</oldValue></item></data>", newEditIsClosed, string.Empty))
                    };

                    EventLogRepository.SaveOrUpdate(eventLog);
                }
            }
            catch (Exception e)
            {

                TempData[MessageType.Error] = e.Message;
            }



            return RedirectToAction("Show", "Folders", new { Id = id });
        }

        [RequiresPermission("")]
        public ActionResult OpenFolderAllChildren(Guid id)
        {
            try
            {
                var folderRepository = ServiceLocator.Current.GetInstance<IRepository<Folder>>();
                Folder folder = documentService.GetFolder(id);

                string sqlCaseFolders = $@"
                            WITH RecursiveChildren AS (
                                SELECT Id, Code, Name
                                FROM StaticContents
                                WHERE Id = '{folder.Id}'

                                UNION ALL

                                SELECT sc.Id, sc.Code, sc.Name
                                FROM StaticContents sc
                                INNER JOIN RecursiveChildren rc ON sc.parentId = rc.Id
                            )
                            SELECT TOP 100 sc.Code
                            FROM RecursiveChildren sc
                            JOIN CaseFolders cf ON cf.caseFolderId = sc.Id
                            JOIN Folders fol ON  cf.caseFolderId = fol.folderId
                            WHERE sc.Code NOT LIKE 'root%'
                            AND fol.IsClosed = 1";

                IList<string> queryCaseFolders = sendq(sqlCaseFolders).List<string>();

                if (!queryCaseFolders.Any())
                {
                    TempData[MessageType.Error] = $"No se pueden abrir las carpetas debido a que todo su contenido se encuentra cerrado y publicado.";
                    return RedirectToAction("Show", "Folders", new { Id = id });
                }



                string sqlDocuments = $@"
                            WITH RecursiveChildren AS (
                                SELECT Id, Code, Name
                                FROM StaticContents
                                WHERE Id = '{folder.Id}'

                                UNION ALL

                                SELECT sc.Id, sc.Code, sc.Name
                                FROM StaticContents sc
                                INNER JOIN RecursiveChildren rc ON sc.parentId = rc.Id
                            )
                            SELECT TOP 100 sc.Code
                            FROM RecursiveChildren sc
                            JOIN Documents doc ON doc.documentId = sc.Id
                            WHERE sc.Code NOT LIKE 'root%'
                            AND doc.WorkflowState NOT Like '%published%'
                            AND doc.WorkflowState NOT Like '%rejected%'";

                IList<string> queryDocuments = sendq(sqlDocuments).List<string>();


                if (!queryDocuments.Any())
                {
                    TempData[MessageType.Error] = $"No se pueden abrir las carpetas debido a que todo su contenido se encuentra publicado.";
                    return RedirectToAction("Show", "Folders", new { Id = id });
                }

                UpdateContentWithIsClosed(folder, true);

                TempData[MessageType.Success] = this.Resource("Core, AllowIsClosedFolderChildrenOk");

                if (!TempData.ContainsKey(MessageType.Error))
                {
                    var newEditIsClosed = this.Resource("core, OpenFolderAllChildren");

                    var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                    var docTitle = folder.Name.ToString();
                    if (docTitle.Length > 255)
                    {
                        docTitle = docTitle.Substring(0, 255);
                    }

                    // Guardamos manualmente el log de auditoría
                    var eventLog = new EventLog
                    {
                        Action = EventAction.Update,
                        Date = DateTime.Now.ToUniversalTime(),
                        Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null ? HttpContext.Request.UserHostAddress : "127.0.0.1",
                        Target = folder.GetType().FullName,
                        TargetName = docTitle,
                        TargetId = folder.Id,
                        Module = "document",
                        UserName = userName,
                        Description = string.Empty,
                        Parameters = new XmlData(string.Format("<data><item><name>IsClosed</name><type>System.String</type><value>{0}</value><oldValue>{1}</oldValue></item></data>", newEditIsClosed, string.Empty))
                    };

                    EventLogRepository.SaveOrUpdate(eventLog);
                }
            }
            catch (Exception e)
            {

                TempData[MessageType.Error] = e.Message;
            }



            return RedirectToAction("Show", "Folders", new { Id = id });
        }

        public void UpdateContentWithIsClosed(Folder folder, bool removeIsClosed = false)
        {
            var folderId = folder.Id;

            var executedSteps = new HashSet<string>();

            void ExecuteStep(string stepName, Action action)
            {
                if (executedSteps.Contains(stepName))
                {
                    return;
                }
                bool success = false;
                int retries = 1;

                while (!success && retries > 0)
                {
                    try
                    {
                        action();
                        executedSteps.Add(stepName);
                        success = true;
                    }
                    catch (Exception ex)
                    {
                        retries--;
                        if (retries == 0)
                        {
                            TempData[MessageType.Error] = $"Error persistente en '{stepName}': {ex.Message}";
                        }
                    }
                }
            }


            ExecuteStep("Folders", () =>
            {
                string sql = string.Empty;
                if (removeIsClosed)
                {
                    sql = @"
                            WITH RecursiveChildren AS (
                                SELECT Id
                                FROM StaticContents
                                WHERE Id = :parentId

                                UNION ALL

                                SELECT sc.Id
                                FROM StaticContents sc
                                INNER JOIN RecursiveChildren rc ON sc.parentId = rc.Id
                            )
                            UPDATE f
                            SET f.IsClosed = 0
                            FROM Folders f
                            INNER JOIN RecursiveChildren rc ON f.folderId = rc.Id
                            WHERE f.folderId NOT IN (SELECT caseFolderId FROM CaseFolders)
                              AND f.folderId IN (SELECT folderId FROM Folders);";

                }
                else
                {
                    sql = @"
                        WITH RecursiveChildren AS (
                                SELECT Id
                                FROM StaticContents
                                WHERE Id = :parentId

                                UNION ALL

                                SELECT sc.Id
                                FROM StaticContents sc
                                INNER JOIN RecursiveChildren rc ON sc.parentId = rc.Id
                            )
                            UPDATE f
                            SET f.IsClosed = 1
                            FROM Folders f
                            INNER JOIN RecursiveChildren rc ON f.folderId = rc.Id
                            WHERE f.folderId NOT IN (SELECT caseFolderId FROM CaseFolders)
                              AND f.folderId IN (SELECT folderId FROM Folders);";
                }


                var session = new BurrowFramework().GetSession(typeof(Folder));
                session.CreateSQLQuery(sql)
                    .SetParameter("parentId", folderId)
                    .ExecuteUpdate();
                session.Flush();
            });


        }

        private static IQuery sendq(string querystring)
        {
            var bf = CreateSession();
            var session = (bf.GetSession());
            IQuery query = session.CreateSQLQuery(querystring);
            return query;
        }
        private static BurrowFramework CreateSession()
        {
            var burrowFramework = new BurrowFramework();

            if (!burrowFramework.WorkSpaceIsReady)
            {
                burrowFramework.InitWorkSpace();
            }

            return burrowFramework;
        }

        [RequiresPermission("Move")]
        public ActionResult MoveTo(FolderListViewModel model)
        {
            if (!model.DestinationFolder.Equals(model.CurrentFolder))
            {
                var isAnyCaseFolder = false;
                var guardsResultMessages = "";
                var transitionsFailsMessages = "";
                var successResults = 0;
                var numfailedGuardsResults = 0;
                var numfailedTransitionsResults = 0;
                var withOutTransitions = 0;
                bool canMove = true;
                bool anyTransition = false;
               
                //Si está configurado para ejecutar transiciones de documentos, se consulta el valor
                string[] transitionsInCode = null;
                var codeTransitionFieldValue = "";
                if (!string.IsNullOrEmpty(documentSettings.MetadataCodeForDocumentTransitions))
                {
                    var codeTransitionField = model.DestinationFolder.GetFieldValue(documentSettings.MetadataCodeForDocumentTransitions);
                    if (codeTransitionField != null && !string.IsNullOrEmpty(codeTransitionField.Value))
                    {
                        codeTransitionFieldValue = codeTransitionField.Value;
                        transitionsInCode = codeTransitionFieldValue.Split(',');
                        anyTransition = true;
                    }
                }

                foreach (var folder in model.Items)
                {
                    var parentEqualsDestination = false;

                    canMove = !anyTransition; //Si hay transición entonces se puede mover siempre y cuando pueda ejecutar alguna.

                    //Comprobamos que la carpeta destino no sea una carpeta hija
                    bool isChild = FolderService.IsChildFolder(folder, (Folder) model.DestinationFolder);

                    //Comprobamos que la carpeta destino no esté cerrada
                    bool isClosed = ((Folder) model.DestinationFolder).IsClosed;

                    TransitionInfo transitionToExecute = null;
                    var workflowResult = new WorkflowResult(false, "");

                    if (!isChild && !isClosed && folder != model.DestinationFolder)
                    {
                        if (folder != null)
                        {
                            var caseFolder = folder as CaseFolder;
                            if (caseFolder != null)
                            {
                                isAnyCaseFolder = true;

                                //Se llama al método que encuentra la transición a ejecutar
                                if (transitionsInCode != null) transitionToExecute = documentService.GetNextTransitionInCode(caseFolder, transitionsInCode);
                                if (transitionToExecute == null) withOutTransitions++;
                                else
                                {
                                    //Si hay transiciones pero sus guardas no pasann, entonces no se mueve.
                                    if (transitionToExecute.GuardFails)
                                    {
                                        numfailedGuardsResults++;
                                        guardsResultMessages += transitionToExecute.GuardFailMessage;
                                        continue;
                                    }

                                    //Si hay al menos una transición entonces se ejecuta
                                    var context = new WorkflowContextBase(transitionToExecute.InitialStateName, transitionToExecute.FinalStateName, transitionToExecute.TransitionName, this.User)
                                    {
                                        Comments = new CultureString("es-ES", "Estado actualizado por movimiento de carpeta.")
                                    };

                                    var resultExecuteWorkflow = WorkflowService.ExecuteWorkflow((IWorkflableContent)caseFolder, context);
                                    if (!resultExecuteWorkflow.IsSuccess)
                                    {
                                        transitionsFailsMessages += caseFolder.Code + " - " + workflowResult.Message.Replace("<br/><br/>", " ") + "</br>";
                                        numfailedTransitionsResults++;
                                    }
                                    successResults++;
                                    parentEqualsDestination = folder.Parent.Equals(model.DestinationFolder);
                                    canMove = true;
                                }

                                //Se reemplazo la siguiente query por rendimiento:
                                /*var isnameBusy = model.DestinationFolder.GetContents<CaseFolder>().Any(x => x != null && x.Name == caseFolder.Name)*/
                                var isNameBusy =
                                   FolderService.FindAllFolderQueryOver().Where(x => x.Parent.Id == model.DestinationFolder.Id && x.Name == caseFolder.Name).Take(1).RowCount() > 0;

                                if (!parentEqualsDestination && canMove && isNameBusy)
                                {
                                    documentService.RenameFolder(caseFolder, (Folder) model.DestinationFolder,string.Format("({0})", this.Resource("Core, Moved")));
                                }

                            }
                            else
                            {
                                if (model.DestinationFolder.GetContents<Folder>().Any(x => x != null && x.Name == folder.Name))
                                {
                                    documentService.RenameFolder(folder, (Folder) model.DestinationFolder,string.Format("({0})", this.Resource("Core, Moved")));
                                }
                            }

                            if (!parentEqualsDestination && canMove) //Se pregunta por si la transición hizo internamente un movimiento
                            {
                                var sourceFolder = folder.Parent;
                                var sourceFolderName = "la raíz";

                                if (sourceFolder != null)
                                {
                                    sourceFolderName = folder.Parent.Name;
                                    sourceFolder.RemoveChildren(folder);
                                }
                                
                                model.DestinationFolder.AddChildren(folder);
                                folder.Parent = model.DestinationFolder as Folder;
                                
                                if (GlobalSettings.Current.DoNotRecalculatePermissions)
                                {
                                    var ContentService = ServiceLocator.Current.GetInstance<IContentService>();
                                    bool notRebuildPermission = true;

                                    int Nchildren = ContentService.FindAllContentsQueryOver().Where(x => x.Parent == (StaticContent)folder).RowCount();
                                    notRebuildPermission = documentService.IsGreaterThanLimit(Nchildren);

                                    // Si el # de hijos no supera el numero limite de config, entonces tenemos en cuenta los nietos del (folder o expediente)
                                    if (!notRebuildPermission) notRebuildPermission = documentService.IsGreaterThanLimit(folder.GetChildCount(true));

                                    if (!notRebuildPermission)
                                    {
                                        // Se eliminan los permisos porque el metodo principal no lo hace (solo añade los nuevos permisos)
                                        AuthorizationService.DeletePermissionCache(folder);
                                        AuthorizationService.DeleteHierarchie(folder, false);
                                    }
                                    documentService.SaveFolder(folder, !notRebuildPermission);

                                    // si no recalculo permisos dejamos un registro en EventLog
                                    if (notRebuildPermission) AuditService.RegisterEntityAction(EventAction.NotRecalculatePermissions, HttpContext.User, folder, folder.Id, $"No se recalculo permisos de: {folder.Name} [{folder.Code}]");
                                }
                                else
                                {
                                    documentService.SaveFolder(folder, true);
                                }
                                
                                // Registro el movimiento en auditoría
                                AuditService.RegisterEntityAction(EventAction.Move, HttpContext.User, folder, folder.Id, string.Format("Movido de {0} a {1}", sourceFolderName, model.DestinationFolder.Name));
                            }
                        }

                        if (model.DestinationFolder is CaseFolder)
                        {
                            documentService.MoveFolderToCaseFolder((CaseFolder) model.DestinationFolder);
                        }
                        else
                        {
                            documentService.MoveFolderToFolder((Folder) model.DestinationFolder);
                        }
                    }
                    else
                    {
                        if (isChild || folder == model.DestinationFolder)
                        {
                            TempData[MessageType.Error] = this.Resource("Messages, InvalidDestinationFolder",
                                this.Resource("Document, ToMove").ToLower(),
                                folder.Name, model.DestinationFolder.Name);
                        }

                        if (isClosed)
                        {
                            TempData[MessageType.Error] = this.Resource("Messages, ClosedDestinationFolder",
                                this.Resource("Document, ToMove").ToLower(),
                                folder.Name, model.DestinationFolder.Name);
                        }

                        return RedirectToAction("Explore", "Browser", new {Id = folder.Code});
                    }
                }

                if (isAnyCaseFolder && anyTransition)
                {
                    TempData = new TempDataDictionary();
                    var messageType = (withOutTransitions > 0 || numfailedGuardsResults > 0 || numfailedTransitionsResults > 0) ?
                                      MessageType.Warning : MessageType.Success;
                    TempData[messageType] = string.Format(
                        "* Se han ejecutado correctamente {0} transiciones sobre {1} folders. </br>" +
                        "* Expedientes sin transiciones de código {2}: {3} </br>" +
                        "* Guardas fallidas ({4}): </br> {5} " +
                        "* Transiciones ejecutadas con errores ({6}): </br> {7}",
                        successResults, model.Items.Count(), codeTransitionFieldValue, withOutTransitions,
                        numfailedGuardsResults, guardsResultMessages, numfailedTransitionsResults,
                        transitionsFailsMessages);
                }
                else
                {
                    TempData[MessageType.Success] = this.Resource("Messages, MoveOK");
                }

                var actionToExecute = (model.DestinationFolder is CaseFolder) ? "CaseFolderExplore" : "Explore";

                return RedirectToAction(actionToExecute, "Browser", new { Id = model.DestinationFolder.Code });
                
            }
            else
            {
                TempData[MessageType.Error] = this.Resource("Messages, DestinationEqualOrigen");
            }
            return RedirectToAction("Explore", "Browser", new { Id = model.CurrentFolder.Code });
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("Move")]
        public virtual JsonResult MoveJson(FolderListViewModel model)
        {
            try
            {
                if (model.Items != null && model.Items.Any() && model.CurrentFolder != null && model.DestinationFolder != null)
                {
                    MoveTo(model);
                    if (TempData[MessageType.Error] is string &&
                        !string.IsNullOrWhiteSpace(TempData[MessageType.Error].ToString()))
                    {
                        var msg = "";
                        if (TempData[MessageType.Error].ToString() == this.Resource("Messages, WrongDatas"))
                        {
                            var error = "";
                            var mErrores = ModelState.Values.Where(x => x.Errors.Count > 0);
                            foreach (var mError in mErrores)
                            {
                                foreach (var menErrors in mError.Errors)
                                {
                                    error += " " + menErrors.ErrorMessage;
                                }
                                mError.Errors.Clear();
                            }
                            msg = error;
                        }
                        else
                        {
                            msg = TempData[MessageType.Error].ToString();
                        }

                        TempData.Remove(MessageType.Error);
                        return Json(new { error = true, result = msg });
                    }
                    return Json(new { error = false, result = "Contenido movido con exito." });
                }
                return Json(new { error = true, result = "Funcionalidad no implementada." });
            }
            catch (Exception e)
            {
                return Json(new { error = true, result = e.Message });
            }
        }

        /// <summary>
        /// Comprueba si el código existe en la BD y no es el de la carpeta que se esta editando
        /// </summary>
        /// <param name="code">Código a comprobar</param>
        /// <param name="oldCode">Código de la carpeta que se esta editando</param>
        /// <returns></returns>  
        [RequiresPermission("Edit")]      
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(false);
                }
            }

            var folder = ContentService.GetContentByCode(code);

            if(folder is Folder)
            {
                return Json(false);
            }
            else
            {
                return Json(true);
            }

            //return Json(folder == null);
        }

        [RequiresPermission("Edit")]
        public ActionResult ChangeCode(Guid folderId)
        {
            var code = documentService.GenerateFolderCode(documentService.GetFolder(folderId));

            return Json(code);
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupFolderSelection(FolderFormViewModel model)
        {
            var folders = new List<Folder>();
            var unlinkedNodes = new List<Folder>();

            model.Item = LoadItem(model);

            var rootFolders = FolderService.FindAllowedRootFolders(this.User, "View").ToList();

            foreach (var f in rootFolders)
            {
                folders.Add(f);
            }

            model.RootFolders = folders;

            var excludeFolders = documentService.FindAllClosedFolders();

            foreach (var folder in excludeFolders)
            {
                unlinkedNodes.Add(folder);
            }

            model.UnlinkedFolders = unlinkedNodes;
           
            if (model.MoveMode)
            {
                return View("PopupDestinationFolderSelection", model);
            }

            if (model.CopyMode)
            {
                return View("PopupDestinationFolderCopySelection", model);
            }
            
            if (model.NewMode)
            {
                return View("PopupFolderSelectionChangeCode", model);
            }

            return View("PopupFolderSelection", model);
        }
        

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowSingleSelection(BrowserViewModel model)
        {
            //buscamos si le carpeta tiene el metadato de tipo carpeta para cargar por defecto en el popup de carpetas
            if (model.Item != null)
            {
                var folderDefaultToPopup = documentService.GetFolderDefaultToPopupFolder(model.Item.Id);
                if (folderDefaultToPopup != null)
                {
                    model.folderMetaDefault = new Dictionary<string, string>();
                    model.folderMetaDefault.Add(folderDefaultToPopup.Id.ToString(), folderDefaultToPopup.Name);
                }
                else
                {
                    model.folderMetaDefault = new Dictionary<string, string>();
                    model.folderMetaDefault.Add(model.Item.Id.ToString(), model.Item.Name);
                }
            }
            return View("PopupFolderSingleSelection", model);
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupMotiveAction()
        {
            return View("PopupMotiveAction");
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupVerifyRecord()
        {
            return View("PopupVerifyRecord");
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupFolderSelectionWithFilter(BrowserViewModel model)
        {
            model.Roots = new List<Folder>();
            model.Filter = BindBrowserFilter();
            
            model.SubFoldersListInfo.SetDefaults("Code", false);

            foreach (var folder in model.RootFolders)
            {
                model.Roots.Add(folder);
            }
            //buscamos si le carpeta tiene el metadato de tipo carpeta para cargar por defecto en el popup de carpetas
            if (model.Item != null)
            {
                var folderDefaultToPopup = documentService.GetFolderDefaultToPopupFolder(model.Item.Id);
                if (folderDefaultToPopup != null)
                    model.Item = folderDefaultToPopup;
            }

            if (model.caseFolderTypeFilter != null)
            {
                model.Item = model.caseFolderTypeFilter.DefaultFolder;
            }

            // Obtenemos las carpetas hijas 
            var allSubFolders = model.caseFolderTypeFilter != null ? 
                FolderService.FindAllowedChildFoldersAndCaseFolders(model.Item, this.HttpContext.User, "View").
                Where(x => x.EntityType.Id == model.caseFolderTypeFilter.Id || x.GetType() == typeof(Folder)) 
                : FolderService.FindAllowedChildFoldersAndCaseFolders(model.Item, this.HttpContext.User, "View");
            
            var totalsubfolders = model.ExceptionFolder != null
                                      ? allSubFolders.Where(x => x.Id != model.ExceptionFolder.Id && !x.IsArchived).
                                            TotalCount()
                                      : allSubFolders.Where(x => !x.IsArchived).TotalCount();

            //TODO: Se utiliza el parametro FiscalClosureWorkflowId de forma provisional para ordenar el contenido de una carpeta por fecha de modificacion o por codigo (Esto es util si dentro se encuentran carpetas o expedientes), la idea es separar las carpetas y los expedientes en otra vista
            if (!string.IsNullOrWhiteSpace(DocumentSettings.Current.FiscalClosureWorkflowId) && model.Item != null)
            {

                if (DocumentSettings.Current.FiscalClosureWorkflowId.Split(',').Contains(model.Item.EntityType.Code))
                {
                    model.SubFoldersListInfo.SortColumn = "DateModified";
                    model.SubFoldersListInfo.SortAscending = true;
                }
            }

            model.SubFoldersQuery = FolderService.OrderFoldersQuery(allSubFolders, model.SubFoldersListInfo.SortColumn,
                                                                         model.SubFoldersListInfo.SortAscending);
            if(model.ExceptionFolder!=null)
                model.SubFoldersQuery.Where(x => x.Id != model.ExceptionFolder.Id && !x.IsArchived);
            else
                model.SubFoldersQuery.Where(x => !x.IsArchived);


            model.SubFoldersPaged = model.SubFoldersQuery.AsPagination(model.SubFoldersListInfo.Page,
                                                                       model.SubFoldersListInfo.PageSize, totalsubfolders);
            model.PreventSelectClosedFolders = true;//tratar de colocar en cada uno de los llamados actuales y quitar de aca

            model.HideBrowser = false;

            foreach (var role in DocumentSettings.Current.HideFolderBrowserToRoles.Split(','))
            {
                if (role.Trim() == Role.All
                    || User.IsInRole(role.Trim())
                    || (User.Identity.IsAuthenticated && role.Trim() == Role.Registered))
                {
                    model.HideBrowser = true;
                    break;
                }
            }

            return View("PopupFolderSelectionWithFilter", model);
        }

        private BrowserFilter BindBrowserFilter()
        {
            var filter = new BrowserFilter();

            UpdateModel(filter);


            if (filter.FolderFilter != null)
            {
                UpdateModel(filter.FolderFilter);
            }

            if (filter.DocumentFilter != null)
            {
                UpdateModel(filter.DocumentFilter);
                filter.DocumentFilter.AllTraslatedStates = WorkflowController.TraslateWorkflowStates(this, filter.DocumentFilter.AllStates);
            }

            var states = new Dictionary<string, string>
                             {
                                 {"all", this.Resource("Core, AllStates")},
                                 {"documents", this.Resource("Document, Documents")},
                                 {"draft", this.Resource("Document, Draft")},
                                 {"record", this.Resource("Document, Record")},
                             };

            filter.States = new SelectList(states, "key", "value", filter.DocumentState);

            return filter;
        }

        [RequiresPermission("View")]
        public ActionResult Feed(Guid id)
        {
            var folder = documentService.GetFolder(id);
            
            var items = (from d in folder.Documents
                         orderby d.DateCreated descending
                         select
                             new RssItem(d.Title.ToString(),
                                         d.Description.ToString(),
                                         Url.Action("Show", "Documents", new RouteValueDictionary { { "Id", d.Id } }),
                                         d.Id.ToString(),
                                         d.DateCreated)).ToList();

            return new RssResult(folder.Name + " RSS",
                                 folder.Description.SingleString,
                                 Url.Action("Show", "Folders", new RouteValueDictionary { { "Id", folder.Id } }),
                                 items);
        }

        [IsVisible]
        [RequiresPermission("New")]
        public virtual ActionResult New_Step1(FolderFormViewModel model)
        {
            LoadFormModelData(model);

            // Comprobamos paremiso para crear carpeta dentro del contenido padre (tengo que poder editar el padre)
            if (model.Item != null && model.Item.Parent != null && !(AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, model.Item.Parent) && AuthorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.User, model.Item.Parent)))
            {
                throw new AuthorizationException(this.Resource("Core, ParentTotalControlPermissionRequired"));
            }

            if (!string.IsNullOrEmpty(model.GoUrl))
            {
                model.ActionToRedirect = System.Web.HttpUtility.UrlDecode(model.GoUrl);
            }

            if (model.Item == null || model.Item.EntityType == null)
            {
                model.PageInfo = new PageInfo { Title = this.Resource("Core, Step1"), Header = this.Resource("Document, Folder"), SubHeader = this.Resource("Core, New") };

                return View("Step1", model);                
            }           

            model.Item.Author = this.HttpContext.User.Identity.Name;

            model.Item.Code = !string.IsNullOrEmpty(documentService.GenerateFolderCode(model.Item.Parent)) ? documentService.GenerateFolderCode(model.Item.Parent) : Folder.RootCode;
            
            model.PageInfo = new PageInfo { Title = this.Resource("Core, Step2"), Header = this.Resource("Document, Folder"), SubHeader = this.Resource("Core, New") };

            return View("Edit", model);                        
        }

        protected override void OnList(FolderListViewModel model)
        {
            model.ListInfo.SetDefaults("Title", false);

            var rootFolders = documentService.FindAllRootFolders();

            var folders = Enumerable.Cast<INode>(rootFolders).ToList();

            model.RootFolders = folders;

            model.Items = documentService.FindAllFolders() ?? (IEnumerable<Folder>) new List<Folder>();

            if (GlobalSettings.Current.UseRecycleBin)
            {
                model.Items = model.Items.Where(x => !x.IsRemoved);
            }
        }

        protected override IViewFilter<Folder> BindFilter()
        {
            var filter = new FolderFilter();

            UpdateModel(filter);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            var actions =  new List<ListAction>();

            // Registro a evento para acciones personalizadas
            ContentService.BeforeShowListDropDownActionsEvent(typeof(Folder), new ListActionsEventArgs { Actions = actions, Controller = this });

            return actions;
        }

       public static IList<RelatedActionsGroup> GetFoldersCommonOperations(Controller controller, Folder folder)
       {
           var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
           var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

           var relatedActions = new List<RelatedAction>();

           if (!folder.IsClosed && authorizationService.CheckAccess(controller.User, new[] { "Permission_Edit" }))
           {
               relatedActions.Add(new RelatedAction(controller.Resource("Core, AssignPermissions"), controller.Url.Action("Step1","StaticPermissions",new {area="Network", staticId=folder.Id}),"assign"));
           }
           
           relatedActions.Add(new RelatedAction(controller.Resource("Core, ViewContents"), controller.Url.Action("Explore", "Browser", new { Id = folder.Id, area = "Document" }), "folder_small"));

           relatedActions.Add(new RelatedAction(controller.Resource("Document, DocumentList"), controller.Url.Action("List", "Documents", new { area = "Document", hFolderId = folder.Id, includeSubFolders = true }), "folder_small"));
             
           relatedActions.Add( new RelatedAction(controller.Resource("Core, Print"), "javascript:print();", "print"));

           if (!folder.IsClosed && authorizationService.CheckAccess(controller.User, new[] { "Folder_Edit" }) && authorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), controller.User, folder))
           {
               relatedActions.Add(new RelatedAction(controller.Resource("Core, ChangeEntity", new object[]{ controller.Resource("Document, FolderType").ToLower()}), controller.Url.Action("EditFolderType", "Folders", new { area = "Document", Id = folder.Id }), "doctype"));
           }

           if (!folder.IsClosed && authorizationService.CheckAccess(controller.User, new[] { "Folder_Edit" }))
           {
               var isParentClosed = (folder.Parent!=null && folder.Parent.IsClosed);
               if(!isParentClosed)
               {
                   bool haveDefaultFolder = documentService.GetDefaultFolderFromFolder(folder.Parent) != null;

                    if (authorizationService.CheckAccess(controller.User, new[] { "Folder_Move" }))
                    {
                        relatedActions.Add(new RelatedAction(controller.Resource("Document, MoveTo"), controller.Url.Action(haveDefaultFolder ? "MoveToDefault" : "MoveTo", "Folders", new { area = "Document", Id = folder.Id }), new { Class = "actionClass" }, "move"));
                    }
               }
           }

           if (authorizationService.CheckAccess(controller.User, new[] { "Folder_New", "Folder_Copy" }, AccessCheckOperators.And))
           {
               if (folder.Parent != null)
               {
                   bool haveDefaultFolder = documentService.GetDefaultFolderFromFolder(folder.Parent) != null;
                   relatedActions.Add(new RelatedAction(controller.Resource("Document, CopyTo"), controller.Url.Action(haveDefaultFolder ? "CopyToDefault" : "CopyTo", "Folders", new { area = "Document", Id = folder.Id }), new { Class = "copyActionClass" }, "copy"));
               }
               else
               {
                   relatedActions.Add(new RelatedAction(controller.Resource("Document, CopyTo"), controller.Url.Action("CopyTo", "Folders", new { area = "Document", Id = folder.Id }), new { Class = "copyActionClass" }, "copy"));
               }
           }

            relatedActions.Add(new RelatedAction(controller.Resource("Document, CopyLink"), controller.Url.Action("Show", "Folders", new { area = "Document", Id = folder.Code }), new { Class = "linklink", onclick = "javascript:openPopupLink();return false;" }, "copylink"));


            if (controller.User.IsInRole(Role.SuperUser) || controller.User.IsInRole(Role.Partner) || controller.User.IsInRole(Role.Admin) || controller.User.IsInRole(Role.Archivist))
            {

                relatedActions.Add(new RelatedAction(controller.Resource("Core, AllowEditTrdUpdateChildren"), controller.Url.Action("AllowEditTrdUpdateChildren", "Folders", new { area = "Document", id = folder.Id }), controller.Resource("Core, ImageAllowEditTrdUpdateChildren")));

                relatedActions.Add(new RelatedAction(controller.Resource("Core, DoNotAllowEditTrdUpdateChildren"), controller.Url.Action("DoNotAllowEditTrdUpdateChildren", "Folders", new { area = "Document", id = folder.Id }), controller.Resource("Core, ImageDoNotAllowEditTrdUpdateChildren")));

            }


            if (controller.User.IsInRole(Role.SuperUser) || controller.User.IsInRole(Role.Partner) || controller.User.IsInRole(Role.Admin) || controller.User.IsInRole(Role.Archivist))
            {
                relatedActions.Add(new RelatedAction(controller.Resource("Core, AllowIsClosedFolderChildren"), controller.Url.Action("AllowIsClosedFolderChildren", "Folders", new { area = "Document", id = folder.Id }), controller.Resource("Core, ImageAllowIsClosedFolderChildren")));
                relatedActions.Add(new RelatedAction(controller.Resource("Core, OpenFolderAllChildren"), controller.Url.Action("OpenFolderAllChildren", "Folders", new { area = "Document", id = folder.Id }), controller.Resource("Core, ImageOpenFolderAllChildren")));
            }


           if (authorizationService.CheckAccess(controller.User, new[] { "Folder_Download" }))
           {
               relatedActions.Add(new RelatedAction(controller.Resource("Document, CreateZip"), controller.Url.Action("CreateAnnexesZip", "Folders", new { Id = folder.Id }), new { onclick = "javascript:openPopupCreateZip();return false;" }, "zip"));
           }

           var groups = new List<RelatedActionsGroup>();
           
           // Punto de extensión para añadir nuevas acciones
           var contentService = ServiceLocator.Current.GetInstance<IContentService>();

           var eventArgs = new FormActionsEventArgs { Actions = relatedActions, Controller = controller };

           contentService.BeforeShowFormRelatedActionsEvent(folder, eventArgs);

           groups.Add(new RelatedActionsGroup { RelatedActions = relatedActions, Title = controller.Resource("Core, Actions") });

           if (!folder.IsClosed && authorizationService.CheckAccess(controller.User, new[] { "Document_Administrator" }))
           {
               var administratorOperations = new List<RelatedAction>();

               administratorOperations.Add(new RelatedAction(controller.Resource("Document, ChangeDocumentProperties"), controller.Url.Action("ChangeFolderProperties", "Folders", new { area = "Document", Id = folder.Id }), "pencil"));

               groups.Add(new RelatedActionsGroup { RelatedActions = administratorOperations, Title = controller.Resource("Document, AdminOperations") });
           }
           //return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = controller.Resource("Core, Actions") } };
           return groups;
       }


        protected override IList<RelatedActionsGroup> GetFormRelatedActions(FolderFormViewModel model)
        {
            return GetFoldersCommonOperations(this, model.Item);
        }
        
        /// <summary>
        /// Establece las pestañas de la derecha de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListRightTabs(FolderListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(FolderListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Folder LoadItem(FolderFormViewModel model)
        {
            if (!string.IsNullOrEmpty(model.Code) && model.Code != Guid.Empty.ToString())
            {
                var folder = documentService.GetFolder(model.Code);
                
                if (folder == null || folder is CaseFolder)
                {
                    return null;
                }

                model.Id = folder.Id;

                ModelState.SetModelValue("Id", new ValueProviderResult(folder.Id, folder.Id.ToString(), CultureInfo.CurrentCulture));

                model.AuthorName = UserService.GetUser(folder.Author).FullName;

                model.CanEditContent = AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, folder);

                return folder;
            }
            var fold = documentService.GetFolder(model.Id);

            model.AuthorName = UserService.GetUser(fold.Author).FullName;

            model.CanEditContent = AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, fold);

            return fold;
        }

        protected override void LoadFormModelData(FolderFormViewModel model)
        {            
            model.AllFolderTypes = documentService.FindAllFolderTypes().ToList();
            
            if (model.IsNew())
            {
                //Se le asigna la carpeta padre seleccionada
                var result = ValueProvider.GetValue("parentId");

                if (result != null)
                {
                    if (result.AttemptedValue.IsGuid())
                    {
                        var parentTypeId = new Guid(result.AttemptedValue);

                        model.Item.Parent = documentService.GetFolder(parentTypeId);
                    }
                }

                //Si solo hay un nivel de carpeta, se asigna
                if (model.AllFolderTypes.Count == 1)
                    model.Item.EntityType = model.AllFolderTypes[0];
                else
                {
                    //Si la carpeta padre tiene el metadato que restringe el tipo entonces se asigna
                    var parent = model.Item.Parent;
                    if (parent != null && model.Item.EntityType == null)
                    {
                        if (model.Item.Parent as CaseFolder != null)
                        {
                            //En caso de ser un expediente se toma la carpeta del él.
                            parent = model.Item.Parent.Parent;

                            //Si está dentro de otro expediente entonces se pasa a null para no buscar el metadato
                            if (parent as CaseFolder != null) parent = null;
                        }
                        if (parent != null)
                        {
                            var relatedSubfolderType = parent.GetFieldValue("relatedSubfolderType");
                            
                            if (relatedSubfolderType != null && !string.IsNullOrEmpty(relatedSubfolderType.Value))
                            {
                                var metValue = relatedSubfolderType.Value;
                                Guid idType;

                                var defaultFolderType = Guid.TryParse(metValue, out idType) ? documentService.GetFolderType(idType) :
                                                                                             documentService.GetFolderType(metValue);
                                if (defaultFolderType != null)
                                    model.Item.EntityType = defaultFolderType;
                            }
                        }
                    }
                }
            }

            model.Cultures = GlobalSettings.Current.AvailableCultures;

            model.FolderHierarchy = model.Item.CalculateAllParents().Reverse().ToList().ToStringList(x => x.Name, "/");
        }

        protected override void OnNew(FolderFormViewModel model)
        {
            if (model.Item.Parent == null)
            {
                model.Item.Parent = documentService.GetFolder(Folder.RootCode);
            }
            
            model.Item.Author = this.HttpContext.User.Identity.Name;

            model.Item.IsClosed = false;

            model.Item.Code = !string.IsNullOrEmpty(documentService.GenerateFolderCode(model.Item.Parent)) ? documentService.GenerateFolderCode(model.Item.Parent) : Folder.RootCode;

            model.Item.Author = HttpContext.User.Identity.Name;

            model.Item.IsClosed = false;

            if (model.Item.EntityType==null)
            {
                model.ActionToRedirect = Url.Action("New_Step1",
                                                    new
                                                        {
                                                            parentId =
                                                            model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty
                                                        });
            }
        }

        protected override void OnEdit(FolderFormViewModel model)
        {
        }

        protected override void OnSave(FolderFormViewModel model, Folder item)
        {
            try
            {
                item.DateModified = DateTime.Now.ToUniversalTime();

                if (GlobalSettings.Current.DoNotRecalculatePermissions && model.HasChangeParent && !model.IsNew())
                {
                    var ContentService = ServiceLocator.Current.GetInstance<IContentService>();
                    bool notRebuildPermission = true;

                    int Nchildren = ContentService.FindAllContentsQueryOver().Where(x => x.Parent == (StaticContent)item).RowCount();
                    notRebuildPermission = documentService.IsGreaterThanLimit(Nchildren);

                    // Si el # de hijos no supera el numero limite de config, entonces tenemos en cuenta los nietos del folder
                    if(!notRebuildPermission) notRebuildPermission = documentService.IsGreaterThanLimit(item.GetChildCount(true));

                    if (!notRebuildPermission)
                    {
                        // Se eliminan los permisos porque el metodo principal no lo hace (solo añade los nuevos permisos)
                        AuthorizationService.DeletePermissionCache(item);
                        AuthorizationService.DeleteHierarchie(item, false);
                    }
                    documentService.SaveFolder(item, !notRebuildPermission);

                    // si no recalculo permisos dejamos un registro en EventLog
                    if (notRebuildPermission) AuditService.RegisterEntityAction(EventAction.NotRecalculatePermissions, HttpContext.User, item, item.Id, $"No se recalculo permisos de: {item.Name} [{item.Code}]");
                }
                else
                {
                    documentService.SaveFolder(item, model.HasChangeParent);
                }

                CustomFieldHelper.SaveCustomFields(item, Request, model.Files, CustomFieldService);
                if (!string.IsNullOrEmpty(model.GoUrl))
                {
                    model.ActionToRedirect = System.Web.HttpUtility.UrlDecode(model.GoUrl);
                }else
                {
                    if (!model.SaveAndContinue && string.IsNullOrEmpty(model.ActionToRedirect))
                    {
                        var action = model.Item.Parent as CaseFolder != null ? "CaseFolderExplore" : "Explore";

                        model.ActionToRedirect = Url.Action(action, "Browser", new { Id = item.Parent != null ? item.Parent.Code : string.Empty });
                    }

                }
            }
            catch (OperationNotPossibleException ex)
            {
                if(ex.Type==FolderExceptionTypes.InvalidDestinationFolder.ToString())
                {
                    
                    TempData[(ex.MessageType != null) ? ex.MessageType.ToString() : MessageType.Error] = this.Resource("Messages, TargetParentFolderIsSubfolder",
                                                                    (item.Parent != null) ? item.Parent.Name : null, item.Name);
                    item.Parent = model.CurrentParentFolder;
                    if (!string.IsNullOrEmpty(model.GoUrl))
                    {
                        model.ActionToRedirect = System.Web.HttpUtility.UrlDecode(model.GoUrl);
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(model.ActionToRedirect))
                        {
                            model.ActionToRedirect = Url.Action("Edit", "Folders", new {Id = item.Id});
                        }
                    }
                }
            }
                                                             
        }

        protected override void OnDelete(FolderFormViewModel model, Folder item)
        {
            try
            {
                bool control = false;
                foreach (var child in item.Contents)
                {
                    if (child.GetType() == typeof(Document) || child.GetType() == typeof(Folder) || child.GetType() == typeof(CaseFolder))
                    {
                        control = true;
                        break;
                    }
                }

                if (!control) 
                {
                    //Borrar  AclCacheHierarchy relacionados al item
                    var AclCacheHierarchyRepository = ServiceLocator.Current.GetInstance<IRepository<AclCacheHierarchy>>();
                    var items = AclCacheHierarchyRepository.FindAll().Where(x => x.Parent.Id == item.Id);

                    if (items.Count() >= 1 && item.Children.Count == 0)
                    {
                        var sessionQuery = (new BurrowFramework().GetSession(typeof(AclCacheHierarchy)));

                        string hqlEntriesHierarchy = string.Format("delete from {1} where parentId = '{0}'", item.Id, typeof(AclCacheHierarchy).FullName);

                        sessionQuery.CreateQuery(hqlEntriesHierarchy).ExecuteUpdate();

                        sessionQuery.Flush();
                    }

                    model.ActionToRedirect = !string.IsNullOrEmpty(model.GoUrl) ? System.Web.HttpUtility.UrlDecode(model.GoUrl) : Url.Action("Explore", "Browser", new { Id = item.Parent != null ? item.Parent.Id : Guid.Empty });
                    documentService.DeleteFolder(item);
                    TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");

                }
                else {
                    TempData[MessageType.Error] = this.Resource("Messages, NotDeletedAssociatedEntitys");
                    model.ActionToRedirect = Url.Action("Show", "Folders", new { Id = item.Id }); 
                }
                
            }

            catch (OperationNotPossibleException ex)
            {
                if (ex.MessageType==null)
                {
                    TempData[MessageType.Error] = ex.Message;
                }
                else
                {
                    TempData[ex.MessageType.ToString()] = ex.Message;
                }

                model.ActionToRedirect = Url.Action("Show", "Folders", new { Id = item.Id });
            }             
        }

        protected override void OnShow(FolderFormViewModel model)
        {
            // Actualizamos estadísticas
            AuditService.SaveOrUpdateStaticContentStatistic(model.Item, User.Identity.Name);
        }

        protected override IList<ListAction> GetFormActions(FolderFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Folder_Edit" }))
            {
                if(!model.Item.IsClosed)
                {
                    if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner) || (!model.Item.IsProtected && !model.Item.IsClosed && AuthorizationService.CheckStaticAccess("Edit", HttpContext.User, model.Item)))
                    {
                        actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code }));
                    }

                    if (!model.Item.IsProtected && AuthorizationService.CheckStaticAccess("Delete", HttpContext.User, model.Item))
                    {
                        actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                    }
                }
                
                // TODO :: implementar entrada de configuración de cerrar carpetas
                if (!model.Item.IsProtected)
                {
                    if (!model.Item.IsClosed)
                    {
                        if (model.Item.IsArchived)
                        {
                            actions.Add(new ListAction("Unarchive", this.Resource("Document, Unarchive"),
                                                       new { Id = model.Item.Id }));
                        }

                        if (AuthorizationService.CheckAccess(HttpContext.User, new[] {"Folder_Close"}))
                        {
                            actions.Add(new ListAction("CloseFolder", this.Resource("Document, CloseFolder"),
                                                       this.Resource("Document, AlertCloseFolder"),
                                                       new {Id = model.Item.Id}));
                        }
                    }
                    else
                    {
                        if (!model.Item.IsArchived && AuthorizationService.CheckAccess(HttpContext.User, new[] {"Folder_Archive"}))
                        {
                            actions.Add(new ListAction("Archive", this.Resource("Document, Archive"),
                                                       this.Resource("Document, AlertArchiveFolder"),
                                                       new {Id = model.Item.Id}));
                        }
                        else
                        {
                            if (model.Item.IsArchived)
                            {
                                actions.Add(new ListAction("Unarchive", this.Resource("Document, Unarchive"),
                                                           new { Id = model.Item.Id }));
                            }
                        }
                    }

                    if (model.Item.IsClosed && !model.Item.IsRecord && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Folder_AvoidClousure" }))
                    {                        
                        actions.Add(new ListAction("AvoidClousure", this.Resource("Document, AvoidClousure"), new { Id = model.Item.Id }));
                    }
                }

                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "FiscalClosure_FiscalClosure" }))
                {
                    if (!model.Item.IsRecord)
                    {
                        actions.Add(new ListAction("ConvertToRecord", (model.Item.IsClosed) ? this.Resource("Document, CreateIndex") : this.Resource("Document, CreateIndexWithClousure"), new { Id = model.Item.Id, Controller = "Folders", area = "Document" }));
                    }
                    else
                    {
                        actions.Add(new ListAction("AvoidRecord", this.Resource("Document, AvoidIndex"),
                                                   new { Id = model.Item.Id, Controller = "Folders", area = "Document" }));
                    }
                }
            }

            return actions;
        }

        protected override ListAction GetCancelAction(FolderFormViewModel model)
        {
            if (model.Item!=null && model.Item.Parent!=null)
            {
                if (typeof(CaseFolder).IsAssignableFrom(model.Item.Parent.GetType()))
                {
                    return new ListAction("CaseFolderExplore", this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = model.Item.Parent != null ? model.Item.Parent.Id : model.Item.Id });
                }
            }

            return new ListAction("Explore", this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = model.Item.Parent != null ? model.Item.Parent.Id : model.Item.Id });
        }

        /// <summary>
        /// Establece las pestañas de la derecha en la ficha de la carpeta
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(FolderFormViewModel model)
        {
            var actions = new List<RelatedAction>
                              {
                                  new RelatedAction(this.Resource("Document, History"), this.Url.Action("Show","FolderHistory",new {Id=model.Item.Id}), new {Class="tabgrande"},string.Empty)
                              };

            if (AuthorizationService.CheckAccess(this.User, new[] { "Permission_View" }))
            {
                if (model.Item.NoInheritPermissions)
                {
                    actions.Add(
                        new RelatedAction(this.Resource("Document, StaticPermissions"), this.Url.Action("Show", "FolderPermission", new { Id = model.Id, entity = "folder" }), new { Class = "tabgrande", Id = this.Resource("Core, StaticPermissions") }, "NoInherit.png")
                     );
                }
                else
                {
                    actions.Add(
                        new RelatedAction(this.Resource("Document, StaticPermissions"), this.Url.Action("Show", "FolderPermission", new { Id = model.Id, entity = "folder" }), new { Class = "tabgrande", Id = this.Resource("Core, StaticPermissions") }, string.Empty)
                    );
                }
            }
            return actions;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(FolderFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                            new RelatedAction(this.Resource("Document, BasicData"), this.Url.Action("Show","Folders",new {Id=model.Item.Id}), new {Class="tabgrande selected"},string.Empty)
                       };
        }

        protected override ActionResult GetListResult(FolderListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason", "AclEntries", "_AclEntries", "AclCacheHierarchies" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                return new XmlResult<Folder>(model.Items);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                return new PdfResult(model.Items, "Listado de carpetas", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, "Listado de carpetas", printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        protected override PageInfo GetPageInfo(FolderFormViewModel model)
        {
            return new PageInfo
                       {
                           Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("Document, Folder"), this.Resource("Core, New")) : this.Resource("Document, Folder") + "," + model.Item.Title.SingleString,
                       };
        }

        protected override bool ValidateLastUpdate(FolderFormViewModel model, Folder item)
        {
            if (item.DateModified > model.LastUpdate)
                return false;
            return base.ValidateLastUpdate(model, item);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Close")]
        public ActionResult CloseFolder(FolderFormViewModel model)
        {
            if (!model.Item.IsProtected)
            {
                var caseFolder = documentService.GetFolder(model.Id);
                FolderService.CloseFolder(caseFolder);
            }

            return RedirectToAction("Show", "Folders", new { Id = model.Id });
        }

        [RequiresPermission("Close")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleCloseFolders(FolderListViewModel model)
        {
            var errorMessage = "";
            var numCorrectos = 0;
            foreach (var folder in model.Items)
            {
                if (folder.IsClosed) errorMessage += folder.Code + ": Ya se encuentra cerrado.</br>";
                else if (folder.IsProtected) errorMessage += folder.Code + ": Se trata de una carpeta especial y por tanto no puede ser editable.</br>";
                else
                {
                    var validationMessage = FolderService.CloseFolderValidation(folder);

                    if (string.IsNullOrEmpty(validationMessage))
                    {
                        FolderService.CloseFolderWithOutFolder(folder);
                        numCorrectos++;
                    }
                    else
                    {
                        errorMessage += folder.Code + ": " + validationMessage + "</br>";
                    }
                }
            }
            if (errorMessage.IsNullOrEmpty()) TempData[MessageType.Success] = this.Resource("Document, ClosedItems");
            else TempData[MessageType.Warning] = String.Format("Se cerraron {0} de {1} elementos seleccionados. </br> {2}", numCorrectos, model.Items.Count(), errorMessage);
            
            return RedirectToAction("Explore", "Browser", new { Id = model.CurrentFolder.Code });
        }

        [RequiresPermission("AvoidClousure")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleOpenFolders(FolderListViewModel model)
        {
            var recordPermission = AuthorizationService.CheckAccess(HttpContext.User, new[] { "FiscalClosure_FiscalClosure" });
            var errorMessage = "";
            var numCorrectos = 0;
            foreach (var folder in model.Items)
            {
                if (!folder.IsClosed) errorMessage += folder.Code + ": No se encuentra cerrado.</br>";
                else if (folder.IsProtected) errorMessage += folder.Code + ": Se trata de una carpeta especial y por tanto no puede ser editable.</br>";
                else
                {
                    if (folder.IsRecord)
                    {
                        if (recordPermission)
                        {
                            FolderService.RecordToFolder(folder);
                        }
                        else
                        {
                            errorMessage += folder.Code + ": Se encuentra con índice.</br>";
                            continue;
                        }
                    }
                    FolderService.OpenFolderWithOutFolders(folder);
                    numCorrectos++;
                }
            }
            if (numCorrectos == model.Items.Count()) TempData[MessageType.Success] = this.Resource("Document, OpenItems");
            else TempData[MessageType.Warning] = String.Format("Se anuló el cierre de {0} de {1} elementos seleccionados. </br> {2}", numCorrectos, model.Items.Count(), errorMessage);

            return RedirectToAction("Explore", "Browser", new { Id = model.CurrentFolder.Code });
        }

        [RequiresPermission("Archive")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleArchiveFolders(FolderListViewModel model)
        {
            var errorMessage = "";
            var numCorrectos = 0;
            foreach (var folder in model.Items)
            {
                if (folder.IsArchived) errorMessage += folder.Code + ": Ya se enncuentra archivada.</br>";
                else if (folder.IsProtected) errorMessage += folder.Code + ": Se trata de una carpeta especial y por tanto no puede ser editable.</br>";
                else
                {
                    FolderService.ArchiveWithOutFolders(folder);
                    numCorrectos++;
                }
            }
            if (numCorrectos == model.Items.Count()) TempData[MessageType.Success] = this.Resource("Document, ArchivedItems");
            else TempData[MessageType.Warning] = String.Format("Se archivaron {0} de {1} elementos seleccionados. </br> {2}", numCorrectos, model.Items.Count(), errorMessage);

            return RedirectToAction("Explore", "Browser", new { Id = model.CurrentFolder.Code });
        }

        [RequiresPermission("Archive")]
        public ActionResult MultipleUnarchiveFolders(FolderListViewModel model)
        {
            var errorMessage = "";
            var numCorrectos = 0;
            foreach (var folder in model.Items)
            {
                if (!folder.IsArchived) errorMessage += folder.Code + ": No se enncuentra archivada.</br>";
                else if (folder.IsProtected) errorMessage += folder.Code + ": Se trata de una carpeta especial y por tanto no puede ser editable.</br>";
                else
                {
                    FolderService.UnArchiveWithOutFolders(folder);
                    numCorrectos++;
                }
            }
            if (numCorrectos == model.Items.Count()) TempData[MessageType.Success] = this.Resource("Document, UnarchivedItems");
            else TempData[MessageType.Warning] = String.Format("Se anuló el archivado de {0} de {1} elementos seleccionados. </br> {2}", numCorrectos, model.Items.Count(), errorMessage);

            return RedirectToAction("Explore", "Browser", new { Id = model.CurrentFolder.Code });
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("AvoidClousure")]
        public ActionResult AvoidClousure(FolderFormViewModel model)
        {
            var caseFolder = documentService.GetFolder(model.Id);
            var trdVersion = trdVersionService.GetTrdVersion(caseFolder.TrdVersionId);
            if (trdVersion == null)
            {
                TempData[MessageType.Warning] = this.Resource("Document,TrdClosed");
                return RedirectToAction("Show", "Folders", new { Id = model.Id, area = "Document" });
            }
            if (!trdVersion.IsActive)
            {
                TempData[MessageType.Warning] = this.Resource("Document,TrdClosed");
                return RedirectToAction("Show", "Folders", new { Id = model.Id, area = "Document" });
            }
            FolderService.OpenFolder(caseFolder);

            return RedirectToAction("Show", "Folders", new { Id = model.Id, area = "Document" });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Archive")]
        public ActionResult Archive(FolderFormViewModel model)
        {
            FolderService.Archive(documentService.GetFolder(model.Id));

            return RedirectToAction("Show", "Folders", new { Id = model.Id, area = "Document" });
        }

        [RequiresPermission("Administrator")]
        [HttpGet]
        public ActionResult ChangeFolderProperties(FolderFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Folder), model.Id);
            }

            model.PageInfo = new PageInfo
            {
                Title = string.Format("{0} : {1}", this.Resource("Document, ChangeDocumentProperties"), model.Item.Title.SingleString)
            };

            return View("ChangeFolderProperties", model);
        }

        [RequiresPermission("Administrator")]
        [HttpPost]
        public ActionResult ChangeFolderPropertiesAction(FolderFormViewModel model)
        {
            var folder = LoadItem(model);

            if (folder == null)
            {
                throw new ResourceNotFoundException(typeof(Folder), model.Id);
            }

            if (model.NewDateCreated == null)
            {
                TempData[MessageType.Error] = this.Resource("Core, DateTimeNotValid");
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            folder.DateCreated = model.NewDateCreated.Value.ToUniversalTime();

            var saveFolder = false;

            if (!string.IsNullOrWhiteSpace(model.NewFolderCode) && model.NewFolderCode != folder.Code)
            {
                if (documentService.GetFolder(model.NewFolderCode) != null)
                {
                    TempData[MessageType.Error] = this.Resource("Messages, CodeEntity", model.NewFolderCode);
                    return Redirect(HttpContext.Request.UrlReferrer.ToString());
                }
                folder.Code = model.NewFolderCode;
                saveFolder = true;
            }

            var newParentCode = this.ControllerContext.HttpContext.Request.Form["NewParentCode"];
            if (!string.IsNullOrWhiteSpace(newParentCode) && folder.Parent.Code != newParentCode)
            {
                var parent = documentService.GetFolder(newParentCode);
                if(parent == null || newParentCode == folder.Code)
                {
                    TempData[MessageType.Error] = this.Resource("Core, InvalidCode");
                    return Redirect(HttpContext.Request.UrlReferrer.ToString());
                }
                folder.Parent = parent;
                parent.AddChildren(folder);
                documentService.SaveFolder(parent, false);
                saveFolder = true;
            }
            var newVersionTrd = this.ControllerContext.HttpContext.Request.Form["NewVersionTrd"];
            if (!string.IsNullOrEmpty(newVersionTrd)){
                var trdVersion = trdVersionService.GetTrdVersion(folder.TrdVersionId);
                Guid.TryParse(newVersionTrd, out Guid id);
                var newtrd = trdVersionService.GetTrdVersion(id);
                if (trdVersion != null)
                {
                    if(newtrd != null && newVersionTrd != trdVersion.VersionLabel)
                    {
                        folder.TrdVersionId = newtrd.Id;
                        saveFolder = true;
                    }
                }
            }
            var NewTypeTrd = this.ControllerContext.HttpContext.Request.Form["NewTypeTrd"];
            if (!string.IsNullOrEmpty(NewTypeTrd)) {
                var trdEntityType = documentService.GetCaseFolderType(NewTypeTrd);
                var casefolder = documentService.GetCaseFolder(folder.Id);
                if (trdEntityType != null && trdEntityType.Id != casefolder.TrdEntityType)
                {
                    casefolder.TrdEntityType = trdEntityType.Id;
                    documentService.SaveCaseFolder(casefolder, false);
                }
            }
            if (saveFolder)
                documentService.SaveFolder(folder, false);

            return RedirectToAction("Show", folder.EntityDiscriminator.ToLower() == "casefolder" ? "CaseFolders" : "Folders", new { Id = model.Id});
        }

        [RequiresPermission("View")]
        public ActionResult ExistFolder(string folderCode)
        {
            if (!String.IsNullOrWhiteSpace(folderCode))
            {
                return Json(documentService.GetFolder(folderCode) != null);
            }
            return Json(false);
        }

        [RequiresPermission("Edit")]
        [HttpGet]
        public ActionResult EditFolderType(FolderFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Document), model.Id);
            }

            LoadFormModelData(model);

            model.PageInfo = GetChangeFolderTypePageInfo(model);

            TempData[MessageType.Warning] = this.Resource("Messages, ChangeFolderTypeWarning");
            return View("ChangeFolderType", model);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Archive")]
        public ActionResult Unarchive(FolderFormViewModel model)
        {
            var folder = documentService.GetFolder(model.Id);
            var trdVersion = trdVersionService.GetTrdVersion(folder.TrdVersionId);
            if (trdVersion == null)
            {
                TempData[MessageType.Warning] = this.Resource("Document,TrdClosed");
                 return RedirectToAction("Show", "Folders", new { Id = model.Id, area = "Document" });
            }
            if (!trdVersion.IsActive)
            {
                TempData[MessageType.Warning] = this.Resource("Document,TrdClosed");
                return RedirectToAction("Show", "Folders", new { Id = model.Id, area = "Document" });
            }
            FolderService.UnArchive(folder);

            return RedirectToAction("Show", "Folders", new { Id = model.Id, area = "Document" });
        }

        [RequiresPermission("Download")]
        public FileResult CreateAnnexesZip(FolderFormViewModel model)
        {
            model.Item = LoadItem(model);
            
            var zipPath = string.Format("{0}\\{1}-{2}.zip", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath,model.Item.Code, model.Item.Name);
          
            var rootPath = FolderService.GenerateFolderWithAnnexes(model.Item, RepositoryService.GetRepository(FileRepository.TempRepository).RootPath);
            
            ZipUtils.CreateDirectoryZip(rootPath,zipPath);

            if (Directory.Exists(rootPath))
            {
                Directory.Delete(rootPath, true);
            }

            var fileStreamResult = new FileStreamResult(new FileStream(zipPath, FileMode.Open), "application/zip")
            {
                FileDownloadName = string.Format("{0}-{1}.zip",model.Item.Code,model.Item.Name)
            };

            return fileStreamResult;
        }

        [RequiresPermission("Download")]
        public FileResult CreateAnnexesZipByDates(FolderFormViewModel model)
        {
            model.Item = LoadItem(model);

            var zipPath = string.Format("{0}\\{1}-{2}.zip", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, model.Item.Code, model.Item.Name);
           
            var rootPath = FolderService.GenerateFolderWithAnnexesByDates(model.Item, RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, model.CreateZipFromDate, model.CreateZipToDate);

            ZipUtils.CreateDirectoryZip(rootPath, zipPath);

            if (Directory.Exists(rootPath))
            {
                Directory.Delete(rootPath, true);
            }

            var fileStreamResult = new FileStreamResult(new FileStream(zipPath, FileMode.Open), "application/zip")
            {
                FileDownloadName = string.Format("{0}-{1}.zip", model.Item.Code, model.Item.Name)
            };

            return fileStreamResult;
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ValidateAnnexesZip(FolderFormViewModel model)
        {
            bool successful;
            var msgError = "";

            model.Item = LoadItem(model);

            successful = FolderService.ValidateAnnexesInFolder(model.Item, model.CreateZipFromDate, model.CreateZipToDate, 0, 0);

            if (!successful)
            {
                msgError = this.Resource("Messages, ReduceDateRange");
            }

            return Json(new {success = successful, error = msgError });
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupCreateZip(FolderFormViewModel model)
        {
            return View("PopupCreateZip", model);
        }

        [RequiresPermission("View")]
        public virtual ActionResult ExportHistoryToPdf(string id)
        {
            if (id.IsGuid())
            {
                var folder = documentService.GetFolder(new Guid(id));

                if (folder != null)
                {
                    return new PdfStaticContentGenerator(AuditService, ContentService, folder, this);
                }
            }

            return RedirectToAction("Show", "Folders", new { Id = id, area = "Document" });
        }

        [RequiresPermission("View")]
        public JsonResult VerifyRecord(string id)
        {
            if (id.IsGuid())
            {
                var folder = documentService.GetFolder(new Guid(id));

                if (folder != null && folder.IsRecord)
                {
                    var result = FolderService.CheckRecord(folder);
                    if (result)
                    {
                        folder.RecordDateHashChecked = DateTime.Now.ToUniversalTime();
                    }
                    else
                    {
                        if (folder.RecordFile != null)
                        {
                            folder.RecordFile.Hash += "_F";
                        }
                    }
                    return Json(result);
                }
            }

            return Json(false);
        }

        [RequiresPermission("View")]
        public JsonResult VerifyRecordByFile(UploadFileFormViewModel model)
        {
            var folderId = ValueProvider.GetValue("FolderSelect");
            if (folderId != null && folderId.AttemptedValue != null && Guid.TryParse(folderId.AttemptedValue, out var id))
            {
                var folder = documentService.GetFolder(id);
                if (folder == null) return Json(new { error = true, result = "Contenido no encontrado." });
                if (folder.RecordFile == null) return Json(new { error = true, result = "Contenido sin índice." });

                var tempFile = ContentService.GetFile(model.FileTempId);

                if (tempFile != null)
                {
                    if (tempFile.MimeType != "text/xml") return Json(new { error = true, result = "El fichero debe ser tipo xml." });
                    var fileRecordHash = ContentService.CalculateFileHash(folder.RecordFile);
                    var tempFileHash = ContentService.CalculateFileHash(tempFile);
                    if (tempFileHash == fileRecordHash && tempFileHash == folder.RecordFile.Hash)
                    {
                        return Json(new { success = true, result = "Índice original verificado. Sin modificaciones." });
                    }
                    else
                    {
                        var streamTempFile = RepositoryService.GetRepository(FileRepository.TempRepository).GetContent(tempFile.Path);
                        var streamFileRecord = RepositoryService.GetRepository(FileRepository.RecordRepository).GetContent(folder.RecordFile.Path);
                        var fileRecord = new StreamReader(streamFileRecord, System.Text.Encoding.Unicode);
                        var fileTemp = new StreamReader(streamTempFile, System.Text.Encoding.Unicode);
                        return Json(new { success = false, fileRecord = fileRecord.ReadToEnd(), fileTemp = fileTemp.ReadToEnd(), result = "Se encontraron los siguiente cambios." });
                    }

                }
                else
                {
                    return Json(new { error = true, result = "Fichero no ingresado." });
                }

            }
            
            return Json(new { error = true, result = "Contenido no encontrado." });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("View")]
        public ActionResult ConvertToRecord(FolderFormViewModel model)
        {
            if (!model.Item.IsProtected)
            {
                model.Item = LoadItem(model);
                FolderService.FolderToRecord(model.Item);
                if (!model.Item.IsClosed)
                {
                    FolderService.CloseFolder(model.Item);
                }
            }

            if (model.Item as CaseFolder != null)
            {
                return RedirectToAction("Show", "CaseFolders", new { Id = model.Id });
            }

            return RedirectToAction("Show", "Folders", new { Id = model.Id });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("View")]
        public ActionResult AvoidRecord(FolderFormViewModel model)
        {
            model.Item = LoadItem(model);
            FolderService.RecordToFolder(model.Item);
            //FolderService.OpenFolder(model.Item);

            var msg = this.HttpContext.Request.QueryString["auditValue"];
            if (!string.IsNullOrEmpty(msg))
            {
                AuditService.RegisterAccionWithMotive(this.User, model.Item, EventAction.AvoidRecord, this.Resource("Core,MsgAuditAction", this.Resource("Document, AvoidRecord"), msg));
            }

            if (model.Item as CaseFolder != null)
            {
                return RedirectToAction("Show", "CaseFolders", new { Id = model.Id });
            }

            return RedirectToAction("Show", "Folders", new { Id = model.Id });
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupLink(FolderFormViewModel model)
        {
            return View("PopupLink", model);
        }

        [RequiresPermission("New")]
        public ActionResult CreateFoldersForOrganizatios(string organizationId)
        {
            var result = false;
            if (organizationId.IsGuid())
            {
                result = FolderService.CreateFolderHierarchyFromOrganization(new Guid(organizationId));
            }

            if (result)
            {
                TempData[MessageType.Success] = this.Resource("Document, CreatedFolderHierarchy");
            }
            else
            {
                TempData[MessageType.Error] = this.Resource("Document, FailedFolderHierarchy");    
            }

            return RedirectToAction("Show", "Organizations", new { Id = organizationId, area = "Network" });
        }

        [RequiresPermission("New")]
        public ActionResult GenerateOrganizationsFoldersHierarchy()
        {
            try
            {
                FolderService.GenerateOrganizationsFoldersHierarchy();
                TempData[MessageType.Success] = "Jerarquía de carpetas de organizaciones creada exitosamente";
            }
            catch(Exception ex)
            {
                TempData[MessageType.Error] = string.Format("Error al momento de crear la jerarquía de carpetas {0}", ex.Message);
            }

            return RedirectToAction("List", "Organizations", new { Area = "Network"});
        }

        private PageInfo GetChangeFolderTypePageInfo(FolderFormViewModel model)
        {
            return new PageInfo
            {
                Title = string.Format("{0} : {1}", this.Resource("Core, ChangeEntity", new object[] { this.Resource("Document, FolderType").ToLower() }), model.Item.Title.SingleString)
            };
        }

        [RequiresPermission("View")]
        public ActionResult GetSimpleFolder(string code)
        {
            object result = "";
            Folder folder;
            if (!string.IsNullOrEmpty(code))
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                folder = documentService.GetFolder(code);
                
                if (folder != null)
                {
                    if(AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), HttpContext.User, folder))
                    {
                        result = new { id = folder.Id, code = folder.Code, name = folder.Name };
                    }
                }
            }

            return Json(result);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetLastUpdate(string code)
        {
            var folder = documentService.GetFolder(code);

            if (folder == null)
            {
                return Json(string.Empty);
            }

            return Json(folder.DateModified.Ticks.ToString());
        }

        [RequiresPermission("View")]
        public ActionResult ExistVersionTrd(string versionTrd)
        {
            if (!String.IsNullOrWhiteSpace(versionTrd))
            {
                   Guid.TryParse(versionTrd, out Guid id);
                var version = trdVersionService.GetTrdVersion(id);
                if (version != null) {
                    return Json(version.Id != null);
                }
              
            }
            return Json(false);
        }
    }
}