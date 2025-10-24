using System.Text;
using DocumentFormat.OpenXml.Wordprocessing;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;

namespace Adapting.Common.Messaging.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using Adapting.Common.Util;
    using DocumentFormat.OpenXml.Packaging;
    using Syncfusion.Pdf.Barcode;

    /// <summary>
    /// Motor de plantillas para ficheros docx de Word 2007
    /// </summary>
    public class DocxTemplateEngine : OpenXmlTemplateEngineBase
    {

        private const string WordmlNamespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        private const string WordANamespace = "http://schemas.openxmlformats.org/drawingml/2006/main";
        private const string WordPicNamespace = "http://schemas.openxmlformats.org/drawingml/2006/picture";
        private const string WordRNamespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        private const string WordWpNamespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing";
        
        /// <summary>
        /// 
        /// </summary>
        public override string InputExtension
        {
            get { return "docx"; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override string OutputExtension
        {
            get { return "docx"; }
        }

        /// <summary>
        /// Trae la lista de codigos de metadatos insertados en la plantilla.
        /// </summary>
        public override string[] GetMetadataCodes(string templateFile)
        {
            string[] result = new string[] { };
            using (var wordDoc = WordprocessingDocument.Open(templateFile, true))
            {
                var nt = new NameTable();
                var nsManager = new XmlNamespaceManager(nt);
                nsManager.AddNamespace("w", WordmlNamespace);
                nsManager.AddNamespace("a", WordANamespace);
                nsManager.AddNamespace("pic", WordPicNamespace);
                nsManager.AddNamespace("r", WordRNamespace);
                nsManager.AddNamespace("wp", WordWpNamespace);
                XmlDocument xDoc = new XmlDocument();
                xDoc.XmlResolver = null;
                xDoc.Load(wordDoc.MainDocumentPart.GetStream());

                XmlNodeList nodeList = xDoc.SelectNodes(@"./w:document/w:body//w:sdt", nsManager);

                if (nodeList != null)
                {
                    foreach (XmlElement node in nodeList)
                    {
                        if (node.SelectSingleNode(@"./w:sdtPr/w:tag", nsManager) != null)
                        {
                            string tagNode = node.SelectSingleNode(@"./w:sdtPr/w:tag", nsManager).Attributes["w:val"].Value;
                            TemplateStringBuilder cleanCode = new TemplateStringBuilder(tagNode);
                            if (!string.IsNullOrEmpty(cleanCode.Condition))
                                tagNode = cleanCode.Code;

                            if(!string.IsNullOrEmpty(tagNode)) result = result.Union(new string[] { tagNode }).ToArray();
                        }
                    }
                }

                // Buscamos etiquetas en el encabezado
                var xDocH = new XmlDocument();
                xDocH.XmlResolver = null;
                IdPartPair hdr = null;

                for (int i = 0; i < wordDoc.MainDocumentPart.Parts.ToList().Count(); i++)
                {
                    var value = wordDoc.MainDocumentPart.Parts.ToList()[i].OpenXmlPart.GetType().GetProperty("Header");
                    if (value != null)
                    {
                        hdr = wordDoc.MainDocumentPart.Parts.ToList()[i];
                        i = wordDoc.MainDocumentPart.Parts.ToList().Count();
                    }
                }

                if(hdr != null)
                {
                    xDocH.Load(hdr.OpenXmlPart.GetStream());
                    XmlNodeList nodeListH = xDocH.SelectNodes(@"./w:hdr/w:p//w:sdt", nsManager);

                    if (nodeListH != null)
                    {
                        foreach (XmlElement node in nodeListH)
                        {
                            if (node.SelectSingleNode(@"./w:sdtPr/w:tag", nsManager) != null)
                            {
                                string tagNode = node.SelectSingleNode(@"./w:sdtPr/w:tag", nsManager).Attributes["w:val"].Value;
                                TemplateStringBuilder cleanCode = new TemplateStringBuilder(tagNode);
                                if (!string.IsNullOrEmpty(cleanCode.Condition))
                                    tagNode = cleanCode.Code;

                                if (!string.IsNullOrEmpty(tagNode)) result = result.Union(new string[] { tagNode }).ToArray();
                            }
                        }
                    }
                }
                wordDoc.Close();
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="templateFile"></param>
        /// <param name="outputFile"></param>
        /// <param name="fieldValues"></param>
        public override void ApplyTemplate(string templateFile, string outputFile, IList<TemplateFieldValue> fieldValues)
        {
            CopyTemplate(templateFile, outputFile);
            if (fieldValues == null || !fieldValues.Any()) return;
            AttachHtmlToDocumentSpire(outputFile, fieldValues);

            using (var wordDoc = WordprocessingDocument.Open(outputFile, true))
            {
                NameTable nt = new NameTable();
                XmlNamespaceManager nsManager = new XmlNamespaceManager(nt);
                nsManager.AddNamespace("w", WordmlNamespace);
                nsManager.AddNamespace("a", WordANamespace);
                nsManager.AddNamespace("pic", WordPicNamespace);
                nsManager.AddNamespace("r", WordRNamespace);
                nsManager.AddNamespace("wp", WordWpNamespace);

                XmlDocument xDoc = new XmlDocument();
                xDoc.XmlResolver = null;
                xDoc.Load(wordDoc.MainDocumentPart.GetStream());
                XmlNodeList nodeList = xDoc.SelectNodes(@"./w:document/w:body//w:sdt", nsManager);

                if (nodeList != null)
                {
                    List<XmlElement> nodeListToRemove = new List<XmlElement>();
                    foreach (XmlElement node in nodeList)
                    {
                        XmlNode tagXmlNode = node.SelectSingleNode(@"./w:sdtPr/w:tag", nsManager);
                        if (tagXmlNode != null)
                        {
                            string tagNode = tagXmlNode.Attributes["w:val"].Value;
                            XmlNodeList textNode = node.SelectNodes(@"./w:sdtContent/w:r/w:t", nsManager) ?? node.SelectNodes(@"./w:sdtContent/w:p/w:r/w:t", nsManager);
                            XmlNode textNode2 = null;
                            if (textNode.Count==0)
                            {
                                textNode2 = node.SelectSingleNode(@"./w:sdtContent/w:r/w:t", nsManager) ?? node.SelectSingleNode(@"./w:sdtContent/w:p/w:r/w:t", nsManager);
                            }
                            else
                            {
                                foreach (var t in textNode)
                                {
                                    try
                                    {
                                        if (t != textNode.Item(0))
                                        {
                                            t.GetType().GetProperty("InnerText").SetValue(t, "", null);
                                        }
                                    }
                                    catch (Exception)
                                    {
                                        continue;
                                    }
                                }
                            }
                            XmlNodeList imageNode = node.GetElementsByTagName("a:blip");
                            bool hasCondition = false;
                            TemplateStringBuilder cleanCode = new TemplateStringBuilder(tagNode);
                            if (!string.IsNullOrEmpty(cleanCode.Condition))
                            {
                                tagNode = cleanCode.Code;
                                hasCondition = true;
                            }

                            TemplateFieldValue field = fieldValues.FirstOrDefault(x => x.Code == tagNode);
                            if (field != null)
                            {
                                if (!string.IsNullOrEmpty(field.Value) && !string.IsNullOrWhiteSpace(field.Value))
                                {
                                    if (hasCondition)
                                    {
                                        if (!ValidateCondition(cleanCode, field))
                                        {
                                            nodeListToRemove.Add(node);
                                        }
                                        continue;
                                    }

                                    if (tagNode == "barcode[this.code]")
                                    {
                                        if (imageNode.Count != 0)
                                        {
                                            string imageId = imageNode[0].Attributes["r:embed"].Value;
                                            wordDoc.MainDocumentPart.DeletePart(imageId);
                                            ImagePart imagePart = wordDoc.MainDocumentPart.AddImagePart("image/png", imageId);
                                            PdfCode128BBarcode barcode = new PdfCode128BBarcode();
                                            //Set the height and text for barcode
                                            barcode.BarHeight = 40f;
                                            barcode.Text = field.Value;
                                            //Convert the barcode to image
                                            Image barcodeImage = barcode.ToImage();
                                            //Save the image
                                            var barcodePath = System.IO.Path.GetTempPath() + "barcode" + field.Value + ".png";
                                            if (!string.IsNullOrEmpty(barcodePath))
                                            {
                                                barcodeImage.Save(barcodePath, ImageFormat.Png);
                                                MemoryStream ms = new MemoryStream(System.IO.File.ReadAllBytes(barcodePath));
                                                imagePart.FeedData(ms);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (textNode != null && textNode.Count != 0)
                                        {
                                            AppendNewLines(xDoc, textNode.Item(0), SetValue(field.Type, field.Value));
                                        }
                                        else if (textNode2 != null)
                                        {
                                            AppendNewLines(xDoc, textNode2, SetValue(field.Type, field.Value));
                                        }

                                        if (imageNode.Count != 0)
                                        {
                                            string imageId = imageNode[0].Attributes["r:embed"].Value;
                                            wordDoc.MainDocumentPart.DeletePart(imageId);
                                            ImagePart imagePart = wordDoc.MainDocumentPart.AddImagePart("image/png", imageId);

                                            if (!string.IsNullOrEmpty(field.Value))
                                            {
                                                var ms = new MemoryStream(System.IO.File.ReadAllBytes(field.Value));
                                                imagePart.FeedData(ms);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    nodeListToRemove.Add(node);
                                }
                            }
                            else
                            {
                                nodeListToRemove.Add(node);
                            }
                        }
                        else
                        {
                            nodeListToRemove.Add(node);
                        }
                    }

                    foreach(XmlElement item in nodeListToRemove)
                    {
                        XmlNode parent = item.ParentNode;
                        parent.RemoveChild(item);
                    }
                }

                string documentXml = xDoc.OuterXml;
                using (var sw = new StreamWriter(wordDoc.MainDocumentPart.GetStream(FileMode.Create)))
                {
                    sw.Write(documentXml);
                    sw.Close();
                }

                IdPartPair hdr = null;
                for (int i = 0; i < wordDoc.MainDocumentPart.Parts.ToList().Count(); i++)
                {
                    var value = wordDoc.MainDocumentPart.Parts.ToList()[i].OpenXmlPart.GetType().GetProperty("Header");

                    if (value != null)
                    {
                        hdr = wordDoc.MainDocumentPart.Parts.ToList()[i];
                        i = wordDoc.MainDocumentPart.Parts.ToList().Count();
                    }
                }

                if (hdr != null)
                {
                    var str = SetValueInHeader(hdr, fieldValues);

                    using (var sw = new StreamWriter(hdr.OpenXmlPart.GetStream(FileMode.Create)))
                    {
                        if (!string.IsNullOrEmpty(str))
                        {
                            sw.Write(str);
                            sw.Close();
                        }
                    }
                }
                wordDoc.Close();
            }
        }

        private string SetValueInHeader(IdPartPair hdr, IList<TemplateFieldValue> fieldValues)
        {
            XmlDocument xDocH = new XmlDocument();
            xDocH.XmlResolver = null;
            NameTable nt = new NameTable();
            XmlNamespaceManager nsManager = new XmlNamespaceManager(nt);
            nsManager.AddNamespace("w", WordmlNamespace);
            nsManager.AddNamespace("a", WordANamespace);
            nsManager.AddNamespace("pic", WordPicNamespace);
            nsManager.AddNamespace("r", WordRNamespace);
            nsManager.AddNamespace("wp", WordWpNamespace);
            

            if (string.IsNullOrEmpty(hdr.RelationshipId))
            {
                return "";
            }
            try
            {
                xDocH.Load(hdr.OpenXmlPart.GetStream());
            }
            catch(Exception)
            {
                return "";
            }
            
            XmlNodeList nodeListH = xDocH.SelectNodes(@"./w:hdr/w:p//w:sdt", nsManager);
            if (nodeListH != null)
            {
                foreach (XmlElement node in nodeListH)
                {
                    if (node.SelectSingleNode(@"./w:sdtPr/w:tag", nsManager) != null)
                    {
                        string tagNode = node.SelectSingleNode(@"./w:sdtPr/w:tag", nsManager).Attributes["w:val"].Value;
                        XmlNodeList textNode = node.SelectNodes(@"./w:sdtContent/w:r/w:t", nsManager) ?? node.SelectNodes(@"./w:sdtContent/w:p/w:r/w:t", nsManager);
                        XmlNode textNode2 = null;
                        if (textNode.Count == 0)
                        {
                            textNode2 = node.SelectSingleNode(@"./w:sdtContent/w:r/w:t", nsManager) ?? node.SelectSingleNode(@"./w:sdtContent/w:p/w:r/w:t", nsManager);
                        }
                        else
                        {
                            foreach (var t in textNode)
                            {
                                try
                                {
                                    if (t != textNode.Item(0))
                                    {
                                        t.GetType().GetProperty("InnerText").SetValue(t, "", null);
                                    }
                                }
                                catch (Exception)
                                {
                                    continue;
                                }
                            }
                        }

                        bool hasCondition = false;
                        TemplateStringBuilder cleanCode = new TemplateStringBuilder(tagNode);
                        if (!string.IsNullOrEmpty(cleanCode.Condition))
                        {
                            tagNode = cleanCode.Code;
                            hasCondition = true;
                        }

                        TemplateFieldValue field = fieldValues.FirstOrDefault(x => x.Code == tagNode);
                        if(field != null && !string.IsNullOrEmpty(field.Value) && !string.IsNullOrWhiteSpace(field.Value))
                        {
                            if (hasCondition)
                            {
                                if (!ValidateCondition(cleanCode, field)) continue;
                            }

                            if (textNode != null || textNode2 != null)
                            {
                                AppendNewLines(xDocH, textNode?.Count == 0 ? textNode2 : textNode.Item(0), SetValue(field.Type, field.Value));
                            }
                        }
                    }
                }
                return xDocH.OuterXml;
            }
            return xDocH.OuterXml;
        }

        private bool ValidateCondition(TemplateStringBuilder templateBuilder, TemplateFieldValue field)
        {
            string[] values = templateBuilder.Value.ToLower().Split(',');

            switch (templateBuilder.Condition.ToLower())
            {
                case "nocontains":
                    foreach(string value in values)
                    {
                        if (field.Value.ToLower().Contains(value))
                        {
                            return false;
                        }
                    }
                    break;
                case "contains":
                    foreach (string value in values)
                    {
                        if (field.Value.ToLower().Contains(value))
                        {
                            return true;
                        }
                    }
                    return false;
                case "noequal":
                    foreach (string value in values)
                    {
                        if (field.Value.ToLower() == value)
                        {
                            return false;
                        }
                    }
                    break;
                case "equal":
                    foreach (string value in values)
                    {
                        if (field.Value.ToLower() == value)
                        {
                            return true;
                        }
                    }
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Aplica la plantilla
        /// </summary>
        /// <param name="templateFile">Plantilla original</param>
        /// <param name="outputFile">Documento con los campos sustituidos</param>
        /// <param name="fieldValues">Valores a sustituir en la plantilla</param>
        public override void ApplyTemplate(string templateFile, string outputFile, IDictionary<Guid, TemplateFieldValue> fieldValues)
        {
            List<TemplateFieldValue> values = fieldValues.Select(value => value.Value).ToList();
            ApplyTemplate(templateFile, outputFile, values);
        }

        private void AppendNewLines(XmlDocument xDoc, XmlNode node, string value)
        {
            bool firstTime = true;
            string[] lines = value.Split(new[] { "\r\n" }, StringSplitOptions.None);
            foreach (string line in lines)
            {
                if(firstTime)
                {
                    node.InnerText = line;
                    firstTime = false;
                }
                else
                {
                    node.ParentNode.AppendChild(xDoc.CreateNode(XmlNodeType.Element, "w:br", WordmlNamespace));
                    if(!string.IsNullOrWhiteSpace(line))
                    {
                        var newNode = xDoc.CreateNode(XmlNodeType.Element, "w:t", WordmlNamespace);
                        newNode.InnerText = line;
                        node.ParentNode.AppendChild(newNode);
                    }
                }
            }
        }

        private void AttachHtmlToDocumentAltChunk(string outputFile, IList<TemplateFieldValue> fieldValues)
        {
            using (var wordDocHtml = WordprocessingDocument.Open(outputFile, true))
            {
                foreach (var field in fieldValues)
                {
                    CreateAltChunkHtmlParagraph(wordDocHtml.MainDocumentPart, field);
                }
                wordDocHtml.MainDocumentPart.Document.Save();
                wordDocHtml.Close();
            }
        }

        public void CreateAltChunkHtmlParagraph(MainDocumentPart mainPart, TemplateFieldValue field)
        {
            var htmlParagraph = mainPart?.Document?.Body
                ?.Elements<Paragraph>()
                ?.FirstOrDefault(x => x.InnerText == $"{{{field.Code}}}");

            if (htmlParagraph != null)
            {
                string html = @"<html>
                            <head/>
                            <body>" +
                              field.Value +
                              @"</body>
                        </html>";

                string altChunkId = "AltChunkId_" + field.Code;
                AlternativeFormatImportPart chunk =
                    mainPart.AddAlternativeFormatImportPart("application/xhtml+xml", altChunkId);
                MemoryStream ms = new MemoryStream(new UTF8Encoding(true).GetPreamble()
                    .Concat(Encoding.UTF8.GetBytes(html)).ToArray());
                chunk.FeedData(ms);
                AltChunk altChunk = new AltChunk();
                altChunk.Id = altChunkId;
                mainPart.Document.Body.InsertAfter(altChunk, htmlParagraph);
                mainPart.Document.Body.RemoveChild(htmlParagraph);
            }
        }

        private void AttachHtmlToDocumentSpire(string outputFile, IList<TemplateFieldValue> fieldValues)
        {
            using (var document = new Spire.Doc.Document(outputFile))
            {
                bool haveChanges = false;
                foreach (TemplateFieldValue field in fieldValues)
                {
                    if (CreateSpireHtmlParagraph(document, field))
                    {
                        haveChanges = true;
                    }
                }

                if (haveChanges)
                {
                    document.SaveToFile(outputFile);
                }
            }
        }

        private bool CreateSpireHtmlParagraph(Spire.Doc.Document document, TemplateFieldValue field)
        {
            bool result = false;
            //Find all text which will be replaced.
            TextSelection[] selections = document.FindAllString($"{{{field.Code}}}", false, true);
            if (selections == null || !selections.Any()) return result;

            string html = @"<html>
                            <head/>
                            <body>" +
                          field.Value +
                          @"</body>
                        </html>";

            //collect the objects which is used to replace text
            List<DocumentObject> replacement = new List<DocumentObject>();
            //create a temporary section
            Section tempSection = document.AddSection();
            //add a paragraph to append html
            var par = tempSection.AddParagraph();
            par.AppendHTML(html);
            //get the objects in temporary section
            foreach (DocumentObject obj in tempSection.Body.ChildObjects)
            {
                replacement.Add(obj);
            }

            List<SpireTextRangeLocation> locations = new List<SpireTextRangeLocation>();
            foreach (TextSelection selection in selections)
            {
                locations.Add(new SpireTextRangeLocation(selection.GetAsOneRange()));
            }
            locations.Sort();

            foreach (SpireTextRangeLocation location in locations)
            {
                //replace the text with HTML
                ReplaceWithHTMLSpire(location, replacement);
                result = true;
            }
            //remove the temp section
            document.Sections.Remove(tempSection);
            return result;
        }

        private static void ReplaceWithHTMLSpire(SpireTextRangeLocation location, List<DocumentObject> replacement)
        {
            //textRange index
            int index = location.Index;
            //get owener paragraph
            var paragraph = location.Owner;
            //get owner text body
            var sectionBody = paragraph.OwnerTextBody;
            //get the index of paragraph in section
            int paragraphIndex = sectionBody.ChildObjects.IndexOf(paragraph);
            int replacementIndex = -1;
            if (index == 0)
            {
                //remove the first child object
                paragraph.ChildObjects.RemoveAt(0);
                replacementIndex = sectionBody.ChildObjects.IndexOf(paragraph);
            }
            else if (index == paragraph.ChildObjects.Count - 1)
            {
                paragraph.ChildObjects.RemoveAt(index);
                replacementIndex = paragraphIndex + 1;
            }
            else
            {
                //split owner paragraph
                var paragraph1 = (Spire.Doc.Documents.Paragraph)paragraph.Clone();
                while (paragraph.ChildObjects.Count > index)
                {
                    paragraph.ChildObjects.RemoveAt(index);
                }
                int i = 0;
                int count = index + 1;
                while (i < count)
                {
                    paragraph1.ChildObjects.RemoveAt(0);
                    i += 1;
                }
                sectionBody.ChildObjects.Insert(paragraphIndex + 1, paragraph1);
                replacementIndex = paragraphIndex + 1;
            }
            //insert replacement
            for (int i = 0; i <= replacement.Count - 1; i++)
            {
                sectionBody.ChildObjects.Insert(replacementIndex + i, replacement[i].Clone());
            }
        }

        public class SpireTextRangeLocation : IComparable<SpireTextRangeLocation>
        {
            public SpireTextRangeLocation(TextRange text)
            {
                this.Text = text;
            }

            public TextRange Text
            {
                get { return m_Text; }
                set { m_Text = value; }
            }

            private TextRange m_Text;
            public Spire.Doc.Documents.Paragraph Owner
            {
                get { return this.Text.OwnerParagraph; }
            }

            public int Index
            {
                get { return this.Owner.ChildObjects.IndexOf(this.Text); }
            }

            public int CompareTo(SpireTextRangeLocation other)
            {
                return -(this.Index - other.Index);
            }
        }
    }
}
