namespace Adapting.Web
{
    using System.Diagnostics;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Web.Views;
    using Core.Application;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Configuration;
    using Common.Data.NH;
    using Common.Logging;
    using Common.Lucene;
    using Common.Windsor;
    using Microsoft.Practices.ServiceLocation;    
    using NHibernate.Burrow;
    using NHibernate.Event;
    using NHibernate.Search.Event;
    using Microsoft.AspNet.SignalR;
    using System.Web.Http;
    using System.Net;
    using System.Security.Cryptography.X509Certificates;
    using System.Net.Security;
    using System.Linq;
    using System;

    public class GlobalApplication : HttpApplication
    {
        private static ILogger log;
        private IServiceLocator locator;

        protected void Application_Start()
        {
            MvcHandler.DisableMvcResponseHeader = true;
            WebApiConfig.Register(GlobalConfiguration.Configuration);
            //Se registran los hubs disponibles
            RouteTable.Routes.MapHubs();

            // Logging
            log = LogService.GetLogger(this.GetType());
            
//#if !DEBUG
            // ViewEngine para buscar las vistas primero en los temas            
            ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(new ThemeRazorViewEngine());
            ViewEngines.Engines.Add(new ThemeWebFormViewEngine());
//#endif

            Stopwatch timer = null;
            if (log.IsInfoEnabled)
            {
                log.Info("Iniciando aplicación...");

                timer = Stopwatch.StartNew();
            }            

            // NHibernate -- TODO :: Esta inicialización se desecha, buscar una mejor opción
            var config = new BurrowFramework().BurrowEnvironment.GetNHConfig("PersistenceUnit");

            if (log.IsInfoEnabled && timer != null)
            {
                timer.Stop();

                log.Info(string.Format("Inicializado burrow en {0} ms", timer.ElapsedMilliseconds));

                timer = Stopwatch.StartNew();
            }
            
            // Poner los EventListeners
            config.SetListener(ListenerType.PreInsert, new EntityDateListener());
            config.SetListener(ListenerType.PreUpdate, new EntityDateListener());

            config.SetListeners(ListenerType.PostDelete, new IPostDeleteEventListener[] { new FullTextIndexEventListener(), new AuditListener() });
            config.SetListeners(ListenerType.PostInsert, new IPostInsertEventListener[] { new FullTextIndexEventListener(), new AuditListener() });
            config.SetListeners(ListenerType.PostUpdate, new IPostUpdateEventListener[] { new FullTextIndexEventListener(), new AuditListener() });

            // TODO:: Hay que buscar una forma de usar varios analyzers
            config.SetProperty(NHibernate.Search.Environment.AnalyzerClass, typeof(SpanishStopAnalyzer).AssemblyQualifiedName);

            
            // Importante para NHSearch
            new BurrowFramework().BurrowEnvironment.RebuildSessionFactories();

            var bootStrapper = new BootStrapper(log);
            var container = new WindsorContainer(new XmlInterpreter());

            // Inicialización del serviceLocator
            this.locator = new WindsorServiceLocator(container);

            ServiceLocator.SetLocatorProvider(() => locator);

            // Registro de filtros globales
            bootStrapper.RegisterGlobalFilters(GlobalFilters.Filters);

            // Registro de rutas
            AreaRegistration.RegisterAllAreas();
            bootStrapper.RegisterRoutes(RouteTable.Routes);


            if (log.IsInfoEnabled && timer != null)
            {
                timer.Stop();

                log.Info(string.Format("Registro de listener, filtros globales, rutas y areas en {0} ms", timer.ElapsedMilliseconds));

                timer = Stopwatch.StartNew();
            }

            // Composición
            var compositionContainer = bootStrapper.ComposeApplication(container, "Adapting.*.dll");

            // Registro de otros componentes
            compositionContainer.RegisterComponents();

            // Creación de los datos
            if (config.Properties != null && config.Properties.ContainsKey("dialect"))
            {
                if (config.Properties["dialect"].ToLowerInvariant().Contains("postgresql"))
                {
                    bootStrapper.CreateTestDataPostgreSql(config);
                }
                else
                {
                    bootStrapper.CreateTestData(config);
                }
            }

            // TODO -- SACAR DE AQUI -- NHValidator
            var ve = new NHibernate.Validator.Engine.ValidatorEngine();
            ve.Configure();

            container.Register(Component.For<NHibernate.Validator.Engine.ValidatorEngine>().Instance(ve));

            if (log.IsInfoEnabled && timer != null)
            {
                timer.Stop();

                log.Info(string.Format("Registro componentes (guardas, acciones, keywords, repositorios, settings, etc) en {0} ms", timer.ElapsedMilliseconds));
            }
        }
    }
}
