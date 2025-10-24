namespace Adapting.Network.Models.Contents
{
    using System;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;

    public class MasterListFormViewModel : FormViewModel<MasterList, Guid>
    {        
        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(MasterList item)
        {
            item.Name = Item.Name;
            item.Code = Item.Code;
            item.IsProtected = Item.IsProtected;       
        }

        public override void Validate(System.Web.Mvc.Controller controller)
        {
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            
            if ( IsNew() && customFieldService.GetMasterList(Item.Code) != null)
            {
                controller.ModelState.AddModelError("code", controller.S("InvalidCode", "Core"));                
            }            
        }        
    }
}
