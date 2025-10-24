namespace Adapting.AboxReport.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Xml;
    using System.Xml.Serialization;
    using Services;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Logging;
    using Common.Serializers;
    using Core.Search;
    using Document.Domain;
    using Document.Services;
    using Network.Services;
    using Microsoft.Practices.ServiceLocation;
    using Domain;

    [Importable(typeof(AboxReport))]
    public class AboxReportImportSerializer : HubImportSerializer, IImportSerializer
    {
        private ISearchService searhService;

        private ISearchService SearhService
        {
            get { if (this.searhService == null) { this.searhService = ServiceLocator.Current.GetInstance<ISearchService>(); } return this.searhService; }
        }

        private IDocumentService documentService;

        private IDocumentService DocumentService
        {
            get { if (this.documentService == null) { this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>(); } return this.documentService; }
        }

        private IAboxReportsService aboxReportService;

        private IAboxReportsService AboxReportService
        {
            get { if (this.aboxReportService == null) { this.aboxReportService = ServiceLocator.Current.GetInstance<IAboxReportsService>(); } return this.aboxReportService; }
        }

        private IList<string> WarningMessages { get; set; }

        private IList<string> Summary { get; set; }

        private IList<string> ImportMessages { get; set; }
  

        /// <summary>
        /// Indica si el usuario actual que se esta importando es válido
        /// </summary>
        private bool IsValid { get; set; }

        /// <summary>
        /// Indica si la importación actual es solo una prueba. No ha de persistir en bd.
        /// </summary>
        private bool IsTest { get; set; }

        //Variables para importador masivo
        private int _init = 0;
        private int _fin = 0;
        private int _batchSize = 0;
        private int importCount = 0;
        private int importTotal = 1;
        private bool final;
        private readonly ILogger logger;

        public AboxReportImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            this.logger = LogService.GetLogger(typeof(AboxReportImportSerializer));
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportAclCacheEntry(stream, overwrite, true, string.Empty);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;

            return ImportAclCacheEntry(stream, overwrite, false, string.Empty);
        }

        private ImportResult ImportAclCacheEntry(Stream stream, bool overwrite, bool isTest, string importCode)
        {

            this.IsTest = isTest;

            importCount = 0;

            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();

            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlAboxReportSerializer));

            var reader = XmlReader.Create(stream);

            XmlAboxReportSerializer aboxReportSerialized = null;
            try
            {
                aboxReportSerialized = serializer.Deserialize(reader) as XmlAboxReportSerializer;
            }
            catch (FormatException ex)
            {
                WarningMessages.Add(string.Format("Error en el formato de los datos: {0}", ex.Message));
            }
            catch (XmlException ex)
            {
                WarningMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message));
            }
            catch (InvalidOperationException ex)
            {
                var innerExceptionMessage = ex.InnerException.Message;

                if (innerExceptionMessage.StartsWith("Carácter no válido"))
                {
                    innerExceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                }
                WarningMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, innerExceptionMessage));
            }
            finally
            {
                reader.Close();
            }

            int aboxReportCount = 0;

            if (aboxReportSerialized != null)
            {
                importTotal = aboxReportSerialized.AboxReport.Count;
                this.SetMessage(
                    "(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal +
                    ") Iniciando...", true);
                this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal +
                                 ") Iniciando...");

                foreach (var serialized in aboxReportSerialized.AboxReport)
                {
                    SavedSearch savedSearch = null;
                    AboxReportType aboxReportType = null;
                    DocumentType documentType = null;
                    AboxReportCategory aboxReportCategory = null;
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;
                    var totalWarningMessages = WarningMessages.Count;

                    IsValid = true;

                    if (string.IsNullOrEmpty(serialized.Code))
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("Es obligatorio indicar el código del informe"));
                    }

                    if (string.IsNullOrEmpty(serialized.TypeAnnex))
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format(
                                "Es obligatorio indicar el type del reporte a generar, codigo del informe: {0}",
                                serialized.Code));
                    }
                    else
                    {
                        if (!(serialized.TypeAnnex.ToLower() != "pdf" || serialized.TypeAnnex.ToLower() != "csv"))
                        {
                            IsValid = false;
                            WarningMessages.Add(
                                string.Format("El tipo de anexo debe ser \"PDF\" o \"CSV\", codigo del informe: {0}",
                                              serialized.Code));
                        }
                    }

                    if (string.IsNullOrEmpty(serialized.SavedSearch))
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format(
                                "Es obligatorio indicar el código de la busqueda guardada, codigo del informe: {0}",
                                serialized.Code));
                    }
                    else
                    {
                        savedSearch = SearhService.GetSavedSearch(serialized.SavedSearch);
                        if (savedSearch == null)
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format(
                                "La busqueda con codigo \"{1}\", codigo del informe: {0}", serialized.Code,
                                serialized.SavedSearch));
                        }
                    }

                    if (string.IsNullOrEmpty(serialized.AboxReportType))
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format(
                                "Es obligatorio indicar el código del tipo del reporte, codigo del informe: {0}",
                                serialized.Code));
                    }
                    else
                    {
                        aboxReportType = AboxReportService.GetAboxReportType(serialized.AboxReportType);
                        if (aboxReportType == null)
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format(
                                "La busqueda con codigo \"{1}\", codigo del informe: {0}", serialized.Code,
                                serialized.AboxReportType));
                        }
                    }

                    if (!string.IsNullOrEmpty(serialized.DocumentType))
                    {
                        documentType = DocumentService.GetDocumentType(serialized.DocumentType);
                        if (documentType == null)
                        {
                            IsValid = false;
                            WarningMessages.Add(
                                string.Format(
                                    "No se encontro un tipo documental con codigo \"{1}\", codigo del informe: {0}",
                                    serialized.Code, serialized.DocumentType));
                        }
                    }

                    if (!string.IsNullOrEmpty(serialized.AboxReportCategory))
                    {
                        aboxReportCategory = AboxReportService.GetAboxReportCategory(serialized.AboxReportCategory);
                        if (aboxReportCategory == null)
                        {
                            IsValid = false;
                            WarningMessages.Add(
                                string.Format(
                                    "No se encontro una categoria con codigo \"{1}\", codigo del informe: {0}",
                                    serialized.Code, serialized.AboxReportCategory));
                        }
                    }

                    if (!string.IsNullOrEmpty(serialized.DayWeek))
                    {
                        var reg = new Regex(@"[1-7]\,*\b", RegexOptions.IgnoreCase);
                        if (!reg.Match(serialized.DayWeek).Success)
                        {
                            IsValid = false;
                            WarningMessages.Add(
                                string.Format(
                                    "Formato o rango incorrecto de los numeros de la semana, codigo del informe: {0}",
                                    serialized.Code));
                        }
                    }

                    if (!string.IsNullOrEmpty(serialized.DayMonth))
                    {
                        var reg = new Regex(@"[1-7]\,*\b", RegexOptions.IgnoreCase);
                        if (!reg.Match(serialized.DayMonth).Success)
                        {
                            IsValid = false;
                            WarningMessages.Add(
                                string.Format(
                                    "Formato o rango incorrecto de los numeros del mes, codigo del informe: {0}",
                                    serialized.Code));
                        }
                    }

                    AboxReport reportOverWrite = AboxReportService.GetAboxReport(serialized.Code);
                    bool isNew = reportOverWrite == null;

                    var guid = new Guid();
                    if (Guid.TryParse(serialized.Id, out guid))
                    {
                        reportOverWrite = AboxReportService.GetAboxReport(guid);
                        isNew = reportOverWrite == null;
                    }

                    if (!isTest && IsValid)
                     {
                        if (isNew)
                        {
                            var report = new AboxReport()
                                {
                                    Name = serialized.Name,
                                    Code = serialized.Code,
                                    SavedSearch = savedSearch,
                                    AboxReportType = aboxReportType,
                                    Description = serialized.Description,
                                    EditSearch = serialized.EditSearch,
                                    DocumentType = documentType,
                                    CheckPermissions = serialized.CheckPermissions,
                                    AllowSelection = serialized.AllowSelection,
                                    AutomaticGenerate = serialized.AutomaticGenerate,
                                    DayWeek = serialized.DayWeek,
                                    DayMonth = serialized.DayMonth,
                                    TypeAnnex = serialized.TypeAnnex.ToUpper(),
                                    AboxReportCategory = aboxReportCategory
                                };
                            AboxReportService.SaveOrUpdateAboxReport(report);
                        }
                        else
                        {
                            if (overwrite)
                            {
                                reportOverWrite.Name = serialized.Name;
                                reportOverWrite.Code = serialized.Code;
                                reportOverWrite.SavedSearch = savedSearch;
                                reportOverWrite.AboxReportType = aboxReportType;
                                reportOverWrite.Description = serialized.Description;
                                reportOverWrite.EditSearch = serialized.EditSearch;
                                reportOverWrite.DocumentType = documentType;
                                reportOverWrite.CheckPermissions = serialized.CheckPermissions;
                                reportOverWrite.AllowSelection = serialized.AllowSelection;
                                reportOverWrite.AutomaticGenerate = serialized.AutomaticGenerate;
                                reportOverWrite.DayWeek = serialized.DayWeek;
                                reportOverWrite.DayMonth = serialized.DayMonth;
                                reportOverWrite.TypeAnnex = serialized.TypeAnnex.ToUpper();
                                reportOverWrite.AboxReportCategory = aboxReportCategory;

                                AboxReportService.SaveOrUpdateAboxReport(reportOverWrite);
                            }
                            else
                            {
                                IsValid = false;
                                if (string.IsNullOrEmpty(serialized.Code))
                                {
                                    WarningMessages.Add(string.Format("Ya existe un reporte con Id {0} en el sistema.", serialized.Id));
                                }
                                else
                                {
                                    WarningMessages.Add(string.Format("Ya existe un reporte con código {0} en el sistema.", serialized.Code)); 
                                }
                                
                            }
                        }
                }

                aboxReportCount++;

                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = Reporte " + serialized.Code + ": " + WarningMessages.LastOrDefault());
                        this.logger.Error("(" + importCount + "/" + importTotal + ") Reporte " + serialized.Code + ". " +
                                          WarningMessages.LastOrDefault());
                    }

                }

                final = (importTotal <= _fin || _fin == 0);
            }
            else
            {
                final = true;
                this.SetMessage("Error = " + WarningMessages.LastOrDefault());
                this.logger.Error(WarningMessages.LastOrDefault());
            }

            timer.Stop();
            var totalTime = GetTotalTime(timer.ElapsedMilliseconds);

            this.SetMessage("Tiempo total: (" + totalTime + ")", true);
            this.logger.Info("Tiempo total: (" + totalTime + ")", true);

            if (importTotal == _init)
            {
                if (!isTest)
                {
                    WarningMessages.Add(string.Format("Se han {0} {1} de {2} reportes", overwrite ? "importado/actualizado" : "importado", aboxReportCount, aboxReportSerialized != null ? aboxReportSerialized.AboxReport.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Se han {0} {1} de {2} reportes", overwrite ? "importado/actualizado" : "importado", aboxReportCount, aboxReportSerialized != null ? aboxReportSerialized.AboxReport.Count.ToString() : "?"));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} reportes", overwrite ? "importado/actualizado" : "importado", aboxReportCount, aboxReportSerialized != null ? aboxReportSerialized.AboxReport.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} reportes", overwrite ? "importado/actualizado" : "importado", aboxReportCount, aboxReportSerialized != null ? aboxReportSerialized.AboxReport.Count.ToString() : "?"));
                }
            }

            var result = new ImportResult()
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = true,
                final = final
            };
            if (WarningMessages.Count == 1)
            {
                result.IsSuccess = true;
            }
            return result;
        }

        private void SetMessage(string message, bool total = false)
        {
            SendMessageWithMoreInfo(message, _batchSize, _init, importTotal, importCount, IsTest, total ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement);
        }

        private void SendMessageWithMoreInfo(string message, int batchSize, int initialElement, int elementsSize, int elementIndex, bool isTest, SerializerFormatMessage formatMessage)
        {
            var batchNumber = 0;
            // Se valida si se le esta entregando lotes para validar si el mensaje es uno a uno o por lotes entregados Ticket #27961.
            if (batchSize == 1)
            {
                batchNumber = (batchSize != 0) ? (initialElement / batchSize) : 0;
            }
            else
            {
                batchNumber = (batchSize != 0) ? ((initialElement == batchSize) ? (initialElement / batchSize) : (initialElement / batchSize) + 1) : 0;
            }
            var htmlMessage = string.Empty;

            var date = DateTime.Now.ToLocalTime();

            switch (formatMessage)
            {
                case SerializerFormatMessage.MessageByElement:
                    htmlMessage = string.Format("{0:s} - ({1}/{2}) {3}", date, elementIndex, elementsSize, message);
                    break;
                case SerializerFormatMessage.MessageByBatch:
                    htmlMessage = string.Format("{0:s} - Lote #{1}: {2}", date, batchNumber, message);
                    break;
            }

            htmlMessage = "<p>" + htmlMessage + "</p>";

            ImportMessages.Add(htmlMessage);

        }

        private string GetTotalTime(long miliseconds)
        {
            var seconds = TimeSpan.FromMilliseconds(miliseconds).TotalSeconds;
            var totalTime = string.Format("00:{0}", seconds.ToString("00"));
            if (seconds > 60)
            {
                var minutes = seconds / 60;

                seconds = seconds % 60;

                totalTime = string.Format("{0}:{1}", minutes.ToString("00"), seconds.ToString("00"));
            }
            return totalTime;
        }

        public AdvancedImportResult ValidateDeserializationAdvancedImport(Stream stream, bool overwrite, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new NotImplementedException();
        }

        public AdvancedImportResult AdvancedImportDeserialize(Stream stream, bool overwrite, string importCode, int init, int range, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new NotImplementedException();
        }
    }
}
