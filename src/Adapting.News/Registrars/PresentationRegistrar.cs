namespace Adapting.News.Registrars
{
    using Common.Attributes;
    using Common.Configuration;
    using Core.Web.Providers;
    using Microsoft.Practices.ServiceLocation;
    using Presentations;

    [Registrar]
    public class PresentationRegistrar : IRegistrar
    {
        /// <summary>
        /// Registra esta instancia. Los elementos importados deberían estar disponibles en este punto.
        /// </summary>
        public void Register()
        {
            var provider = ServiceLocator.Current.GetInstance<ContentPresentationProvider>();

            if (provider != null)
            {
                provider.RegisterContentPresentation(new ArticlePresentation());
                provider.RegisterContentPresentation(new WebPagePresentation());
                provider.RegisterContentPresentation(new EventPresentation());
            }
        }
    }
}
