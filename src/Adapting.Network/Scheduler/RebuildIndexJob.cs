namespace Adapting.Network.Scheduler
{
	using System.IO;
	using System.Text;
	using Common.Providers;
    using Common.Interfaces;
    using Common.Logging;
    using Common.NH;
    using System.Reflection;
    using Core.Application;
    using Services;
    using Microsoft.Practices.ServiceLocation;
    using System;
    using Common.Scheduler;
    using Quartz;

    [Job(JobFrequency.Daily, Interval = 1, Hour = 3)]
    class RebuildIndexJob : IJob
    {
        public int starIndex = 2;
        public int maxRows = 200;
        public int numberOfIndex = 0;
        public Boolean final = false;
        //la hora que se esta marcando es segun la ejecucion del job
        //que se esta ejecutando a las 3 am, la idea es que cubra los documentos y expedientes 24 horas atras
        //es decir si el job se ejecuta el 20/07/2015 a las 10 pm la fecha que le pasaremos al metodo de reindexacion seran
        //fromdate 19/07/2015 22:00 y todate 20/07/2015 22:00
        public DateTime fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day , DateTime.Now.Hour, 0, 0).AddDays(-1);
        public DateTime fromDateInitial = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, 0, 0).AddDays(-1);
        public DateTime toDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, 0, 0);
        public string entity = "Document";
        private static bool _flag = false;
        public const string fileName = "lock";
        private readonly ILogger logger = LogService.GetLogger(typeof(RebuildIndexJob));

        private IDbSession dbSession;
        public IDbSession DbSession
        {
            get { return dbSession ?? (dbSession = new BurrowDbSession()); }
            set { this.dbSession = value; }
        }

        public void Execute(JobExecutionContext context)
        {
            var pathString = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"), fileName);
            string logPath = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"), string.Format(@"Temp\RebuildIndex.log"));
            if (!File.Exists(pathString))
            {
                DbSession.OpenDbSession();
                using (FileStream fs = File.Create(pathString))
                {
                    Byte[] info = new UTF8Encoding(true).GetBytes("acrivo bandera");
                    // Add some information to the file.
                    fs.Write(info, 0, info.Length);
                }

                var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
                var isEnableEntry = configurationService.GetConfigurationEntry("Document", "RebuildIndex");

                if (isEnableEntry.Value == "0" || isEnableEntry.Value.ToLower() == "false")
                {
                    DbSession.CloseDbSession();
                    return;
                }

                using (var fileLog = new StreamWriter(logPath, true))
                {
                    fileLog.WriteLine("Job \"RebuildIndexJob\" se ejecuto : {0}",DateTime.Now.ToString("dd/MM/yyyy hh:mm"));
                    _flag = true;
                    //indice para documentos
                    var count = 0;
                    do
                    {
                        count++;
                        fileLog.WriteLine("Job \"RebuildIndexJob\" DOCUMENTOS parametro fromDate : {0}, contador de ciclo: {1}",fromDate, count);
                        RebuildIndex();
                    } while (!final);

                    SetInitialValues();
                    entity = "CaseFolder";

                    //indice para expedientes
                    count = 0;
                    do
                    {
                        count++;
                        fileLog.WriteLine("Job \"RebuildIndexJob\" DOCUMENTOS parametro fromDate : {0}, contador de ciclo: {1}",fromDate, count);
                        RebuildIndex();
                    } while (!final);
                    _flag = false;
                    DbSession.CloseDbSession();
                    fileLog.WriteLine("Job \"RebuildIndexJob\" se termino de ejecutar : {0}", DateTime.Now.ToString("dd/MM/yyyy hh:mm"));
                    File.Delete(pathString);
                }
            }
        }

        /// <summary>
        /// armar indice segun entidad (document/casefolder) por fecha de modificacion
        /// </summary>
        private void RebuildIndex()
        {
            var searchService = ServiceLocator.Current.GetInstance<ISearchService>();


            var result = searchService.RebuildEntity(maxRows, starIndex, entity, numberOfIndex, fromDate, toDate, "DateModified");

            Type resultType = result.GetType();

            PropertyInfo[] proInfoResult = resultType.GetProperties();

            foreach (PropertyInfo info in proInfoResult)
            {
                switch (info.Name.ToLower())
                {
                    case "initial":
                        starIndex = Convert.ToInt32(info.GetValue(result, null));
                        break;
                    case "batchsizevalue":
                        maxRows = Convert.ToInt32(info.GetValue(result, null));
                        break;
                    case "indexof":
                        numberOfIndex = Convert.ToInt32(info.GetValue(result, null));
                        break;
                    case "final":
                        final = Convert.ToBoolean(info.GetValue(result, null));
                        break;
                    case "fromdate":
                        fromDate = Convert.ToDateTime(info.GetValue(result, null));
                        break;
                }
            }
        }

        /// <summary>
        /// reiniciar valores iniciales
        /// </summary>
        private void SetInitialValues()
        {
            starIndex = 2;
            maxRows = 200;
            numberOfIndex = 0;
            final = false;
            fromDate = fromDateInitial;
        }
    }
}
