namespace Adapting.AboxReport.Models
{
    using Domain;
    using System;
    using Core.Web.Models;
    using System.Web.Mvc;
    using Core.Web.Extensions;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    public class AboxReportCategoriesFormViewModel : FormViewModel<AboxReportCategory, Guid>
    {
        public string[] Cultures { get; set; }

        public override bool IsNew()
        {
            return Id == Guid.Empty;
        }

        public override void UpdateItem(AboxReportCategory item)
        {
            item.Code = Item.Code;
            item.Name = Item.Name;
            item.Description = Item.Description;            
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var aboxReportService = ServiceLocator.Current.GetInstance<IAboxReportsService>();
            var category = aboxReportService.GetAboxReportCategory(Item.Code);
                
            // Si ya hay una catergoría con ese código, y no es la actual
            if ( category != null && category.Id != Id )
            {
                controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
            }
        }
    }
}
