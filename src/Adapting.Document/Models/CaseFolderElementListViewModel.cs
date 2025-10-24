namespace Adapting.Document.Models
{
    using Core.Web.Models;
    using Domain;

    public class CaseFolderElementListViewModel : ListViewModel<CaseFolderElement>
    {   
        public int id { get; set; }
        public CaseFolderType RelatedCaseFolderType { get; set; }

    }


}
