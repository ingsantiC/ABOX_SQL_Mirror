namespace Adapting.Common.Messaging.Impl
{
    using System.Collections.Generic;
    using System.IO;
    using iTextSharp.text.pdf;

    /// <summary>
    /// Motor de plantillas para archivos PDF.
    /// </summary>
    public class PdfTemplateEngine : HtmlTemplateEngine
    {
        /// <summary>
        /// Extensión del archivo de entrada.
        /// </summary>
        public override string InputExtension
        {
            get { return "html"; }
        }

        /// <summary>
        /// Extensión del archivo de entrada.
        /// </summary>
        public override string OutputExtension
        {
            get { return "pdf"; }
        }

        /// <summary>
        /// Aplica la plantilla
        /// </summary>
        /// <param name="templateFile">Plantilla</param>
        /// <param name="outputFile">Documento de salida</param>
        /// <param name="fieldValues">Campos a sustituir</param>
        public override void ApplyTemplate(string templateFile, string outputFile, IList<TemplateFieldValue> fieldValues)
        {
            string htmlBaseFile = outputFile.Replace(".pdf", "_base.html");
            base.ApplyTemplate(templateFile, htmlBaseFile, fieldValues);
            iTextSharp.text.Document document = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 80, 50, 30, 65);
            document.Open();
            var stream = new FileStream(outputFile, FileMode.Create);
            var writer = PdfWriter.GetInstance(document, stream);
            //cambio por actualizacion de libreria
            using (var srHtml = new StringReader(htmlBaseFile))
            {
                //Parse the HTML
                iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, srHtml);
            }
            document.Close();
        }

        /// <summary>
        /// Trae la lista de codigos de metadatos insertados en la plantilla.
        /// </summary>
        public override string[] GetMetadataCodes(string templateFile)
        {
            return new string[] { };
        }
    }
}
