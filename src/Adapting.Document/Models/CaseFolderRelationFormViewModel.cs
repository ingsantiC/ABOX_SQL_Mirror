namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Web.Models;
    using Domain;

    public class CaseFolderRelationFormViewModel : FormViewModel<ContentRelation, int>
    {
        public bool Bidirectional { get; set; }
        public IList<CaseFolder> Targets { get; set; }

        public override bool IsNew()
        {
            return this.Id == 0;
        }

        public override void UpdateItem(ContentRelation item)
        {
            item.Source = Item.Source;
            item.Target = Item.Target;
            item.Position = Item.Position;
        }
    }
}
