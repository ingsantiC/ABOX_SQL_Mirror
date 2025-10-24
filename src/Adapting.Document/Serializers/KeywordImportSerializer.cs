using System;
using System.Diagnostics;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Adapting.Common.Culture;
using Adapting.Common.Util;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Serializers
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Adapting.Common.Interfaces;
    using Common.Attributes;
    using Common.Serializers;
    using Domain;

    [Importable(typeof(Keyword))]
    class KeywordImportSerializer : HubImportSerializer, IImportSerializer
    {
        private IDocumentService documentService;

        private IDocumentService DocumentService
        {
            get{return this.documentService?? (this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>());}
        }

        private IList<string> WarningMessages { get; set; }

        private IList<string> Summary { get; set; }

        private IList<string> ImportMessages { get; set; }

        /// <summary>
        /// Indica si el documento actual que se esta importando es válido
        /// </summary>
        private bool IsValid { get; set; }

        /// <summary>
        /// Indica si se trata de una prueba de importación. No modificará nada de la BD.
        /// </summary>
        private bool IsTest { get; set; }

        /// <summary>
        /// Contiene el identificador de la importación. Utilizado desde importadores externos
        /// </summary>        
        private string ImportCode { get; set; }

        private int importCount = 0;

        private int importTotal = 1;

        private int _init = 0;

        private int _fin = 0;

        private int _batchSize = 0;

        private bool final;

        public KeywordImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            _init = init;
            _fin = init + batchSize - 1;
            _batchSize = batchSize;
            IsTest = true;
            return ImportKeywords(stream, overwrite);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            _init = init;
            _fin = init + batchSize - 1;
            _batchSize = batchSize;
            IsTest = false;
            ImportCode = importCode;

            return ImportKeywords(stream, overwrite);
        }

        private ImportResult ImportKeywords(Stream stream, bool overwrite)
        {
            importCount = 0;

            var timer = Stopwatch.StartNew();

            this.WarningMessages.Clear();
            this.Summary.Clear();
            this.ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlKeywordsSerializer));

            var reader = XmlReader.Create(stream);

            XmlKeywordsSerializer keywordsSerialized = null;
            try
            {
                keywordsSerialized = serializer.Deserialize(reader) as XmlKeywordsSerializer;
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

            if (keywordsSerialized != null)
            {
                importTotal = keywordsSerialized.Keywords.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                foreach (var keywordSerialized in keywordsSerialized.Keywords)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;

                    var totalWarningMessages = WarningMessages.Count;

                    IsValid = true;

                    if (string.IsNullOrEmpty(keywordSerialized.Code))
                    {
                        IsValid = false;
                        this.SetMessage(string.Format("Es obligatorio indicar el codigo."));
                        continue;
                    }

                    if (string.IsNullOrEmpty(keywordSerialized.Word))
                    {
                        IsValid = false;
                        this.SetMessage(string.Format("{0}:Es obligatorio indicar la palabra clave.",keywordSerialized.Code));
                        continue;
                    }
                    
                    var keyword = DocumentService.GetKeyword(keywordSerialized.Code);

                    bool isNew = keyword == null;

                    // Idioma
                    if (string.IsNullOrEmpty(keywordSerialized.Language))
                    {
                        if (isNew)
                        {
                            IsValid = false;
                            this.SetMessage("Es obligatorio indicar el idioma de las palabras claves");
                            continue;
                        }
                    }
                    else
                    {
                        if (!keywordSerialized.Language.IsValidCultureName())
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("La cultura {0} no es una cultura reconocida", keywordSerialized.Language));
                        }
                    }

                    if (isNew)
                    {
                        //la keyword no existe, se trata de un alta
                        keyword = GetNewKeywordValidated(keywordSerialized);
                    }
                    else
                    {
                        // La keyword ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            // Actualización de la keyword
                            GetUpdateKeywordValidated(keywordSerialized, keyword);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe una palabra clave con código {0} en abox.", keywordSerialized.Code));
                        }
                    }
                    if (IsValid)
                    {
                        count++;
                        if (!IsTest)
                        {
                            DocumentService.SaveKeyword(keyword);
                        }
                    }

                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = palabra clave " + keyword.Code + ". " + WarningMessages.LastOrDefault());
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
                if (!IsTest)
                {
                    WarningMessages.Add(string.Format("Se han {0} un total de {1} carpetas.", overwrite ? "importado/actualizado" : "importado", count));
                    ImportMessages.Add(string.Format("Se han {0} un total de {1} carpetas.", overwrite ? "importado/actualizado" : "importado", count));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la validación. Se habrían {0} un total de {1} carpetas", overwrite ? "importado/actualizado" : "importado", count));
                    ImportMessages.Add(string.Format("Fin de la validación. Se habrían {0} un total de {1} carpetas", overwrite ? "importado/actualizado" : "importado", count));
                }
            }
            var result = new ImportResult { Summary = Summary, WarningMessages = WarningMessages, IsValid = true, final = final, ImportMessages = ImportMessages };
            if (WarningMessages.Count == 1)
            {
                result.IsSuccess = true;
            }
            return result;
        }

        private Keyword GetNewKeywordValidated(XmlKeywordSerializer keywordSerialized)
        {
            var keyword = keywordSerialized.GetKeyword();

            keyword.Code = keywordSerialized.Code;
            keyword.Word = new CultureString(keywordSerialized.Language, keywordSerialized.Word);
            keyword.Name = keywordSerialized.Name;
            keyword.Definition = new CultureString(keywordSerialized.Language, keywordSerialized.Definition);

            return keyword;
        }

        private void GetUpdateKeywordValidated(XmlKeywordSerializer keywordSerialized, Keyword keyword)
        {
            if (!string.IsNullOrEmpty(keywordSerialized.Word))
                keyword.Word = new CultureString(keywordSerialized.Language, keywordSerialized.Word);
            if (!string.IsNullOrEmpty(keywordSerialized.Name)) keyword.Name = keywordSerialized.Name;
            if (!string.IsNullOrEmpty(keywordSerialized.Definition))
                keyword.Definition = new CultureString(keywordSerialized.Language,
                                                       keywordSerialized.Definition);
            if (!string.IsNullOrEmpty(keywordSerialized.NewCode))
            {
                var newCode = DocumentService.GetKeyword(keywordSerialized.NewCode);
                if (newCode == null)
                {
                    keyword.Code = keywordSerialized.NewCode;
                }
                else
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("{0}: Ya existe una palabra clave co código {1}",keywordSerialized.Code,keywordSerialized.NewCode));
                }
            }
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
