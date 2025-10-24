namespace Adapting.Document.Models
{
    using Domain;

    public class CaseFolderHistoryFormViewModel : HistoryFormViewModelBase<CaseFolder>
    {
        public string CaseFolderCode { get; set; }

        public int TotalMessage { get; set; }
    }
}
