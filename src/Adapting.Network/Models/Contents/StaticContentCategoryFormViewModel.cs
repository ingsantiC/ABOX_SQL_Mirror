namespace Adapting.Network.Models.Contents
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Extensions;
    using Core.Web.Models;

    public class StaticContentCategoryFormViewModel : FormViewModel<StaticContentCategory, Guid>
    {
        public string[] Cultures { get; set; }

        public StaticContentCategory RootFileCategory { get; set; }

        public IList<StaticContentCategory> RootCategories { get; set; }

        public StaticContentCategory SelectedItem { get; set; }

        /// <summary>
        /// Indica si ha cambiado el padre de la categoría para reconstruir la cache del contenido
        /// </summary>
        public bool HasChangeParent { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(StaticContentCategory item)
        {
            item.Description = Item.Description;
            item.Title = Item.Title;
            item.Code = Item.Code;
            if (Item.Parent != null)
            {
                if (item.Parent != this.Item.Parent)
                {
                    this.HasChangeParent = true;
                }
                item.Parent = Item.Parent;
            }
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            if (string.IsNullOrEmpty(Item.Code))
            {
                controller.ModelState.Remove("code");
                controller.ModelState.AddModelError("Code", controller.S("NoCode", "Messages"));
            }
        }
    }
}
