namespace Adapting.Document.Services
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Security.Cryptography.X509Certificates;
    using System.Security.Principal;
    using System.Text;
    using System.Web;
    using System.Xml;
    using System.Xml.Serialization;

    using Adapting.Core.Web.Helpers;

    using Common.Culture;
    using Common.Data;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Workflow;
    using Domain;
    using Domain.FiscalClosure;

    /// <summary>
    /// Estos códigos a continuación son los que se pusieron en ISDEFE
    /// TODO :: Habría que poder configurar esto... pero ¿cómo?
    /// </summary>
    public static class InvoiceFieldCodes
    {
        public static string InvoiceNumber = "numFactura";
        public static string ExpeditionDate = "fechasExpedicion";
        public static string IssuerName = "razonSocialEmisor";
        public static string ReceiverName = "razonSocialReceptor";
        public static string IssuerId = "nifEmisor";
        public static string ReceiverId = "nifReceptor";
        public static string IssuerAddress = "domicilioEmisor";
        public static string ReceiverAddress = "domicilioReceptor";
        public static string IssueDate = "fechaPrestacionServicio";
        public static string TaxValue = "baseImponible";
        public static string OperationDescription = "descoperaciones";
        public static string TipoImpositivo = "tipoImpositivo";
        public static string CuotaTributaria = "cuotaTributaria";
        public static string AccountingDate = "FContable";
    }

    public class ClosureService : IClosureService
    {
        public static string FiscalClosureTypeCode = "clo";

        public IRepository<Folder> FolderRepository { get; set; }

        public IRepositoryService RepositoryService { get; set; }
        public IDocumentService DocumentService { get; set; }
        public IFolderService FolderService { get; set; }
        public IContentService ContentsService { get; set; }
        public IWorkflowService WorkflowService { get; set; }

        public void Initialize()
        {
        }

        public string GenerateFiscalClosureString(FiscalClosure fiscalClosure)
        {
            var sb = new StringBuilder();

            sb.Append(fiscalClosure.ToString());

            var serializer = new XmlSerializer(typeof(FiscalClosure));

            using (var writerToString = XmlWriter.Create(sb))
            {
                serializer.Serialize(writerToString, fiscalClosure);
            }

            return sb.ToString();
        }

        public FileStream GenerateFiscalClosureXml(FiscalClosure fiscalClosure, string fileName)
        {
            var serializer = new XmlSerializer(typeof(FiscalClosure));

            var repository = RepositoryService.GetRepository(DocumentModule.DocumentRepository);
            var rootPath = repository.RootPath;

            var file = new FileStream(Path.Combine(rootPath, fileName), FileMode.Create);

            using (var writerToFile = XmlWriter.Create(file, new XmlWriterSettings { Indent = true }))
            {
                serializer.Serialize(writerToFile, fiscalClosure);
            }

            file.Close();

            return file;
        }

        public FiscalClosure GenerateFiscalClosure(IList<Folder> folders)
        {
            var fiscalClosure = new FiscalClosure
            {
                Info = new FiscalClosureInfo
                {
                    ClosureDate = DateTime.Now,
                    Folders = new string[folders.Count]
                },
                Invoices = new Invoice[0]
            };

            foreach (var folder in folders)
            {
                AddFoldersAndDocumentsToXml(fiscalClosure, folder);
            }

            return fiscalClosure;
        }

        public bool FiscalClosure(IList<Folder> folders, User user, string pathCertificate, string privateKey, string description, out string message, out Document fiscalClosureXml)
        {
            fiscalClosureXml = null;
            message = "CreateFiscalClosure";

            var stateName = DocumentSettings.Current.FiscalClosureDocumentStateName;
            var documentTransitionName = DocumentSettings.Current.FiscalClosureDocumentTransitionName;

            // Se comprueba que se van a poder cerrar todas las carpetas
            if (folders.Any(folder => !CanCloseFolder(folder, stateName)))
            {
                message = "NotAllFoldersCanBeClosed";

                return false;
            }

            foreach (var folder in folders)
            {
                CloseAllFoldersAndDocuments(folder, new UserPrincipal(user), documentTransitionName);
            }

            var guid = Guid.NewGuid();

            var filePath = string.Format("{0}{1}", guid, ".xml");
            var fileSignedPath = string.Format("{0}_signed{1}", guid, ".xml");

            var fiscalClosure = GenerateFiscalClosure(folders);

            var documentType = DocumentService.GetDocumentType(FiscalClosureTypeCode);

            if (documentType == null)
            {
                message = "NotFiscalClosureDocumentType";
                return false;
            }

            var documentFolder = documentType.DefaultFolder;

            var documentCode = DocumentService.GenerateDocumentCode(documentType, documentFolder);

            // TODO :: No me gusta aquí ¿dónde narices lo ponemos?
            var descriptionText = GetDescription(pathCertificate, privateKey, "Prueba", folders);
            
            var titleText = GetFiscalClosureTitle(folders, null, null);

            fiscalClosureXml = new Document
            {
                Author = user.UserName,
                Code = documentCode,
                Description = new CultureString(CultureInfo.CurrentUICulture.Name, descriptionText),
                EntityType = documentType,
                Folder = documentFolder,
                Title = titleText,
                VersionDetail = string.Empty,
                VersionSerieId = Guid.NewGuid(),
                IsActiveVersion = true,
                VersionLabel = "1.0",
                IsRecord = true,
            };

            var file = new Core.Contents.File
            {
                Code = documentCode + "_closure",
                MimeType = MimeHelper.MimeType(fileSignedPath),
                Path = fileSignedPath,
                Name = fileSignedPath,
                RepositoryName = DocumentModule.DocumentRepository
            };

            GenerateFiscalClosureXml(fiscalClosure, filePath);

            var repository = RepositoryService.GetRepository(DocumentModule.DocumentRepository);

            var reader = XmlReader.Create(new FileStream(Path.Combine(repository.RootPath, filePath), FileMode.Open, FileAccess.Read));

            var fileStreamSigned = new FileStream(Path.Combine(repository.RootPath, fileSignedPath), FileMode.Create, FileAccess.Write);

            var writer = XmlWriter.Create(fileStreamSigned, new XmlWriterSettings { Indent = true });

            CryptoUtils.SignXmlFile(pathCertificate, privateKey, reader, writer);

            fileStreamSigned.Close();

            writer.Close();
            reader.Close();

            // Tamaño del fichero
            file.Size = new FileInfo(Path.Combine(repository.RootPath, fileSignedPath)).Length;

            fiscalClosureXml.MainFile = file;

            ContentsService.SaveFile(fiscalClosureXml.MainFile);

            var workflowState = WorkflowService.GetAllPossibleInitialStates(fiscalClosureXml)[0];

            fiscalClosureXml.WorkflowState = workflowState.StateName;
            fiscalClosureXml.WorkflowStateDate = DateTime.Now.ToUniversalTime();

            // Actualizar metadatos de captura
            this.DocumentService.SetCaptureValues(fiscalClosureXml, "FiscalClosure", "abox Fiscal Closure");
            this.DocumentService.SetRegistryCaptureValues(fiscalClosureXml, "FiscalClosure", fiscalClosureXml.Code);

            DocumentService.SaveDocument(fiscalClosureXml,false);

            return true;
        }

        /// <summary>
        /// Determina si la carpeta puede ser cerrada. Esto valida que ella y todos sus documentos y
        /// subcarpetas cumplen las condiciones para ser cerradas.
        /// </summary>
        /// <param name="folder">Carpeta que se quiere analizar si se puede cerrar</param>
        /// <param name="stateName">Estado en el que deben estar los documentos para ser cerrada la carpeta.</param>
        /// <returns>Devuelve true si la carpeta se puede cerrar.</returns>
        public bool CanCloseFolder(Folder folder, string stateName)
        {
            // Si no tiene ni Documentos ni Carpetas no se puede cerrar.
            if (!folder.AllChildren.Any())
            {
                return false;
            }

            Func<Document, bool> cond =
                d => d.WorkflowState.ToLowerInvariant() == stateName.ToLowerInvariant();

            return folder.Documents.Where(cond).Count() == folder.Documents.Count();
        }

        public IList<Folder> FindNotPossibleFiscalClosureFolders(string stateName)
        {
            var result = new List<Folder>();

            var allFolders = this.FolderRepository.FindAll();

            var closedFolders = from folder in allFolders where folder.IsClosed select folder;
            var openFolders = from folder in allFolders where !folder.IsClosed select folder;

            var foldersWithDocumentsNotInCorrectState = openFolders.ToList().Where(f => !this.CanCloseFolder(f, stateName));

            var excludedFolders = new List<Folder>();

            excludedFolders.AddRange(closedFolders);
            excludedFolders.AddRange(foldersWithDocumentsNotInCorrectState);

            foreach (var folder in excludedFolders)
            {
                var resultp = this.FolderService.CalculateAllParentFolders(folder);

                result.AddRange(resultp.Except(result));
            }

            result.AddRange(excludedFolders);

            return result.ToList();
        }

        private static void AddFoldersAndDocumentsToXml(FiscalClosure fiscalClosure, Folder folder)
        {
            //Redimensionamos el array de carpetas
            var arrayFoldersCopy = fiscalClosure.Info.Folders;

            fiscalClosure.Info.Folders = new string[fiscalClosure.Info.Folders.Length + 1];

            Array.Copy(arrayFoldersCopy, fiscalClosure.Info.Folders, arrayFoldersCopy.Length);

            fiscalClosure.Info.Folders.SetValue(folder.Name, arrayFoldersCopy.Length - 1);

            //Redimensionamos el array de documentos
            var documentIndex = fiscalClosure.Invoices.Length;

            var arrayDocumentTamaño = fiscalClosure.Invoices.Length + folder.Documents.Count;

            var arrayDocumentCopy = fiscalClosure.Invoices;

            fiscalClosure.Invoices = new Invoice[arrayDocumentTamaño];

            Array.Copy(arrayDocumentCopy, fiscalClosure.Invoices, arrayDocumentCopy.Length);

            foreach (var document in folder.Documents)
            {
                var invoice = new Invoice
                {
                    Title = document.Title.SingleString,
                    Code = document.Code,
                    DocumentId = document.Id.ToString(),
                    Hash = document.MainFile.Hash,
                    FiscalData = CreateFiscalData(document)
                };

                if (HttpContext.Current != null)
                {
                    var url = BaseUrlHelper.GetBaseUrl(HttpContext.Current);

                    invoice.Link = string.Format("{0}/Document/Documents/Show/{1}", url, document.Id.ToString());
                }

                fiscalClosure.Invoices.SetValue(invoice, documentIndex);

                documentIndex++;
            }

            foreach (var child in folder.AllChildren)
            {
                if (child.GetType() == typeof(Folder))
                {
                    AddFoldersAndDocumentsToXml(fiscalClosure, (Folder)child);
                }
            }
        }

        private static FiscalData CreateFiscalData(Document document)
        {
            var fiscalData = new FiscalData
            {
                InvoiceNumber = document.GetFieldValue(InvoiceFieldCodes.InvoiceNumber) == null ? string.Empty : document.GetFieldValue(InvoiceFieldCodes.InvoiceNumber).Value,
                IssuerName = document.GetFieldValue(InvoiceFieldCodes.IssuerName) == null ? string.Empty : document.GetFieldValue(InvoiceFieldCodes.IssuerName).Value,
                ReceiverName = document.GetFieldValue(InvoiceFieldCodes.ReceiverName) == null ? string.Empty : document.GetFieldValue(InvoiceFieldCodes.ReceiverName).Value,
                IssuerId = document.GetFieldValue(InvoiceFieldCodes.IssuerId) == null ? string.Empty : document.GetFieldValue(InvoiceFieldCodes.IssuerId).Value,
                ReceiverId = document.GetFieldValue(InvoiceFieldCodes.ReceiverId) == null ? string.Empty : document.GetFieldValue(InvoiceFieldCodes.ReceiverId).Value,
                IssuerAddress = document.GetFieldValue(InvoiceFieldCodes.IssuerAddress) == null ? string.Empty : document.GetFieldValue(InvoiceFieldCodes.IssuerAddress).Value,
                ReceiverAddress = document.GetFieldValue(InvoiceFieldCodes.ReceiverAddress) == null ? string.Empty : document.GetFieldValue(InvoiceFieldCodes.ReceiverAddress).Value,
                OperationDescription = document.GetFieldValue(InvoiceFieldCodes.OperationDescription) == null ? string.Empty : document.GetFieldValue(InvoiceFieldCodes.OperationDescription).Value,
                TipoImpositivo = document.GetFieldValue(InvoiceFieldCodes.TipoImpositivo) == null ? string.Empty : document.GetFieldValue(InvoiceFieldCodes.TipoImpositivo).Value
            };

            DateTime expeditionDate;
            if (document.GetFieldValue(InvoiceFieldCodes.ExpeditionDate) != null && DateTime.TryParse(document.GetFieldValue(InvoiceFieldCodes.ExpeditionDate).Value, out expeditionDate))
            {
                fiscalData.ExpeditionDate = expeditionDate;
            }

            DateTime issueDate;
            if (document.GetFieldValue(InvoiceFieldCodes.IssueDate) != null && DateTime.TryParse(document.GetFieldValue(InvoiceFieldCodes.IssueDate).Value, out issueDate))
            {
                fiscalData.IssueDate = issueDate;
            }

            DateTime accountingDate;
            if (document.GetFieldValue(InvoiceFieldCodes.AccountingDate) != null && DateTime.TryParse(document.GetFieldValue(InvoiceFieldCodes.AccountingDate).Value, out accountingDate))
            {
                fiscalData.AccountingDate = accountingDate;
            }

            decimal taxValue;
            if (document.GetFieldValue(InvoiceFieldCodes.TaxValue) != null && decimal.TryParse(document.GetFieldValue(InvoiceFieldCodes.TaxValue).Value, out taxValue))
            {
                fiscalData.TaxBase = taxValue;
            }

            decimal cuotaTributaria;
            if (document.GetFieldValue(InvoiceFieldCodes.CuotaTributaria) != null && decimal.TryParse(document.GetFieldValue(InvoiceFieldCodes.CuotaTributaria).Value, out cuotaTributaria))
            {
                fiscalData.CuotaTributaria = cuotaTributaria;
            }

            return fiscalData;
        }

        private static CultureString GetFiscalClosureTitle(IList<Folder> folders, DateTime? init, DateTime? end)
        {
            foreach (var folder in folders)
            {
                foreach (var child in folder.AllChildren)
                {
                    if (child.GetType() == typeof (Folder))
                    {
                        var folderList = new List<Folder> {(Folder) child};

                        GetFiscalClosureTitle(folderList, init, end);
                    }
                    else
                    {
                        if (child.GetType() == typeof (Document))
                        {
                            var document = child as Document;

                            if (document != null)
                            {
                                if (init == null || document.DateCreated < init)
                                {
                                    init = document.DateCreated;
                                }

                                if (end == null || document.DateCreated > end)
                                {
                                    end = document.DateCreated;
                                }
                            }
                        }
                    }
                }
            }

            return new CultureString(CultureInfo.CurrentUICulture.Name, string.Format("Cierre fiscal {0}/{1:D2} - {2}/{3:D2}", ((DateTime)init).Year, ((DateTime)init).Month,((DateTime)end).Year, ((DateTime)end).Month));
        }



        private void CloseAllFoldersAndDocuments(Folder folder, IPrincipal user, string transitionName)
        {
            this.FolderService.CloseFolder(folder);

            foreach (var child in folder.AllChildren)
            {
                if (child.GetType() == typeof(Folder))
                {
                    CloseAllFoldersAndDocuments((Folder)child, user, transitionName);
                }
                else
                {
                    if (child.GetType() == typeof(Document))
                    {
                        var document = child as Document;

                        if (document != null)
                        {
                            WorkflowService.ExecuteWorkflow(document, new WorkflowContextBase(document.WorkflowState, transitionName, user));

                            DocumentService.DocumentToRecord(document);
                        }
                    }
                }
            }
        }

        private static string GetDescription(string pathCertificate, string certificateKey, string description, IEnumerable<Folder> folders)
        {
            var cert = new X509Certificate2(pathCertificate, certificateKey, X509KeyStorageFlags.MachineKeySet);

            var certText = cert.GetNameInfo(X509NameType.SimpleName, false) + " (" + cert.SubjectName.Name + ")";

            var sb = new StringBuilder();

            sb.AppendFormat("Fecha de cierre: {0}<br/>", DateTime.Now.ToLongDateString());
            sb.AppendFormat("Firma digital: {0}<br/>", certText);
            sb.AppendFormat("Descripción: {0}<br/>", description);

            sb.Append("<br/>Carpetas seleccionadas:<br/>");

            foreach (var folder in folders)
            {
                sb.AppendFormat("{0} - {1}<br/>", folder.Code, folder.Name);
            }

            return sb.ToString();
        }
    }
}
