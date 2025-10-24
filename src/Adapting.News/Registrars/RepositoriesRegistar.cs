namespace Adapting.News.Registrars
{
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Configuration;
    using Core.Data;
    using Data;
    using Domain;
    using Adapting.Common.Attributes;

    [Registrar]
    public class RepositoriesRegistar : IRegistrar
    {
        [Import]
        public IWindsorContainer Container { get; set; }

        /// <summary>
        /// Registra esta instancia. Los elementos importados deberían estar disponibles en este punto.
        /// </summary>
        public void Register()
        {
            Container.Register(Component.For(typeof(IContentRepository<Article>)).ImplementedBy(typeof(NHArticleRepository)));
            Container.Register(Component.For(typeof(IContentRepository<WebPage>)).ImplementedBy(typeof(NHWebPagesRepository)));

        }
    }
}
