using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Adapting.Common.Attributes;
using Adapting.Common.Exceptions;
using Adapting.Common.Interfaces;
using Adapting.Core.TempData;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Network.Models;
using Adapting.Network.Models.TempData;

namespace Adapting.Network.Controllers
{
    [Area("Network")]
    [ManagesEntity("TempData")]
    public class TempDataController : CommonController<TempData, Guid, TempDataListViewModel, TempDataFormViewModel>
    {
        public ITemporalDataService TempDataService { get; set; }

        public TempDataController(ITemporalDataService tempDataService)
        {
            this.TempDataService = tempDataService;
        }

        protected override void OnList(TempDataListViewModel model)
        {
            model.ListInfo.SetDefaults("UserName", false);

            model.Items = TempDataService.FindAllTemporalDatas();
        }

        protected override IViewFilter<TempData> BindFilter()
        {
            var filter = new TempDataFilter();

            this.UpdateModel(filter);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(TempDataListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(TempDataListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override TempData LoadItem(TempDataFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void LoadFormModelData(TempDataFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnNew(TempDataFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnEdit(TempDataFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnSave(TempDataFormViewModel model, TempData item)
        {
            throw new NotImplementedException();
        }

        protected override void OnDelete(TempDataFormViewModel model, TempData item)
        {
            TempDataService.DeleteTemporalData(item);
        }

        protected override bool OnMultipleDelete(TempDataListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    TempDataService.DeleteTemporalData(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

        protected override void OnShow(TempDataFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetFormActions(TempDataFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override ListAction GetCancelAction(TempDataFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetFormRightTabs(TempDataFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(TempDataFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(TempDataFormViewModel model)
        {
            throw new NotImplementedException();
        }
    }
}
