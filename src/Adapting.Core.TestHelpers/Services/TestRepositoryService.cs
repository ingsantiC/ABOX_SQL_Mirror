namespace Adapting.Core.TestHelpers.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Contents;

    public class TestRepositoryService : IRepositoryService
    {
        public IDictionary<string, FileRepository> Repositories { get; set; }


        public TestRepositoryService()
        {
            Repositories = new Dictionary<string, FileRepository>
                               {
                                   {"testRepository", new FileRepository("testRepository", AppDomain.CurrentDomain.BaseDirectory)},
                                   {"Workflow", new FileRepository("Workflow", AppDomain.CurrentDomain.BaseDirectory + "\\TestItems")},
                                   //{Repository.Templates, new FileRepository(Repository.Templates, AppDomain.CurrentDomain.BaseDirectory)},
                                   {FileRepository.TempRepository, new FileRepository(FileRepository.TempRepository, AppDomain.CurrentDomain.BaseDirectory)}
                               };
        }

        public void Initialize()
        {
            
        }

        public FileRepository GetRepository(string name)
        {
            return (from rep in Repositories
                    where rep.Key == name
                    select rep.Value).SingleOrDefault();
        }

        public void AddRepository(FileRepository repository)
        {
            Repositories.Add(new KeyValuePair<string, FileRepository>(repository.Name, repository));
        }

        public bool ExistFile(string repositoryName, Guid id)
        {
            return true;
        }

        public bool ExistFile(string repositoryName, string code)
        {
            return true;
        }

        public void DeleteFile(string repositoryName, Guid id)
        {
            
        }

        public IDictionary<string, FileRepository> FindAllRepositories()
        {
            return this.Repositories;
        }
    }
}
