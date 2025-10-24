using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Web.Security;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Common.Interfaces;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Tasks;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Document.Models;
using Adapting.Network.Services;

namespace Adapting.Archivo.Controllers
{
    using Adapting.Document.Domain;
    public class PendingTasksController : CommonController<Task, Guid, PendingTaskListViewModel, PendingTaskFormViewModel>
    {
        public ITaskService TaskService { get; set; }
        public IUserService UserService { get; set; }
        public IArchivoService Archivoservice { get; set; }
        public IList<Document> Documents { get; set; }

        protected override void OnList(PendingTaskListViewModel model)
        { 
          model.ListInfo.SetDefaults("Name",true);
          model.Items = new Collection<Task>();
          model.RootContainer = Archivoservice.GetRootContainer();
          
        }

        protected override IViewFilter<Task> BindFilter()
        {
            var filter = new PendingTaskFilter();

            filter.Categories = TaskService.FindAllCategories().Where(x => x.Code == "tcat_01").ToList();
            filter.States = new Dictionary<string, string>() { { "Pending", "Pendiente" } };
            filter.Roles = UserService.FindAllRoles().ToList();
            filter.Organizations = UserService.FindAllOrganizations();
            UpdateModel(filter);
            return filter; 
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(PendingTaskListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(PendingTaskListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Task LoadItem(PendingTaskFormViewModel model)
        {
            return new Task();
        }


        protected override void LoadFormModelData(PendingTaskFormViewModel model)
        {
           
        }

        protected override void OnNew(PendingTaskFormViewModel model)
        {
          
        }

        protected override void OnEdit(PendingTaskFormViewModel model)
        {
            
        }

        protected override void OnSave(PendingTaskFormViewModel model, Task item)
        {
            
        }

        protected override void OnDelete(PendingTaskFormViewModel model, Task item)
        {
            
        }

        protected override void OnShow(PendingTaskFormViewModel model)
        {
            
        }

        protected override IList<ListAction> GetFormActions(PendingTaskFormViewModel model)
        {
           return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(PendingTaskFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(PendingTaskFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(PendingTaskFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(PendingTaskFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override PageInfo GetListPageInfo(PendingTaskListViewModel model)
        {
            return new PageInfo
            {

                Title = string.Format("{0},{1}",
                                      this.Resource("Core, List"), "Archivos Pendientes")

            };
        }


      


       
    }
}
