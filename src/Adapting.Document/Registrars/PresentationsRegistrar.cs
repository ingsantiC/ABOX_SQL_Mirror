namespace Adapting.Document.Registrars
{
    using Common.Attributes;
    using Common.Configuration;
    using Core.Web.Providers;
    using Microsoft.Practices.ServiceLocation;
    using Presentations;

    [Registrar]
    public class PresentationsRegistrar: IRegistrar
    {
        /// <summary>
        /// Registra esta instancia. Los elementos importados deberían estar disponibles en este punto.
        /// </summary>
        public void Register()
        {
            var provider = ServiceLocator.Current.GetInstance<ContentPresentationProvider>();

            if (provider!=null)
            {
                provider.RegisterContentPresentation(new DocumentPresentation());
                provider.RegisterContentPresentation(new CaseFolderPresentation());
                provider.RegisterContentPresentation(new RequestFormPresentation());
            }
        }
    }
}
