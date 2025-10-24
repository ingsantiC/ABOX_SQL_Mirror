namespace Adapting.Document.Models
{
    using Domain;

    public class DocumentHistoryFormViewModel : HistoryFormViewModelBase<Document>
    {
        public bool CanChangeDocumentTypeOnHolder { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la transición que ha intentado ejecutar el documento
        /// </summary>
        public string Transition { get; set; }

        public string DocumentCode { get; set; }

        public string DocumentVersion { get; set; }

        /// <summary>
        /// Indica si se deben mostrar las estadísticas de acceso al documento
        /// </summary>
        public bool ShowStats { get; set; }


        public int TotalMessage { get; set; }

    

    }
}
