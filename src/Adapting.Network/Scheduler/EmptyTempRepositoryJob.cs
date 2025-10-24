namespace Adapting.Network.Scheduler
{
    using System;
    using System.IO;
    using Adapting.Common.Interfaces;
    using Adapting.Common.NH;
    using Adapting.Core.Application;
    using Common.Scheduler;    
    using Core.Contents;
    using Microsoft.Practices.ServiceLocation;    
    using Quartz;

    /// <summary>
    /// Semanalmente vaciamos el repositorio Temp de Abox
    /// </summary>
    [Job(JobFrequency.Weekly, Interval = 1, Hour = 4)]
    public class EmptyTempRepositoryJob : IJob
    {

        private IConfigurationService _ConfigurationService;
        private IConfigurationService ConfigurationService
        {
            get { return _ConfigurationService ?? (_ConfigurationService = ServiceLocator.Current.GetInstance<IConfigurationService>()); }
        }

        private IDbSession dbSession;
        public IDbSession DbSession
        {
            get { return dbSession ?? (dbSession = new BurrowDbSession()); }
            set { this.dbSession = value; }
        }

        public void Execute(JobExecutionContext context)
        {
            DbSession.OpenDbSession();

            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var tempRepository = repositoryService.GetRepository(FileRepository.TempRepository);

            if (Directory.Exists(tempRepository.RootPath))
            {
                var directoryInfo = new DirectoryInfo(tempRepository.RootPath);

                var monthsLimit = 0;
                int.TryParse(ConfigurationService.GetConfigurationEntry("Network", "NumMonthAllowResetStats").Value, out monthsLimit);
                var limitDate = DateTime.Now.AddMonths(-monthsLimit);

                DbSession.CloseDbSession();

                DeleteDirectories(directoryInfo, limitDate);

                DeleteFiles(directoryInfo, limitDate);
            }
        }

        private void DeleteDirectories(DirectoryInfo directoryInfo, DateTime limitDate)
        {
            foreach (var subDirectory in directoryInfo.GetDirectories())
            {
                DeleteDirectories(subDirectory, limitDate);

                DeleteFiles(subDirectory, limitDate);

                try
                {
                    Directory.Delete(subDirectory.FullName);
                }
                catch (Exception)
                {
                    continue;
                }
            }
        }

        /// <summary>
        /// Borra todos los ficheros de un directorio
        /// </summary>
        /// <param name="directory"></param>
        private void DeleteFiles(DirectoryInfo directory, DateTime limitDate)
        {
            foreach (var file in directory.GetFiles())
            {
                try
                {
                    //Sólo se eliminan los ficheros que superen la cantidad de meses de antigüedad colocada en el parámetro
                    if (file.CreationTime < limitDate)
                    {
                        System.IO.File.Delete(file.FullName);
                    }
                }
                catch (Exception)
                {
                    continue;                    
                }
            }            
        }
    }
}
