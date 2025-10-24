namespace Adapting.Core.TestHelpers
{
    using System;
    using System.Linq;
    using Castle.MicroKernel.Registration;
    using Common.Data;
    using Common.Data.NH;
    using Common.Interfaces;
    using Common.NH;
    using Common.Windsor;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Lucene;
    using Application;
    using Contents;
    using Data;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Burrow;
    using NHibernate.Cfg;
    using NHibernate.Event;
    using NHibernate.Search.Event;
    using NUnit.Framework;

    public abstract class RepositoryFixtureBase
    {
        private IServiceLocator locator;
        private BurrowFramework framework;

        protected WindsorContainer Container;

        //protected MockRepository Mocks { get; private set; }

        protected IDbSession DbSession;

        [TestFixtureSetUp]
        public void GlobalSetup()
        {
            // Traza de NHibernate
            //HibernatingRhinos.Profiler.Appender.NHibernate.NHibernateProfiler.Initialize();

            // Inicializar contenedor
            Container = new WindsorContainer(new XmlInterpreter());
            
            this.Container.Register(Component.For(typeof(IDbSession)).ImplementedBy(typeof(BurrowDbSession)).Named("burrow"));
            this.Container.Register(Component.For(typeof(IRepository<>)).ImplementedBy(typeof(NHibernateBaseRepository<>)).Named("repository"));
            this.Container.Register(Component.For(typeof(IContentRepository<>)).ImplementedBy(typeof(NHContentRepository<>)).Named("contentrepository"));
            
            this.locator = new WindsorServiceLocator(Container);

            ServiceLocator.SetLocatorProvider(() => this.locator);

            this.framework = new BurrowFramework();

            Configuration config = this.framework.BurrowEnvironment.GetNHConfig("PersistenceUnit1");

            // Poner los EventListeners
            config.SetListener(ListenerType.PreInsert, new EntityDateListener());
            config.SetListener(ListenerType.PreUpdate, new EntityDateListener());

            config.SetListeners(ListenerType.PostDelete, new IPostDeleteEventListener[] { new FullTextIndexEventListener(), new AuditListener() });
            config.SetListeners(ListenerType.PostInsert, new IPostInsertEventListener[] { new FullTextIndexEventListener(), new AuditListener() });
            config.SetListeners(ListenerType.PostUpdate, new IPostUpdateEventListener[] { new FullTextIndexEventListener(), new AuditListener() });
            
            config.SetProperty(NHibernate.Search.Environment.AnalyzerClass, typeof(SpanishStopAnalyzer).AssemblyQualifiedName);
            
            this.framework.BurrowEnvironment.RebuildSessionFactories();
        }

        [TestFixtureTearDown]
        public void GlobalCleanUp()
        {
            ////NHibernateSession.Current.Dispose();
        }

        [SetUp]
        public void Init()
        {
            this.Setup();

            this.framework.InitWorkSpace();
            
            var service = new DataService();

            service.RunScripts();
            
            this.CreateTestData();

            this.framework.CloseWorkSpace();
            this.framework.InitWorkSpace();
        }

        [TearDown]
        public void Close()
        {
            this.Cleanup();

            this.framework.CloseWorkSpace();
        }

        protected virtual void CreateData()
        {
            this.CreateTestData();
        }

        protected virtual void Setup()
        {
        }

        protected virtual void Cleanup()
        {
        }

        protected abstract void CreateTestData();

        /// <summary>
        /// Flushes the and evict. Esto esta sacado de S#harp Arch. Sirve para que en los tests
        /// se pueda persistir una entidad y eliminarla de la caché de NH para que al recuperarla
        /// lo haga de la BD directamente.
        /// </summary>
        /// <param name="instance">The instance.</param>
        protected void FlushAndEvict(object instance)
        {
            ////NHibernateSession.Current.Flush();
            ////NHibernateSession.Current.Evict(instance);
            this.framework.GetSession(instance.GetType()).Flush();
            this.framework.GetSession(instance.GetType()).Evict(instance);
        }

        /// <summary>
        /// Pruebas básicas del repositorio de un contenido. Comprueba que se puede crear, modificar y borrar un contenido en el repositorio.
        /// </summary>
        /// <remarks>
        /// Este método genérico comprueba las siguientes condiciones de un repositorio de contenidos en este orden
        ///     1. Exista un <param name="repository">repositorio</param> y que en base de datos exista al menos una entrada que represente una instancia de ese contenido.
        ///     2. Que en el <param name="repository">repositorio</param> exista un contenido con código igual al valor pasado en el parámetro <param name="code">code</param>
        ///     3. Que se modifique correctamente el nombre del contenido en el <param name="repository">repositorio</param>
        ///     4. Que se elimine correctamente el contenido del <param name="repository">repositorio</param>
        /// </remarks> 

        /// <typeparam name="T">Contenido</typeparam>
        /// <param name="repository">Repositorio de contenidos</param>
        /// <param name="id1">Id de un contenido que exista en el repositorio</param>
        /// <param name="code">Código de un contenido que exista en el repositorio</param>
        public void BasicGetUpdateAndDeleteContentTests<T>(IRepository<T> repository, Guid id1, string code) where T : StaticContent
        {

            Assert.IsNotNull(repository, "Para hacer estas pruebas el repositorio no puede ser NULL");

            const string expectedName = "titulo del contenido 1 modificado";

            var contents = repository.FindAll();
            var numContents = contents.Count();

            Assert.Greater(numContents, 0);

            var content = repository.FindOne(x => x.Code == code);

            Assert.IsNotNull(content, string.Format("No existe un contenido de tipo {0} con código {1}", typeof(T).Name, code));

            content.Name = expectedName;

            repository.SaveOrUpdate(content);

            var modifiedcontent = repository.Get(id1);

            Assert.AreEqual(expectedName, modifiedcontent.Name);

            repository.Delete(modifiedcontent);

            Assert.AreEqual(numContents - 1, repository.FindAll().Count());
        }
    }
}