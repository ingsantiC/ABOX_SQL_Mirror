namespace Adapting.Network.Models.Contents
{
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Web.Models;

    public class StaticContentCategoryListViewModel : ListViewModel<StaticContentCategory>
    {
        public IList<StaticContentCategory> RootCategories { get; set; }
    }
}
