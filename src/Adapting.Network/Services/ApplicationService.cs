namespace Adapting.Network.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Common.Configuration;
    using Adapting.Common.Data;
    using Adapting.Common.Interfaces;
    using Common.Attributes;
    using Core.Application;

    /// <summary>
    /// Implementación estándar de <see cref="IApplicationService"/>.
    /// </summary>
    [Service]
    public class ApplicationService : IApplicationService
    {
        private readonly IConfigurator config;

        public ApplicationService(IConfigurator config, IRepository<IModule> moduleRepository, IDataService dataService)
        {
            this.config = config;
            this.ModuleRepository = moduleRepository;
            this.DataService = dataService;
        }

        private IRepository<IModule> ModuleRepository { get; set; }

        private IDataService DataService { get; set; }
        
        public void Initialize()
        {
            // TODO :: Inicializar infrastructura: Logging, ORM, IoC
            // TODO :: Inicializar funcionalidades: Modulos, Licencias, Actualizaciones...

            var modules = new List<IModule>();

            this.config.Initialize();

            modules.AddRange(this.config.RegisterModules());

            this.LoadData(modules);
        }

        public IModule GetModule(string name)
        {
            return (from m in this.ModuleRepository.FindAll()
                    where m.Name.Equals(name)
                    select m)
                .FirstOrDefault();
        }

        public IList<IModule> GetModules()
        {
            return this.ModuleRepository.FindAll().ToList();
        }

        private void LoadData(IEnumerable<IModule> modules)
        {
            this.DataService.LoadBasicData(true);
        }
    }
}