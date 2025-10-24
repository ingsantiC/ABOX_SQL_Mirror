using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Core.TempData;
using Adapting.Core.Web.Binding;
using Adapting.Network.Models.TempData;

namespace Adapting.Network.Binders.TempData
{
    public class TempDataListViewModelBinder : IFilteredModelBinder
    {
        public ITemporalDataService TempDataService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as TempDataListViewModel ?? new TempDataListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => TempDataService.GetTemporalData(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TempDataListViewModel));
        }
    }
}

