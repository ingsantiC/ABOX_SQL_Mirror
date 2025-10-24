namespace Adapting.Network.Models.Contents
{
    using System.Collections.Generic;
    using System.Web.Routing;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;

    public class MasterListElementFormViewModel : FormViewModel<MasterListElement, int>
    {
        public IList<MasterList> AllMasterList { get; set; }

        public string[] Cultures { get; set; }

        public string MasterListId { get; set; }

        public override bool IsNew()
        {
            return this.Id == 0;
        }

        public override void UpdateItem(MasterListElement item)
        {
            item.Value = Item.Value;
            item.Code = Item.Code;
            item.ChildList = Item.ChildList;
            item.MasterList = Item.MasterList;
            item.Description = Item.Description;
            item.IsInactive = Item.IsInactive;
        }

        public override RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary { { "masterListId", MasterListId } };
        }

        public override void Validate(System.Web.Mvc.Controller controller)
        {
            base.Validate(controller);

            var customFieldsService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            if (customFieldsService.FindAllMasterListElementsByMasterListAndCodeExceptMasterListElement(Item.MasterList, Item.Code,Id).Count > 0)
            {
                controller.ModelState.AddModelError("reference", controller.S("WrongReferenceMasterListElement", "Messages"));
            }
        }
    }
}
