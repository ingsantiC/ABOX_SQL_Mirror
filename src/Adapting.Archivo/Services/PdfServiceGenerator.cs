using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Adapting.Core.Membership;
using Adapting.Core.Web.Extensions;
using Adapting.Network.Services.PdfGenerators;
using Microsoft.Practices.ServiceLocation;
using iTextSharp.text.pdf;


namespace Adapting.Archivo.Services
{
 
    using iTextSharp.text;
    using Common.Util;
    using Domain;
    using Adapting.Core.Contents;
    using Adapting.Core.Application;
    using Adapting.Network.Web.Helpers.Parsers;
    using System.Web;

    public class PdfServiceGenerator : PdfBaseGenerator
    {
        public Service Service { get; set; }
        public IServiceService ServiceService { get; set; }
        public IUserService UserService { get; set; }
        readonly IArchivoService ArchivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
        readonly IAuditService AuditService = ServiceLocator.Current.GetInstance<IAuditService>();
        readonly IContentService ContentService = ServiceLocator.Current.GetInstance<IContentService>();

        public PdfServiceGenerator(IServiceService serviceService, Service service,Controller controller) : base(controller)
        {
            Service = service;
            ServiceService = serviceService;
            PdfByteArray = BuildPdf();
        }


        public override void DrawPdf(Document document)
        {
            UserService = ServiceLocator.Current.GetInstance<IUserService>();
            #region Fuentes
            //ajustes por nueva libreria
            var fontH1 = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD);
            var font10 = new Font(Font.FontFamily.HELVETICA, 10);
            var font8 = new Font(Font.FontFamily.HELVETICA, 8);
            var fontHeader = new Font(Font.FontFamily.HELVETICA, 13, Font.BOLD);
            var fontT = new Font(Font.FontFamily.HELVETICA, 8, Font.BOLD); 
            #endregion

            // Cabecera
            #region Header
            var header = new Paragraph(Service.Name, fontHeader) { Alignment = Element.ALIGN_CENTER };
            document.Add(header);
            document.Add(new Paragraph("\n")); 
            #endregion

            
            // Datos básicos representados en una tabla
            #region TabBasicsData
            var table = new PdfPTable(2) { HorizontalAlignment = Element.ALIGN_JUSTIFIED, WidthPercentage = 90};
            var basicsHeader = new PdfPCell(new Phrase("Datos básicos", fontH1))
            {
                Colspan = 2,
                BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0)
            };
            table.AddCell(basicsHeader);

            table.AddCell(new Phrase(Controller.Resource("Archivo, Code"), font10));
            table.AddCell(new Phrase(Service.Code, font10));
            table.AddCell(new Phrase(Controller.Resource("Document, DocumentType"), font10));
            table.AddCell(new Phrase(Service.EntityType.Name.SingleString, font10));
            table.AddCell(new Phrase(Controller.Resource("Core, State"), font10));
            table.AddCell(new Phrase(Controller.Resource("Workflow, " + Service.WorkflowState).SanitizeWorkflow(), font10));
            table.AddCell(new Phrase(Controller.Resource("Document, Author"), font10));
            table.AddCell(new Phrase(Service.Autor, font10));
            table.AddCell(new Phrase(Controller.Resource("Core, DateCreated"), font10));
            table.AddCell(new Phrase(Service.DateCreated.ToLocalTime().ToString(CultureInfo.InvariantCulture), font10));
            table.AddCell(new Phrase(Controller.Resource("Core, DateModified"), font10));
            table.AddCell(new Phrase(Service.DateModified.ToLocalTime().ToString(CultureInfo.InvariantCulture), font10));
            if (Service.Keywords != null && Service.Keywords.Count > 0)
            {
                table.AddCell(new Phrase(Controller.Resource("Document, Keywords"), font10));
                table.AddCell(new Phrase(Service.Keywords.ToStringList(x => x.Name), font10));
            }
            document.Add(table);
            document.Add(new Paragraph("\n"));
            #endregion
            
            // Metadatos
            #region TabMetadata
            if (Service.FieldValues != null && Service.FieldValues.Count > 0)
            {
                var metadataTable = new PdfPTable(2) { HorizontalAlignment = Element.ALIGN_CENTER, WidthPercentage = 90};

                var metadataHeader = new PdfPCell(new Phrase("Metadatos", fontH1))
                {
                    Colspan = 2,
                    BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0)
                };
                metadataTable.AddCell(metadataHeader);

                foreach (var fieldValue in Service.FieldValues)
                {
                    var valor = fieldValue.Value;
                    if (!string.IsNullOrEmpty(valor))
                    {
                        metadataTable.AddCell(new Phrase(fieldValue.Field.Name.SingleString, font10));
                        if(fieldValue.Field.Type.Equals("User"))
                        {
                            var user = UserService.GetUser(new Guid(valor));
                            if(user != null) metadataTable.AddCell(new Phrase(user.FullName, font10));
                        }
                        else
                        {
                            if(fieldValue.Field.Type.Equals("RoleLink"))
                            {
                                var nombres = "";
                                var rolesRecibe = fieldValue.Value.Split(',');
                                foreach (string[] split in rolesRecibe.Select(s=>s.Split('_')))
                                {
                                    switch (split.First())
                                    {
                                        case "r":
                                            var role = UserService.GetRole(new Guid(split[1]));
                                            if (role != null) nombres = nombres + role.Name + "\n";
                                            break;
                                        case "o":
                                            var org = UserService.GetOrganization(new Guid(split[1]));
                                            if (org != null) nombres = nombres + org.Name + "\n";
                                            break;
                                        case "u":
                                            var us = UserService.GetUser(new Guid(split[1]));
                                            if (us != null) nombres = nombres + us.FullName + "\n";
                                            break;
                                    }
                                    
                                }
                                if (!nombres.IsNullOrEmpty()) metadataTable.AddCell(new Phrase(nombres, font10));
                            }
                            else
                            {
                                metadataTable.AddCell(new Phrase(fieldValue.Value, font10));
                            }
                        }
                        
                       
                    }
                }
                document.Add(metadataTable);

                document.Add(new Paragraph("\n"));
            } 
            #endregion
            
            //Documentos
            #region TabDocument
            var documentTable = new PdfPTable(8) { HorizontalAlignment = Element.ALIGN_CENTER, WidthPercentage = 90};
            var documents = ServiceService.GetDocumentsInService(Service).OrderBy("Code").ToList(); ;
            if (documents.Count > 0)
            {
                var documentHeader = new PdfPCell(new Phrase("Documentos", fontH1))
                    {
                        Colspan = 8,
                        BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0)
                    };
                documentTable.AddCell(documentHeader);

                documentTable.AddCell(new Phrase(Controller.Resource("Document, Title"), fontT));
                documentTable.AddCell(new Phrase(Controller.Resource("Document, Code"), fontT));
                documentTable.AddCell(new Phrase(Controller.Resource("Document, DocumentType"), fontT));
                documentTable.AddCell(new Phrase(Controller.Resource("Document, Folder"), fontT));
                documentTable.AddCell(new Phrase(Controller.Resource("Archivo, EntidadProductora"), fontT));
                //Estado del workflow
                documentTable.AddCell(new Phrase(Controller.Resource("Core, State"), fontT));
                documentTable.AddCell(new Phrase(Controller.Resource("Core, DateCreated"), fontT));
                //Estado del documento en el servicio
                documentTable.AddCell(new Phrase(Controller.Resource("Core, State"), fontT));

                foreach (var doc in documents)
                {
                    documentTable.AddCell(new Phrase(doc.Title.SingleString, font8));
                    documentTable.AddCell(new Phrase(doc.Code, font8));
                    documentTable.AddCell(new Phrase(doc.EntityType.Name.SingleString, font8));
                    documentTable.AddCell(new Phrase(doc.Parent.Name, font8));
                    documentTable.AddCell(new Phrase(ArchivoService.GetOrganizationName(doc), font8));
                    documentTable.AddCell(new Phrase(("Workflow, " + doc.WorkflowState).SanitizeWorkflow(), font8));
                    documentTable.AddCell(new Phrase(doc.DateModified.ToLocalTime().ToString(CultureInfo.InvariantCulture), font8));
                    documentTable.AddCell(new Phrase(ServiceService.GetServiceDocumentState(Service, doc.Id).State, font8));
                }
            }
            document.Add(documentTable);
            document.Add(new Paragraph("\n"));
            
            #endregion

            //Contenedores
            #region TabContainers
            var containerTable = new PdfPTable(new float[]{40, 16, 13, 13, 18}) { HorizontalAlignment = Element.ALIGN_CENTER, WidthPercentage = 90};
            var containers = ServiceService.GetContainersInService(Service).OrderBy("Code").ToList();
            if (containers.Count > 0)
            {
                var containerHeader = new PdfPCell(new Phrase("Contenedores (" + containers.Count + ")", fontH1))
                {
                    Colspan = 5,
                    BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0)
                };
                containerTable.AddCell(containerHeader);
                containerTable.AddCell(new Phrase(Controller.Resource("Document, Title"), fontT));
                containerTable.AddCell(new Phrase(Controller.Resource("Document, Code"), fontT));
                containerTable.AddCell(new Phrase(Controller.Resource("Core, EntityType"), fontT));
                containerTable.AddCell(new Phrase(Controller.Resource("Core, State"), fontT));
                containerTable.AddCell(new Phrase(Controller.Resource("Core, DateCreated"), fontT));

                foreach (var cont in containers)
                {
                    containerTable.AddCell(new Phrase(cont.Title.SingleString, font8));
                    containerTable.AddCell(new Phrase(cont.Code, font8));
                    containerTable.AddCell(new Phrase(cont.EntityType.Name.SingleString, font8));
                    containerTable.AddCell(new Phrase(ServiceService.GetServiceContainerState(Service, cont.Id).State, font8));
                    containerTable.AddCell(new Phrase(cont.DateModified.ToLocalTime().ToString(CultureInfo.InvariantCulture), font8));
                }
            }
            document.Add(containerTable);
            document.Add(new Paragraph("\n"));
            
            #endregion
            base.DrawPdf(document);
        }

        public void DrawHeader(Document doc, PdfWriter writer, StaticContent staticContent)
        {
            //ajuste por libreria nueva
            PdfContentByte cb = writer.DirectContent;
            var header = new Phrase(staticContent.Name, new Font(Font.FontFamily.HELVETICA, 13, Font.BOLD));
            ColumnText.ShowTextAligned(cb, Element.ALIGN_CENTER, header, (doc.Right - doc.Left) / 2 + doc.LeftMargin, doc.Top + 10, 0);
        }
        public void DrawPdfGenetator(Document doc, StaticContent staticContent, bool isContainer)
        {
            //ajustes por nueva libreria
            var font10 = new Font(Font.FontFamily.HELVETICA, 10);
            var font10Bold = new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD);
            var fontHeader = new Font(Font.FontFamily.HELVETICA, 13, Font.BOLD);
            var contentStats = ContentService.GetContentLogs(staticContent);
            if (contentStats.Any())
            {
                PdfPTable tableStats;
                if (isContainer)
                {
                    tableStats = new PdfPTable(new float[] { 40, 30, 30 }) { HorizontalAlignment = Element.ALIGN_LEFT };
                }
                else
                {
                    tableStats = new PdfPTable(new float[] { 40, 30, 30, 30 }) { HorizontalAlignment = Element.ALIGN_JUSTIFIED };
                }

                var headerStats = new Paragraph(Controller.Resource("Document, AccessLog"), fontHeader) { Alignment = Element.ALIGN_CENTER };
                doc.Add(headerStats);
                doc.Add(new Paragraph("\n"));
                tableStats.AddCell(new Phrase(Controller.Resource("Core, User"), font10Bold));
                tableStats.AddCell(new Phrase(Controller.Resource("Core, Date"), font10Bold));
                foreach (var contentStat in contentStats)
                {
                    tableStats.AddCell(new Phrase(contentStat.User == null ? "Anonymous" : contentStat.User.FullName, font10));
                    tableStats.AddCell(new Phrase(contentStat.Date.ToLocalTime().ToString(), font10));
                    tableStats.AddCell(new Phrase(contentStat.Ip, font10));
                }

                doc.Add(tableStats);
                doc.Add(new Paragraph("\n"));
            }

            var events = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == staticContent.Id).ToList();

            if (!isContainer)
            {
                var serviceDocumentState = ServiceService.FindAllDocumentsInService(staticContent as Service);
                events.AddRange(from state in serviceDocumentState
                                let logs = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == state.Id).ToList()
                                from eventLog in logs
                                select new EventLog()
                                {
                                    Action = eventLog.Action,
                                    Date = eventLog.Date,
                                    Description = eventLog.Description,
                                    Module = eventLog.Module,
                                    Parameters = eventLog.Parameters,
                                    TargetName = "Préstamo: " + state.Document.Code,
                                    UserName = eventLog.UserName
                                });

                var serviceContainerState = ServiceService.FindAllContainersInService(staticContent as Service);
                events.AddRange(from state in serviceContainerState
                                let logs = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == state.Id).ToList()
                                from eventLog in logs
                                select new EventLog()
                                {
                                    Action = eventLog.Action,
                                    Date = eventLog.Date,
                                    Description = eventLog.Description,
                                    Module = eventLog.Module,
                                    Parameters = eventLog.Parameters,
                                    TargetName = "Préstamo: " + state.Container.Code,
                                    UserName = eventLog.UserName
                                });
            }
            else
            {
                var serviceContainerState = ServiceService.FindAllServiceContainerState(staticContent as Container);
                events.AddRange(from state in serviceContainerState
                                let logs = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == state.Id).ToList()
                                from eventLog in logs
                                select new EventLog()
                                {
                                    Action = eventLog.Action,
                                    Date = eventLog.Date,
                                    Description = eventLog.Description,
                                    Module = eventLog.Module,
                                    Parameters = eventLog.Parameters,
                                    TargetName = "Préstamo: " + state.Service.Code,
                                    UserName = eventLog.UserName
                                });
            }
            /*
             * La asignación anterior es equivalente a la del método LoadFormModelData de ServiceHistoryController or ContainerHistoryController 
             * 
             */

            if (events.Count > 0)
            {
                foreach (var eventLog in events)
                {
                    // Cabecera
                    var header = new Paragraph(new EventLogParser().Parse(eventLog), fontHeader) { Alignment = Element.ALIGN_CENTER };
                    doc.Add(header);
                    doc.Add(new Paragraph("\n"));

                    var table = new PdfPTable(new float[] { 25, 75 }) { HorizontalAlignment = Element.ALIGN_LEFT };

                    table.AddCell(new Phrase(Controller.Resource("Core, ModifyBy"), font10Bold));
                    table.AddCell(new Phrase(eventLog.UserName, font10));

                    table.AddCell(new Phrase(Controller.Resource("Core, Date"), font10Bold));
                    table.AddCell(new Phrase(eventLog.Date.ToLocalTime().ToString(), font10));

                    table.AddCell(new Phrase(Controller.Resource("Core, Parameters"), font10Bold));
                    table.AddCell(
                        new Phrase(
                            HttpUtility.HtmlDecode(
                                new EventLogParser().ParseParams(eventLog).Replace("<br/>", "\n\n").Replace("&rarr;",
                                                                                                            "-->")).
                                StripHtml(), font10));

                    table.AddCell(new Phrase(Controller.Resource("Core, Description"), font10Bold));
                    table.AddCell(new Phrase(eventLog.Description, font10));
                    doc.Add(table);
                    doc.Add(new Paragraph("\n"));
                }
            }
            else
            {
                var empty = new Paragraph(Controller.Resource("Document, HistoricEmpty"), font10);
                doc.Add(empty);
            }
        }
    }
}
