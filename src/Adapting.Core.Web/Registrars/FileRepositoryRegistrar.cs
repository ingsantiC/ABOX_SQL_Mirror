namespace Adapting.Core.Web.Registrars
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Configuration;
    using System.IO;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Common.Interfaces;
    using Common.Providers;
    using Core.Contents;

    [Registrar(Priority = 99)]
    public class FileRepositoryRegistrar : IRegistrar
    {
        [ImportMany]
        public IEnumerable<Lazy<IModule, IModuleMetadata>> Modules { get; set; }

        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            // Obtención de la ruta de datos
            var rootPath = ConfigurationManager.AppSettings["dataPath"];

            var uncPath = ConfigurationManager.AppSettings["UNCDataPath"];

            bool hasUncPath = false;

            if (!string.IsNullOrEmpty(uncPath))
            {
                hasUncPath = true;

                if (!uncPath.EndsWith("\\"))
                {
                    uncPath += "\\";
                }
            }

            string physicalPath;

            if (hasUncPath)
            {
                physicalPath = uncPath;
            }
            else
            {
                if (rootPath.StartsWith("~"))
                {
                    if (!rootPath.EndsWith("/")) rootPath += "/";

                    physicalPath = rootPath.Replace("~/", AppDomain.CurrentDomain.BaseDirectory).Replace("/", "\\");
                }
                else
                {
                    if (!rootPath.EndsWith("\\")) rootPath += "\\";


                    physicalPath = rootPath;
                }
            }

            if (!Directory.Exists(physicalPath))
            {
                Directory.CreateDirectory(physicalPath);
            }

            var repositoryService = Container.Resolve<IRepositoryService>();

            foreach (var repository in FileRepositoryRegistry.FileRepositories)
            {
                repositoryService.AddRepository(hasUncPath
                                                    ? new FileRepository(repository.Key,
                                                                         Path.Combine(physicalPath, repository.Value[0]), repository.Value[1], true)
                                                    : new FileRepository(repository.Key,
                                                                         Path.Combine(physicalPath, repository.Value[0]), repository.Value[1], false));
            }
        }
    }
}
