namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Domain;

    public class CaseFolderHolderPopupViewModel
    {
        public Document DocumentReference { get; set; }
        public IEnumerable<CaseFolderHolder> Items { get; set; }
    }
}
