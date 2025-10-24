namespace Adapting.Core.Web.Registrars
{
    using System.Web.Mvc;
    using Binding;
    using Common.Attributes;
    using Common.Configuration;
    using Microsoft.Practices.ServiceLocation;

    [Registrar(Priority=20)]
    public class SmartModelBinderRegistrar : IRegistrar
    {
        public void Register()
        {
            var filteredModelBinders = ServiceLocator.Current.GetAllInstances<IFilteredModelBinder>();

            var smartModelBinder = new SmartModelBinder(filteredModelBinders);

            ModelBinders.Binders.DefaultBinder = smartModelBinder;
        }
    }
}
