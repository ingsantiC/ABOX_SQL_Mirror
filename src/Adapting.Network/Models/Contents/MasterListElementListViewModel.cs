namespace Adapting.Network.Models.Contents
{
    using Core.Metadata;
    using Core.Web.Models;

    public class MasterListElementListViewModel : ListViewModel<MasterListElement>
    {
        public int id { get; set; }
        public MasterList MasterList { get; set; }
    }
}
