using Syncfusion.Pdf;
using Syncfusion.Pdf.Parsing;

namespace Adapting.Core.Web.Search
{
    using System;
    using System.IO;
    using Common.Util;


    public class PdfSyncfusionFilterParser : CommonIFilterParser
    {
        private PdfLoadedDocument loadedDocument;

        public PdfSyncfusionFilterParser(string fileName)
            : base(fileName)
        {
            // Load an existing PDF document.
            loadedDocument = new PdfLoadedDocument(fileName);
        }

        public override string GetAuthor()
        {
            return loadedDocument != null ? loadedDocument.DocumentInformation.Author : base.GetAuthor();
        }

        public override DateTime? GetCreationDate()
        {
            return loadedDocument != null ? loadedDocument.DocumentInformation.CreationDate : base.GetCreationDate();
        }

        public override string GetCreator()
        {
            return loadedDocument != null ? loadedDocument.DocumentInformation.Creator : base.GetCreator();
        }

        public override string GetKeywords()
        {
            return loadedDocument != null ? loadedDocument.DocumentInformation.Keywords : base.GetKeywords();
        }

        public override DateTime? GetModificationDate()
        {
            return loadedDocument != null ? loadedDocument.DocumentInformation.ModificationDate : base.GetModificationDate();
        }

        public override string GetProducer()
        {
            return loadedDocument != null ? loadedDocument.DocumentInformation.Producer : base.GetProducer();
        }

        public override string GetSubject()
        {
            return loadedDocument != null ? loadedDocument.DocumentInformation.Subject : base.GetSubject();
        }

        public override string GetTitle()
        {
            return loadedDocument != null ? loadedDocument.DocumentInformation.Title : base.GetTitle();
        }

        public override void Close()
        {
            if (loadedDocument != null)
            {
                loadedDocument.Close(true);
            }
        }

        public override bool ExtractText(out string text)
        {
            if (loadedDocument != null)
            {
                // Loading page collections
                PdfLoadedPageCollection loadedPages = loadedDocument.Pages;

                string extractedText = string.Empty;

                // Extract text from existing PDF document pages
                foreach (PdfLoadedPage lpage in loadedPages)
                {

                    extractedText += lpage.ExtractText();

                }
                text = extractedText.StripTabsAndNewlines();
            }
            else
            {
                text = string.Empty;
            }
            return true;
        }

        public override bool ExtractText(string outFileName)
        {
            return false;
        }

        public override bool ExtractText(Stream outputStream)
        {
            return false;
        }
    }
}
