using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Common.Util;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Models;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Controllers
{
    public class MigrationController : CommonController<Container, Guid, ContainerListViewModel, ContainerFormViewModel>
    {
        protected override void OnList(ContainerListViewModel model)
        {
         
        }

        protected override IViewFilter<Container> BindFilter()
        {
            return new ContainerFilter();
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(ContainerListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ContainerListViewModel model)
        {
           return new List<RelatedAction>();
        }

        protected override Container LoadItem(ContainerFormViewModel model)
        {   
           return new Container();
        }

        protected override void LoadFormModelData(ContainerFormViewModel model)
        {
            
        }

        protected override void OnNew(ContainerFormViewModel model)
        {
           
        }

        protected override void OnEdit(ContainerFormViewModel model)
        {
            
        }

        protected override void OnSave(ContainerFormViewModel model, Container item)
        {
           
        }

        protected override void OnDelete(ContainerFormViewModel model, Container item)
        {
            
        }

        protected override void OnShow(ContainerFormViewModel model)
        {
            
        }

        protected override IList<ListAction> GetFormActions(ContainerFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(ContainerFormViewModel model)
        {
           return new ListAction("List","cancel");
        }

        protected override IList<RelatedAction> GetFormRightTabs(ContainerFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ContainerFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ContainerFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }
        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult Migration(ContainerListViewModel model)
        {
            model = new ContainerListViewModel();
            model.Logs = new MvcHtmlString("");
            return View("List", model);
        }

        [RequiresPermission("View")]
        public ActionResult Load(ContainerListViewModel model)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            model.Logs = MvcHtmlString.Create(archivoService.Migration(model.Index,model.Cantidad));
            if(model.Logs.Equals("<ul></ul>"))
            {
                TempData[MessageType.Success] = "Datos importados con exito";
            }
            return View("List",model);
        }

    }
}
