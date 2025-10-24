namespace Adapting.Network.Models.Search
{
    using System;
    using Core.Search;
    using Services;
    using Core.Web.Models;
    using System.Web.Mvc;
    using Core.Web.Extensions;
    using Microsoft.Practices.ServiceLocation;

    public class SavedSearchCategoriesFormViewModel : FormViewModel<SavedSearchCategory, Guid>
    {
        public string[] Cultures { get; set; }

        public override bool IsNew()
        {
            return Id == Guid.Empty;
        }
        
        public override void UpdateItem(SavedSearchCategory item)
        {
            item.Code = Item.Code;
            item.Name = Item.Name;
            item.Description = Item.Description;            
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var searchService = ServiceLocator.Current.GetInstance<ISearchService>();

            var category = searchService.GetSavedSearchCategory(Item.Code);
                
            // Si ya hay una catergoría con ese código, y no es la actual
            if ( category != null && category.Id != Id )
            {
                controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
            }
        }
    }
}
