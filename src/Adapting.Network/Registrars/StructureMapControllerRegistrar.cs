
namespace Adapting.Network.Registrars
{
    using System;
    using System.ComponentModel.Composition;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Common.Exceptions;
    using Controllers;
    using Core.Web.Controllers;
    using Microsoft.Practices.ServiceLocation;

    [Registrar]
    public class StructureMapControllerRegistrar : IRegistrar
    {
        [Import]
        public IWindsorContainer Container { get; set; }

        /// <summary>
        /// Registra esta instancia. Los elementos importados deberían estar disponibles en este punto.
        /// </summary>
        public void Register()
        {
            Container.Register(Component.For<IErrorsController>().ImplementedBy<BaseErrorController>().LifeStyle.PerWebRequest);

            ControllerBuilder.Current.SetControllerFactory(typeof(StructureMapControllerFactory));
        }
    }


    public class StructureMapControllerFactory : DefaultControllerFactory
    {
        protected override IController GetControllerInstance(System.Web.Routing.RequestContext requestContext, Type controllerType)
        {
            try
            {

                    return base.GetControllerInstance(requestContext, controllerType);
                
            }
            catch (Exception)
            {

                IController errorController = ServiceLocator.Current.GetInstance<ErrorsController>();

                requestContext.RouteData.Values["controller"] = "Errors";
                requestContext.RouteData.Values["action"] = "Http404";
                requestContext.RouteData.Values["url"] = requestContext.HttpContext.Request.Url.OriginalString;

                if (requestContext.RouteData.DataTokens.ContainsKey("Area"))
                {
                    requestContext.RouteData.DataTokens.Remove("Area");
                }

                requestContext.RouteData.DataTokens.Add("Area", "Network");

                return errorController;
            }

            throw new ResourceNotFoundException("No se puede crear el controllador");
        }
    }
}
