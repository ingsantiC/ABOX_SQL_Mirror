namespace Adapting.Network.Services.PdfGenerators
{
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Application;
    using Core.Contents;
    using Core.Web.Extensions;
    using Web.Helpers.Parsers;
    using iTextSharp.text;
    using iTextSharp.text.pdf;
    using System.Reflection;
    using System;
    using System.Collections.Generic;
    using Adapting.Common.Culture;

    public class PdfStaticContentGenerator : PdfBaseGenerator
    {
        public object StaticContent { get; private set; }

        public IAuditService AuditService { get; private set; }

        public IContentService ContentService { get; private set; }

        public PdfStaticContentGenerator(IAuditService auditService, IContentService contentService, object staticContent, Controller controller)
            : base(controller)
        {
            AuditService = auditService;
            StaticContent = staticContent;
            ContentService = contentService;

            PdfByteArray = BuildPdf();
        }

        public override void DrawHeader(Document doc, PdfWriter writer)
        {
            //ajuste por libreria nueva
            PdfContentByte cb = writer.DirectContent;
            var properties = StaticContent.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var propertyName = GetPropertyValue(properties, StaticContent, "Name");
            String headeReport = "";
            if (propertyName != null)
            {
                if (propertyName is CultureString)
                {
                    CultureString culture = (CultureString)propertyName;
                    headeReport = culture.SingleString;
                }
                else
                {
                    headeReport = propertyName.ToString();
                }
            }
            var header = new Phrase(headeReport, new Font(Font.FontFamily.HELVETICA, 13, Font.BOLD));

            ColumnText.ShowTextAligned(cb, Element.ALIGN_CENTER, header, (doc.Right - doc.Left) / 2 + doc.LeftMargin, doc.Top + 10, 0);
        }

        public override void DrawPdf(Document doc)
        {

            var properties = StaticContent.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            //ajuste por libreria nueva
            var font10 = new Font(Font.FontFamily.HELVETICA, 10);
            var font10Bold = new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD);
            var fontHeader = new Font(Font.FontFamily.HELVETICA, 13, Font.BOLD);
            var propertyId = GetPropertyValue(properties, StaticContent, "Id");
            Guid.TryParse(propertyId != null? propertyId.ToString() : string.Empty, out Guid id);
            var contentStats = ContentService.FindAllContentLogs().Where(x=>x.StaticContent.Id == id).OrderByDescending(x=> x.Date);

            if (contentStats.Count() > 0)
            {
                var tableStats = new PdfPTable(new float[] { 40, 30, 30 }) { HorizontalAlignment = Element.ALIGN_LEFT };

                var headerStats = new Paragraph(Controller.Resource("Document, AccessLog"), fontHeader) { Alignment = Element.ALIGN_CENTER };
                doc.Add(headerStats);
                doc.Add(new Paragraph("\n"));

                tableStats.AddCell(new Phrase(Controller.Resource("Core, User"), font10Bold));
                tableStats.AddCell(new Phrase(Controller.Resource("Core, Date"), font10Bold));
                tableStats.AddCell(new Phrase("Ip", font10Bold));



                foreach (var contentStat in contentStats)
                {
                    tableStats.AddCell(new Phrase(contentStat.User == null ? "Anonymous" : contentStat.User.FullName, font10));
                    tableStats.AddCell(new Phrase(contentStat.Date.ToLocalTime().ToString(), font10));
                    tableStats.AddCell(new Phrase(contentStat.Ip, font10));
                }

                doc.Add(tableStats);
                doc.Add(new Paragraph("\n"));
            }

            List<EventLog> events = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == id).OrderByDescending(x => x.Date).ToList();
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

        private object GetPropertyValue(PropertyInfo[] properties, object item, string propertyName)
        {
            var property = properties.FirstOrDefault(x => x.Name == propertyName);

            if (property != null)
            {
                return property.GetValue(item, null);
            }

            return null;
        }

    }
}
