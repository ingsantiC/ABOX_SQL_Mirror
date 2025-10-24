namespace Adapting.Core.Web.Binding
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;
    using Settings;

    /// <summary>
    /// ModelBinder que usa uno de los binders registrados y en su defecto el <see cref="DefaultModelBinder" />.
    /// http://www.lostechies.com/blogs/jimmy_bogard/archive/2009/03/17/a-better-model-binder.aspx
    /// </summary>
    public class SmartModelBinder : DefaultModelBinder
    {
        private readonly IEnumerable<IFilteredModelBinder> filteredModelBinders;

        public SmartModelBinder(IEnumerable<IFilteredModelBinder> filteredModelBinders)
        {
            this.filteredModelBinders = filteredModelBinders;
        }

        public override object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            // Establece la cultura actual
            var container = ServiceLocator.Current.GetInstance<ICookieContainer>();

            if (container != null)
            {
                LocalizationHelpers.SetCulture(LocalizationHelpers.GetCulture(container));
            }

            foreach (var filteredModelBinder in this.filteredModelBinders)
            {
                if (filteredModelBinder.IsMatch(bindingContext.ModelType))
                {
                    return filteredModelBinder.BindModel(controllerContext, bindingContext);
                }
            }

            return base.BindModel(controllerContext, bindingContext);
        }
    }
}