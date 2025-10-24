using Adapting.Core.Web.Metadata;
using System.Web;
using Adapting.Common.Util;

namespace Adapting.AboxReport.Services
{
    using Common.Events;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Domain;
    using iTextSharp.text;
    using iTextSharp.text.pdf;
    using Microsoft.Practices.ServiceLocation;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using Utils;
    using Document = iTextSharp.text.Document;
    using Adapting.Document.Models;
    public class ReportGenerator : IReportGenerator
    {
        public void Initialize()
        {
            
        }

        #region pdf

        #region Generate pdf document

        public byte[] GeneratePdfReport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, bool withEvents, Adapting.Document.Domain.Document document)
        {
            aboxReport.ObjectWithProperties = objectWithProperties;

            if (aboxReport.Columns.Count == 0)
            {
                return null;
            }

            var e = new SaveEventArgs();

            if (withEvents)
            {
                OnBeforeExportReport(aboxReport, e);
            }

            if (!e.Cancel)
            {
                byte[] buildPdf = BuildPdf(aboxReport, objectWithProperties, document);

                if (withEvents)
                {
                    OnAfterExportReport(aboxReport, e);
                }

                return buildPdf;
            }

            return BuildPdf(aboxReport, objectWithProperties);
        }

        public byte[] GeneratePdfReport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, bool withEvents)
        {
            aboxReport.ObjectWithProperties = objectWithProperties;

            if (aboxReport.Columns.Count == 0)
            {
                return null;
            }

            var e = new SaveEventArgs();

            if (withEvents)
            {
                OnBeforeExportReport(aboxReport, e);
            }

            if (!e.Cancel)
            {
                byte[] buildPdf = BuildPdf(aboxReport, objectWithProperties);
                
                if (withEvents)
                {
                    OnAfterExportReport(aboxReport, e);
                }

                return buildPdf;
            }

            return BuildPdf(aboxReport, objectWithProperties);
        }

        private static byte[] BuildPdf(AboxReport aboxReport, IEnumerable<ObjectWithProperties> objectWithProperties, Adapting.Document.Domain.Document documentabox)
        {
            var a4 = new Rectangle(842, 595);

            var document = new Document(a4, 36, 36, 36, 36);

            var memoryStream = new MemoryStream();

            PdfWriter.GetInstance(document, memoryStream);

            document.Open();

            DrawPdf(document, aboxReport, objectWithProperties, documentabox);

            document.Close();

            return memoryStream.ToArray();
        }

        private static byte[] BuildPdf(AboxReport aboxReport, IEnumerable<ObjectWithProperties> objectWithProperties)
        {
            var a4 = new Rectangle(842, 595);

            var document = new Document(a4, 36, 36, 36, 36);

            var memoryStream = new MemoryStream();

            PdfWriter.GetInstance(document, memoryStream);

            document.Open();

            DrawPdf(document, aboxReport, objectWithProperties);

            document.Close();

            return memoryStream.ToArray();
        }

        private static void DrawPdf(Document document, AboxReport aboxReport, IEnumerable<ObjectWithProperties> objectWithProperties, Adapting.Document.Domain.Document documentabox)
        {
            //ajuste por libreria nueva
            var fontH1 = new Font(Font.FontFamily.HELVETICA, 8, Font.BOLD);
            var font8 = new Font(Font.FontFamily.HELVETICA, 8);

            if (aboxReport.Groups == null)
            {
                bool result = objectWithProperties.All(x => !x.Exportable);

                if (!result)
                {
                    aboxReport.AboxReportType.AboxReportTypeFields = aboxReport.AboxReportType.AboxReportTypeFields.OrderBy(x => x.Position).ToList();
                    document.Add(GetDataTable(aboxReport, document, objectWithProperties, fontH1, font8, documentabox, true));
                }
            }
            else
            {
                aboxReport.AboxReportType.AboxReportTypeFields = aboxReport.AboxReportType.AboxReportTypeFields.OrderBy(x => x.Position).ToList();
                GetGroupDataTable(aboxReport, document, fontH1, font8, objectWithProperties, documentabox, true);
            }
        }

        private static void DrawPdf(Document document, AboxReport aboxReport, IEnumerable<ObjectWithProperties> objectWithProperties)
        {
            //ajuste por libreria nueva
            var fontH1 = new Font(Font.FontFamily.HELVETICA, 8, Font.BOLD);
            var font8 = new Font(Font.FontFamily.HELVETICA, 8);
            
            if (aboxReport.Groups == null)
            {
                bool result = objectWithProperties.All(x => !x.Exportable);

                if (!result)
                {
                    aboxReport.AboxReportType.AboxReportTypeFields = aboxReport.AboxReportType.AboxReportTypeFields.OrderBy(x => x.Position).ToList();
                    document.Add(GetDataTable(aboxReport, document, objectWithProperties, fontH1, font8, null, false));
                }
            }
            else
            {
                aboxReport.AboxReportType.AboxReportTypeFields = aboxReport.AboxReportType.AboxReportTypeFields.OrderBy(x => x.Position).ToList();
                GetGroupDataTable(aboxReport, document, fontH1, font8, objectWithProperties, null, false);
            }
        }

        #endregion

        #region Common pdf logic

        private static int ColumnsTotal { get; set; }

        private static Image SetReportImage(AboxReport aboxReport)
        {
            var baseId = aboxReport.Id + "_" + "AboxReportLogo";
            var contentsService = ServiceLocator.Current.GetInstance<IContentService>();
            var image = contentsService.GetFile(baseId);

            if (image != null)
            {
                var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
                FileRepository fileRepository = repositoryService.GetRepository(FileRepository.ImageTypeRepository);
                Stream imageFile = fileRepository.GetContent(image.Path);

                if (imageFile != null)
                {
                    Image instance = Image.GetInstance(imageFile);

                    instance.ScaleToFit(60, 60);
                    
                    return instance;
                }
            }

            return null;
        }

        private static Document OpenPDFDoc(string file, out PdfWriter writer, float x)
        {
            var stream = new FileStream(file, FileMode.Append);

            // 288 = 4*72
            // 108 = 1.5*72 
            var doc = new Document(new Rectangle(x, 78));

            doc.SetMargins(20, 20, 20, 20);

            writer = PdfWriter.GetInstance(doc, stream);

            doc.Open();

            return doc;
        }

        private static float GetX(float length)
        {
            return ((length / 10) + 3) * 72;
        }

        private static void GetHeaderTable(AboxReport aboxReport, Document document, Font font8, IEnumerable<ObjectWithProperties> objectWithProperties, Adapting.Document.Domain.Document documentabox, bool isDocAbox)
        {
            if(isDocAbox)
            {
                var tablehead = new PdfPTable(3);
                tablehead.WidthPercentage = 90f;

                int[] widthshead = { 10, 100, 10 };
                tablehead.SetWidths(widthshead);

                var image = SetReportImage(aboxReport);
                if (image != null)
                {

                    var cellimage = new PdfPCell(image);
                    cellimage.Border = PdfPCell.NO_BORDER;
                    cellimage.HorizontalAlignment = PdfPCell.ALIGN_LEFT;

                    tablehead.AddCell(cellimage);

                }
                else
                {


                    tablehead.AddCell(new Phrase("", font8));
                }

                //ajuste por libreria nueva
                var fontHeader = new Font(Font.FontFamily.HELVETICA, 13, Font.BOLD);
                var header = new Paragraph(string.Format("{0} ({1})", aboxReport.Name, DateTime.Now), fontHeader);
                header.Alignment = Element.ALIGN_CENTER;

                var celltittle = new PdfPCell(header);
                celltittle.Border = PdfPCell.NO_BORDER;
                celltittle.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                celltittle.VerticalAlignment = PdfPCell.ALIGN_BOTTOM;
                tablehead.AddCell(celltittle);

                if (documentabox != null)
                {
                    float x = GetX(documentabox.Code.Length);
                    var code128 = new Barcode128 { Code = documentabox.Code, BarHeight = 40 };
                    PdfWriter writer;

                    var doc = OpenPDFDoc(Path.GetTempFileName(), out writer, x);
                    var cb = writer.DirectContent;

                    var imagebarcode = code128.CreateImageWithBarcode(cb, null, null);
                    imagebarcode.ScaleAbsolute(120, 40);
                    var cellbarcode = new PdfPCell(imagebarcode);
                    cellbarcode.Border = PdfPCell.NO_BORDER;
                    cellbarcode.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                    cellbarcode.PaddingRight = 2;
                    tablehead.AddCell(cellbarcode);
                }

                tablehead.HorizontalAlignment = Element.ALIGN_LEFT;
                document.Add(tablehead);
                document.Add(new Paragraph("\n"));
            }
            else
            {
                var image = SetReportImage(aboxReport);
            if (image != null)
            {
                document.Add(image);
            }
            var fontHeader = new Font(Font.FontFamily.HELVETICA, 13, Font.BOLD);
            var header = new Paragraph(string.Format("{0} ({1})", aboxReport.Name, DateTime.Now), fontHeader);
            header.Alignment = Element.ALIGN_CENTER;
            document.Add(header);
            document.Add(new Paragraph("\n"));
            }     

            var table1 = new PdfPTable(4) { HorizontalAlignment = Element.ALIGN_LEFT };
            table1.WidthPercentage = 100f;

            int[] widths = { 10, 40, 10, 40 };
            table1.SetWidths(widths);

            var cell1 = new PdfPCell(new Phrase(AboxReportUtil.GetTranslateTag("Core", "Name") + " :", font8));
            cell1.Colspan = 1;
            cell1.Border = PdfPCell.NO_BORDER;

            var cell2 = new PdfPCell(new Phrase(aboxReport.Name, font8));
            cell2.Colspan = 1;
            cell2.Border = PdfPCell.NO_BORDER;

            var cell3 = new PdfPCell(new Phrase(AboxReportUtil.GetTranslateTag("Core", "Description") + " :", font8));
            cell3.Rowspan = 2;
            cell3.Border = PdfPCell.NO_BORDER;

            var cell4 = new PdfPCell(new Phrase(aboxReport.Description, font8));
            cell4.Rowspan = 2;
            cell4.Border = PdfPCell.NO_BORDER;

            var cell5 = new PdfPCell(new Phrase(AboxReportUtil.GetTranslateTag("Core", "Type") + " :", font8));
            cell5.Colspan = 1;
            cell5.Border = PdfPCell.NO_BORDER;

            var cell6 = new PdfPCell(new Phrase(aboxReport.AboxReportType.Name, font8));
            cell6.Colspan = 1;
            cell6.Border = PdfPCell.NO_BORDER;

            var cell7 = new PdfPCell(new Phrase(AboxReportUtil.GetTranslateTag("Core", "Date") + " :", font8));
            cell7.Colspan = 1;
            cell7.Border = PdfPCell.NO_BORDER;

            var cell8 = new PdfPCell(new Phrase(DateTime.Now.ToLocalTime().ToString(), font8));
            cell8.Colspan = 1;
            cell8.Border = PdfPCell.NO_BORDER;

            var cell9 = new PdfPCell(new Phrase("No " + AboxReportUtil.GetTranslateTag("Core", "Contents") + " :", font8));
            cell9.Colspan = 1;
            cell9.Border = PdfPCell.NO_BORDER;

            AboxReportUtil.SetContentAmountAndDates(aboxReport, objectWithProperties);

            var cell10 = new PdfPCell(new Phrase(string.Format("{0}    {1}:    ({2} - {3})", aboxReport.ContentAmount,
                                                                AboxReportUtil.GetTranslateTag("Core", "Dates"),
                                                                aboxReport.MinDate, aboxReport.MaxDate), font8));
            cell10.Colspan = 1;
            cell10.Border = PdfPCell.NO_BORDER;

            table1.AddCell(cell1);
            table1.AddCell(cell2);
            table1.AddCell(cell3);
            table1.AddCell(cell4);
            table1.AddCell(cell5);
            table1.AddCell(cell6);
            table1.AddCell(cell7);
            table1.AddCell(cell8);
            table1.AddCell(cell9);
            table1.AddCell(cell10);

            document.Add(table1);
            document.Add(new Paragraph("\n"));
        }        
        private static void AddDatatableColumns(AboxReport aboxReport, PdfPTable table2, KeyValuePair<string, string> column, Font fontH1)
        {
            var rtf = aboxReport.AboxReportType.AboxReportTypeFields.Where(x => AboxReportUtil.GetRealCode(x.Field.Code) == column.Key);

            if (rtf.Any())
            {
                switch (rtf.First().Field.Type.ToLower())
                {
                    case "organizationdatabaselink":
                    case "customorganizationdatabaselink":
                        table2.AddCell(GetCell(column.Value, fontH1));
                        table2.AddCell(GetCell("Dirección, Ciudad y País", fontH1));
                        break;

                    default:
                        if (rtf.First().Field.Code.EndsWith(".DownloadZip"))
                        {

                            table2.AddCell(GetCell(column.Value + " (Link)", fontH1));
                            break;
                        }
                        table2.AddCell(GetCell(column.Value, fontH1));
                        break;
                }
            }
            else
            {
                table2.AddCell(GetCell(column.Value, fontH1));
            }
        }

        private static PdfPCell GetCell(string value, Font fontH1)
        {
            var cell = new PdfPCell(new Phrase(value, fontH1));
            cell.Colspan = 1;
            //ajuste por libreria nueva
            cell.BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0);

            return cell;
        }

        private static void AddDatatableGroupColumns(AboxReport aboxReport, PdfPTable table2, ObjectWithProperties obj, IEnumerable<Organization> organizations, KeyValuePair<string, string> column, Font font8)
        {
            var rtf = aboxReport.AboxReportType.AboxReportTypeFields.Where(x => AboxReportUtil.GetRealCode(x.Field.Code) == column.Key);

            if (rtf.Any())
            {
                switch (rtf.First().Field.Type.ToLower())
                {
                    case "organizationdatabaselink":
                    case "customorganizationdatabaselink":
                        GetOrgDbLinkPdfColumn(obj, organizations, rtf.First().Field, table2, font8);
                        break;

                    case "currency":
                        table2.AddCell(new Phrase(rtf.First().Field.ViewValue(null, obj.Properties[column.Key], null).ToString(),
                            font8));
                        break;

                    case "table":

                        string TableExpression = "<table[^>]*>(.*?)</table>";
                        string RowExpression = "<tr[^>]*>(.*?)</tr>";
                        string ColumnExpression = "<td[^>]*>(.*?)</td>";
                        var values = AboxReportUtil.GetFormatedValue(column.Key, obj.Properties[column.Key]);
                       
                        MatchCollection Tables = Regex.Matches(values, TableExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                        PdfPTable subTable = new PdfPTable(1) { HorizontalAlignment = Element.ALIGN_LEFT };
                        PdfPCell cell;

                        foreach (Match Table in Tables)
                        {
                            MatchCollection Rows = Regex.Matches(Table.Value, RowExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);
                            
                            List<string> headers = new List<string>();

                            var rowCount = 0;

                            foreach (Match Row in Rows)
                            {
                                MatchCollection Columns = Regex.Matches(Row.Value, ColumnExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);
                                var columnCount = 0;

                                var para = new Paragraph();
                                var normalFont = new Font(Font.FontFamily.HELVETICA, 8);
                                var boldFont = new Font(Font.FontFamily.HELVETICA, 8, Font.BOLD);

                                foreach (Match Column in Columns)
                                {
                                    if (rowCount == 0)
                                    {
                                        headers.Add(AboxReportUtil.ScapeHtmlTagsPdf(Column.Groups[1].ToString()));
                                    }
                                    else
                                    {
                                        Chunk c1 = new Chunk(string.Format("{0}: ", headers[columnCount]), boldFont);
                                        Chunk c2 = new Chunk(string.Format("{0}{1}", AboxReportUtil.ScapeHtmlTagsPdf(Column.Groups[1].ToString()), Environment.NewLine), normalFont);
                                        para.Add(c1);
                                        para.Add(c2);
                                    }

                                    columnCount++;
                                }
                           
                                var tcell = new PdfPCell();
                                para.SetLeading(7.3f, 0);
                                tcell.AddElement(para);
                                tcell.PaddingBottom = 3f;
                                subTable.AddCell(tcell);

                                rowCount++;
                            }
                        }

                        cell = new PdfPCell(subTable);
                        table2.AddCell(cell);
                        break;

                    default:

                        if (rtf.First().Field.Code.EndsWith(".BarCode"))
                        {


                            string pathToLoad = "~/Content/Barcodes";
                            string dir = HttpContext.Current.Server.MapPath(pathToLoad);
                            Stream imageFile = null;

                            if (Directory.Exists(dir))
                            {
                                if (System.IO.File.Exists(Path.Combine(dir, obj.Properties[column.Key].Split(',')[0])))
                                {
                                    imageFile = new StreamReader(Path.Combine(dir, obj.Properties[column.Key].Split(',')[0])).BaseStream;
                                }
                            }

                            if (imageFile != null)
                            {
                                Image instance = Image.GetInstance(imageFile);

                                float totalWidth = table2.TotalWidth;


                                instance.ScaleToFit(180, 60);

                                instance.Alignment = Element.ALIGN_CENTER;

                                PdfPCell imageCell = new PdfPCell();

                                imageCell.PaddingTop = 2f;
                                imageCell.PaddingRight = 2f;
                                imageCell.PaddingBottom = 2f;
                                imageCell.PaddingLeft = 2f;
                                var p = new Paragraph();
                                var c1 = new Chunk(instance, 0, 0);
                                var c2 = new Chunk(Environment.NewLine + obj.StaticCode,font8);

                                p.Add(c1);
                                p.Add(c2);
                                p.Alignment = Element.ALIGN_CENTER;
                                imageCell.AddElement(p);

                                imageCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                imageCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                table2.AddCell(imageCell);
                            }
                            else
                            {
                                table2.AddCell(new Phrase("", font8));
                            }

                            return;
                        }
                        if (rtf.First().Field.Code.EndsWith(".DownloadZip"))
                        {
                            string valor = AboxReportUtil.GetDownloadZipLink(obj.Properties[column.Key]);

                            table2.AddCell(new Phrase(valor, font8));
                            return;
                        }
                        if (column.Key == "TrdVersionId")
                        {
                            Guid trdId;
                            var value = AboxReportUtil.GetFormatedValue(column.Key, obj.Properties[column.Key]);
                            string value2 = DocumentFormViewModel.ViewTrd(Guid.TryParse(value, out trdId) ? trdId : Guid.Empty);
                            table2.AddCell(new Phrase(AboxReportUtil.ScapeHtmlTagsPdf(value2), font8));
                        }
                        else
                        {
                            var value = AboxReportUtil.GetFormatedValue(column.Key, obj.Properties[column.Key]);
                            table2.AddCell(new Phrase(AboxReportUtil.ScapeHtmlTagsPdf(value), font8));
                        }
                        break;
                }
            }
            else
            {
                var value = AboxReportUtil.GetFormatedValue(column.Key, obj.Properties[column.Key]);
                table2.AddCell(new Phrase(AboxReportUtil.ScapeHtmlTagsPdf(value), font8));
            }
        }

        private static void GetOrgDbLinkPdfColumn(ObjectWithProperties obj, IEnumerable<Organization> organizations, Field field, PdfPTable table2, Font font8)
        {
            var fieldValue = obj.GetFieldValue(field.Code);
            if (fieldValue != null)
            {
                var orgId = fieldValue.Value;
                Guid id;

                var orgs = new List<Organization>();

                if(Guid.TryParse(orgId, out id))
                {
                    orgs.AddRange(organizations.Where(o => o != null).Where(o => o.Id == id));
                }
                else
                {
                    orgs.AddRange(organizations.Where(o => o != null).Where(o => o.Code == orgId));
                }

                if (orgs.Count() > 0)
                {
                    var org = orgs.First();
                    var firstColumn = org.Name;

                    var nombreContacto = org.Content.FieldValues.Where(x => x.Field.Code == "NombreContacto");
                    if (nombreContacto.Count() > 0)
                    {
                        firstColumn += "\n" + nombreContacto.First().Value;
                    }

                    table2.AddCell(new Phrase(firstColumn, font8));

                    var secondColumn = string.Empty;

                    var direccion = org.Content.FieldValues.Where(x => x.Field.Code == "Direccion");
                    if (direccion.Count() > 0)
                    {
                        secondColumn += direccion.First().Value;
                    }

                    var ciudad = org.Content.FieldValues.Where(x => x.Field.Code == "Ciudad");
                    if (ciudad.Count() > 0)
                    {
                        if (string.IsNullOrEmpty(secondColumn))
                        {
                            secondColumn += ciudad.First().Value;
                        }
                        else
                        {
                            secondColumn += "\n" + ciudad.First().Value;
                        }
                    }

                    var pais = org.Content.FieldValues.Where(x => x.Field.Code == "Pais");
                    if (pais.Count() > 0)
                    {
                        if (string.IsNullOrEmpty(secondColumn))
                        {
                            secondColumn += pais.First().Value;
                        }
                        else
                        {
                            secondColumn += "\n" + pais.First().Value;
                        }
                    }

                    table2.AddCell(new Phrase(secondColumn, font8));
                }
                else
                {
                    table2.AddCell(new Phrase(string.Empty, font8));
                    table2.AddCell(new Phrase(string.Empty, font8));
                }
            }
            else
            {
                table2.AddCell(new Phrase(string.Empty, font8));
                table2.AddCell(new Phrase(string.Empty, font8));
            }
        }

        private static int GetOrgDbLinkAmount(Dictionary<string, string> columns, List<AboxReportTypeField> reportTypeFields)
        {
            int cont = 0;

            for (int i = 0; i < columns.Count; i++)
            {
                var columnKey = columns.ElementAt(i).Key;

                var rtf = reportTypeFields.Where(x => AboxReportUtil.GetRealCode(x.Field.Code) == columnKey);

                if (rtf.Any())
                {
                    if (rtf.First().Field.Type.ToLower().Contains("organizationdatabaselink") && !rtf.First().Hidden)
                    {
                        cont++;
                    }
                }
            }

            return cont;
        }

        private static void ChangeColumnsWidth(PdfPTable table2, List<AboxReportTypeField> reportTypeFields, int colTotal)
        {
            var visibleFields = reportTypeFields.Where(x => !x.Hidden);

            if (visibleFields.Count() > 1 && visibleFields.Any(x => x.Field.Code.EndsWith(".BarCode")))
            {
                var columnsWidth = new float[colTotal];
                float columnWidth = 75F / (colTotal - 1);
                var i = 0;

                var vfList = visibleFields.ToList();
                if (vfList.Count < colTotal)
                {
                    colTotal = vfList.Count;
                }

                // Solcucion actual que no sirve
                while (i <= colTotal - 1)
                {
                    var field = vfList[i];

                    if (field.Field.Code.EndsWith(".BarCode"))
                    {
                        columnsWidth[i] = 25f;
                    }
                    else
                    {
                        columnsWidth[i] = columnWidth;
                    }

                    i++;
                }



                table2.SetWidths(columnsWidth);
            }
        }

        #endregion

        #region pdf notGroup logic

        private static PdfPTable GetDataTable(AboxReport aboxReport, Document document, IEnumerable<ObjectWithProperties> objectWithProperties, Font fontH1, Font font8, Adapting.Document.Domain.Document documentabox, bool isDocAbox)
        {
            if (isDocAbox)
            {
                GetHeaderTable(aboxReport, document, font8, objectWithProperties, documentabox, true);
            }
            else
            {
                GetHeaderTable(aboxReport, document, font8, objectWithProperties, null, false);
            }            

            var columns = AboxReportUtil.GetColumnsWithOutHistoryStates(aboxReport);
            var reportTypeFields = AboxReportUtil.GetAboxReportTypeFieldsWithOutHistoryStates(aboxReport);

            columns = AboxReportUtil.RemoveHiddenColumns(columns, reportTypeFields);

            // Columns Width
            int cont = GetOrgDbLinkAmount(columns, reportTypeFields);
            ColumnsTotal = columns.Count + cont;


            var table2 = new PdfPTable(ColumnsTotal) { HorizontalAlignment = Element.ALIGN_LEFT };
            table2.WidthPercentage = 100f;

            ChangeColumnsWidth(table2, reportTypeFields, ColumnsTotal);

            // Table header
            for (int i = 0; i < columns.Count; i++)
            {
                var column = columns.ElementAt(i);
                AddDatatableColumns(aboxReport, table2, column, fontH1);
            }

            var organizations = AboxReportUtil.Organizations;

            // Table content
            foreach (var obj in objectWithProperties)
            {
                if (!obj.Exportable)
                {
                    continue;
                }

                for (int i = 0; i < columns.Count; i++)
                {
                    var column = columns.ElementAt(i);
                    AddDatatableGroupColumns(aboxReport, table2, obj, organizations, column, font8);
                }
            }

            return table2;
        }
        
        #endregion

        #region pdf group logic

        private static void GetGroupDataTable(AboxReport aboxReport, Document document, Font fontH1, Font font8, IEnumerable<ObjectWithProperties> objectWithProperties, Adapting.Document.Domain.Document documentabox, bool isDocAbox)
        {
            List<AboxReportTypeField> reportTypeFields;
            var columns = new Dictionary<string, string>();

            switch (aboxReport.GroupColumn)
            {
                case "HistoryStates":

                    reportTypeFields = aboxReport.AboxReportType.AboxReportTypeFields.ToList();

                    foreach (var column in aboxReport.Columns)
                    {
                        columns.Add(column.Key, column.Value);
                    }

                    break;

                default:
                    reportTypeFields = AboxReportUtil.GetAboxReportTypeFieldsWithOutHistoryStates(aboxReport);
                    columns = AboxReportUtil.GetColumnsWithOutHistoryStates(aboxReport);
                    break;
            }

            columns = AboxReportUtil.RemoveHiddenColumns(columns, reportTypeFields);

            var organizations = AboxReportUtil.Organizations;

            for (int index = 0; index < aboxReport.Groups.Count; index++)
            {
                var group = aboxReport.Groups[index];
                var rGroup = aboxReport.GroupsList.First(x => x.GroupName == group);

                bool result = rGroup.Elements.All(x => !x.Exportable);

                if (result)
                {
                    continue;
                }

                if (index != 0) document.NewPage();

                if (isDocAbox)
                {
                    GetHeaderTable(aboxReport, document, font8, objectWithProperties, documentabox, true);
                }
                else
                {
                    GetHeaderTable(aboxReport, document, font8, objectWithProperties, null, false);
                }               

                var columnsNumber = columns.Count;

                if (rGroup.Elements.Count > 0)
                {
                    AboxReportUtil.SetContentAmountAndDatesForObjs(rGroup, rGroup.Elements);
                }

                PdfPTable table2 = GetGroupHeaderDataTable(aboxReport, columns, reportTypeFields, columnsNumber, group, rGroup, fontH1);

                // Table header;
                for (int i = 0; i < columnsNumber; i++)
                {
                    var column = columns.ElementAt(i);

                    if (column.Key == aboxReport.GroupColumn && aboxReport.GroupColumn != "HistoryStates")
                    {
                        continue;
                    }

                    AddDatatableColumns(aboxReport, table2, column, fontH1);
                }

                var reportGroup = aboxReport.GroupsList.First(x => x.GroupName == group);

                if (reportGroup == null)
                {
                    continue;
                }

                // Table rows
                foreach (var obj in reportGroup.Elements)
                {
                    if (!obj.Exportable)
                    {
                        continue;
                    }

                    for (int i = 0; i < columnsNumber; i++)
                    {
                        var column = columns.ElementAt(i);

                        if (column.Key == aboxReport.GroupColumn && aboxReport.GroupColumn != "HistoryStates")
                        {
                            continue;
                        }

                        AddDatatableGroupColumns(aboxReport, table2, obj, organizations, column, font8);
                    }
                }

                document.Add(new Paragraph("\n"));
                document.Add(table2);
            }
        }

        private static PdfPTable GetGroupHeaderDataTable(AboxReport aboxReport, Dictionary<string, string> columns, List<AboxReportTypeField> reportTypeFields, int columnsNumber, string group, ReportGroup rGroup, Font fontH1)
        {
            int cont = GetOrgDbLinkAmount(columns, reportTypeFields);
            ColumnsTotal = columns.Count + cont;
            int colTotal = 0;

            PdfPTable table2;
            PdfPCell headerTableCell;
            WorkflowInfo workflowInfo;

            switch (aboxReport.GroupColumn)
            {
                case "HistoryStates":
                    table2 = new PdfPTable(ColumnsTotal) { HorizontalAlignment = Element.ALIGN_LEFT };
                    workflowInfo = AboxReportUtil.GetWorkflowInfo(group);
                    headerTableCell = new PdfPCell(new Phrase(GetWorkflowHeader(workflowInfo, rGroup), fontH1));
                    headerTableCell.Colspan = ColumnsTotal;
                    colTotal = ColumnsTotal;
                    break;

                case "WorkflowState":
                    table2 = new PdfPTable(ColumnsTotal - 1) { HorizontalAlignment = Element.ALIGN_LEFT };
                    workflowInfo = AboxReportUtil.GetWorkflowInfo(group);
                    headerTableCell = new PdfPCell(new Phrase(GetWorkflowHeader(workflowInfo, rGroup), fontH1));
                    headerTableCell.Colspan = ColumnsTotal - 1;
                    colTotal = ColumnsTotal - 1;
                    break;

                default:

                    IEnumerable<AboxReportTypeField> aboxReportTypeFields = reportTypeFields.Where(x => x.Field.Code == aboxReport.GroupColumn);

                    if (aboxReportTypeFields.Any() && aboxReportTypeFields.FirstOrDefault().Field.Type.ToLower().Contains("organizationdatabaselink"))
                    {
                        table2 = new PdfPTable(ColumnsTotal - 2) { HorizontalAlignment = Element.ALIGN_LEFT };
                        headerTableCell = new PdfPCell(new Phrase(GetGroupHeader(group, rGroup), fontH1));
                        headerTableCell.Colspan = ColumnsTotal;
                        colTotal = ColumnsTotal - 2;
                    }
                    else
                    {
                        table2 = new PdfPTable(ColumnsTotal - 1) { HorizontalAlignment = Element.ALIGN_LEFT };
                        headerTableCell = new PdfPCell(new Phrase(GetGroupHeader(group, rGroup), fontH1));
                        headerTableCell.Colspan = ColumnsTotal - 1;
                        colTotal = ColumnsTotal - 1;
                    }

                    break;
            }

            table2.WidthPercentage = 100f;
            //ajuste por libreria nueva
            headerTableCell.BackgroundColor = new BaseColor(0xC0, 0xC0, 0xC0);

            ChangeColumnsWidth(table2, reportTypeFields, colTotal);
            
            table2.AddCell(headerTableCell);
            return table2;
        }

        #endregion

        #endregion

        #region csv

        #region Generate csv document

        public string GenerateCsvReport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, bool withEvents)
        {
            aboxReport.ObjectWithProperties = objectWithProperties;

            if (aboxReport.Columns.Count == 0)
            {
                return null;
            }

            var e = new SaveEventArgs();

            if (withEvents)
            {
                OnBeforeExportReport(aboxReport, e);
            }

            if (!e.Cancel)
            {
                var buildCsv = BuildCsv(aboxReport, objectWithProperties);

                if (withEvents)
                {
                    OnAfterExportReport(aboxReport, e);
                }

                return buildCsv;
            }

            return BuildCsv(aboxReport, objectWithProperties);
        }

        private static string BuildCsv(AboxReport aboxReport, IEnumerable<ObjectWithProperties> objectWithProperties)
        {
            var csv = string.Empty;
            AboxReportUtil.SetContentAmountAndDates(aboxReport, objectWithProperties);
            csv += GetCsvHeader(aboxReport);

            List<AboxReportTypeField> reportTypeFields;
            List<OrganizationType> organizationTypes;
            Dictionary<string, string> columns;
            IEnumerable<Organization> organizations;
            
            if (aboxReport.Groups == null)
            {
                bool result = objectWithProperties.All(x => !x.Exportable);

                if (!result)
                {
                    reportTypeFields = AboxReportUtil.GetAboxReportTypeFieldsWithOutHistoryStates(aboxReport);
                    columns = AboxReportUtil.GetColumnsWithOutHistoryStates(aboxReport);
                    organizationTypes = AboxReportUtil.GetOrganizationTypes(reportTypeFields);
                    organizations = AboxReportUtil.Organizations;

                    // Csv DataTableHeader
                    csv += GetCsvDataTableHeader(columns, objectWithProperties, reportTypeFields, organizationTypes);
                    
                    // Csv DataTable
                    csv += GetCsvDataTable(columns, objectWithProperties, reportTypeFields, organizations, organizationTypes);
                }
            }
            else
            {
                switch (aboxReport.GroupColumn)
                {
                    case "HistoryStates":
                        reportTypeFields = aboxReport.AboxReportType.AboxReportTypeFields.ToList();
                        columns = aboxReport.Columns;
                        break;

                    default:
                        reportTypeFields = AboxReportUtil.GetAboxReportTypeFieldsWithOutHistoryStates(aboxReport);
                        columns = AboxReportUtil.GetColumnsWithOutHistoryStates(aboxReport);
                        break;
                }

                organizations = AboxReportUtil.Organizations;
                organizationTypes = AboxReportUtil.GetOrganizationTypes(reportTypeFields);

                foreach (var group in aboxReport.Groups)
                {
                    var rGroup = aboxReport.GroupsList.First(x => x.GroupName == group);
                    bool result = rGroup.Elements.All(x => !x.Exportable);

                    if (result)
                    {
                        continue;
                    }

                    if (rGroup.Elements.Count > 0)
                    {
                        AboxReportUtil.SetContentAmountAndDatesForObjs(rGroup, rGroup.Elements);
                    }

                    // CsvGroupHeaderDataTable
                    WorkflowInfo workflowInfo;
                    switch (aboxReport.GroupColumn)
                    {
                        case "HistoryStates":
                            workflowInfo = AboxReportUtil.GetWorkflowInfo(group);
                            csv += GetWorkflowHeader(workflowInfo, rGroup) + ";";
                            break;

                        case "WorkflowState":
                            workflowInfo = AboxReportUtil.GetWorkflowInfo(group);
                            csv += GetWorkflowHeader(workflowInfo, rGroup) + ";";
                            break;

                        default:
                            csv += GetGroupHeader(group, rGroup) + ";";
                            break;
                    }

                    // CsvGroupColumnsHeader
                    csv += "\n";
                    csv += GetCsvGroupColumnsHeader(aboxReport, columns, reportTypeFields, organizationTypes, objectWithProperties);

                    // CsvGroupDataTable
                    csv += GetCsvGroupDataTable(aboxReport, columns, rGroup, reportTypeFields, organizations, organizationTypes);
                    csv += "\n";
                }
            }

            return csv;
        }

        private static string GetCsvHeader(AboxReport aboxReport)
        {
            var csvHeader = string.Format("No {0}: {1}    {2}: ({3} - {4})",
                                 AboxReportUtil.GetTranslateTag("Core", "Contents"),
                                 aboxReport.ContentAmount,
                                 AboxReportUtil.GetTranslateTag("Core", "Dates"),
                                 aboxReport.MinDate,
                                 aboxReport.MaxDate);

            csvHeader += ";\n\n";

            return csvHeader;
        }

        #endregion

        #region Common csv logic

        private static string GetCsvEmptyColumnsFromOrgType(IEnumerable<OrganizationType> organizationTypes, Field field)
        {
            var csv = string.Empty;
            var orgType = organizationTypes.Where(x => x.Code == field.MinValue).First();

            if (orgType != null)
            {
                csv += ";";
                csv += ";";

                foreach (var schema in orgType.Schemas)
                {
                    foreach (var fieldInSchema in schema.Fields.Where(x => x.Featured))
                    {
                        csv += ";";
                    }
                }
            }

            return csv;
        }

        #endregion

        #region csv notGroup logic

        private static int ColumnsTableField { get; set; }
        private static string GetCsvDataTableHeader(Dictionary<string, string> columns, IEnumerable<ObjectWithProperties> objectsWithProperties, IEnumerable<AboxReportTypeField> reportTypeFields, IEnumerable<OrganizationType> organizationTypes)
        {
            var csv = string.Empty;

            // Csv DataTableHeader
            var tablesCount = 0;

            for (int i = 0; i < columns.Count; i++)
            {
                var columnKey = columns.ElementAt(i).Key;
                var field = reportTypeFields.Where(x => AboxReportUtil.GetRealCode(x.Field.Code) == columnKey).First().Field;

                switch (field.Type.ToLower())
                {
                    case "organizationdatabaselink":
                    case "customorganizationdatabaselink":
                        if (organizationTypes.Any())
                        {
                            var orgType = organizationTypes.Where(x => x.Code == field.MinValue).First();

                            if (orgType != null)
                            {
                                csv += AboxReportUtil.GetTranslateTag("Core", "OrganizationName") + ";";
                                csv += AboxReportUtil.GetTranslateTag("Core", "OrganizationCode") + ";";

                                foreach (var schema in orgType.Schemas)
                                {
                                    foreach (var fieldInSchema in schema.Fields.Where(x => x.Featured))
                                    {
                                        csv += fieldInSchema.Name.ToString() + ";";
                                    }
                                }
                            }
                        }
                        
                        break;

                    case "table":

                        if (tablesCount == 0)
                        {
                            var tableField = field as TableField;
                            var obj = objectsWithProperties.FirstOrDefault(x => x.GetFieldValue(field.Code) != null && !x.GetFieldValue(field.Code).Value.IsNullOrEmpty());
                            string TableExpression = "<table[^>]*>(.*?)</table>";
                            string RowExpression = "<tr[^>]*>(.*?)</tr>";
                            string ColumnExpression = "<td[^>]*>(.*?)</td>";
                            var tableColumn = columns.ElementAt(i);

                            if (obj != null)
                            {
                                var tableValues = AboxReportUtil.GetFormatedValueForCsv(tableColumn.Key, obj.Properties[tableColumn.Key]);

                                var tableMatches = Regex.Matches(tableValues, TableExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                                foreach (Match Table in tableMatches)
                                {
                                    MatchCollection Rows = Regex.Matches(Table.Value, RowExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);


                                    for (int r = 0; r < 1; r++)
                                    {
                                        MatchCollection Columns = Regex.Matches(Rows[r].Value, ColumnExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                                        foreach (Match Column in Columns)
                                        {
                                            var columnValue = Column.Groups[1].Value.Replace("\r\n", "");
                                            csv += string.Format("{0} ({1});", AboxReportUtil.ScapeHtmlTagsCsv(columnValue), tableField.Name.SingleString);
                                            ColumnsTableField++;
                                        }

                                        ColumnsTableField = Columns.Count;
                                    }
                                }
                            }
                        }

                        tablesCount++;
                        break;

                    default:
                        var column = columns.ElementAt(i);
                        if (column.Key.Equals("DownloadZip"))
                        {
                            var nameCol = AboxReportUtil.ScapeHtmlTagsCsv(column.Value);
                            csv += string.Format("{0} (Link);", nameCol);
                            break;
                        }
                        csv += AboxReportUtil.ScapeHtmlTagsCsv(column.Value) + ";";
                        break;
                }
            }

            csv += "\n";
            return csv;
        }

        private static string GetCsvDataTable(Dictionary<string, string> columns, IEnumerable<ObjectWithProperties> objectWithProperties, IEnumerable<AboxReportTypeField> reportTypeFields, IEnumerable<Organization> organizations, IEnumerable<OrganizationType> organizationTypes)
        { 
            var csv = string.Empty;
            MatchCollection tableMatches = null;
            var positionTable = 0;

            foreach (var obj in objectWithProperties)
            {
                if (!obj.Exportable)
                {
                    continue;
                }

                tableMatches = null;
                var tablesCount = 0;

                for (int i = 0; i < columns.Count; i++)
                {
                    var columnKey = columns.ElementAt(i).Key;
                    var field = reportTypeFields.Where(x => AboxReportUtil.GetRealCode(x.Field.Code) == columnKey).First().Field;

                    switch (field.Type.ToLower())
                    {
                        case "organizationdatabaselink":
                        case "customorganizationdatabaselink":

                            var fieldValue = obj.GetFieldValue(field.Code);;
                            if (fieldValue != null)
                            {
                                var orgId = fieldValue.Value;
                                Guid id;

                                var orgs = new List<Organization>();

                                if (Guid.TryParse(orgId, out id))
                                {
                                    orgs.AddRange(organizations.Where(o => o != null).Where(o => o.Id == id));
                                }
                                else
                                {
                                    orgs.AddRange(organizations.Where(o => o != null).Where(o => o.Code == orgId));
                                }

                                if (orgs.Count() > 0)
                                {
                                    var org = orgs.First();
                                    csv += AboxReportUtil.ScapeHtmlTagsCsv(org.Name) + ";";
                                    csv += AboxReportUtil.ScapeHtmlTagsCsv(org.Code) + ";";
                                    var userService = ServiceLocator.Current.GetInstance<IUserService>();
                                    var newOrganization = userService.GetOrganization(org.Id);
                                    var orgType = organizationTypes.Any() ? organizationTypes.FirstOrDefault(x => x.Id == org.OrganizationType.Id) : null;
                                    if (orgType == null)
                                    {
                                        orgType = newOrganization.OrganizationType;
                                    }

                                    if (orgType != null)
                                    {
                                        foreach (var schema in orgType.Schemas)
                                        {
                                            foreach (var fieldInSchema in schema.Fields)
                                            {
                                                if (fieldInSchema.Featured)
                                                {
                                                    var fieldValuesInOrg =
                                                        org.Content.FieldValues.Where(
                                                            x => x.Field.Code == fieldInSchema.Code);

                                                    if (fieldValuesInOrg.Count() > 0)
                                                    {
                                                        csv +=
                                                            AboxReportUtil.ScapeHtmlTagsCsv(
                                                                fieldValuesInOrg.First().Value) + ";";
                                                    }
                                                    else
                                                    {
                                                        csv += ";";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    csv += GetCsvEmptyColumnsFromOrgType(organizationTypes, field);
                                }
                            }
                            else
                            {
                                csv += GetCsvEmptyColumnsFromOrgType(organizationTypes, field);
                            }
                            break;

                        case "table":

                            if (tablesCount == 0)
                            {
                                var fv = obj.GetFieldValue(field.Code);
                                if (fv != null && !fv.Value.IsNullOrEmpty())
                                {
                                    string TableExpression = "<table[^>]*>(.*?)</table>";
                                    string RowExpression = "<tr[^>]*>(.*?)</tr>";
                                    string ColumnExpression = "<td[^>]*>(.*?)</td>";
                                    var tableColumn = columns.ElementAt(i);
                                    var tableValues = AboxReportUtil.GetFormatedValueForCsv(tableColumn.Key, obj.Properties[tableColumn.Key]);

                                    tableMatches = Regex.Matches(tableValues, TableExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                                    foreach (Match Table in tableMatches)
                                    {
                                        MatchCollection Rows = Regex.Matches(Table.Value, RowExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                                        var tableRowCount = 0;
                                        foreach (Match Row in Rows)
                                        {
                                            if (tableRowCount == 1)
                                            {
                                                positionTable = i;
                                                MatchCollection Columns = Regex.Matches(Row.Value, ColumnExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                                                foreach (Match Column in Columns)
                                                {
                                                    var columnValue = Column.Groups[1].Value.Replace("\r\n", "");
                                                    csv += string.Format("{0};", AboxReportUtil.ScapeHtmlTagsCsv(columnValue));
                                                }
                                                break;
                                            }

                                            tableRowCount++;
                                        }
                                    }
                                }
                                else
                                {
                                    for (int j = 0; j < ColumnsTableField; j++)
                                    {
                                        csv += ";";
                                    }
                                }
                            }
                            tablesCount++;

                            break;

                        default:

                            if(field.Code.EndsWith(".BarCode"))
                            {
                                var barCodeColumn = columns.ElementAt(i);
                                string barCodeValue = AboxReportUtil.GetFormatedValueForCsv(barCodeColumn.Key, obj.Properties[barCodeColumn.Key].Split(',')[1]);
                                csv += AboxReportUtil.ScapeHtmlTagsCsv(barCodeValue) + ";";
                                continue;
                            }
                            if (field.Code.EndsWith(".DownloadZip"))
                            {
                                var col = columns.ElementAt(i);
                                string valor = AboxReportUtil.GetDownloadZipLink(obj.Properties[col.Key]);
                                csv += string.Format("{0};",valor);
                                continue;
                            }

                            var column = columns.ElementAt(i);
                            if (column.Key == "TrdVersionId")
                            {
                                Guid trdId;
                                string value = AboxReportUtil.GetFormatedValueForCsv(column.Key, obj.Properties[column.Key]);
                                string value2 =  DocumentFormViewModel.ViewTrd(Guid.TryParse(value, out trdId) ? trdId : Guid.Empty);
                                csv += AboxReportUtil.ScapeHtmlTagsCsv(value2) + ";";

                            }
                            else
                            {
                                string value = AboxReportUtil.GetFormatedValueForCsv(column.Key, obj.Properties[column.Key]);
                                csv += AboxReportUtil.ScapeHtmlTagsCsv(value) + ";";
                            }
                            break;
                    }
                }

                csv += "\n";

                if (tableMatches != null)
                {
                    //Agregar filas restantes del metadato tabla
                    string RowExpression = "<tr[^>]*>(.*?)</tr>";
                    string ColumnExpression = "<td[^>]*>(.*?)</td>";

                    foreach (Match Table in tableMatches)
                    {
                        MatchCollection Rows = Regex.Matches(Table.Value, RowExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                        var tableRowCount = 0;

                        foreach (Match Row in Rows)
                        {
                            if (tableRowCount >= 2)
                            {
                                MatchCollection Columns = Regex.Matches(Row.Value, ColumnExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                                var columnCount = 0;
                                foreach (Match Column in Columns)
                                {
                                    if (columnCount == 0)
                                    {
                                        for (int i = 0; i < positionTable; i++)
                                        {
                                            csv += ";";
                                        }
                                    }

                                    var columnValue = Column.Groups[1].Value.Replace("\r\n", "");
                                    csv += string.Format("{0};", AboxReportUtil.ScapeHtmlTagsCsv(columnValue));
                                    columnCount++;
                                }
                                csv += "\n";
                            }

                            tableRowCount++;
                        }
                    }
                }
            }

            

            return csv;
        }

        #endregion

        #region csv group logic

        private static string GetCsvGroupColumnsHeader(AboxReport aboxReport, Dictionary<string, string> columns, IEnumerable<AboxReportTypeField> reportTypeFields, IEnumerable<OrganizationType> organizationTypes, IEnumerable<ObjectWithProperties> objectsWithProperties)
        {
            var csv = string.Empty;
            var tablesCount = 0;

            for (int i = 0; i < columns.Count; i++)
            {
                var column = columns.ElementAt(i);

                if (column.Key == aboxReport.GroupColumn && aboxReport.GroupColumn != "HistoryStates")
                {
                    continue;
                }

                var rtf = reportTypeFields.Where(x => AboxReportUtil.GetRealCode(x.Field.Code) == column.Key);

                if (rtf.Any())
                {
                    var field = rtf.First().Field;

                    switch (field.Type.ToLower())
                    {
                        case "organizationdatabaselink":
                        case "customorganizationdatabaselink":

                            var orgType = organizationTypes.Where(x => x.Code == field.MinValue).First();

                            if (orgType != null)
                            {
                                csv += AboxReportUtil.GetTranslateTag("Core", "OrganizationName") + ";";
                                csv += AboxReportUtil.GetTranslateTag("Core", "OrganizationCode") + ";";

                                foreach (var schema in orgType.Schemas)
                                {
                                    foreach (var fieldInSchema in schema.Fields)
                                    {
                                        if (fieldInSchema.Featured)
                                        {
                                            csv += fieldInSchema.Name.ToString() + ";";
                                        }
                                    }
                                }
                            }

                            break;

                        case "table":

                            if (tablesCount == 0)
                            {
                                var tableField = field as TableField;
                                var obj = objectsWithProperties.FirstOrDefault(x => x.GetFieldValue(field.Code) != null && !x.GetFieldValue(field.Code).Value.IsNullOrEmpty());
                                string TableExpression = "<table[^>]*>(.*?)</table>";
                                string RowExpression = "<tr[^>]*>(.*?)</tr>";
                                string ColumnExpression = "<td[^>]*>(.*?)</td>";
                                var tableColumn = columns.ElementAt(i);

                                if (obj != null)
                                {
                                    var tableValues = AboxReportUtil.GetFormatedValueForCsv(tableColumn.Key, obj.Properties[tableColumn.Key]);

                                    var tableMatches = Regex.Matches(tableValues, TableExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                                    foreach (Match Table in tableMatches)
                                    {
                                        MatchCollection Rows = Regex.Matches(Table.Value, RowExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);


                                        for (int r = 0; r < 1; r++)
                                        {
                                            MatchCollection Columns = Regex.Matches(Rows[r].Value, ColumnExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                                            foreach (Match Column in Columns)
                                            {
                                                var columnValue = Column.Groups[1].Value.Replace("\r\n", "");
                                                csv += string.Format("{0} ({1});", AboxReportUtil.ScapeHtmlTagsCsv(columnValue), tableField.Name.SingleString);
                                                ColumnsTableField++;
                                            }

                                            ColumnsTableField = Columns.Count;
                                        }
                                    }
                                }
                            }

                            tablesCount++;
                            break;

                        default:
                            csv += AboxReportUtil.ScapeHtmlTagsCsv(column.Value) + ";";
                            break;
                    }
                }
                else
                {
                    csv += AboxReportUtil.ScapeHtmlTagsCsv(column.Value) + ";";
                }
            }

            csv += "\n";
            return csv;
        }

        private static string GetCsvGroupDataTable(AboxReport aboxReport, Dictionary<string, string> columns, ReportGroup reportGroup, IEnumerable<AboxReportTypeField> reportTypeFields, IEnumerable<Organization> organizations, IEnumerable<OrganizationType> organizationTypes)
        {
            var csv = string.Empty;
            MatchCollection tableMatches = null;
            var positionTable = 0;

            foreach (var obj in reportGroup.Elements)
            {
                if (!obj.Exportable)
                {
                    continue;
                }

                tableMatches = null;
                var tablesCount = 0;

                for (int i = 0; i < columns.Count; i++)
                {
                    var column = columns.ElementAt(i);

                    if (column.Key == aboxReport.GroupColumn && aboxReport.GroupColumn != "HistoryStates")
                    {
                        continue;
                    }

                    var rtf = reportTypeFields.Where(x => AboxReportUtil.GetRealCode(x.Field.Code) == column.Key);

                    if (rtf.Any())
                    {
                        var field = rtf.First().Field;

                        switch (field.Type.ToLower())
                        {
                            case "organizationdatabaselink":
                            case "customorganizationdatabaselink":

                                var fieldValue = obj.GetFieldValue(field.Code);
                                if (fieldValue != null)
                                {
                                    var orgId = fieldValue.Value;
                                    var orgs = organizations.Where(o => o != null).Where(o => o.Id.ToString() == orgId);

                                    if (orgs.Count() > 0)
                                    {
                                        var org = orgs.First();
                                        csv += AboxReportUtil.ScapeHtmlTagsCsv(org.Name) + ";";
                                        csv += AboxReportUtil.ScapeHtmlTagsCsv(org.Code) + ";";
                                        var types = organizationTypes.Where(x => x.Id == org.OrganizationType.Id);

                                        if (types.Count() > 0)
                                        {
                                            var type = types.First();

                                            foreach (var schema in type.Schemas)
                                            {
                                                foreach (var fieldInSchema in schema.Fields)
                                                {
                                                    if (fieldInSchema.Featured)
                                                    {
                                                        var fieldValuesInOrg =
                                                            org.Content.FieldValues.Where(
                                                                x => x.Field.Code == fieldInSchema.Code);

                                                        if (fieldValuesInOrg.Count() > 0)
                                                        {
                                                            csv +=
                                                                AboxReportUtil.ScapeHtmlTagsCsv(
                                                                    fieldValuesInOrg.First().Value) + ";";
                                                        }
                                                        else
                                                        {
                                                            csv += ";";
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        csv += GetCsvEmptyColumnsFromOrgType(organizationTypes, field);
                                    }
                                }
                                else
                                {
                                    csv += GetCsvEmptyColumnsFromOrgType(organizationTypes, field);
                                }

                                break;

                            case "table":

                                if (tablesCount == 0)
                                {
                                    var fv = obj.GetFieldValue(field.Code);
                                    if (fv != null && !fv.Value.IsNullOrEmpty())
                                    {
                                        string TableExpression = "<table[^>]*>(.*?)</table>";
                                        string RowExpression = "<tr[^>]*>(.*?)</tr>";
                                        string ColumnExpression = "<td[^>]*>(.*?)</td>";
                                        var tableColumn = columns.ElementAt(i);
                                        var tableValues = AboxReportUtil.GetFormatedValueForCsv(tableColumn.Key, obj.Properties[tableColumn.Key]);

                                        tableMatches = Regex.Matches(tableValues, TableExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                                        foreach (Match Table in tableMatches)
                                        {
                                            MatchCollection Rows = Regex.Matches(Table.Value, RowExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                                            var tableRowCount = 0;
                                            foreach (Match Row in Rows)
                                            {
                                                if (tableRowCount == 1)
                                                {
                                                    positionTable = i;
                                                    MatchCollection Columns = Regex.Matches(Row.Value, ColumnExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                                                    foreach (Match Column in Columns)
                                                    {
                                                        var columnValue = Column.Groups[1].Value.Replace("\r\n", "");
                                                        csv += string.Format("{0};", AboxReportUtil.ScapeHtmlTagsCsv(columnValue));
                                                    }
                                                    break;
                                                }

                                                tableRowCount++;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        for (int j = 0; j < ColumnsTableField; j++)
                                        {
                                            csv += ";";
                                        }
                                    }
                                }
                                tablesCount++;

                                break;

                            default:

                                if (field.Code.EndsWith(".BarCode"))
                                {
                                    var barCodeColumn = columns.ElementAt(i);
                                    string barCodeValue = AboxReportUtil.GetFormatedValueForCsv(barCodeColumn.Key,obj.Properties[barCodeColumn.Key].Split(',')[1]);
                                    csv += AboxReportUtil.ScapeHtmlTagsCsv(barCodeValue) + ";";
                                    continue;
                                }

                                string value = AboxReportUtil.GetFormatedValueForCsv(column.Key,obj.Properties[column.Key]);
                                csv += AboxReportUtil.ScapeHtmlTagsCsv(value) + ";";

                                break;
                        }
                    }
                    else
                    {
                        string value = AboxReportUtil.GetFormatedValueForCsv(column.Key,obj.Properties[column.Key]);
                        csv += AboxReportUtil.ScapeHtmlTagsCsv(value) + ";";
                    }

                }

                csv += "\n";

                if (tableMatches != null)
                {
                    //Agregar filas restantes del metadato tabla
                    string RowExpression = "<tr[^>]*>(.*?)</tr>";
                    string ColumnExpression = "<td[^>]*>(.*?)</td>";

                    foreach (Match Table in tableMatches)
                    {
                        MatchCollection Rows = Regex.Matches(Table.Value, RowExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                        var tableRowCount = 0;

                        foreach (Match Row in Rows)
                        {
                            if (tableRowCount >= 2)
                            {
                                MatchCollection Columns = Regex.Matches(Row.Value, ColumnExpression, RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnoreCase);

                                var columnCount = 0;
                                foreach (Match Column in Columns)
                                {
                                    if (columnCount == 0)
                                    {
                                        for (int i = 1; i < positionTable; i++)
                                        {
                                            csv += ";";
                                        }
                                    }

                                    var columnValue = Column.Groups[1].Value.Replace("\r\n", "");
                                    csv += string.Format("{0};", AboxReportUtil.ScapeHtmlTagsCsv(columnValue));
                                    columnCount++;
                                }
                                csv += "\n";
                            }

                            tableRowCount++;
                        }
                    }
                }

                csv += "\n";
            }

            return csv;
        }

        #endregion

        #endregion

        #region xml

        public string GenerateXmlReport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties)
        {
            return BuildXml(aboxReport, objectWithProperties);
        }

       private static string BuildXml(AboxReport aboxReport, IEnumerable<ObjectWithProperties> objectWithProperties)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            stringBuilder.Append(string.Format("<entities>"));

            foreach (var obj in objectWithProperties)
            {
                stringBuilder.Append(string.Format("<{0}>", aboxReport.AboxReportType.Entity));

                foreach (var column in aboxReport.Columns)
                {
                    stringBuilder.Append(string.Format("<{0}>{1}</{0}>", column.Value, obj.Properties[column.Key]));
                }

                stringBuilder.Append(string.Format("</{0}>", aboxReport.AboxReportType.Entity));
            }

            stringBuilder.Append(string.Format("</entities>"));

            return stringBuilder.ToString();
        }

        #endregion

        #region Shared
        
        private static string GetWorkflowHeader(WorkflowInfo workflowInfo, ReportGroup rGroup)
        {
            string workflowHeaderTableCell = string.Format("{0} - {1}   No {2}: {3}    {4}: ({5} - {6})",
                                            workflowInfo.WorkflowName,
                                            AboxReportUtil.GetTranslateTag("Workflow", workflowInfo.GroupName),
                                            AboxReportUtil.GetTranslateTag("Core", "Contents"),
                                            rGroup.ContentAmount,
                                            AboxReportUtil.GetTranslateTag("Core", "Dates"),
                                            rGroup.MinDate,
                                            rGroup.MaxDate);

            return workflowHeaderTableCell;
        }

        private static string GetGroupHeader(string group, ReportGroup rGroup)
        {
            string groupHeaderTableCell = string.Format("{0}   No {1}: {2}    {3}: ({4} - {5})",
                                                           AboxReportUtil.ScapeHtmlTagsPdf(group),
                                                           AboxReportUtil.GetTranslateTag("Core", "Contents"),
                                                           rGroup.ContentAmount,
                                                           AboxReportUtil.GetTranslateTag("Core", "Dates"),
                                                           rGroup.MinDate,
                                                           rGroup.MaxDate);

            return groupHeaderTableCell;
        }

        #endregion

        #region events
        
        public static event EventHandler<SaveEventArgs> BeforeExportReport;

        public void OnBeforeExportReport(AboxReport aboxReport, SaveEventArgs e)
        {
            if (BeforeExportReport != null)
            {
                BeforeExportReport(aboxReport, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterExportReport;

        public void OnAfterExportReport(AboxReport aboxReport, SaveEventArgs e)
        {
            if (AfterExportReport != null)
            {
                AfterExportReport(aboxReport, e);
            }
        }

        #endregion
    }
}