using Adapting.Core.Web.Binding;
using Adapting.Network.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace Adapting.Network.Binders
{
    class GenerateModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as GenerateModel ?? new GenerateModel();
            model.SelectClass = helper.BindText("class");
            model.Dependencia = helper.BindText("OrgValue");
            model.Codigos = helper.BindText("Lotsize");
            model.ImportId = helper.BindText("IdImport");
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(GenerateModel));
        }
    }
}
