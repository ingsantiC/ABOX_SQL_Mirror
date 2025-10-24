namespace Adapting.Network.Models
{
    using System;
    using System.Linq;
    using Core.Contents;
    using Core.Tasks;
    using Core.Web.Models;
    using System.Web.Mvc;
    using Core.Web.Extensions;
    using Microsoft.Practices.ServiceLocation;

    public class TaskCategoriesFormViewModel : FormViewModel<TaskCategory, Guid>
    {
        public string[] Cultures { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(TaskCategory item)
        {
            item.Code = Item.Code;
            item.Name = Item.Name;
            item.Description = Item.Description;            
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var taskService = ServiceLocator.Current.GetInstance<ITaskService>();
            
            var category = taskService.GetCategory(Item.Code);
                
            // Si ya hay una catergoría con ese código, y no es la actual
            if ( category != null && category.Id != Id )
            {
                controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
            }
 
        }
    }
}
