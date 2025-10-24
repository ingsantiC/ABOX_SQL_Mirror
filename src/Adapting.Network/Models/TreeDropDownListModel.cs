namespace Adapting.Network.Models
{
    using System.Collections.Generic;
    using Core.Metadata;
    using Core.Web.Models;

    public class TreeDropDownListModel : BaseViewModel
    {
        public IList<EntityTypeBase> Items { get; set; }

        public EntityTypeBase Parent { get; set; }

        public string FirstOptionText { get; set; }
    }
}
