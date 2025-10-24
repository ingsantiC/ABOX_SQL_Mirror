namespace Adapting.Document.Models
{
    using Core.Web.Models;
    using Document.Domain;

    /// <summary>
    /// Representa el modelo para las estadísticas del Document
    /// </summary>
    public class DocumentStatsViewModel : BaseViewModel    
    {
        public Folder Item { get; set; }

        public int Last7DaysDocuments { get; set; }

        public int Last30DaysDocuments { get; set; }

        public int TotalDocuments { get; set; }

        public int Last7DaysCaseFolders { get; set; }

        public int Last30DaysCaseFolders { get; set; }

        public int TotalCaseFolders { get; set; }

        public int Last7DaysDocumentTypes { get; set; }

        public int Last30DaysDocumentTypes { get; set; }

        public int TotalDocumentTypes { get; set; }
    }
}
