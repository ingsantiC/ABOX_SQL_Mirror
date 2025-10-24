namespace Adapting.AboxReport.Scheduler
{
    using Core.Application;
    using Common.Logging;
    using System;
    using System.Linq;
    using Services;
    using Common.Interfaces;
    using Common.NH;
    using Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using Common.Scheduler;
    using Quartz;
    using Common.Providers;
    using System.Text;
    using System.Collections.Generic;
    using System.IO;
    using System.Web;
    using System.Web.Hosting;
    using Core.Membership;

    //[Job(JobFrequency.Minutely, Interval = 5)]
    [Job(JobFrequency.Daily, Hour = 20)] 
    public class ExecuteReportAutomaticJob : IJob
    {
        private IDbSession dbSession;
        public IDbSession DbSession
        {
            get { return dbSession ?? (dbSession = new BurrowDbSession()); }
            set { this.dbSession = value; }
        }

        private IAboxReportsService _AboxReportsService;
        private IAboxReportsService AboxReportsService
        {
            get { return _AboxReportsService ?? (_AboxReportsService = ServiceLocator.Current.GetInstance<IAboxReportsService>()); }
        }

        private IDocumentService _DocumentService;
        private IDocumentService DocumentService
        {
            get { return _DocumentService ?? (_DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>()); }
        }

        private IUserService _UserService;
        private IUserService UserService
        {
            get { return _UserService ?? (_UserService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }

        private readonly ILogger logger = LogService.GetLogger(typeof(ExecuteReportAutomaticJob));

        public static string reportCode;
        private const string fileName = "3ylstskr.fie";

        public void Execute(JobExecutionContext context)
        {



            DbSession.OpenDbSession();
            var aboxUser = UserService.GetUser("partner");
            var user = new UserPrincipal(aboxUser);
            DbSession.CloseDbSession();
            if (HttpContext.Current == null)
            {
                TextWriter t = new StringWriter();
                HttpContext.Current = new HttpContext(new SimpleWorkerRequest("test", "string", t)) { User = user };
            }
            DbSession.OpenDbSession();
            var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
            var isEnableEntry = configurationService.GetConfigurationEntry("Network", "ReportAutomatic");

            if (isEnableEntry.Value == "0" || isEnableEntry.Value.ToLower() == "false")
            {
                DbSession.CloseDbSession();
                return;
            }

            var pathString = System.IO.Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"), fileName);
            this.logger.Info(string.Format("Job \"ExecuteReportAutomaticJob\" se ejecuto : {0}", DateTime.Now.ToString("dd/MM/yyyy hh:mm")));
            this.logger.Info(string.Format("\"ExecuteReportAutomaticJob\" Ruta bandera : {0}", pathString));
            if (!System.IO.File.Exists(pathString))
            {

                using (System.IO.FileStream fs = System.IO.File.Create(pathString))
                {
                    Byte[] info = new UTF8Encoding(true).GetBytes("acrivo bandera");
                    // Add some information to the file.
                    fs.Write(info, 0, info.Length);
                }
                try
                {
                    List<Domain.AboxReport> report = new List<Domain.AboxReport>();

                    
                    var dayWeekNow = (int)DateTime.Now.DayOfWeek;
                    //reportes dias de la semana
                    report = AboxReportsService.FindAllAboxReport().Where(
                           x => x.AutomaticGenerate && x.DayWeek.Contains(dayWeekNow.ToString()) && x.DocumentType != null).ToList();

                    //reportes dias del mes
                    report.AddRange(AboxReportsService.FindAllAboxReport().Where(
                                x => x.AutomaticGenerate && x.DayMonth.Contains(DateTime.Now.Day.ToString()) && x.DocumentType != null));

                    //reportes fin de mes
                    //estamos usando el 31 como dia de referencia para fin de mes
                   var listReportMonth = AboxReportsService.FindAllAboxReport().
                        Where( x => x.AutomaticGenerate && x.DayMonth.Contains("31") && x.DocumentType != null).ToList();

                   if (DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month) == DateTime.Now.Day)
                   {
                       report.AddRange(listReportMonth);
                   }

                   var listReport = report.Distinct();
                    
                   foreach (var aboxReport in listReport)
                    {
                        reportCode = aboxReport.Code;
                        if (DocumentService.GetDocument(string.Format("{0}-{1}", DateTime.Now.ToLocalTime().ToString("yyyyMMdd"), aboxReport.Code, DateTime.Now.ToLocalTime().ToString("mm"))) != null) continue;

                        var doc = AboxReportsService.CreateDocumentForAutomatic(aboxReport);
                        if (doc != null)
                        {
                            this.logger.Info(string.Format("\"ExecuteReportAutomaticJob\" reporte OK : {0}, Documento: {2}, Carpeta Padre:{3} fecha:{1}", aboxReport.Code, DateTime.Now.ToString("dd/MM/yyyy hh:mm"), doc.Code, doc.Parent.Id.ToString()));
                        }
                        else
                        {
                            this.logger.Info(string.Format("\"ExecuteReportAutomaticJob\" reporte CANCELADO : {0}, fecha:{1}", aboxReport.Code, DateTime.Now.ToString("dd/MM/yyyy hh:mm")));
                        }

                        break;

                    }
                }
                catch (Exception ex)
                {
                    this.logger.Error("\"ExecuteReportAutomaticJob\" Error {0} detalle :{1}", ex.Message, ex.InnerException.Message);
                }
                finally
                {
                    reportCode = "";
                    DbSession.CloseDbSession();
                    File.Delete(pathString);
                }



            }
            else
            {
                this.logger.Info(string.Format("\"ExecuteReportAutomaticJob\" ejecutando reporte : {0}", reportCode));
                if(string.IsNullOrEmpty(reportCode))
                {
                    File.Delete(pathString);
                }
            }
        }
    }
}
