namespace Adapting.Network.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Web;
    using System.Xml;
    using System.Xml.Serialization;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Serializers;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Core.Metadata;
    using Core.Serializers;
    using Microsoft.Practices.ServiceLocation;

    [Importable(typeof(MasterListElement))]
    public class MasterListElementsImportSerializer : IImportSerializer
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
        /// Indica si el elemento de lista maestra actual que se esta importando es válido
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
        /// <summary>
        /// Contendrá los elementos procesados (para validar que no se repita ninguna posición)
        /// </summary>
        private List<MasterListElement> MasterListElementsProcesed { get; set; }

        /// <summary>
        /// Cache de listas maestras para evitarnos llamadas a bd
        /// </summary>
        private IDictionary<string, MasterList> MasterListsCached { get; set; } 

        public MasterListElementsImportSerializer()
        {
            WarningMessages = new List<string>();
            ImportMessages = new List<string>();
            Summary = new List<string>();
            MasterListsCached = new Dictionary<string, MasterList>();
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            MasterListsCached = new Dictionary<string, MasterList>();
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportMasterListElements(stream, overwrite, true, string.Empty);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            MasterListsCached = new Dictionary<string, MasterList>();
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportMasterListElements(stream, overwrite, false, string.Empty);
        }

        private ImportResult ImportMasterListElements(Stream stream, bool overwrite, bool isTest, string importCode)
        {
            importCount = 0;
            _htmlMessage = "";
            var timer = Stopwatch.StartNew();
            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();
            this.IsTest = isTest;

            var serializer = new XmlSerializer(typeof(XmlMasterListElementsSerializer));

            var reader = XmlReader.Create(stream);

            this.MasterListElementsProcesed = new List<MasterListElement>();

            XmlMasterListElementsSerializer masterListElementsSerialized = null;
            try
            {
                masterListElementsSerialized = serializer.Deserialize(reader) as XmlMasterListElementsSerializer;                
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

            int count = 0;

            if (masterListElementsSerialized != null)
            {
                importTotal = masterListElementsSerialized.MasterListElements.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                foreach (var serialized in masterListElementsSerialized.MasterListElements)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;
                    var totalWarningMessages = WarningMessages.Count;
                    IsValid = true;

                    if (string.IsNullOrEmpty(serialized.Code))
                    {
                        WarningMessages.Add(string.Format("Es obligatorio indicar el código."));
                        continue;
                    }

                    var masterList = MasterListsCached.ContainsKey(serialized.MasterList)
                                         ? MasterListsCached[serialized.MasterList]
                                         : CustomFieldService.GetMasterList(serialized.MasterList);

                    if (masterList == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("Indicar una lista maestra existente para el elemento con código {0}.", serialized.Code));
                        continue;
                    }
                    
                    if (!MasterListsCached.ContainsKey(serialized.MasterList))
                    {
                        MasterListsCached.Add(serialized.MasterList, masterList);
                    }
                    
                    var masterListElement = CustomFieldService.GetMasterListElementByReferenceAndMasterListId(masterList.Id, serialized.Code);

                    bool isNew = masterListElement == null;

                    if (isNew)
                    {
                        masterListElement = GetNewMasterListElementValidated(serialized, masterListElementsSerialized);

                        masterListElement.IsInactive = serialized.IsInactive;

                        masterListElement.MasterList = masterList;
                    }
                    else
                    {
                        masterListElement.MasterList = masterList;

                        masterListElement.IsInactive = serialized.IsInactive;

                        if (overwrite)
                        {
                            // Actualización
                            GetUpdatedMasterListElementValidated(serialized, masterListElement);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe un elemento de lista maestra con código {0}.", serialized.Code));
                        }
                    }

                    // Finalmente actualizamos la lista en BD
                    if (IsValid)
                    {
                        count++;

                        if (!isTest)
                        {                           
                            CustomFieldService.SaveMasterListElement(masterListElement);
                        }

                        this.MasterListElementsProcesed.Add(masterListElement);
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
                    WarningMessages.Add(string.Format("Se han {0} {1} de {2} elementos de lista maestra", overwrite ? "importado/actualizado" : "importado", count, masterListElementsSerialized != null ? masterListElementsSerialized.MasterListElements.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Se han {0} {1} de {2} elementos de lista maestra", overwrite ? "importado/actualizado" : "importado", count, masterListElementsSerialized != null ? masterListElementsSerialized.MasterListElements.Count.ToString() : "?"));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} elementos de lista maestra", overwrite ? "importado/actualizado" : "importado", count, masterListElementsSerialized != null ? masterListElementsSerialized.MasterListElements.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} elementos de lista maestra", overwrite ? "importado/actualizado" : "importado", count, masterListElementsSerialized != null ? masterListElementsSerialized.MasterListElements.Count.ToString() : "?"));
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

        private MasterListElement GetNewMasterListElementValidated(XmlMasterListElementSerializer masterListElementSerialized, XmlMasterListElementsSerializer elementsSerialized)
        {
            var masterListElement = masterListElementSerialized.GetMasterListElement();
                     
            CommonOperations(masterListElementSerialized, masterListElement);
            
            var masterList = MasterListsCached.ContainsKey(masterListElementSerialized.MasterList) 
                ? MasterListsCached[masterListElementSerialized.MasterList] 
                : CustomFieldService.GetMasterList(masterListElementSerialized.MasterList);

            var elementsProcesed = MasterListElementsProcesed.Count(x => x.MasterList.Code == masterListElementSerialized.MasterList);
            //usar codigio de element serializado
            if (masterListElement.Position == 0)
            {
                masterListElement.Position = masterList.ListElements.Count + elementsProcesed + 1;
            }

            var numElementsSerialized = elementsSerialized.MasterListElements.Count(x => x.MasterList == masterList.Code);

            // Comprobamos que la posición indicada no sea mayor al tamaño final de la lista
            if (masterListElement.Position > masterList.ListElements.Count + numElementsSerialized)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("El elmento {0} tiene una posición no correlativa a los elementos de la lista", masterListElement.Code));
            }

            return masterListElement;
        }

        private MasterListElement GetUpdatedMasterListElementValidated(XmlMasterListElementSerializer masterListElementSerialized, MasterListElement masterListElement)
        {
            var masterList = MasterListsCached.ContainsKey(masterListElementSerialized.MasterList)
                ? MasterListsCached[masterListElementSerialized.MasterList]
                : CustomFieldService.GetMasterList(masterListElementSerialized.MasterList);

            // Comprobamos que la posición indicada no sea mayor al tamaño final de la lista
            if (masterListElementSerialized.Position > masterList.ListElements.Count)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("El elmento {0} tiene una posición no correlativa a los elementos de la lista", masterListElement.Code));
            }
            else
            {
                if (!IsTest && masterListElementSerialized.Position != 0)
                {
                    masterListElement.Position = masterListElementSerialized.Position;
                }
            }                

            CommonOperations(masterListElementSerialized, masterListElement);

            if (!string.IsNullOrEmpty(masterListElementSerialized.NewCode) && !masterListElement.Code.Equals(masterListElementSerialized.NewCode))
            {
                var elementWithNewCode = CustomFieldService.GetMasterListElementByReferenceAndMasterListId(masterList.Id, masterListElementSerialized.NewCode);

                if (elementWithNewCode != null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("Ya existe un elemento de lista maestra con código {0}.", masterListElementSerialized.NewCode)); 
                }
                else
                {
                    if (!IsTest) masterListElement.Code = masterListElementSerialized.NewCode.Replace(" ", "");
                }
            }

            return masterListElement;
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private void CommonOperations(XmlMasterListElementSerializer masterListElementSerialized, MasterListElement masterListElement)
        {
            // Valor
            if (string.IsNullOrEmpty(masterListElementSerialized.Value))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar el valor del elemento de la lista maestra."));
            }
            else
            {
                if (!IsTest)
                {
                    masterListElement.Value = new CultureString(Thread.CurrentThread.CurrentCulture.Name, masterListElementSerialized.Value);
                }
            }

            if (!string.IsNullOrEmpty(masterListElementSerialized.ChildList))
            {
                var childList = MasterListsCached.ContainsKey(masterListElementSerialized.ChildList)
                    ? MasterListsCached[masterListElementSerialized.ChildList] 
                    : this.CustomFieldService.GetMasterList(masterListElementSerialized.ChildList);                

                if (childList == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No se ha indicado una lista maestra hija válida para el elemento {0}", masterListElementSerialized.Code));
                }
                else
                {                    
                    if (!IsTest)
                    {
                        masterListElement.ChildList = childList;
                    }
                }
            }

            // Validamos que la posición del elemento actual no esté repetida con uno de los que estamos insertando
            var element = MasterListElementsProcesed.FirstOrDefault(x => x.MasterList.Code == masterListElementSerialized.MasterList && x.Position == masterListElementSerialized.Position);

            if (element == null)
            {
                // Validamos que la posición del elemento actual no esté repetida con uno de los que ya existan en abox
                var masterList = masterListElement.MasterList;
                if (masterList == null)
                {
                    masterList = MasterListsCached.ContainsKey(masterListElementSerialized.MasterList)
                        ? MasterListsCached[masterListElementSerialized.MasterList] 
                        : CustomFieldService.GetMasterList(masterListElementSerialized.MasterList);

                    if (masterList != null)
                    {
                        element = masterList.ListElements.FirstOrDefault(x => x.Position == masterListElementSerialized.Position);

                        if (!MasterListsCached.ContainsKey(masterList.Code))
                        {
                            MasterListsCached.Add(masterList.Code, masterList);
                        }
                    }
                }                
            }

            if (element != null)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Los elementos {0} y {1} tienen el mismo número de posición, lo que puede provocar alguna inconsistencia.", element.Code, masterListElement.Code));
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
