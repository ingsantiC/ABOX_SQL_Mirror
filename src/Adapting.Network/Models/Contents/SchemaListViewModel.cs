namespace Adapting.Network.Models.Contents
{
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Metadata;
    using Core.Web.Models;

    public class SchemaListViewModel: ListViewModel<Schema>
    {
        public SelectList Entities { get; set; }

        public string EntityName { get; set; }
        public bool SortableList { get; set; }
        public string selectedIds { get; set; }
        public int Id { get; set; }

        public override RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary { { "entity", this.EntityName } };
        }
    }
}
