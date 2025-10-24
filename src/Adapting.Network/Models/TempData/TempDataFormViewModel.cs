namespace Adapting.Network.Models.TempData
{
    using System;
    using Core.Web.Models;
    using Core.TempData;

    public class TempDataFormViewModel : FormViewModel<TempData, Guid>
    {
        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(TempData item)
        {
            item.Code = Item.Code;
            item.DateCreated = Item.DateCreated;
            item.DateModified = Item.DateModified;
            item.DateToExpire = Item.DateToExpire;
            item.Description = Item.Description;
            item.Username = Item.Username;
            item.Value = Item.Value;
        }
    }
}
