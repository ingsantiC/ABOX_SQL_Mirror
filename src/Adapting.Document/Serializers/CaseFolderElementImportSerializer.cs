using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;
using Adapting.Common.Logging;
using Adapting.Common.Serializers;
using Adapting.Core.Contents;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Serializers
{
    using Adapting.Common.Interfaces;
    using Adapting.Core.Membership;
    using Common.Attributes;
    using Domain;

    [Importable(typeof(CaseFolderElement))]
    class CaseFolderElementImportSerializer : HubImportSerializer, IImportSerializer
    {
        private readonly ILogger logger;

        private IDocumentService documentService;

        private IDocumentService DocumentService
        {
            get
            {
                return this.documentService
                       ?? (this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }

        private IContentService contentService;

        private IContentService ContentService
        {
            get
            {
                return this.contentService
                       ?? (this.contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }
        private IUserService userService;

        private IUserService UserService
        {
            get
            {
                return this.userService
                       ?? (this.userService = ServiceLocator.Current.GetInstance<IUserService>());
            }
        }

        private int _init = 0;

        private int _fin = 0;

        private int _batchSize = 0;

        private bool final;

        /// <summary>
        /// Indica si se trata de una prueba de importación. No modificará nada de la BD.
        /// </summary>
        private bool IsTest { get; set; }

        private IList<string> WarningMessages { get; set; }

        private IList<string> Summary { get; set; }

        private IList<string> ImportMessages { get; set; }

        /// <summary>
        /// Indica si el documento actual que se esta importando es válido
        /// </summary>
        private bool IsValid { get; set; }

        /// <summary>
        /// Contiene el identificador de la importación. Utilizado desde importadores externos
        /// </summary>        
        private string ImportCode { get; set; }

        /// <summary>
        /// Cache para los tipos de expediente, de modo que si hay varios tipos de expedientes a importar como hija de otros tipos de expedientes solo hacemos 1 consulta a bd
        /// Key = Código del tipo de expediente, Value = Tipo de expediente
        /// </summary>
        private IDictionary<string, CaseFolderType> CaseFolderTypesCache { get; set; }

        /// <summary>
        /// Cache para los tipos documentales, de modo que si hay varios tipos documentales a importar como hija de otros tipos documentales solo hacemos 1 consulta a bd
        /// Key = Código del tipo documental, Value = Tipo documental
        /// </summary>
        private IDictionary<string, DocumentType> DocumentTypesCache { get; set; }

        /// <summary>
        /// Cache para los huecos, de modo que si hay varios huecos a importar que tengan dependecia a un mismo hueco solo hacemos 1 consulta a bd
        /// Key = Código del tipo documental, Value = Tipo documental
        /// </summary>
        private IDictionary<string, CaseFolderElement> CaseFolderElementsCache { get; set; }

        private int importTotal = 1;

        private int importCount = 0;

        public CaseFolderElementImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            this.logger = LogService.GetLogger(typeof(CaseFolderElementImportSerializer));
        }

        /// <summary>
        /// Valida que el xml a deserializar es válido
        /// </summary>
        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            IsTest = true;

            _init = init;

            _fin = init + batchSize - 1;

            _batchSize = batchSize;

            return ImportCaseFolderElementTypes(stream, overwrite);
        }

        /// <summary>
        /// Importa elementos a partir de un xml
        /// </summary>
        /// <param name="stream">Stream del fichero xml con los elementos a importar</param>
        /// <param name="overwrite">Indica si se actualizan los datos de los elementos ya existentes en la BD</param>
        /// <param name="importCode">Código para localizar los ficheros físicos a importar que deberán estar en el repositorio temporal</param>
        /// <returns></returns>
        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            IsTest = updateClosed;
            ImportCode = importCode;
            _init = init;

            _fin = init + batchSize - 1;

            _batchSize = batchSize;
            return ImportCaseFolderElementTypes(stream, overwrite);
        }

        private ImportResult ImportCaseFolderElementTypes(Stream stream, bool overwrite)
        {
            if (this.CaseFolderTypesCache != null)
            {
                this.CaseFolderTypesCache.Clear();
            }

            if (this.DocumentTypesCache != null)
            {
                this.DocumentTypesCache.Clear();
            }

            if (this.CaseFolderElementsCache != null)
            {
                this.CaseFolderElementsCache.Clear();
            }

            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlCaseFolderElementsSerializer));

            var reader = XmlReader.Create(stream);

            XmlCaseFolderElementsSerializer caseFolderElementsSerialized = null;
            try
            {
                caseFolderElementsSerialized = serializer.Deserialize(reader) as XmlCaseFolderElementsSerializer;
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

            int caseFolderElementCount = 0;

            importCount = 0;

            if (caseFolderElementsSerialized != null)
            {
                importTotal = caseFolderElementsSerialized.CaseFolderElements.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...");
                bool importItem = false;
                foreach (var caseFolderElementSerialized in caseFolderElementsSerialized.CaseFolderElements)
                {

                    importCount++;
                    //if (importItem)
                    //    break;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    
                    if (_fin != 0 && importCount > _fin) break;

                    importItem = true;
                    var totalWarningMessages = WarningMessages.Count;

                    IsValid = true;

                    string dateMessageImport = "(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ")";
                    this.SetMessage(string.Format("<p><strong>{0} - Entidad con codigo: {1}</strong></p>", dateMessageImport, caseFolderElementSerialized.Code), true);


                    var caseFolderElement = GetCaseFolderElement(caseFolderElementSerialized.Code);
                    

                    bool isNew = caseFolderElement == null;

                    if (isNew)
                    {
                        // El hueco no existe, se trata de un alta de documento
                        caseFolderElement = GetNewCaseFolderElementValidated(caseFolderElementSerialized);
                    }
                    else
                    {
                        // El hueco ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            // Actualización del hueco
                            GetUpdatedCaseFolderElementValidated(caseFolderElementSerialized, caseFolderElement);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe un docuemnto esperado con código {0} en el sistema.",
                                                              caseFolderElementSerialized.Code));
                        }
                    }

                    //Antes de guardar, comprobamos si se va a cambiar el código
                    if (IsValid && !isNew && !IsTest && overwrite && !caseFolderElement.Code.Equals(caseFolderElementSerialized.NewCode) && !string.IsNullOrEmpty(caseFolderElementSerialized.NewCode))
                    {
                        var caseFolderElementWithCode = DocumentService.GetCaseFolderElement(caseFolderElementSerialized.NewCode);
                        if (caseFolderElementWithCode == null)
                        {
                            caseFolderElement.Code = caseFolderElementSerialized.NewCode;
                        }
                        else
                        {
                            WarningMessages.Add(string.Format("{0}: Ya existe un elemento con código {1}.", caseFolderElement.Code, caseFolderElementSerialized.NewCode));
                            IsValid = false;
                        }
                    }
                    if (IsValid && !string.IsNullOrEmpty(caseFolderElementSerialized.HideRoles))
                    {
                        if (caseFolderElementSerialized.HideRoles.ToLower() == "[null]")
                        {
                            caseFolderElement.HideRoles.Clear();
                        }
                        else if (overwrite && caseFolderElementSerialized.HideRoles != "[null]")
                        {
                            caseFolderElement.HideRoles.Clear();

                            foreach (var code in caseFolderElementSerialized.HideRoles.Split(','))
                            {
                                if (code != string.Empty)
                                {
                                    caseFolderElement.HideRoles.Add(UserService.GetRole(code));
                                }
                            }
                        }
                        else
                        {
                            foreach (var code in caseFolderElementSerialized.HideRoles.Split(','))
                            {
                                if (code != string.Empty)
                                {
                                    caseFolderElement.HideRoles.Add(UserService.GetRole(code));
                                }
                            }
                        }
                    }

                    // Finalmente actualizamos el documento en BD
                    if (IsValid)
                    {
                        caseFolderElementCount++;

                        if (!IsTest)
                        {
                            DocumentService.SaveCaseFolderElement(caseFolderElement);                            
                        }
                    }
                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = Documento " + caseFolderElement.Code + ". " + WarningMessages.LastOrDefault());
                        this.logger.Error("(" + importCount + "/" + importTotal + ") Documento " + caseFolderElement.Code + ". " + WarningMessages.LastOrDefault());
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
                if (!IsTest)
                {
                    WarningMessages.Add(string.Format("Se han {0} un total de {1} documentos esperados ({2}).", overwrite ? "importado/actualizado" : "importado", caseFolderElementCount, totalTime));
                    ImportMessages.Add(string.Format("Se han {0} un total de {1} documentos esperados ({2}).", overwrite ? "importado/actualizado" : "importado", caseFolderElementCount, totalTime));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} documentos esperados", overwrite ? "importado/actualizado" : "importado", caseFolderElementCount, totalTime));
                    ImportMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} documentos esperados", overwrite ? "importado/actualizado" : "importado", caseFolderElementCount, totalTime));
                }
            }

            bool succesImport = false;
            if (IsValid)
            {
                succesImport = true;
            }

            var result = new ImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = true,
                final = final
            };
            if (succesImport)
            {
                result.IsSuccess = true;
            }
            return result;
        }

        private CaseFolderElement GetNewCaseFolderElementValidated(XmlCaseFolderElementSerializer caseFolderElementSerialized)
        {
            var caseFolderElement = caseFolderElementSerialized.GetCaseFolderElement();

            CommonOperations(caseFolderElementSerialized, caseFolderElement);

            // Si el tipo y la carpeta son válidos, obtenemos el código
            if (IsValid)
            {
                if ((string.IsNullOrEmpty(caseFolderElementSerialized.Code) || GetCaseFolderElement(caseFolderElementSerialized.Code) != null) && !IsTest)
                {
                    caseFolderElement.Code = documentService.GenerateCaseFolderElementCode(caseFolderElement.CaseFolderType);
                }
            }

            return caseFolderElement;
        }

        /// <summary>
        /// Obtiene toda la información de los huecos actualizada, ya validada
        /// </summary>
        private void GetUpdatedCaseFolderElementValidated(XmlCaseFolderElementSerializer caseFolderElementSerialized, CaseFolderElement caseFolderElement)
        {
            // Modificar el nombre del hueco
            if (!string.IsNullOrWhiteSpace(caseFolderElementSerialized.Name) && 
                caseFolderElement.Name != caseFolderElementSerialized.Name &&
                !IsTest)
            {
                caseFolderElement.Name = caseFolderElementSerialized.Name;
            }

            // Modificar la descripción del tipo documental
            if (!string.IsNullOrWhiteSpace(caseFolderElementSerialized.Description) && 
                caseFolderElement.Description != caseFolderElementSerialized.Description &&
                !IsTest)
            {
                caseFolderElement.Description = caseFolderElementSerialized.Description;
            }

            CommonOperations(caseFolderElementSerialized, caseFolderElement);
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private void CommonOperations(XmlCaseFolderElementSerializer caseFolderElementSerialized, CaseFolderElement caseFolderElement)
        {
            if (!string.IsNullOrWhiteSpace(caseFolderElementSerialized.Mandatory))
            {
                try
                {
                    caseFolderElement.Mandatory = Boolean.Parse(caseFolderElementSerialized.Mandatory);
                }catch (Exception)
                {
                    if(caseFolderElementSerialized.Mandatory.Trim().Equals("1"))
                        caseFolderElement.Mandatory = true;
                    else if(caseFolderElementSerialized.Mandatory.Trim().Equals("0"))
                        caseFolderElement.Mandatory = false;
                    else
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("El valor {0} del campo Mandatory, no tiene un formato Booleano.", caseFolderElementSerialized.Mandatory));
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(caseFolderElementSerialized.Position))
            {
                try
                {
                    caseFolderElement.Position = int.Parse(caseFolderElementSerialized.Position);
                }catch (Exception)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("El valor {0} del campo Position, no tiene un formato Entero.", caseFolderElementSerialized.Position));
                }
            }

            if (!string.IsNullOrWhiteSpace(caseFolderElementSerialized.Cardinality))
            {
                try
                {
                    caseFolderElement.Cardinality = int.Parse(caseFolderElementSerialized.Cardinality);
                }catch (Exception)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("El valor {0} del campo Cardinality, no tiene un formato Entero.", caseFolderElementSerialized.Cardinality));
                }
            }

            if (!string.IsNullOrWhiteSpace(caseFolderElementSerialized.DocumentType))
            {
                var documentType = GetDocumentType(caseFolderElementSerialized.DocumentType);
                if (documentType == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No existe el tipo de documental {0}.", caseFolderElementSerialized.DocumentType));
                }
                else
                {
                    if(!IsTest)
                        caseFolderElement.DocumentType = documentType;
                }
            }
            else
            {
                if (caseFolderElementSerialized.DocumentType == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("Error al subir el documento esperado {0}: El tipo documental es obligatorio.", caseFolderElementSerialized.Code));
                }
            }

            if (!string.IsNullOrWhiteSpace(caseFolderElementSerialized.CaseFolderType))
            {
                var caseFolderType = GetCaseFolderType(caseFolderElementSerialized.CaseFolderType);
                if (caseFolderType == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No existe la serie documental {0}.", caseFolderElementSerialized.CaseFolderType));
                }
                else
                {
                    if(!IsTest)
                        caseFolderElement.CaseFolderType = caseFolderType;
                }
            }
            else
            {
                if (caseFolderElementSerialized.CaseFolderType == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("Error al subir el documento esperado {0}: la serie documental es obligatoria.", caseFolderElementSerialized.Code));
                }
            }

            if (!string.IsNullOrWhiteSpace(caseFolderElementSerialized.Prerequisite) && caseFolderElement.CaseFolderType != null)
            {
                var prerequisite = GetCaseFolderElement(caseFolderElementSerialized.Prerequisite);
                if (prerequisite == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No existe el hueco {0} para ser prerrequisito.", caseFolderElementSerialized.Prerequisite));
                }
                else
                {
                    if (prerequisite.CaseFolderType.Code.Equals(caseFolderElement.CaseFolderType.Code))
                    {
                        if (!IsTest)
                            caseFolderElement.Prerequisite = prerequisite;
                    }
                    else
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("El hueco {0} debe encontrarse en el mismo tipo para poder ser prerrequisito.", caseFolderElementSerialized.Prerequisite));
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(caseFolderElement.Code) || string.IsNullOrWhiteSpace(caseFolderElement.Name))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio el nombre del hueco y su código"));
            }
        }

        /// <summary>
        /// Busca el tipo de documento en la caché, si no está la busca en BD
        /// </summary>
        private DocumentType GetDocumentType(string code)
        {
            if (DocumentTypesCache == null)
            {
                DocumentTypesCache = new Dictionary<string, DocumentType>();
            }

            if (DocumentTypesCache.ContainsKey(code))
            {
                return DocumentTypesCache[code];
            }

            var documentType = DocumentService.GetDocumentType(code);

            if (documentType != null)
            {
                DocumentTypesCache.Add(code, documentType);
            }

            return documentType;
        }

        /// <summary>
        /// Busca el tipo de expediente en la caché, si no está la busca en BD
        /// </summary>
        private CaseFolderType GetCaseFolderType(string code)
        {
            if (CaseFolderTypesCache == null)
            {
                CaseFolderTypesCache = new Dictionary<string, CaseFolderType>();
            }

            if (CaseFolderTypesCache.ContainsKey(code))
            {
                return CaseFolderTypesCache[code];
            }

            var caseFolderType = DocumentService.GetCaseFolderType(code);

            if (caseFolderType != null)
            {
                CaseFolderTypesCache.Add(code, caseFolderType);
            }

            return caseFolderType;
        }

        /// <summary>
        /// Busca el hueco en la caché, si no está la busca en BD
        /// </summary>
        private CaseFolderElement GetCaseFolderElement(string code)
        {
            if (CaseFolderElementsCache == null)
            {
                CaseFolderElementsCache = new Dictionary<string, CaseFolderElement>();
            }

            if (CaseFolderElementsCache.ContainsKey(code))
            {
                return CaseFolderElementsCache[code];
            }

            var caseFolderElement = DocumentService.GetCaseFolderElement(code);

            if (caseFolderElement != null)
            {
                CaseFolderElementsCache.Add(code, caseFolderElement);
            }

            return caseFolderElement;
        }

        private string GetTotalTime(long miliseconds)
        {
            return new DocumentImportSerializer().GetTotalTime(miliseconds);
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
