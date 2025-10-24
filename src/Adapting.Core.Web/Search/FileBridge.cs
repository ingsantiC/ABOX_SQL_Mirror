using Adapting.Core.Web.Settings;

namespace Adapting.Core.Web.Search
{
    using System;
    using System.IO;
    using Common.Providers;
    using Lucene.Net.Documents;
    using NHibernate.Search.Bridge;
    using Adapting.Common.Lucene;
    using File = Core.Contents.File;
    using System.Linq;

    /// <summary>
    /// Los campos los saco de:
    /// http://www.pdfbox.org/javadoc/org/pdfbox/searchengine/lucene/LucenePDFDocument.html
    /// 
    /// Y son los siguientes:
    /// path  	File system path if loaded from a file
    /// url 	URL to PDF document
    /// contents 	Entire contents of PDF document, indexed but not stored
    /// summary 	First 500 characters of content
    /// modified 	The modified date/time according to the url or path
    /// uid 	A unique identifier for the Lucene document.
    /// CreationDate 	From PDF meta-data if available
    /// Creator 	From PDF meta-data if available
    /// Keywords 	From PDF meta-data if available
    /// ModificationDate 	From PDF meta-data if available
    /// Producer 	From PDF meta-data if available
    /// Subject 	From PDF meta-data if available
    /// Trapped 	From PDF meta-data if available
    /// </summary>
    public class FileBridge : IFieldBridge
    {
        public void Set(string name, object value, Document document, Field.Store store, Field.Index index, float? boost)
        {
            var file = value as File;

            if (file == null) return;

            document.AddTextField("FileName", (string.IsNullOrEmpty(file.Name) ? file.Path : Path.GetFileNameWithoutExtension(file.Name)));

            var path = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath(file.RepositoryName), file.Path);

            document.AddUnindexedField("path", path.Replace("/", "\\"));
            document.AddUnindexedField("url", path.Replace("\\", "/"));

            document.AddKeywordField("modified", file.DateModified.DateToString());

            document.AddUnstoredKeywordField("uid", file.Id.ToString());

            var physicalPath = path;
            if(!path.Replace("/", "\\").StartsWith("\\"))
                physicalPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path.Replace("/", "\\").TrimStart('\\'));

            //Indexar la extensión
            var ext = Path.GetExtension(physicalPath);
            if (!string.IsNullOrEmpty(ext))
                document.AddTextField("FileExtension", ext.Substring(1)); 

            var isIndexed = false;
            if (!GlobalSettings.Current.IndexFilesEver)
            {
                try
                {
                    if (document.GetField("DateModified") != null)
                    {
                        var docModifiedDate = document.GetField("DateModified").StringValue();

                        if (!string.IsNullOrWhiteSpace(docModifiedDate))
                        {
                            const string datetimeFormat = "yyyyMMddHHmmssfff";
                            var dateModifiedDoc = DateTime.ParseExact(docModifiedDate, datetimeFormat, null);
                            var difSecDate = (dateModifiedDoc - file.DateModified).TotalSeconds;
                            if (difSecDate > 4 || difSecDate < -4)
                            {
                                isIndexed = true;
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    isIndexed = false;
                }
            }
            try
            {
                if(!isIndexed)
                {
                    if (System.IO.File.Exists(physicalPath) &&
                    GlobalSettings.Current.SupportedIndexedExtensions.Any(
                        x => x == Path.GetExtension(physicalPath).Remove(0, 1).ToLowerInvariant()))
                    {
                        AddContent(document, physicalPath);
                    }
                }
            }
            catch
            {
                //Código para capturar excepción
            }
        }

        private static void AddContent(Document document, string fileName)
        {
            var ext = Path.GetExtension(fileName);
            
            IDocumentParser parser;

            if (ext.ToLowerInvariant() == ".pdf")
            {
                try
                {
                    parser = new PdfSyncfusionFilterParser(fileName);
                }
                catch (Exception)
                {
                    parser = new PdfFilterParser(fileName);
                }
            }
            else
            {
                parser = new GenericFilterParser(fileName);
            }

            var ms = new MemoryStream();

            try
            {
                string result;
                if (parser.ExtractText(ms))
                {

                    ms.Flush();
                    ms.Position = 0;

                    result = new StreamReader(ms).ReadToEnd();
                }
                else
                {
                    parser.ExtractText(out result);
                    if (result.Length > 16383)
                    {
                        result = result.Substring(0, 16383);
                    }
                }

                document.AddTextField("contents", result);

                document.AddTextField("author", parser.GetAuthor());
                document.AddTextField("creationDate", parser.GetCreationDate());
                document.AddTextField("creator", parser.GetCreator());
                document.AddTextField("keywords", parser.GetKeywords());
                document.AddTextField("modificationDate", parser.GetModificationDate());
                document.AddTextField("producer", parser.GetProducer());
                document.AddTextField("subject", parser.GetSubject());
                document.AddTextField("title", parser.GetTitle());

                var summarySize = Math.Min(result.Length, 500);
                var summary = result.Substring(0, summarySize);

                // Add the summary as an UnIndexed field, so that it is stored and returned
                // with hit documents for display.
                document.AddUnindexedField("summary", summary);

                parser.Close();
            }
            catch (ArgumentException)
            {
                // Aquí entra cuando no hay ningún filtro definido
            }
            finally
            {
                ms.Close();
                ms.Dispose();
            }
        }
    }
}
