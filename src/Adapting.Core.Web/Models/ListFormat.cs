namespace Adapting.Core.Web.Models
{
    /// <summary>
    /// Enumera los diferentes tipos de formato en los que se puede representar un listado
    /// </summary>
    public static class ListFormat
    {
     
        /// <summary>
        /// Comma-Separated Values
        /// </summary>
        public static string Csv = "text/plain";

        /// <summary>
        /// Extensible Markup Language
        /// </summary>
        public static string Xml = "text/xml";

        /// <summary>
        /// Portable document format
        /// </summary>
        public static string Pdf = "application/pdf";

        /// <summary>
        /// OpenXML Document
        /// </summary>
        public static string Docx = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

        /// <summary>
        /// Vista de impresión
        /// </summary>
        public static string Print = "text/html";


        
    }
}