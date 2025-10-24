namespace Adapting.Network.Models.Contents
{
    using System;
    using Core.Metadata;
    using Core.Web.Models;

    [Obsolete("Esta clase aún no se utiliza, se hizo para pasar FieldsController al nuevo controlador")]
    public class FieldFormViewModel : FormViewModel<Field, int>
    {

        public override bool IsNew()
        {
            return this.Id == 0;
        }

        public override void UpdateItem(Field item)
        {
            item.Code = this.Item.Code;

            item.Compulsory = this.Item.Compulsory;

            item.DefaultValue = this.Item.DefaultValue;

            item.MaxValue = this.Item.MaxValue;

            item.MinValue = this.Item.MinValue;

            item.Name = this.Item.Name;

            item.Description = this.Item.Description;

            item.Schema = this.Item.Schema;

            item.Searchable = this.Item.Searchable;

            item.ShowChildLists = this.Item.ShowChildLists;

            item.LevelConfidentiality = this.Item.LevelConfidentiality;
        }

        public string[] Cultures { get; set; }
    }
}
