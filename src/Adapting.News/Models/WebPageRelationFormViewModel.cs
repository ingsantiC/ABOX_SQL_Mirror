namespace Adapting.News.Models
{
    using System.Collections.Generic;
    using System.Web.Routing;
    using Adapting.Core.Contents;
    using Adapting.Core.Web.Models;
    using Adapting.News.Domain;

    public class WebPageRelationFormViewModel : FormViewModel<ContentRelation, int>
    {
        public bool Bidirectional { get; set; }

        /// <summary>
        /// Obtiene o establece los documentos relacionados
        /// </summary>
        public IList<WebPage> Targets { get; set; }

        public override bool IsNew()
        {
            return this.Id == 0;
        }

        public override void UpdateItem(ContentRelation item)
        {
            item.Target = this.Item.Target;
            item.Source = this.Item.Source;
            item.Position = this.Item.Position;
        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            var route = new RouteValueDictionary { { "itemId", this.Item.Source != null ? this.Item.Source.Code : string.Empty } };

            return route;
        }
    }
}
