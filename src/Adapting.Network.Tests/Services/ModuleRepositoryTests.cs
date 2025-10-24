namespace Adapting.Network.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.Diagnostics;
    using System.Linq;
    using Castle.MicroKernel;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Common.Data;
    using Common.Interfaces;
    using MefContrib.Hosting.Generics;
    using NUnit.Framework;

    [TestFixture]
    public class ModuleRepositoryTests
    {
        [Import]
        public IRepository<IModule> ModuleRepository { get; set; }

        [Import]
        public IKernel Kernel { get; set; }

        [Import]
        public IConfigurator Configurator { get; set; }

        [ImportMany]
        public IEnumerable<Lazy<IService, IServiceMetadata>> Services { get; set; }

        //[Import]
        //public IService Service { get; set; }

        //[Import]
        //public IRepository<User> UserRepository { get; set; }

        //[Import]
        //public User User { get; set; }

        [Test]
        public void Compose_ImportsModules()
        {
            var windsor = new WindsorContainer();

            var catalog = new AggregateCatalog(
                new AssemblyCatalog(typeof (NetworkModule).Assembly),
                new AssemblyCatalog(typeof (IModule).Assembly));
            
           // var genericCatalog = new GenericCatalog(catalog);

            //var container = new CompositionContainer(catalog, new CastleExportProvider(kernel));
            var container = new CompositionContainer(catalog);
            var batch = new CompositionBatch();

            batch.AddPart(this);
            batch.AddExportedValue(windsor.Kernel);
            //batch.AddExportedValue(container);
            batch.AddPart(catalog);

            container.Compose(batch);
            
            Assert.That(Kernel, Is.Not.Null);
            Assert.That(Configurator, Is.Not.Null);
            Assert.That(ModuleRepository, Is.Not.Null);
            Assert.That(ModuleRepository.FindAll().Count(), Is.GreaterThan(0));
            //Assert.That(Services.Count(), Is.GreaterThan(0));
            //Assert.That(Service, Is.Not.Null);
            //Assert.That(UserRepository, Is.Not.Null);

            var sw = new Stopwatch();

            //sw.Start();

            //foreach (var module in ModuleRepository.FindAll())
            //{
            //    var services = from t in module.GetType().Assembly.GetTypes()
            //                   where t.IsDefined(typeof (ServiceAttribute), false)
            //                   select t;

            //    foreach (var service in services)
            //    {
            //        //Debug.WriteLine("A:"+service);
            //        Assert.That(service.Name.Contains("Service"));
            //    }
            //}

            //sw.Stop();

            Debug.WriteLine("Attributes: " + sw.ElapsedTicks + " ticks.");

            sw.Reset();

            sw.Start();

            foreach (var module in ModuleRepository.FindAll())
            {
                var services = from t in module.GetType().Assembly.GetTypes()
                               where t.IsClass && (from i in t.GetInterfaces() where i == typeof(IService) select i).Any()
                               select t;

                foreach (var service in services)
                {
                    //Debug.WriteLine("I:"+service);
                    Assert.That(service.Name.Contains("Service"));
                }
            }

            sw.Stop();

            Debug.WriteLine("Instances: " + sw.ElapsedTicks + " ticks.");
        }
    }

    public class RepositoryTypeLocator : GenericContractTypeMapping
    {
        public RepositoryTypeLocator()
            : base(typeof(IRepository<>), typeof(Adapting.Common.Data.NH.NHibernateBaseRepository<>))
        {
        }
    }

    [Service]
    public class TestService : IService
    {
        public void Initialize()
        {
            // Do nothing because of X and Y.
        }
    }
}
