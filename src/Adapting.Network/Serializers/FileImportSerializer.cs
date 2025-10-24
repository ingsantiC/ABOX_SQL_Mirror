

using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using Adapting.Common.Logging;
using Adapting.Core.Serializers;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Network.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Common.Attributes;
    using Core.Contents;
    using Common.Interfaces;
    using Common.Serializers;

    [Importable(typeof(File))]
    public class FileImportSerializer : HubImportSerializer, IImportSerializer
    {
        private IFileService fileService;
        private IFileService FileService
        {
            get
            {
                if (this.fileService == null)
                {
                    this.fileService = ServiceLocator.Current.GetInstance<IFileService>();
                }

                return this.fileService;
            }
        }

        private IContentService contenService;
        private IContentService ContetnService
        {
            get
            {
                if (this.contenService == null)
                {
                    this.contenService = ServiceLocator.Current.GetInstance<IContentService>();
                }

                return this.contenService;
            }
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

        public FileImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            this.logger = LogService.GetLogger(typeof(AclCacheEntryImportSerializer));
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportFile(stream, overwrite, true, string.Empty);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();

            _init = init;
            _fin = init + range - 1;
            _batchSize = range;

            return ImportFile(stream, overwrite, false, importCode);
        }

        private ImportResult ImportFile(Stream stream, bool overwrite, bool isTest, string importCode)
        {
            this.IsTest = isTest;

            importCount = 0;

            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();

            Summary.Clear();

            var serializer = new XmlSerializer(typeof(XmlFilesSerializer));

            var reader = XmlReader.Create(stream);

            XmlFilesSerializer FilessSerialized = null;
            try
            {
                FilessSerialized = serializer.Deserialize(reader) as XmlFilesSerializer;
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

            int filesCount = 0;
            if(FilessSerialized != null)
            {
                importTotal = FilessSerialized.File.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...");
                foreach (var serialized in FilessSerialized.File)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;
                    var totalWarningMessages = WarningMessages.Count;

                    IsValid = true;
                    File file = null;
                    var isNew = true;

                    if (!Guid.Empty.Equals(serialized.Id))
                    {
                        file = ContetnService.GetFile(serialized.Id);
                        if (file == null)
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("No existe un fichero con id {0} en abox.", serialized.Id));
                        }
                        else
                        {
                            isNew = false;
                        }
                            
                    }

                    //logica de validadcion
                    if (string.IsNullOrEmpty(serialized.Code))
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("Es obligatorio indicar el código del contenido"));
                        continue;
                    }
                    else
                    {
                        var fileTemp = ContetnService.GetFile(serialized.Code);
                        if (fileTemp != null)
                        {
                            file = fileTemp;
                            isNew = false;
                        }
                    }
                    //el tamaño de de la imagen en bytes
                    long valSize;
                    if (!long.TryParse(serialized.Size, out valSize))
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("Es obligatorio indicar el size del fichero"));
                        continue;
                    }
                    
                    if (string.IsNullOrEmpty(serialized.RepositoryName))
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("Es obligatorio indicar el repositorio del fichero"));
                        continue;
                    }

                    if (IsValid && !isTest)
                    {
                        if (isNew)
                        {
                            var newFile = new File()
                            {
                                Name = serialized.Name,
                                Code = serialized.Code,
                                Description = serialized.Description,
                                MimeType = "image/jpeg",
                                RepositoryName = "ImageTypes",
                                Path = serialized.Path,
                                Size = long.TryParse(serialized.Size, out valSize) ? valSize : 100,
                            };
                            ContetnService.SaveFile(newFile);
                        }
                        else
                        {
                            // El file ya existe, comprobamos si se ha indicado actualizar sus datos
                            if (overwrite)
                            {
                                // Actualización del usuario
                                file.Name = serialized.Name;
                                file.Code = serialized.Code;
                                file.Description = serialized.Description;
                                file.MimeType = "image/jpeg";
                                file.RepositoryName = "ImageTypes";
                                file.Path = serialized.Path;
                                file.Size = long.TryParse(serialized.Size, out valSize) ? valSize : 100;
                                ContetnService.SaveFile(file);
                            }
                            else
                            {
                                IsValid = false;
                                if (serialized.Id == Guid.Empty)
                                {
                                    WarningMessages.Add(string.Format("Ya existe un fichero con Codigo {0} en el sistema.",serialized.Code));
                                }
                                else
                                {
                                    WarningMessages.Add(string.Format("Ya existe un fichero con id {0} en el sistema.",serialized.Id));   
                                }


                            }
                        }
                    }
                    


                    filesCount++;
                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = File " + serialized.Code + ": " + WarningMessages.LastOrDefault());
                        this.logger.Error("(" + importCount + "/" + importTotal + ") File " + serialized.Code + ". " + WarningMessages.LastOrDefault());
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
                    WarningMessages.Add(string.Format("Se han {0} {1} de {2} files", overwrite ? "importado/actualizado" : "importado", filesCount, FilessSerialized != null ? FilessSerialized.File.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Se han {0} {1} de {2} files", overwrite ? "importado/actualizado" : "importado", filesCount, FilessSerialized != null ? FilessSerialized.File.Count.ToString() : "?"));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} files", overwrite ? "importado/actualizado" : "importado", filesCount, FilessSerialized != null ? FilessSerialized.File.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} files", overwrite ? "importado/actualizado" : "importado", filesCount, FilessSerialized != null ? FilessSerialized.File.Count.ToString() : "?"));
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
            var isLast = elementIndex == elementsSize;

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
