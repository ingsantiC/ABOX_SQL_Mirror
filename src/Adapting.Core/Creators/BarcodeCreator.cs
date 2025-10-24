namespace Adapting.Core.Creators
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Common.Util;
    using Contents;
    using iTextSharp.text;
    using iTextSharp.text.pdf;
    using File = System.IO.File;
    using Rectangle = iTextSharp.text.Rectangle;

    /// <summary>
    /// Generador de códigos de barras.
    /// </summary>
    public class BarcodeCreator
    {

        /// <summary>
        /// Genera un PDF con el código especificado.
        /// </summary>
        /// <param name="file">Fichero en el que guardar el PDF.</param>
        /// <param name="code">Código a guardar en el PDF.</param>
        /// <param name="title">Título a guardar en el PDF</param>
        public void CreateBarcodePdf(string file, string code, string title)
        {
            if (string.IsNullOrEmpty(file))
            {
                throw new ArgumentNullException(nameof(file));
            }

            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentNullException(nameof(code));
            }

            if (File.Exists(file))
            {
                File.Delete(file);
            }
                                    
            float x = GetX(code.Length);            

            PdfWriter writer;
            var doc = OpenPDFDoc(file, out writer, x);

            AddBarcodeToDocumentPDF(doc, code, title, writer);
            
            doc.Close();
        }

        /// <summary>
        /// Regla para adecuar el ancho del pdf a la longitud del código
        /// </summary>
        /// <param name="length">Longitud del código</param>
        /// <returns></returns>
        private static float GetX(float length)
        {
            return ((length / 10) + 3) * 72;
        }

        /// <summary>
        /// Genera un PDF con los códigos especificados
        /// </summary>
        /// <param name="file">Fichero en el que guardar el PDF.</param>
        /// <param name="entities">Listado de entidades a etiquetar</param>
        public void CreateBarcodePdf(string file, object entities)
        {
            var labeledContents = entities as IEnumerable<StaticContent>;

            if (string.IsNullOrEmpty(file))
            {
                throw new ArgumentNullException(nameof(file));
            }

            if (labeledContents == null)
            {
                throw new ArgumentNullException("LabeledContents");
            }

            if (File.Exists(file))
            {
                File.Delete(file);
            }

            if (labeledContents.Any())
            {
                var maxCodeLength = labeledContents.Max(x => x.Code.Length);

                PdfWriter writer;
                var doc = OpenPDFDoc(file, out writer, GetX(maxCodeLength));

                foreach (var labeledContent in labeledContents)
                {
                    var title = labeledContent.Name.Shorten(40);

                    AddBarcodeToDocumentPDF(doc, labeledContent.Code, title, writer);
                }

                doc.Close();
            }
        }

        private static void AddBarcodeToDocumentPDF(Document doc, string code, string title, PdfWriter writer)
        {
            var cb = writer.DirectContent;

            // CODE 128
            var code128 = new Barcode128 { Code = code, BarHeight = 40 };

            var image = code128.CreateImageWithBarcode(cb, null, null);

            // Title
            //ajustado por nueva libreria
            var font8 = new Font(Font.FontFamily.HELVETICA, 8);
            var p = new Paragraph(title, font8);

            if (title.Length > 60)
            {
                //ajustado por nueva libreria
                var font7 = new Font(Font.FontFamily.HELVETICA, 7);

                p = new Paragraph(title.Shorten(70), font7);
            }

            doc.Add(p);

            doc.Add(image);
        }

        private static Document OpenPDFDoc(string file, out PdfWriter writer)
        {
            return OpenPDFDoc(file, out writer, 288);
        }

        private static Document OpenPDFDoc(string file, out PdfWriter writer, float x)
        {
            var stream = new FileStream(file, FileMode.Create);
            
            // 288 = 4*72
            // 108 = 1.5*72 
            var doc = new Document(new Rectangle(x, 108));

            doc.SetMargins(20, 20, 20, 20);

            writer = PdfWriter.GetInstance(doc, stream);

            doc.Open();

            return doc;
        }
    }
}
