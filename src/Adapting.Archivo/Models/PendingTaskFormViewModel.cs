using System;
using Adapting.Core.Tasks;
using Adapting.Core.Web.Models;

namespace Adapting.Archivo.Models
{
    public class PendingTaskFormViewModel : FormViewModel<Task, Guid>
    {
        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(Task item)
        {
           
        }
    }
}
