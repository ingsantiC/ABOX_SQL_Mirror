namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Linq;
    using Adapting.Core.Contents;
    using Common.Attributes;
    using Common.Data;
    using File=Adapting.Core.Contents.File;

    [Service]
    public class RepositoryService : IRepositoryService
    {
        /// <summary>
        /// Obtiene o establece la colección de repositorios de la aplicación
        /// </summary>
        public IDictionary<string, FileRepository> Repositories { get; set; }

        private IRepository<File> FileRepository { get; set; }

        public RepositoryService(IRepository<File> fileRepository)
        {
            this.FileRepository = fileRepository;

            this.Repositories = new Dictionary<string, FileRepository>();
        }

        public void Initialize()
        {
            
        }

        /// <summary>
        /// Obtiene un repositorio a partir del nombre
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public FileRepository GetRepository(string name)
        {
            return (from rep in Repositories
                    where rep.Key == name
                    select rep.Value).SingleOrDefault();
        }

        /// <summary>
        /// Añade un repositorio a la colección de repositorios
        /// </summary>
        /// <param name="repository"></param>
        public void AddRepository(FileRepository repository)
        {
            Repositories.Add(new KeyValuePair<string, FileRepository>(repository.Name, repository));
        }

        /// <summary>
        /// Determina si existe un fichero físico
        /// </summary>
        /// <param name="repositoryName">Repositorio donde buscar el fichero</param>
        /// <param name="id">Identificador del fichero</param>
        /// <returns></returns>
        public bool ExistFile(string repositoryName, Guid id)
        {
            var repository = this.GetRepository(repositoryName);

            if (repository == null)
            {
                return false;
            }

            var file = FileRepository.Get(id);

            return file != null && System.IO.File.Exists(Path.Combine(repository.RootPath, file.Path));
        }

        /// <summary>
        /// Determina si existe un fichero físico
        /// </summary>
        /// <param name="repositoryName">Repositorio donde buscar el fichero</param>
        /// <param name="code">Código del fichero</param>
        /// <returns></returns>
        public bool ExistFile(string repositoryName, string code)
        {
            var repository = this.GetRepository(repositoryName);

            if (repository == null || string.IsNullOrEmpty(code))
            {
                return false;
            }

            var file= FileRepository.FindOne(x=>x.Code == code);

            return file != null && System.IO.File.Exists(Path.Combine(repository.RootPath, file.Path));
        }

        /// <summary>
        /// Borrado físico del fichero (si existe)
        /// </summary>
        /// <param name="repositoryName"></param>
        /// <param name="id"></param>
        public void DeleteFile(string repositoryName, Guid id)
        {
            var repository = this.GetRepository(repositoryName);

            var file = FileRepository.Get(id);

            if (file != null && System.IO.File.Exists(Path.Combine(repository.RootPath, file.Path)))
            {
                try
                {
                    System.IO.File.Delete(Path.Combine(repository.RootPath, file.Path));

                    //Buscamos si existe el fichero pdf para borrarlo también

                    var pdfFilePath = Path.ChangeExtension(file.Path, ".pdf");

                    var pdfPath = Path.Combine(repository.RootPath, pdfFilePath);

                    if (System.IO.File.Exists(pdfPath))
                    {
                        System.IO.File.Delete(Path.Combine(repository.RootPath, pdfPath));
                    }

                    //Buscamos si existe el fichero swf para borrarlo también

                    var swfFilePath = Path.ChangeExtension(file.Path, ".pdf.swf");

                    var swfPath = Path.Combine(repository.RootPath, swfFilePath);

                    if (System.IO.File.Exists(swfPath))
                    {
                        System.IO.File.Delete(Path.Combine(repository.RootPath, swfPath));
                    }
                }
                catch (Exception)
                {
                    //Código para capturar excepción
                }
            }
        }

        public IDictionary<string, FileRepository> FindAllRepositories()
        {
            return Repositories;
        }

        public static string FindPhysicalPath()
        {
            // Obtención de la ruta de datos
            var rootPath = ConfigurationManager.AppSettings["dataPath"];

            string physicalPath;

            if (rootPath.StartsWith("~"))
            {
                if (!rootPath.EndsWith("/")) rootPath += "/";

                physicalPath = rootPath.Replace("/", "\\").Replace("~", AppDomain.CurrentDomain.BaseDirectory);
            }
            else
            {
                if (!rootPath.EndsWith("\\")) rootPath += "\\";

                physicalPath = rootPath;
            }

            if (!Directory.Exists(physicalPath))
            {
                Directory.CreateDirectory(physicalPath);
            }

            return physicalPath;
        }
    }
}