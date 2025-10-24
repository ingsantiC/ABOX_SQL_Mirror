

namespace Adapting.Document.Services.PdfGenerators
{
    using System.Linq;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Web.Extensions;
    using Network.Services.PdfGenerators;
    using iTextSharp.text;
    using iTextSharp.text.pdf;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading;
    using Adapting.Core.Metadata;
    using Newtonsoft.Json.Linq;

    public class PdfDocumentGenerator : PdfBaseGenerator
    {
        public Domain.Document Document { get; private set; }

        public IDocumentService DocumentService { get; private set; }

        public PdfDocumentGenerator(IDocumentService documentService, Domain.Document document, Controller controller) : base (controller)
        {
            Document = document;
            DocumentService = documentService;

            PdfByteArray = BuildPdf();
        }


        public override void DrawPdf(Document doc)
        {
            //ajustes por nueva libreria
            var fontH1 = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD);
            var font10 = new Font(Font.FontFamily.HELVETICA, 10);
            var font10Bold = new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD);
            var fontHeader = new Font(Font.FontFamily.HELVETICA, 13, Font.BOLD);

            // Cabecera
            var header = new Paragraph(Document.Title.SingleString, fontHeader);
            header.Alignment = Element.ALIGN_CENTER;
            doc.Add(header);
            doc.Add(new Paragraph("\n"));

            // Datos básicos representados en una lista
            #region List Basic Data
            #endregion

            // Datos básicos representados en una tabla
            var table = new PdfPTable(2) { HorizontalAlignment = Element.ALIGN_LEFT };
            
            table.AddCell(new Phrase(Controller.Resource("Document, Code"), font10));
            table.AddCell(new Phrase(Document.Code, font10Bold));
            table.AddCell(new Phrase(Controller.Resource("Document, Version"), font10));
            table.AddCell(new Phrase(Document.VersionLabel, font10));
            table.AddCell(new Phrase(Controller.Resource("Core, State"), font10));
            table.AddCell(new Phrase(Controller.Resource("Workflow, " + Document.WorkflowState).SanitizeWorkflow(), font10));
            table.AddCell(new Phrase(Controller.Resource("Core, DateCreated"), font10));
            table.AddCell(new Phrase(Document.DateCreated.ToLocalTime().ToString(), font10));
            table.AddCell(new Phrase(Controller.Resource("Core, DateModified"), font10));
            table.AddCell(new Phrase(Document.DateModified.ToLocalTime().ToString(), font10));
            table.AddCell(new Phrase(Controller.Resource("Document, DocumentType"), font10));
            table.AddCell(new Phrase(Document.EntityType.Name.SingleString, font10));
            table.AddCell(new Phrase(Controller.Resource("Document, Author"), font10));
            table.AddCell(new Phrase(Document.Author, font10));
            table.AddCell(new Phrase(Controller.Resource("Document, Folder"), font10));
            table.AddCell(new Phrase(Document.Folder.Name, font10));

            if (Document.Keywords != null && Document.Keywords.Count > 0)
            {
                table.AddCell(new Phrase(Controller.Resource("Document, Keywords"), font10));
                table.AddCell(new Phrase(Document.Keywords.ToStringList(x => x.Name), font10));
            }                        
            
            if (!string.IsNullOrEmpty(Document.Description.SingleString))
            {
                table.AddCell(new Phrase(Controller.Resource("Core, Description"), font10));
                table.AddCell(new Phrase(Document.Description.SingleString.Sanitize(), font10));
            }
            
            if (Document.MainFile != null)
            {
                table.AddCell(new Phrase(Controller.Resource("Document, Mainfile"), font10));
                table.AddCell(new Phrase(Document.MainFile.Name, font10));
            }

            doc.Add(table);

            doc.Add(new Paragraph("\n"));
            
            // Metadatos
            if (Document.FieldValues != null && Document.FieldValues.Count > 0)
            {
                HtmlHelper helper = null;

                try
                {
                    helper = GetNewHtmlHelper(Controller.ControllerContext);
                }
                catch (Exception)
                {
                    //Código para capturar excepción
                }

                    foreach (var schema in Document.Schemas.OrderBy(x => x.Position))
                {
                    var fieldsWithFeatured = schema.Fields.Where(x => x.Featured).ToList();
                    if (!fieldsWithFeatured.Any())
                    {
                        continue;
                    }
                    var metadataTable = new PdfPTable(2) { HorizontalAlignment = Element.ALIGN_LEFT };
                    var headerTable = new PdfPCell(new Phrase(schema.Name.SingleString, font10Bold)) { Colspan = 2 };
                    headerTable.BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0);
                    metadataTable.AddCell(headerTable);

                    foreach (var fieldValue in Document.FieldValues.Where(f=> fieldsWithFeatured.Any(f2=> f.Field.Id == f2.Id)).OrderBy(x => x.Field.Position))
                    {
                        string value = "";

                        try
                        {
                            value = fieldValue.Field.StringValue(helper, string.IsNullOrEmpty(fieldValue.Value) ? string.Empty : fieldValue.Value, Document);
                        }
                        catch (Exception)
                        {
                            value = fieldValue.Field.GetFieldRawValue(string.IsNullOrEmpty(fieldValue.Value) ? string.Empty : fieldValue.Value, Document);
                        }

                        metadataTable.AddCell(new Phrase(fieldValue.Field.Name.SingleString, font10));
                        if (string.IsNullOrEmpty(value))
                        {
                            metadataTable.AddCell(new Phrase(value, font10));
                            continue;
                        }

                        metadataTable.AddCell(new Phrase(value, font10));

                    }
                    doc.Add(metadataTable);

                    doc.Add(new Paragraph("\n"));
                }

                
            }

            // Anexos
            var annexesTable = new PdfPTable(2) { HorizontalAlignment = Element.ALIGN_LEFT };            

            if (Document.Files != null && Document.Files.Count > 0)
            {
                var annexesHeader = new PdfPCell(new Phrase("Ficheros anexos", fontH1));
                annexesHeader.Colspan = 2;
                annexesHeader.BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0);
                annexesTable.AddCell(annexesHeader);

                foreach (var annex in Document.Files)
                {
                    annexesTable.AddCell(new Phrase(annex.DateModified.ToLocalTime().ToString(), font10));
                    annexesTable.AddCell(new Phrase(annex.Name, font10));
                }

                doc.Add(annexesTable);

                doc.Add(new Paragraph("\n"));
            }

            // Relaciones
            var relationsTable = new PdfPTable(1) { HorizontalAlignment = Element.ALIGN_LEFT };            

            var relations = DocumentService.GetRelatedDocuments(Document);

            if (relations != null && relations.Count > 0)
            {
                var relationHeader = new PdfPCell(new Phrase("Documentos relacionados", fontH1));                
                relationHeader.BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0);
                relationsTable.AddCell(relationHeader);

                foreach (var relation in relations)
                {
                    relationsTable.AddCell(new Phrase(string.Format("{0} [{1}]",relation.Title.SingleString,relation.Code), font10));
                }

                doc.Add(relationsTable);

                doc.Add(new Paragraph("\n"));
            }

            

            // Versiones
            var versionsTable = new PdfPTable(2) { HorizontalAlignment = Element.ALIGN_LEFT };
            
            var versions = DocumentService.GetVersionDocuments(Document.VersionSerieId);

            if (versions != null && versions.Count() > 0)
            {
                var versionHeader = new PdfPCell( new Phrase("Versiones del documento", fontH1));
                versionHeader.Colspan = 2;
                versionHeader.BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0);
                versionsTable.AddCell(versionHeader);

                foreach (var version in versions)
                {
                    versionsTable.AddCell(new Phrase(version.VersionLabel, font10));
                    versionsTable.AddCell(new Phrase(version.Title.SingleString, font10));
                }

                doc.Add(versionsTable);
                doc.Add(new Paragraph("\n"));
            }

            //Comentarios
            var commentTable = new PdfPTable(2) {HorizontalAlignment = Element.ALIGN_LEFT};
            if (Document.Comments.Any())
            {
                var commentHeader = new PdfPCell(new Phrase("Comentarios del documento", fontH1));
                commentHeader.Colspan = 2;
                commentHeader.BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0);
                commentTable.AddCell(commentHeader);

                foreach (var comment in Document.Comments)
                {
                    commentTable.AddCell(new Phrase(string.Format("{0} ({1})",comment.UserName,comment.Date), font10));
                    commentTable.AddCell(new Phrase(string.Format("{0}",comment.Text), font10));
                }
                doc.Add(commentTable);
            }
        }

       protected HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }
    }
}
