namespace Adapting.News.Models
{
    using System.Collections.Generic;
    using System.Web.Routing;
    using Core.Contents;
    using Core.Web.Models;
    using Domain;

    public class ArticleRelationFormViewModel : FormViewModel<ContentRelation, int>
    {
        public bool Bidirectional { get; set; }

        /// <summary>
        /// Obtiene o establece los documentos relacionados
        /// </summary>
        public IList<Article> Targets { get; set; }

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
