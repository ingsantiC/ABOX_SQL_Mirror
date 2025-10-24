namespace Adapting.Document.Registrars
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading;
    using System.Web;
    using Common.Attributes;
    using Common.Configuration;
    using Common.Culture;
    using Common.Events;
    using Common.Exceptions;
    using Common.Util;
    using Core.Application;
    using Core.Contents;
    using Core.Data;
    using Core.Events;
    using Core.Membership;
    using Core.Metadata;
    using Core.Template;
    using Domain;
    using Mailing.Services;
    using Microsoft.Practices.ServiceLocation;
    using Network.Controllers;
    using Network.Services;
    using Services;
    using Core.Tasks;

    [Registrar]
    public class EventRegistrar : IRegistrar
    {
        public void Register()
        {
            UserService.DeletingUserValidation += UserService_DeletingUserValidation;
            UserService.BeforeDeletingUser += UserService_BeforeDeletingUser;
            UserService.AfterDeletingUser += UserService_AfterDeletingUser;

            DocumentService.DeletingDocumentTypeValidation += DocumentService_DeletingDocumentTypeValidation;
            DocumentService.BeforeDeletingKeyword += DocumentService_BeforeDeletingKeyword;
            DocumentService.DeletingDocumentValidation += DocumentService_DeletingDocumentValidation;
            DocumentService.BeforeDeletingDocument += DocumentService_BeforeDeletingDocument;
            DocumentService.DeletingFolderValidation += DocumentService_DeletingFolderValidation;
            DocumentService.BeforeDeletingFolder += DocumentService_BeforeDeletingFolder;
            DocumentService.DeletingCaseFolderValidation += DocumentService_DeletingCaseFolderValidation;
            DocumentService.BeforeDeletingCaseFolder += DocumentService_BeforeDeletingCaseFolder;
            DocumentService.DeletingCaseFolderTypeValidation += DocumentService_DeletingCaseFolderTypeValidation;
            DocumentService.DeletingFolderTypeValidation += DocumentService_DeletingFolderTypeValidation;
            DocumentService.AfterSavingDocument += DocumentService_AfterSavingDocument;
            DocumentService.AfterSavingCaseFolder += DocumentService_AfterSavingCaseFolder;
            DocumentService.AfterSavingFolder += DocumentService_AfterSavingFolder;

            LoginController.AfterLogin += LoginController_AfterLogin_CreateUserFolder;
            ConfigurationController.AfterConfigurationUpdate += ConfigurationController_AfterConfigurationUpdate;

            UserService.AfterSavingOrganization += UserService_BeforeSavingOrganization;
            UserService.BeforeDeletingOrganization += UserService_BeforeDeletingOrganization;

            FileController.BeforeGetFile += new System.EventHandler<GetFileEventArgs>(BeforeGetFile_CheckDownloadPermission);

            TemplateService.BeforeDeletingTemplate += new EventHandler<DeleteEventArgs>(TemplateService_BeforeDeletingTemplate);


   
        }

        void TemplateService_BeforeDeletingTemplate(object sender, DeleteEventArgs e)
        {
            //Se debe evaluar si la plantilla que se está borrando esta relacionada con un tipo, y en caso que sea asi borra la relación.
            // Solución de #3194

            var template = sender as Template;

            if (template == null)
            {
                return;
            }

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var doctypes = documentService.FindAllQueryDocumentTypes();

            Template templates = null;

            var relatedTypes =
                doctypes.JoinAlias(x => x.FormTemplates, () => templates).Where(() => templates.Id == template.Id).List();

            foreach (var doctype in relatedTypes)
            {
                doctype.FormTemplates.Remove(template);

            }

            var doctypes1 = documentService.FindAllQueryDocumentTypes().Where(x => x.Template == template).List();

            foreach (var doctype in doctypes1)
            {
                doctype.Template = null;
            }

        }

        void BeforeGetFile_CheckDownloadPermission(object sender, GetFileEventArgs e)
        {

           var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if (e.Content == null)
            {
                return;
            }

            if ((e.Content.Parent as Document) != null && !authorizationService.CheckAccess(e.User, new[] { "Document_Download" }))
            {
                throw new UnauthorizedContentException("No tiene permisos para descargar este documento");

                e.Cancel = true;
            }
        }

        void UserService_BeforeDeletingOrganization(object sender, DeleteEventArgs e)
        {
            var organization = sender as Organization;

            if (organization != null)
            {
                var folderService = ServiceLocator.Current.GetInstance<IFolderService>();
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

                var folder = folderService.FindFolderByOrganization(organization.Id);

                if (folder != null)
                {
                    var organizationField = customFieldService.GetField(DocumentSettings.Current.OrganizationFieldCode);
                    if (organizationField == null)
                    {
                        return;
                    }

                    folder.SetFieldValue(organizationField, string.Empty);

                    documentService.SaveFolder(folder, false);
                }
            }
        }

        /// <summary>
        /// Suscripción al evento de guardado de organizaciones para actualizar la carpeta relacionada a la organización.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void UserService_BeforeSavingOrganization(object sender, SaveEventArgs e)
        {
            var organization = sender as Organization;

            if (organization != null)
            {
                var folderService = ServiceLocator.Current.GetInstance<IFolderService>();
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                var folder = folderService.FindFolderByOrganization(organization.Id);

                if (folder != null)
                {
                    folder.Name = organization.Name;
                    folder.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, organization.Name);

                    documentService.SaveFolder(folder, false);
                }
            }
        }

        internal void DocumentService_DeletingCaseFolderTypeValidation(object sender, DeleteEventArgs e)
        {
            var casefolderType = sender as CaseFolderType;

            if (casefolderType == null) return;

            var message = new StringBuilder();

            e.Message = string.Empty;

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (documentService != null)
            {
                //Evaluamos si existen expediente de este tipo.
                var allCaseFolder = documentService.FindAllCaseFolders();

                var casefolders = from cf in allCaseFolder where cf.EntityType == casefolderType select cf;

                if (casefolders.Count() > 0)
                {
                    e.Cancel = true;

                    message.AppendFormat(" {1} {0} {2}.", casefolders.Count(), HttpContext.GetGlobalResourceObject("Messages", "Exists"), HttpContext.GetGlobalResourceObject("Messages", "SuchCaseFolders"));
                }

                if (casefolderType.IsProtected)
                {
                    message.AppendFormat("{1} {0}: {2}", casefolderType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteType"), HttpContext.GetGlobalResourceObject("Messages", "TypeProtected"));
                    e.Cancel = true;
                }
                e.Message = message.ToString();
                
            }
        }

        internal void DocumentService_DeletingFolderTypeValidation(object sender, DeleteEventArgs e)
        {
            var folderType = sender as FolderType;

            if (folderType == null) return;

            var message = new StringBuilder();

            e.Message = string.Empty;

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (documentService != null)
            {
                //Evaluamos si existen expediente de este tipo.
                var allFolder = documentService.FindAllFolders();

                var folders = from cf in allFolder where cf.EntityType == folderType select cf;

                if (folders.Count() > 0)
                {
                    e.Cancel = true;

                    message.AppendFormat("{1} {0} {2}", folders.Count(), HttpContext.GetGlobalResourceObject("Messages", "Exists"), HttpContext.GetGlobalResourceObject("Messages", "SuchFolders"));
                }

                //Evaluamos si el tipo tiene asignados esquemas
                if (folderType.Schemas.Count > 0)
                {
                    e.Cancel = true;

                    if (message.Length > 0)
                    {
                        message.Append(" y ");
                    }

                    message.AppendFormat("{0}", HttpContext.GetGlobalResourceObject("Messages", "AssociatedMetadataSchemas"));
                }

                if (e.Cancel)
                {
                    e.Message = string.Format("{2} {0} {3} {1}", folderType.Name.SingleString, message, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteType"), HttpContext.GetGlobalResourceObject("Messages", "As"));
                }
            }
        }

        internal void DocumentService_DeletingFolderValidation(object sender, DeleteEventArgs e)
        {
            var folder = sender as Folder;

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if (folder != null)
            {
                var result = CheckChildrenPermissionsDelete(folder);

                if (!result)
                {
                    e.MessageType = MessageType.Error;
                    e.Message = string.Format("{1} {0} {2}", folder.Name, HttpContext.GetGlobalResourceObject("Messages", "NotAuthorizedDelete"), HttpContext.GetGlobalResourceObject("Messages", "OrAnyContents"));
                    e.Cancel = true;
                    return;
                }

                if (folder.IsProtected || folder.Code == Folder.InboxCode || folder.Code == Folder.RootCode)
                {
                    e.MessageType = MessageType.Error;
                    e.Message = string.Format("{1} {0} {2}.", folder.Name, HttpContext.GetGlobalResourceObject("Messages", "TheFolder"), HttpContext.GetGlobalResourceObject("Messages", "ProtectedFolderNotDeleted"));
                    e.Cancel = true;
                    return;
                }

                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                foreach (var document in folder.Documents)
                {
                    if (documentService.FindAllCaseFolderHolderByDocument(document).Any(x => x.IsReference))
                    {
                        e.MessageType = MessageType.Warning;
                        e.Message = string.Format("{1} {0}: {2}.", folder.Name, HttpContext.GetGlobalResourceObject("Messages", "TheFolder"), string.Format((HttpContext.GetGlobalResourceObject("Messages", "DeleteBlockedByReferences") ?? "").ToString(), document.Code));
                        e.Cancel = true;
                        return;
                    }
                }

                //Borramos los logs que tenga asociado el usuario
                var auditService = ServiceLocator.Current.GetInstance<IAuditService>();

                var staticContentLogs = auditService.FindAllStaticContentLogs().Where(x => x.StaticContent == folder);

                foreach (var staticContentLog in staticContentLogs)
                {
                    auditService.DeleteStaticContentLog(staticContentLog);
                }

                authorizationService.DeletePermissionCache(folder);
            }
        }


        private static bool CheckChildrenPermissionsDelete(INode node)
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();


            if (!authorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.Current.User, node))
            {
                return false;
            }

            foreach (var child in node.Children)
            {
                if (child.GetType() == typeof(Document))
                {
                    if (!authorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.Current.User, child))
                    {
                        return false;
                    }
                }

                if (child.GetType() == typeof(Folder) || child.GetType() == typeof(CaseFolder))
                {
                    var result = CheckChildrenPermissionsDelete(child);

                    if (!result)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        internal void DocumentService_BeforeDeletingFolder(object sender, DeleteEventArgs e)
        {
            var folder = sender as Folder;

            if (folder != null)
            {
                DeleteFolderRestrictions(folder);

                DeleteFolderContents(folder);
            }
        }


        internal void DocumentService_DeletingCaseFolderValidation(object sender, DeleteEventArgs e)
        {
            var casefolder = sender as CaseFolder;

            if (casefolder != null)
            {
                var result = CheckChildrenPermissionsDelete(casefolder);

                if (!result)
                {
                    e.Message = string.Format("{1} {0} {2}.", casefolder.Name, HttpContext.GetGlobalResourceObject("Messages", "NotAuthorizedDelete"), HttpContext.GetGlobalResourceObject("Messages", "OrAnyContents"));
                    e.Cancel = true;
                    return;
                }

                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                foreach (var document in casefolder.Documents)
                {
                    if (documentService.FindAllCaseFolderHolderByDocument(document).Any(x => x.IsReference))
                    {
                        e.MessageType = MessageType.Warning;
                        e.Message = string.Format("{1} {0}: {2}.", casefolder.Name, HttpContext.GetGlobalResourceObject("Messages", "TheExpedient"), string.Format((HttpContext.GetGlobalResourceObject("Messages", "DeleteBlockedByReferences") ?? "").ToString(), document.Code));
                        e.Cancel = true;
                        return;
                    }
                }
            }
        }

        internal void DocumentService_BeforeDeletingCaseFolder(object sender, DeleteEventArgs e)
        {
            var casefolder = sender as CaseFolder;

            if (casefolder != null)
            {
                DeleteCaseFolderRestrictions(casefolder);

                DeleteCaseFolderContents(casefolder);
            }
        }

        private static void DeleteFolderRestrictions(Folder folder)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var formService = ServiceLocator.Current.GetInstance<IFormService>();
            var auditService = ServiceLocator.Current.GetInstance<IAuditService>();
            var mailingService = ServiceLocator.Current.GetInstance<IMailingService>();

            Folder rootFolder = null;

            // Desvinculamos los tipos de documentos que tenian esta carpeta como carpeta por defecto
            var documentTypes = documentService.FindAllDocumentTypes().Where(x => x.DefaultFolder == folder);

            foreach (var type in documentTypes)
            {
                if (rootFolder == null)
                {
                    rootFolder = documentService.GetFolder(Folder.RootCode);
                }

                type.DefaultFolder = rootFolder;
                documentService.SaveDocumentType(type);
            }

            // Desvinculamos los tipos de documentos que tenian esta carpeta como carpeta por defecto
            var caseFolderTypes = documentService.FindAllCaseFolderTypes().Where(x => x.DefaultFolder == folder);

            foreach (var type in caseFolderTypes)
            {
                if (rootFolder == null)
                {
                    rootFolder = documentService.GetFolder(Folder.RootCode);
                }

                type.DefaultFolder = rootFolder;
                documentService.SaveCaseFolderType(type);
            }

            // Borrar logs (num. visitas)
            var staticContentLogs = auditService.FindAllStaticContentLogs().Where(x => x.StaticContent == folder);

            foreach (var log in staticContentLogs)
            {
                auditService.DeleteStaticContentLog(log);
            }

            // Borramos las relaciones del contenido con el mailing
            var mailingContentRelations = mailingService.FindAllMailingContentRelation(folder);

            foreach (var mailingContentRelation in mailingContentRelations)
            {
                mailingService.DeleteMailingContentRelation(mailingContentRelation);
            }
        }


        // Borramos subcarpetas, subexpedientes y documentos de la carpeta recursivamente
        private static void DeleteFolderContents(Folder folder)
        {
            foreach (var content in folder.Contents)
            {
                if (content as Document != null)
                {
                    DeleteDocumentRestrictions(content as Document);
                }
                else
                {
                    if (content as CaseFolder != null)
                    {
                        DeleteCaseFolderRestrictions(content as CaseFolder);
                        DeleteCaseFolderContents(content as CaseFolder);
                    }
                    else
                    {
                        if (content as Folder != null)
                        {
                            var subFolder = content as Folder;

                            DeleteFolderRestrictions(subFolder);

                            DeleteFolderContents(subFolder);
                        }
                    }
                }
            }
        }


        private static void DeleteDocumentRestrictions(Document document)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var auditService = ServiceLocator.Current.GetInstance<IAuditService>();
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
            var taskService = ServiceLocator.Current.GetInstance<ITaskService>();
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            var cs = document.Parent as CaseFolder;

            // Si esta asociado a algún expediente borramos la relación
            var caseFolderHolder = documentService.FindAllCaseFoldeHolders().Where(x => x.Document != null && x.Document.Id == document.Id);
            foreach (var holder in caseFolderHolder)
            {
                holder.Document = null;
                documentService.SaveCaseFolderHolder(holder);
                if (cs != null)
                {
                    cs.CaseFolderHolders.Remove(holder);
                    documentService.SaveCaseFolder(cs, false);
                    documentService.DeleteCaseFolderHolder(holder);
                }
            }

            // Borrar relaciones con otros documentos
            var allContentRelations = contentService.FindAllContentRelations().Where(rel => rel.Source == document || rel.Target == document);

            foreach (var relation in allContentRelations)
            {
                var docTarget = relation.Target as Document;
                var docSource = documentService.GetDocument(relation.Source.Id);

                if (docTarget != null)
                {
                    // Comprobamos si el documento tiene más relaciones
                    if (!contentService.FindAllContentRelations(docTarget).Except(new[] { relation }).Any())
                    {
                        docTarget.HasRelations = false;
                       documentService.SaveDocument(docTarget, false);
                    }
                }

                // Comprobamos si el documento tiene más relaciones
                if (docSource != null)
                {
                    if (!contentService.FindAllContentRelations(docSource).Except(new[] { relation }).Any())
                    {
                        docSource.HasRelations = false;
                        documentService.SaveDocument(docSource, false);
                    }
                }

                contentService.DeleteContentRelation(relation.Id);
            }

            // Borrar logs (num. visitas)
            var staticContentLogs = auditService.FindAllStaticContentLogs().Where(log => log.StaticContent == document);

            foreach (var log in staticContentLogs)
            {
                auditService.DeleteStaticContentLog(log);
            }

            //if (document.IsRecord)
            //{
            //    documentService.RecordToDocument(document);
            //}

            ////if (document.WorkflowId != null)
            ////{
            ////    documentService.ResetWorkflow(document, document.WorkflowId);
            ////}

            // Borrar ficheros relacionados
            var files = new List<File>();

            if (document.MainFile != null)
            {
                files.Add(document.MainFile);
            }

            files.AddRange(document.Files);

            foreach (var file in files)
            {
                var repository = repositoryService.GetRepository(file.RepositoryName);

                repository.RemoveContent(file.Path);
                file.Parent = null;
                document.RemoveChildren(file);
            }


            var comments = contentService.FindAllComments(document);
            foreach (var comment in comments)
            {
                contentService.DeleteComment(comment);
            }
            
            var messageLogItems = auditService.FindAllMessageLogEntries().Where(x => x.IdContent == document.Id); ;
            foreach (var messageLog in messageLogItems)
            {
                auditService.DeleteMesssageLog(messageLog);
            }

            //authorizationService.DeletePermissionCacheInBD(document);
            //contentService.DeleteContentQueryInBD(document);
           
            // authorizationService.DeleteHierarchie(document, true, false);

            // Si tiene tareas asociadas, las eliminamos            
            var tasks = taskService.FindAllTasks().Where(x => x.SourceId == document.Id);

            foreach (var task in tasks)
            {
                taskService.DeleteTask(task);
            }
        }


        // Borramos restricciones de subcarpetas, subexpedientes y documentos del expediente recursivamente
        private static void DeleteCaseFolderContents(CaseFolder caseFolder)
        {
            foreach (var content in caseFolder.Contents)
            {
                if (content as Document != null)
                {
                    DeleteDocumentRestrictions(content as Document);
                }
                else
                {
                    if (content as CaseFolder != null)
                    {
                        var subCaseFolder = content as CaseFolder;
                        DeleteCaseFolderRestrictions(subCaseFolder);
                        DeleteCaseFolderContents(subCaseFolder);
                    }
                    else
                    {
                        if (content as Folder != null)
                        {
                            DeleteFolderRestrictions(content as Folder);
                            DeleteFolderContents(content as Folder);
                        }
                    }
                }
            }
        }

        private static void DeleteCaseFolderRestrictions(CaseFolder caseFolder)
        {
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var auditService = ServiceLocator.Current.GetInstance<IAuditService>();
            var mailingService = ServiceLocator.Current.GetInstance<IMailingService>();
            var taskService = ServiceLocator.Current.GetInstance<ITaskService>();

            // Borrar relaciones con otros expedientes
            var allContentRelations = contentService.FindAllContentRelations().Where(x => x.Source.Id == caseFolder.Id || x.Target.Id == caseFolder.Id);

            foreach (var relation in allContentRelations)
            {
                contentService.DeleteContentRelation(relation.Id);
            }

            // Borrar logs (num. visitas)
            var staticContentLogs = auditService.FindAllStaticContentLogs().Where(x => x.StaticContent.Id == caseFolder.Id);

            foreach (var log in staticContentLogs)
            {
                auditService.DeleteStaticContentLog(log);
            }

            // Borramos las relaciones del contenido con el mailing
            var mailingContentRelations = mailingService.FindAllMailingContentRelation(caseFolder);

            foreach (var mailingContentRelation in mailingContentRelations)
            {
                mailingService.DeleteMailingContentRelation(mailingContentRelation);
            }

            // Si tiene tareas asociadas, las eliminamos            
            var tasks = taskService.FindAllTasks().Where(x => x.SourceId == caseFolder.Id);

            foreach (var task in tasks)
            {
                taskService.DeleteTask(task);
            }
        }

        internal void DocumentService_DeletingDocumentValidation(object sender, DeleteEventArgs e)
        {
            var document = sender as Document;

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if (document != null)
            {
                if (document.Folder != null && document.Folder.IsClosed)
                {
                    e.Message = string.Format("{0} {1}", HttpContext.GetGlobalResourceObject("Messages", "NotDeleteDocumentsClosedFolder"), document.Code);
                    e.Cancel = true;
                }

                if (!authorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), e.User, document))
                {
                    e.Message = string.Format("{0} {1} {2}",
                        HttpContext.GetGlobalResourceObject("Messages", "NotAuthorizedRemove"),
                        document.Title.SingleString, document.Code);
                    e.Cancel = true;

                    return;
                }


                if (DocumentSettings.Current.HasCaseFolders)
                {
                    var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                    // Si el documento tiene referencias en algun expediente, 
                    // tengo que validar primero que ninguna de ellas pertenece a un expediente cerrado
                    var caseFolderReferences =
                        documentService.FindAllCaseFoldeHolders().Where(
                            x => x.Document.Id == document.Id && x.IsReference);

                    foreach (var caseFolderReference in caseFolderReferences)
                    {
                        if (caseFolderReference.CaseFolder != null && caseFolderReference.CaseFolder.IsClosed)
                        {
                            e.Message = string.Format("{0} {2} {1} {3}", HttpContext.GetGlobalResourceObject("Messages", "NotDeleteDocument"), HttpContext.GetGlobalResourceObject("Messages", "IsReferencedInExpedientClosed"), document.Code, caseFolderReference.CaseFolder.Code);

                            e.Cancel = true;
                        }
                    }
                }
            }
        }

        internal void DocumentService_BeforeDeletingDocument(object sender, DeleteEventArgs e)
        {
            var document = sender as Document;

            var mailingService = ServiceLocator.Current.GetInstance<IMailingService>();

            if (document != null)
            {
                //Borramos las restricciones de los documentos:
                DeleteDocumentRestrictions(document);

                //Borramos las relaciones del contenido con el mailing
                var mailingContentRelations = mailingService.FindAllMailingContentRelation(document);

                foreach (var mailingContentRelation in mailingContentRelations)
                {
                    mailingService.DeleteMailingContentRelation(mailingContentRelation);
                }
            }
        }

        internal void UserService_DeletingUserValidation(object sender, DeleteEventArgs e)
        {
            var user = sender as User;

            if (user != null)
            {
                var userName = user.UserName;

                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                var docs = from d in documentService.FindAllDocuments()
                           where d.Author == userName
                           select d;

                // NOTES:: antes se utlizaba docs.Any(), pero fallaba mostrando el error del tiquet #2028
                if (docs.Count() > 0)
                {
                    e.Message = string.Format("{1} {0} {2}.", user.UserName, HttpContext.GetGlobalResourceObject("Messages", "TheUser"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedAssociatedDocuments"));
                    e.Cancel = true;

                    return;
                }

                var folders = from d in documentService.FindAllFolders()
                              where d.Author == userName
                              select d;

                var userFolder = documentService.GetFolder(string.Format(Folder.UserFolderCode, user.UserName));

                // No borramos si tiene carpetas asociadas
                if (folders.Count() > 0 && !(folders.Count() == 1 && folders.ToList()[0] == userFolder))
                {
                    e.Message = string.Format("{1} {0} {2}.", user.UserName, HttpContext.GetGlobalResourceObject("Messages", "TheUser"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedFoldersFilesAssociated"));
                    e.Cancel = true;

                    return;
                }

                if (userFolder != null)
                {
                    if (e.User != null)
                    {
                        var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

                        if (!authorizationService.CheckAccess(e.User, new[] { "Folder_Delete" }))
                        {
                            e.Message =
                                string.Format("{1} {0}, {2}", HttpContext.GetGlobalResourceObject("Messages", "NotAuthorizedDeleteFoldersUserNotErase"), HttpContext.GetGlobalResourceObject("Messages", "NotDeleteFolderRelated"), user.FullName);
                            e.Cancel = true;
                        }
                    }
                    else
                    {
                        e.Message = string.Format("{0}", HttpContext.GetGlobalResourceObject("Messages", "FailedDeleteUser"));
                        e.Cancel = true;
                    }
                }
            }
        }

        internal void UserService_BeforeDeletingUser(object sender, DeleteEventArgs e)
        {
            var user = sender as User;

            if (user != null)
            {
                var contentService = ServiceLocator.Current.GetInstance<IContentService>();

                var contents = from cont in contentService.FindAllFiles()
                    where cont.DownloadedUsers.Contains(user)
                    select cont;

                foreach (var content in contents)
                {
                    content.DownloadedUsers.Remove(user);
                    contentService.SaveContent(content);
                }
            }
        }

        internal void UserService_AfterDeletingUser(object sender, DeleteEventArgs e)
        {
            var user = sender as User;

            if (user != null)
            {
                // Borramos carpeta del usuario
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
                var userService = ServiceLocator.Current.GetInstance<IUserService>();

                var userFolder = documentService.GetFolder(string.Format(Folder.UserFolderCode, user.UserName));

                if (userFolder != null)
                {
                    var u = userService.GetUser(e.User.Identity.Name);
                    var roleName = u.FullName;
                    var roleCode = "u" + u.Id;

                    var role = userService.GetRole(roleCode);

                    if (role == null)
                    {
                        role = new Role
                                   {
                                       DateCreated = DateTime.Now,
                                       DateModified = DateTime.Now,
                                       Description = string.Format("Internal Role for {0}.", roleName),
                                       Hidden = true,
                                       Name = roleName,
                                       Code = roleCode
                                   };

                        // Creamos nuevo rol dinámico
                        userService.SaveRole(role);
                    }

                    authorizationService.SetStaticPermission(true, true, true, userFolder, role);
                    authorizationService.DeletePermissionCache(userFolder);
                    authorizationService.RebuildPermissionCache(userFolder);

                    documentService.DeleteFolder(userFolder);
                }
            }
        }

        internal void DocumentService_DeletingDocumentTypeValidation(object sender, DeleteEventArgs e)
        {
            var documentType = sender as DocumentType;

            if (documentType != null)
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                // Si es un tipo raíz
                if (documentType.Parent == null)
                {
                    e.Message = string.Format("{1} {0}.", documentType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteRootType"));
                    e.Cancel = true;

                    return;
                }

                // No permitimos borrar los tipos documentales que tengan documentos
                var docs = from d in documentService.FindAllDocuments()
                           where d.EntityType == documentType
                           select d;

                if (docs.Count() > 0)
                {
                    e.Message = string.Format("{1} {0} {2}", documentType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteType"), HttpContext.GetGlobalResourceObject("Messages", "IsRelatedFiles"));
                    e.Cancel = true;

                    return;
                }

                // Que estén definidos como el tipo de un hueco en un expediente
                var caseFolderElements = from c in documentService.FindAllCaseFolderElements()
                                         where c.DocumentType == documentType
                                         select c;

                if (caseFolderElements.Count() > 0)
                {
                    e.Message = string.Format("{1} {0} {2}", documentType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteType"), HttpContext.GetGlobalResourceObject("Messages", "ExistRecordsWaitingSuchDocuments"));
                    e.Cancel = true;

                    return;
                }


                if (documentType.IsProtected)
                {
                    e.Message = string.Format("{1} {0} {2}", documentType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteType"), HttpContext.GetGlobalResourceObject("Messages", "TypeProtected"));
                    e.Cancel = true;

                    return;
                }
            }
        }


        internal void DocumentService_BeforeDeletingKeyword(object sender, DeleteEventArgs e)
        {
            var keyword = sender as Keyword;

            if (keyword != null)
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                var docs = from d in documentService.FindAllDocuments()
                           where d.Keywords.Contains(keyword)
                           select d;

                foreach (var document in docs)
                {
                    document.Keywords.Remove(keyword);
                    documentService.SaveDocument(document, false);
                }

                var folders = from d in documentService.FindAllFolders()
                              where d.Keywords.Contains(keyword)
                              select d;

                foreach (var folder in folders)
                {
                    folder.Keywords.Remove(keyword);
                    documentService.SaveFolder(folder, false);
                }
            }
        }


        internal void LoginController_AfterLogin_CreateUserFolder(object sender, EventArgs e)
        {
            var user = sender as User;

            if (user != null)
            {
                // Crear carpeta Mis Documentos si no existe, para el usuario actual
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                var userfoldercode = string.Format(Folder.UserFolderCode, user.UserName);

                var userFolder = documentService.GetFolder(userfoldercode);

                if (userFolder == null)
                {
                    // TODO :: arreglar primero la funcion ApplyPermissions utilizada en BrowserController
                    documentService.CreateUserFolder(HttpContext.GetGlobalResourceObject("Document", "DocumentsOf").ToString(), user.UserName);
                }
            }
        }

        internal void ConfigurationController_AfterConfigurationUpdate(object sender, EventArgs e)
        {
            DocumentSettings.Current.UpdateSettings();
        }

        void DocumentService_AfterSavingDocument(object sender, SaveEventArgs e)
        {

            var doc = sender as Document;

            if (doc == null)
            {
                return;
            }

            var _trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>();

            // Asignar TrdVersionId si no está definido
            doc.TrdVersionId = doc.TrdVersionId == Guid.Empty
                ? _trdVersionService.TrdVersions.FirstOrDefault(x => x.IsActive)?.Id ?? Guid.Empty
                : doc.TrdVersionId;

            // Asignar TrdEntityType si es un DocumentType válido
            if (doc.TrdEntityType == Guid.Empty && doc.EntityType is DocumentType docType)
            {
                doc.TrdEntityType = docType.Id;
            }

        }

        void DocumentService_AfterSavingCaseFolder(object sender, SaveEventArgs e)
        {

            var cf = sender as CaseFolder;

            if (cf == null)
            {
                return;
            }

            var _trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>();

            // Asignar TrdVersionId si no está definido
            cf.TrdVersionId = cf.TrdVersionId == Guid.Empty
                ? _trdVersionService.TrdVersions.FirstOrDefault(x => x.IsActive)?.Id ?? Guid.Empty
                : cf.TrdVersionId;

            // Asignar TrdEntityType si es un DocumentType válido
            if (cf.TrdEntityType == Guid.Empty && cf.EntityType is CaseFolderType cfType)
            {
                cf.TrdEntityType = cfType.Id;
            }

        }


        void DocumentService_AfterSavingFolder(object sender, SaveEventArgs e)
        {

            var folder = sender as Folder;

            if (folder == null)
            {
                return;
            }

            var _trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>();

            // Asignar TrdVersionId si no está definido
            folder.TrdVersionId = folder.TrdVersionId == Guid.Empty
                ? _trdVersionService.TrdVersions.FirstOrDefault(x => x.IsActive)?.Id ?? Guid.Empty
                : folder.TrdVersionId;

        }


    }
}
