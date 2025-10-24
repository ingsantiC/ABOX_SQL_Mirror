namespace Adapting.Document.Models
{
    using System.Linq;
    using System.Web.Mvc;
    using Helpers;
    using System.Collections.Generic;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    public class CaseFolderBrowserFilter
    {

        public bool CanViewArchived { get; set; }
        public SelectList Entities { get; set; }
        public string SearchIn { get; set; }
        public string FilterString { get; set;}
        public bool? IsArchived { get; set; }
        public IList<CaseFolderHolder> Holders { get; set; }
        public IList<Document> Documents { get; set; }

        /// <summary>
        /// Indica si se muestran solo los huecos rellenos
        /// </summary>
        public bool ShowOnlyLinked { get; set; }

        public DocumentFilter DocumentFilter { get; set; }
        public CaseFolderHolderFilter HolderFilter { get; set; }

        public CaseFolderType CaseFolderType { get; set; }

        public IList<CaseFolderType> AllCaseFolderTypes
        {
            get
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                if (documentService != null)
                {
                    return documentService.FindAllCaseFolderTypes().ToList();
                }

                return new List<CaseFolderType>();
            }
        }

        public void Validate() { }

        public IList<ExpectedDocumentGridItem> Apply(IList<ExpectedDocumentGridItem> expectedDocumentGridItems)
        {

            var gridItems = new List<ExpectedDocumentGridItem>();
            Holders = new List<CaseFolderHolder>();
            Documents = new List<Document>();


            HolderFilter.FilterString = FilterString;
            HolderFilter.ShowOnlyLinked = ShowOnlyLinked;

            foreach (var expectedDocumentGridItem in expectedDocumentGridItems)
            {
                if (expectedDocumentGridItem.Holder == null)
                {
                    Documents.Add(expectedDocumentGridItem.Document);
                }
                else
                {
                    Holders.Add(expectedDocumentGridItem.Holder);
                }
            }

            foreach (var holder in HolderFilter.Apply(Holders))
            {
                gridItems.Add(new ExpectedDocumentGridItem { Holder = holder });
            }

            DocumentFilter.FilterString = FilterString;

            foreach (var document in DocumentFilter.Apply(Documents))
            {
                gridItems.Add(new ExpectedDocumentGridItem { Document = document });
            }

            return gridItems;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString)) || ShowOnlyLinked || (IsArchived != null && IsArchived.Value); }
        }
    }
}
