namespace Adapting.Network.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using System.Xml.Serialization;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Logging;
    using Adapting.Common.Serializers;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Metadata;
    using Core.Serializers;
    using Microsoft.Practices.ServiceLocation;

    [Importable(typeof(MasterList))]
    public class MasterListsImportSerializer : IImportSerializer
    {
        private ICustomFieldService customFieldService;

        private ICustomFieldService CustomFieldService
        {
            get
            {
                if (this.customFieldService == null)
                {
                    this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                }

                return this.customFieldService;
            }
        }

        private IList<string> WarningMessages { get; set; }
        private IList<string> ImportMessages { get; set; }
        private IList<string> Summary { get; set; }

        /// <summary>
        /// Indica si la lista maestra actual que se esta importando es válida
        /// </summary>
        private bool IsValid { get; set; }

        /// <summary>
        /// Indica si la importación actual es solo una prueba. No ha de persistir en bd.
        /// </summary>
        private bool IsTest { get; set; }
        private string _htmlMessage = "";
        //Variables para importador masivo
        private int _init = 0;
        private int _fin = 0;
        private int _batchSize = 0;
        private int importCount = 0;
        private int importTotal = 1;
        private bool final;

        public MasterListsImportSerializer()
        {
            WarningMessages = new List<string>();
            ImportMessages = new List<string>();
            Summary = new List<string>();
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;

            return ImportMasterLists(stream, overwrite, true, string.Empty);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportMasterLists(stream, overwrite, false, string.Empty);
        }

        private ImportResult ImportMasterLists(Stream stream, bool overwrite, bool isTest, string importCode)
        {
            importCount = 0;
            _htmlMessage = "";
            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            this.IsTest = isTest;

            var serializer = new XmlSerializer(typeof(XmlMasterListsSerializer));

            var reader = XmlReader.Create(stream);

            XmlMasterListsSerializer masterListsSerialized = null;
            try
            {
                masterListsSerialized = serializer.Deserialize(reader) as XmlMasterListsSerializer;               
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

            int masterListCount = 0;

            if (masterListsSerialized != null)
            {
                importTotal = masterListsSerialized.MasterLists.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                
                foreach (var serialized in masterListsSerialized.MasterLists)
                {
                    IsValid = true;

                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;
                    var totalWarningMessages = WarningMessages.Count;

                    if (string.IsNullOrEmpty(serialized.Code))
                    {
                        WarningMessages.Add(string.Format("Es obligatorio indicar el código."));
                        continue;
                    }

                    var masterList = CustomFieldService.GetMasterList(serialized.Code);

                    bool isNew = masterList == null;

                    if (isNew)
                    {
                        // La organización no existe, se trata de un alta
                        masterList = GetNewMasterListValidated(serialized);
                    }
                    else
                    {
                        // La organización ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            // Actualización
                            GetUpdatedMasterListValidated(serialized, masterList);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe una lista maestra con código {0}.", serialized.Code));
                        }
                    }                   

                    // Finalmente actualizamos la lista en BD
                    if (IsValid)
                    {
                        masterListCount++;

                        if (!isTest)
                        {                           
                            CustomFieldService.SaveMasterList(masterList);
                        }
                    }
                    
                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = " + serialized.Code + ": " + WarningMessages.LastOrDefault());
                       
                    }
                }
                final = (importTotal <= _fin || _fin == 0);
            }
            else
            {
                final = true;
                this.SetMessage("Error = " + WarningMessages.LastOrDefault());
                
            }
            timer.Stop();
            var totalTime = GetTotalTime(timer.ElapsedMilliseconds);
            this.SetMessage("Tiempo total: (" + totalTime + ")", true);

            if (importTotal == _init)
            {
                if (!isTest)
                {
                    WarningMessages.Add(string.Format("Se han {0} {1} de {2} listas maestras", overwrite ? "importado/actualizado" : "importado", masterListCount, masterListsSerialized != null ? masterListsSerialized.MasterLists.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Se han {0} {1} de {2} listas maestras", overwrite ? "importado/actualizado" : "importado", masterListCount, masterListsSerialized != null ? masterListsSerialized.MasterLists.Count.ToString() : "?"));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} listas maestras", overwrite ? "importado/actualizado" : "importado", masterListCount, masterListsSerialized != null ? masterListsSerialized.MasterLists.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} listas maestras", overwrite ? "importado/actualizado" : "importado", masterListCount, masterListsSerialized != null ? masterListsSerialized.MasterLists.Count.ToString() : "?"));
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


        private MasterList GetNewMasterListValidated(XmlMasterListSerializer masterListSerialized)
        {
            var masterList = masterListSerialized.GetMasterList();
                      

            CommonOperations(masterListSerialized, masterList);

            return masterList;
        }

        private MasterList GetUpdatedMasterListValidated(XmlMasterListSerializer masterListSerialized, MasterList masterList)
        {
            CommonOperations(masterListSerialized, masterList);

            return masterList;
        }

        

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private void CommonOperations(XmlMasterListSerializer masterListSerialized, MasterList masterList)
        {
            // Título
            if (string.IsNullOrEmpty(masterListSerialized.Name))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar el nombre de la lista maestra."));
            }
            else
            {
                if (!IsTest)
                {
                    masterList.Name = masterListSerialized.Name;
                }
            }

            if (!IsTest)
            {
                masterList.DateModified = DateTime.Now.ToUniversalTime();
            }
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
