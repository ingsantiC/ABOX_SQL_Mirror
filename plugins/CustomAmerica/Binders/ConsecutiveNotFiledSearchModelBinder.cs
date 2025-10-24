using Adapting.Core.Web.Binding;
using Adapting.CustomAmerica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace Adapting.CustomAmerica.Binders
{
    public class ConsecutiveNotFiledSearchModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var model = bindingContext.Model as ConsecutiveNotFiledSearchModel ?? new ConsecutiveNotFiledSearchModel();
            var helper = new ModelBindingHelper(bindingContext);

            //var importId = bindingContext.ValueProvider.GetValue("ImportId");
            string importId = helper.BindText("ImportId");
            if (!string.IsNullOrEmpty(importId))
            {
                model.ImportId = importId;
            }

            DateTime? minimumCreationDate = helper.BindNullableDateTime("MinimumCreationDate");
            if (minimumCreationDate != null)
            {
                model.MinimumCreationDate = minimumCreationDate;
            }

            DateTime? maximumCreationDate = helper.BindNullableDateTime("MaximumCreationDate");
            if (maximumCreationDate != null)
            {
                model.MaximumCreationDate = maximumCreationDate;
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ConsecutiveNotFiledSearchModel));
        }
    }
}
