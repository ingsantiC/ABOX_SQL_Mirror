namespace Adapting.Common.Lucene
{
    using System;
    using System.IO;
    using global::Lucene.Net.Documents;

    /// <summary>
    /// Extensiones para simplificar añadir campos a un <see cref="Document"/> de Lucene.
    /// 
    /// Inspirado en: http://svn.apache.org/viewvc/pdfbox/trunk/src/main/java/org/apache/pdfbox/searchengine/lucene/LucenePDFDocument.java?view=markup
    /// </summary>
    public static class LuceneDocumentExtensions
    {
        private static DateTools.Resolution _defaultResolution = DateTools.Resolution.SECOND;

        /// <summary>
        /// Conviete una fecha a un string adecuado para Lucene.
        /// </summary>
        /// <param name="time">Fecha a convertir</param>
        /// <returns>Un string con la fecha en el formato de Lucene.</returns>
        public static string DateToString(this DateTime time)
        {
            return DateTools.DateToString(time, _defaultResolution);
        }

        /// <summary>
        /// Añade un campo a un <see cref="Document" /> de Lucene.
        /// </summary>
        /// <param name="document">Documento de Lucene.</param>
        /// <param name="name">Nombre del campo.</param>
        /// <param name="value">Valor del campo.</param>
        public static void AddKeywordField(this Document document, string name, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                document.Add(new Field(name, value, Field.Store.YES, Field.Index.UN_TOKENIZED)); // Era NOT_ANALYZED
            }
        }

        /// <summary>
        /// Añade un campo de texto a un <see cref="Document" /> de Lucene.
        /// </summary>
        /// <param name="document">Documento de Lucene.</param>
        /// <param name="name">Nombre del campo.</param>
        /// <param name="value">Valor del campo.</param>
        public static void AddTextField(this Document document, string name, TextReader value)
        {
            if (value != null)
            {
                document.Add(new Field(name, value));
            }
        }

        /// <summary>
        /// Añade un campo de texto a un <see cref="Document" /> de Lucene.
        /// </summary>
        /// <param name="document">Documento de Lucene.</param>
        /// <param name="name">Nombre del campo.</param>
        /// <param name="value">Valor del campo.</param>
        public static void AddTextField(this Document document, string name, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                document.Add(new Field(name, value, Field.Store.YES, Field.Index.TOKENIZED)); // Era ANALYZED
            }
        }

        /// <summary>
        /// Añade una fecha como un campo de texto a un <see cref="Document" /> de Lucene.
        /// </summary>
        /// <param name="document">Documento de Lucene.</param>
        /// <param name="name">Nombre del campo.</param>
        /// <param name="value">Valor del campo como fecha.</param>
        public static void AddTextField(this Document document, string name, DateTime? value)
        {
            if (value.HasValue)
            {
                document.AddTextField(name, DateTools.DateToString(value.Value, _defaultResolution));
            }
        }

        /// <summary>
        /// Añade un campo no indexado a un <see cref="Document" /> de Lucene.
        /// </summary>
        /// <param name="document">Documento de Lucene.</param>
        /// <param name="name">Nombre del campo.</param>
        /// <param name="value">Valor del campo.</param>
        public static void AddUnindexedField(this Document document, string name, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                document.Add(new Field(name, value, Field.Store.YES, Field.Index.NO));
            }
        }

        /// <summary>
        /// Añade un campo no almacenado (sólo indexado) a un <see cref="Document" /> de Lucene.
        /// </summary>
        /// <param name="document">Documento de Lucene.</param>
        /// <param name="name">Nombre del campo.</param>
        /// <param name="value">Valor del campo.</param>
        public static void AddUnstoredKeywordField(this Document document, string name, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                document.Add(new Field(name, value, Field.Store.NO, Field.Index.UN_TOKENIZED)); // Era NOT_ANALYZED
            }
        }
    }
}
