namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Core.Metadata;
    using Core.Web.Models;
    using Domain;

    public class CaseFolderTypeListViewModel : ListViewModel<CaseFolderType>
    {
        public IList<EntityTypeBase> RootParents { get; internal set; }

        /// <summary>
        /// Indica si el alta de tipos documentales esta habilitada en la licencia actual
        /// </summary>
        public bool IsNewCaseFolderTypeEnabled { get; set; }
    }
}
