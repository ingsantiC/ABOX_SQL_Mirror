namespace Adapting.AboxReport.Models
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    public class AboxReportTypeFormViewModel : FormViewModel<AboxReportType, Guid>
    {
        public SelectList Entities { get; set; }
        public ListFieldViewModel ListModel { get; set; }
        
        public override bool IsNew()
        {
            return Id == new Guid();
        }

        public override void UpdateItem(AboxReportType item)
        {
            item.Code = Item.Code;
            item.Name = Item.Name;
            item.Entity = Item.Entity;
            item.Description = Item.Description;
            item.AboxReportTypeFields = Item.AboxReportTypeFields;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);
            var aboxReportsService = ServiceLocator.Current.GetInstance<IAboxReportsService>();

            if (string.IsNullOrEmpty(Item.Code))
            {
                controller.ModelState.AddModelError("code", controller.S("NullOrEmptyCode", "AboxReport"));
            }

            if (aboxReportsService.GetAboxReportTypeByCodeExceptActual(Item.Code, Id) != null)
            {
                controller.ModelState.AddModelError("code", controller.S("SameCode", "AboxReport"));
            }

            if (string.IsNullOrEmpty(Item.Name))
            {
                controller.ModelState.AddModelError("name", controller.S("NullOrEmptyName", "AboxReport"));
            }

            if (string.IsNullOrEmpty(Item.Entity))
            {
                controller.ModelState.AddModelError("entity", controller.S("NullOrEmptyEntity", "AboxReport"));
            }
        }
    }
}