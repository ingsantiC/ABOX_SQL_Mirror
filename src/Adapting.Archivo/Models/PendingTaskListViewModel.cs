using Adapting.Archivo.Domain;
using Adapting.Core.Tasks;
using Adapting.Core.Web.Models;

namespace Adapting.Archivo.Models
{
    public class PendingTaskListViewModel : ListViewModel<Task>
    {
       
        public bool ShowAll { get; set; }
        public Container RootContainer { get; set; }
       
    }
}
