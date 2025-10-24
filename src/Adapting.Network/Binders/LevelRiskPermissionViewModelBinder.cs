using Adapting.Core.Web.Binding;
using Adapting.Network.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace Adapting.Network.Binders
{
    public class LevelRiskPermissionViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as LevelRiskPermissionViewModel ?? new LevelRiskPermissionViewModel();
            model.Id = helper.BindGuid("id");
            model.ExpiryDateRiskInformation = helper.BindText("ExpiryDateRiskInformation");
            model.MotiveRiskInformation = helper.BindText("MotiveRiskInformation");
            model.RiskLevelInformation = helper.BindText("RiskLevelInformation");
            model.expirydaterisk_reserved = helper.BindText("DateExpiryReserved");
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(LevelRiskPermissionViewModel));
        }
    }
}
