using System.Threading;
using Adapting.Core.Metadata;
using FluentNHibernate.Conventions;

namespace Adapting.Document.Services.PdfGenerators
{
    using System.Linq;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Web.Extensions;
    using Domain;
    using Network.Services.PdfGenerators;
    using iTextSharp.text;
    using iTextSharp.text.pdf;
    using System;
    using System.Collections.Generic;
    using Microsoft.Practices.ServiceLocation;
    using Core.Web.Settings;
    using System.IO;

    public class PdfCaseFolderGenerator : PdfBaseGenerator
    {
        public CaseFolder CaseFolder { get; private set; }

        public IDocumentService DocumentService { get; private set; }

        public PdfCaseFolderGenerator(IDocumentService documentService, CaseFolder caseFolder, Controller controller) : base(controller)
        {
            CaseFolder = caseFolder;
            DocumentService = documentService;

            PdfByteArray = BuildPdf();
        }

       
        public override void DrawHeader(iTextSharp.text.Document doc,PdfWriter writer)
        {
            //ajuste por libreria nueva
            PdfContentByte cb = writer.DirectContent;
            var header = new Phrase(CaseFolder.Title.SingleString, new Font(Font.FontFamily.HELVETICA, 13, Font.BOLD));
            ColumnText.ShowTextAligned(cb, Element.ALIGN_CENTER, header, (doc.Right - doc.Left) / 2 + doc.LeftMargin, doc.Top + 10, 0);
        }
        
        public override void DrawPdf(iTextSharp.text.Document doc)
        {
            //ajuste por libreria nueva
            var fontH1 = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD);
            var font10 = new Font(Font.FontFamily.HELVETICA, 10);
            var font10Bold = new Font(Font.FontFamily.HELVETICA, 10,Font.BOLD);
            var font8 = new Font(Font.FontFamily.HELVETICA, 8);
            var font8Bold = new Font(Font.FontFamily.HELVETICA, 8, Font.BOLD);  

            // Datos básicos
            var table = new PdfPTable(2) { HorizontalAlignment = Element.ALIGN_LEFT };
            
            table.AddCell(new Phrase(Controller.Resource("Document, Code"), font10));
            table.AddCell(new Phrase(CaseFolder.Code, font10Bold));
            table.AddCell(new Phrase(Controller.Resource("Document, Title"), font10));
            table.AddCell(new Phrase(CaseFolder.Title.SingleString, font10));
            table.AddCell(new Phrase(Controller.Resource("Core, DateCreated"), font10));
            table.AddCell(new Phrase(CaseFolder.DateCreated.ToLocalTime().ToString(), font10));
            table.AddCell(new Phrase(Controller.Resource("Core, DateModified"), font10));
            table.AddCell(new Phrase(CaseFolder.DateModified.ToLocalTime().ToString(), font10));
            table.AddCell(new Phrase(Controller.Resource("Document, Author"), font10));
            table.AddCell(new Phrase(CaseFolder.Author, font10));
            table.AddCell(new Phrase(Controller.Resource("Document, CaseFolderType"), font10));
            table.AddCell(new Phrase(CaseFolder.EntityType.Name.SingleString, font10));
            table.AddCell(new Phrase(Controller.Resource("Document, ParentFolder"), font10));
            table.AddCell(new Phrase(CaseFolder.Parent.Code, font10));
            table.AddCell(new Phrase(Controller.Resource("Document, Keywords"), font10));
            table.AddCell(new Phrase(string.Join(",",CaseFolder.Keywords), font10));
            table.AddCell(new Phrase(Controller.Resource("Document, Completed"), font10));
            table.AddCell(new Phrase(CaseFolder.IsCompleted ? Controller.Resource("Core, Yes") : Controller.Resource("Core, No"), font10));
            table.AddCell(new Phrase(Controller.Resource("Workflow, Closed"), font10));
            table.AddCell(new Phrase(CaseFolder.IsClosed ? Controller.Resource("Core, Yes") : Controller.Resource("Core, No"), font10));
            table.AddCell(new Phrase(Controller.Resource("Workflow, Archive"), font10));
            table.AddCell(new Phrase(CaseFolder.IsArchived ? Controller.Resource("Core, Yes") : Controller.Resource("Core, No"), font10));
            table.AddCell(new Phrase(Controller.Resource("Document, DocsFree"), font10));
            table.AddCell(new Phrase(CaseFolderInformation(), font10));
            
            
            table.AddCell(new Phrase(Controller.Resource("Core, State"), font10));
            table.AddCell(new Phrase(Controller.Resource("Workflow, " + CaseFolder.WorkflowState).SanitizeWorkflow(), font10));
            
            if (CaseFolder.Description!=null)
            {
                table.AddCell(new Phrase(Controller.Resource("Core, Description"), font10));
                table.AddCell(new Phrase(CaseFolder.Description.SingleString.Sanitize(), font10));
            }

            doc.Add(table);

            doc.Add(new Paragraph("\n"));

            // Relaciones
            var relationsTable = new PdfPTable(1) { HorizontalAlignment = Element.ALIGN_LEFT };

            var relations = DocumentService.GetRelatedCaseFolders(CaseFolder);

            if (relations != null && relations.Count > 0)
            {
                var relationHeader = new PdfPCell(new Phrase("Expedientes relacionados", fontH1));
                relationHeader.BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0);
                relationsTable.AddCell(relationHeader);

                foreach (var relation in relations)
                {
                    relationsTable.AddCell(new Phrase(string.Format("{0} [{1}]", relation.Title.SingleString, relation.Code), font10));
                }

                doc.Add(relationsTable);

                doc.Add(new Paragraph("\n"));
            }

            //Comentarios
            var commentTable = new PdfPTable(2) { HorizontalAlignment = Element.ALIGN_LEFT };
            if (CaseFolder.Comments.Any())
            {
                var commentHeader = new PdfPCell(new Phrase("Comentarios del expediente", fontH1));
                commentHeader.Colspan = 2;
                commentHeader.BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0);
                commentTable.AddCell(commentHeader);

                foreach (var comment in CaseFolder.Comments)
                {
                    commentTable.AddCell(new Phrase(string.Format("{0} ({1})", comment.UserName, comment.Date), font10));
                    commentTable.AddCell(new Phrase(string.Format("{0}", comment.Text), font10));
                }
                doc.Add(commentTable);
                doc.Add(new Paragraph("\n"));
            }

            // Metadatos
            if (CaseFolder.FieldValues != null && CaseFolder.FieldValues.Count > 0)
            {
                AddSchemaToPdf(doc);
                doc.NewPage();
            }

            // Estructura del expediente
            var caseFolderType = (CaseFolderType) CaseFolder.EntityType;

            //DefMetadatos AGN
            const string isDigital = "Sop.Defecto.El";
            const string valDigital = "Sop.Defecto.TipoSopEl";
            const string isPaper = "Sop.Defecto.P";
            const string isOther = "Sop.Defecto.O";
            const string valOther = "Sop.Defecto.TipoSoporte";
            const string numFolios = "Sop.Defecto.NumFolios";
            const string numFoliosDefault = "autoNumberPages";

            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            if (customFieldService.ExistsField(isDigital) && customFieldService.ExistsField(isPaper) &&
                customFieldService.ExistsField(isOther))
            {

                var p = new Paragraph("Listado de documentos identificados con su formato", fontH1);
                doc.Add(p);
                doc.Add(new Paragraph("\n"));

                PdfPTable contentsTable = new PdfPTable(10);
                contentsTable.PaddingTop = 20f;
                contentsTable.WidthPercentage = 100;
                var colWidthPercentages = new[] { 10f, 26f, 10f, 5f, 10f, 10f, 5f, 8f, 8f, 8f };
                contentsTable.SetWidths(colWidthPercentages);  

                //Header
                var headerCell = new PdfPHeaderCell()
                {
                    Phrase = new Phrase(Controller.Resource("Document, DateCreated"), font8Bold),
                    BackgroundColor = new BaseColor(192, 192, 192),
                    Rowspan = 2,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE
                };
                contentsTable.AddCell(headerCell);

                headerCell.Phrase = new Phrase(Controller.Resource("Document, Title"), font8Bold);
                contentsTable.AddCell(headerCell);

                headerCell.Phrase = new Phrase(Controller.Resource("Document, Code"), font8Bold);
                contentsTable.AddCell(headerCell);

                headerCell.Phrase = new Phrase(Controller.Resource("Document, Version"), font8Bold);
                contentsTable.AddCell(headerCell);

                headerCell.Phrase = new Phrase(Controller.Resource("Document, DocumentType"), font8Bold);
                contentsTable.AddCell(headerCell);

                headerCell.Phrase = new Phrase(Controller.Resource("Document, ExpectDocument"), font8Bold);
                contentsTable.AddCell(headerCell);

                headerCell.Phrase = new Phrase("# Folios", font8Bold);
                contentsTable.AddCell(headerCell);

                headerCell.Phrase = new Phrase(Controller.Resource("Core, Format"), font8Bold);
                headerCell.Colspan = 3;
                headerCell.Rowspan = 1;
                contentsTable.AddCell(headerCell);

                headerCell.Phrase = new Phrase("Electronico", font8Bold);
                headerCell.Colspan = 1;
                headerCell.BackgroundColor = new BaseColor(224, 224, 224);
                contentsTable.AddCell(headerCell);

                headerCell.Phrase = new Phrase("Papel", font8Bold);
                contentsTable.AddCell(headerCell);

                headerCell.Phrase = new Phrase("Otro", font8Bold);
                contentsTable.AddCell(headerCell);

                var documentCell = new PdfPCell();
                documentCell.VerticalAlignment = Element.ALIGN_MIDDLE;


                var docs = CaseFolder.GetContents<Domain.Document>();

                var activedocs = docs.Where(x => x.IsActiveVersion && !x.IsRemoved);

                //Obtenemos los docmentos que estan dentro de un hueco para excluirlos
                var filledexpecteddocs = CaseFolder.CaseFolderHolders.Where(x => x.IsFilled).Select(x => x.Document);
                //Excluimos los documentos que ya están en un hueco.
                var alldocuments =
                    activedocs.Union(filledexpecteddocs);

                var font7 = new Font(Font.FontFamily.HELVETICA, 7, Font.NORMAL);

                foreach (var document in alldocuments.OrderBy( x => x.DateCreated))
                {
                    documentCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    documentCell.Phrase = new Phrase(document.DateCreated.ToLocalTime().ToString(), font7);
                    contentsTable.AddCell(documentCell);

                    documentCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    documentCell.Phrase = new Phrase(document.Title.SingleString, font7);
                    contentsTable.AddCell(documentCell);

                    documentCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    documentCell.Phrase = new Phrase(document.Code, font7);
                    contentsTable.AddCell(documentCell);

                    documentCell.Phrase = new Phrase(document.VersionLabel, font7);
                    contentsTable.AddCell(documentCell);

                    documentCell.Phrase = new Phrase(document.EntityType.Code, font7);
                    contentsTable.AddCell(documentCell);

                    var codEsp = "";
                    if (filledexpecteddocs.Contains(document))
                    {
                        codEsp = CaseFolder.CaseFolderHolders.First(x => x.Document.Id == document.Id).CaseFolderElement.Code;
                    }
                    documentCell.Phrase = new Phrase(codEsp, font7);
                    contentsTable.AddCell(documentCell);

                    documentCell.Phrase = new Phrase(GetFolios(document, numFolios, numFoliosDefault).ToString(), font7);
                    contentsTable.AddCell(documentCell);
                    documentCell.Phrase = new Phrase(GetValueRadicacion(document, isDigital, valDigital), font7);
                    contentsTable.AddCell(documentCell);
                    documentCell.Phrase = new Phrase(GetValueRadicacion(document, isPaper, null), font7);
                    contentsTable.AddCell(documentCell);
                    documentCell.Phrase = new Phrase(GetValueRadicacion(document, isOther, valOther), font7);
                    contentsTable.AddCell(documentCell);
                }

                doc.Add(contentsTable);
            }
            else
            {
                foreach (var caseFolderElement in caseFolderType.CaseFolderElements.OrderBy(x => x.Position))
                {
                    var linkedHolders = from caseFolder in CaseFolder.CaseFolderHolders
                                        where caseFolder.CaseFolderElement == caseFolderElement && caseFolder.Document != null
                                        select caseFolder;

                    var p = new Paragraph(caseFolderElement.Name, fontH1);

                    if (caseFolderElement.Mandatory)
                    {
                        p.Add(new Phrase(string.Format(" ({0} de {1} documentos esperados)", linkedHolders.Count(), caseFolderElement.GetCardinalityText), font8));
                    }

                    doc.Add(p);

                    foreach (var linkedHolder in linkedHolders)
                    {
                        doc.Add(new Paragraph(string.Format("- ({0}) {1}", linkedHolder.Document.DateCreated.ToLocalTime(), linkedHolder.Document.Title.SingleString), font10));
                    }
                }
            }

            doc.Add(new Paragraph("\n"));

            //Agregamos los pdfs            
            foreach (var document in CaseFolder.GetLinkedDocuments())
            {
                doc.NewPage();

                var pdfDocumentGenerator = new PdfDocumentGenerator(DocumentService, document, Controller);

                pdfDocumentGenerator.DrawPdf(doc);
            }      

        }

        private string GetValueRadicacion(Domain.Document document, string metadataCode, string metadataCodeList)
        {
            var boolMetadata = document.GetFieldValue(metadataCode);
            if (boolMetadata == null) return "-";
            if (boolMetadata.Value == null || boolMetadata.Value.ToLower() == "") return "---";
            if (boolMetadata.Value.ToLower() == "0" || boolMetadata.Value.ToLower() == "false") return "No";

            if (string.IsNullOrEmpty(metadataCodeList)) return boolMetadata.Value.ToLower() == "true" ? "Si" : boolMetadata.Value;
            var listMetadata = document.GetFieldValue(metadataCodeList);
            if (listMetadata == null) return "Si";
            if (string.IsNullOrEmpty(listMetadata.Value)) return "Si, no especificado";

            var value = listMetadata.Value;

            var element = (from e in listMetadata.Field.ListElements
                           where e.Id == int.Parse(listMetadata.Value)
                           select e).SingleOrDefault();

            if (element != null)
            {
                value = element.Value.ToString(Thread.CurrentThread.CurrentCulture.Name);
            }
            return value;
        }

        private int GetFolios(Domain.Document document, string metadataCodeValue, string metadataCodeDefault)
        {
            if (string.IsNullOrEmpty(metadataCodeValue)) return 0;

            var intMetadata = document.GetFieldValue(metadataCodeValue);
            if (intMetadata == null || intMetadata.Value == null || intMetadata.Value.ToLower() == "") return GetFolios(document, metadataCodeDefault, string.Empty);

            return int.TryParse(intMetadata.Value, out int result) && result > 0
                ? result
                : GetFolios(document, metadataCodeDefault, string.Empty);
        }

        private string CaseFolderInformation()
        {
            var caseFolderType = CaseFolder.EntityType as CaseFolderType;

            // holders obligatorios con cardinalidad y 1 por cada holder no obligatorio
            var m = caseFolderType.CaseFolderElements.Where(x => x.Mandatory).Sum(e => e.Cardinality);
            m = m + caseFolderType.CaseFolderElements.Count(x => !x.Mandatory);

            // Docs en holder obligatorios
            var docService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var cs = docService.GetCaseFolder(CaseFolder.Id);
            var p = cs.CaseFolderHolders != null ?
                                            cs.CaseFolderHolders.Count(x => x.Document != null && x.CaseFolderElement.Mandatory) :
                                            0;

            // Docs en holders no obligatorios menos 1
            var cont = 0;

            // Docs libres
            var fDocs = 0;

            if (cs.CaseFolderHolders != null)
            {
                // 1 por cada holder no obligatorio
                var cfeIds = cs.CaseFolderHolders.Where(x => x.Document != null && !x.CaseFolderElement.Mandatory).Select(y => y.CaseFolderElement.Id).ToList();
                var c = cfeIds.Distinct();
                p = p + c.Count();

                // Docs en holders no obligatorios menos 1
                foreach (var t in c)
                {
                    cont += cs.CaseFolderHolders.Count(x => x.CaseFolderElement.Id == t);
                    cont = cont - 1;
                }

                // Docs libres
                var d = cs.Documents.Where(doc => cs.CaseFolderHolders.All(x => x.Document.Code != doc.Code));
                var a = new Dictionary<string, string>();

                var docs = d.Where(doc => !a.ContainsKey(doc.Code));

                if (GlobalSettings.Current.UseRecycleBin)
                {
                    docs = docs.Where(doc => !doc.IsRemoved);
                }

                foreach (var doc in docs)
                {
                    a.Add(doc.Code, "");
                }

                fDocs = a.Any() ? a.Count : 0;
            }
            else
            {
                // Docs libres
                fDocs = cs.Documents.Count;
            }

            var q = cont + fDocs;

            var format = m == 0 ? "{2} docs libres" : "{0}/{1} + {2} docs libres";
            return string.Format(format, p, m, q);
        }

        private void AddSchemaToPdf(iTextSharp.text.Document doc)
        {
            //ajuste por libreria nueva
            var font10 = new Font(Font.FontFamily.HELVETICA, 10);
            var font10Bold = new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD);
            foreach (var schema in CaseFolder.Schemas.OrderBy(x=> x.Position))
            {

                var fieldsWithFeatured = schema.Fields.Where(x => x.Featured).ToList();
                if (!fieldsWithFeatured.Any())
                {
                    continue;
                }

                if (!CaseFolder.FieldValues.Any(f => fieldsWithFeatured.Any(f2 => f.Field.Id == f2.Id) && !string.IsNullOrEmpty(f.Value)))
                {
                    continue;
                }
                

                var metadataTable = new PdfPTable(2) { HorizontalAlignment = Element.ALIGN_LEFT };
                var headerTable = new PdfPCell(new Phrase(schema.Name.SingleString, font10Bold)) { Colspan = 2 };
                //ajustes por nueva libreria
                headerTable.BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0);
                metadataTable.AddCell(headerTable);

                HtmlHelper helper = null;

                try
                {
                    helper = GetNewHtmlHelper(Controller.ControllerContext);
                }
                catch (Exception)
                {
                    //Código para capturar excepción
                }

                foreach (var field in schema.Fields.Where(x => x.Featured).OrderBy(x => x.Position))
                {
                    var fieldValue = CaseFolder.FieldValues.FirstOrDefault(f => f.Field.Id == field.Id);
                    if (fieldValue == null)
                    {
                        continue;
                    }
                    
                    string value = "";
                    
                    try
                    {
                        value = fieldValue.Field.StringValue(helper, string.IsNullOrEmpty(fieldValue.Value) ? string.Empty : fieldValue.Value, CaseFolder);
                    }
                    catch (Exception)
                    {
                        value = fieldValue.Field.GetFieldRawValue(string.IsNullOrEmpty(fieldValue.Value) ? string.Empty : fieldValue.Value, CaseFolder);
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
