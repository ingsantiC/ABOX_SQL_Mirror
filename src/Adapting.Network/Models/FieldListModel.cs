namespace Adapting.Network.Models
{
    using Core.Metadata;
    using Core.Web.Models;

    public class FieldListModel : ListViewModel<Field>
    {
        public string EntityName { get; set; }
        public Schema Schema { get; set; }
    }
}
