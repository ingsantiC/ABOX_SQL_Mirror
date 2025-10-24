namespace Adapting.Network.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;
    using System.Xml.Serialization;
    using System.Threading;
    using Common.Culture;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Membership;
    using Core.Metadata;
    using Core.Contents;
    using Core.Serializers;
    using Microsoft.Practices.ServiceLocation;
    using System.Diagnostics;
    using Adapting.Common.Serializers;
    using System.Linq;

    [Importable(typeof(Schema))]
    public class SchemaImportSerializer : IImportSerializer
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

        private IContentService contentService;

        private IContentService ContentService
        {
            get
            {
                if (this.contentService == null)
                {
                    this.contentService = ServiceLocator.Current.GetInstance<IContentService>();
                }

                return this.contentService;
            }
        }

        private IAuthorizationService authorizationService;

        private IAuthorizationService AuthorizationService
        {
            get
            {
                if (this.authorizationService == null)
                {
                    this.authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
                }

                return this.authorizationService;
            }
        }

        private IList<string> WarningMessages { get; set; }
        private IList<string> ImportMessages { get; set; }

        private IList<string> Summary { get; set; }

        /// <summary>
        /// Indica si el usuario actual que se esta importando es válido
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
        public SchemaImportSerializer()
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
            return ImportSchema(stream, overwrite, true, string.Empty);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportSchema(stream, overwrite, false, string.Empty);
        }

        private ImportResult ImportSchema(Stream stream, bool overwrite, bool isTest, string importCode)
        {
            importCount = 0;
            _htmlMessage = "";
            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();
            this.IsTest = isTest;

            var serializer = new XmlSerializer(typeof(XmlSchemasSerializer));

            var reader = XmlReader.Create(stream);

            XmlSchemasSerializer schemasSerialized = null;
            try
            {
                schemasSerialized = serializer.Deserialize(reader) as XmlSchemasSerializer;                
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

            int schemasCount = 0;

            if (schemasSerialized != null)
            {
                importTotal = schemasSerialized.Schemas.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                foreach (var schemaSerialized in schemasSerialized.Schemas)
                {
                    IsValid = true;
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;
                    var totalWarningMessages = WarningMessages.Count;
                    var schema = this.CustomFieldService.GetSchema(schemaSerialized.Code);

                    bool isNew = schema == null;

                    if (isNew)
                    {
                        // El esquema no existe, se trata de un alta de esquema
                        schema = GetNewSchemaValidated(schemaSerialized);
                    }
                    else
                    {
                        // El documento ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            // Actualización del documento
                            schema = GetUpdatedSchemaValidated(schemaSerialized, schema);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("{0}: Ya existe un esquema con código {0} en el sistema.",
                                                              schemaSerialized.Code));
                        }
                    }
                    // Finalmente actualizamos el esquema en la BD
                    if (IsValid)
                    {
                        schemasCount++;

                        if (!IsTest)
                        {
                            CustomFieldService.SaveSchema(schema);
                        }
                    }

                    //Después de guardar se pueden asignar los tipos
                    //Tipos
                    if (!string.IsNullOrEmpty(schemaSerialized.Types))
                    {
                        var types = schemaSerialized.Types.Split(',');
                        var errorTypes = "";
                        foreach (var type in types)
                        {
                            var entityType = CustomFieldService.GetEntityType(type.Trim());
                            if (entityType != null && entityType.Entity.ToLower().Equals(schema.Entity.ToLower()))
                            {
                                if (!IsTest && IsValid)
                                {
                                    if (!entityType.Schemas.Contains(schema))
                                    {
                                        entityType.AddSchema(schema);
                                    }

                                    //Eliminamos el esquema si algún tipo hijo lo tiene. Así el item continua teniendo los metadatos
                                    //pero no tiene dos veces el esquema
                                    foreach (var childrenType in entityType.Children)
                                    {
                                        if (childrenType.Schemas.Contains(schema))
                                        {
                                            childrenType.Schemas.Remove(schema);
                                            CustomFieldService.SaveEntityType(childrenType);
                                        }
                                    }
                                    CustomFieldService.SaveEntityType(entityType);
                                }
                            }
                            else
                            {
                                errorTypes += type + ",";
                            }
                        }
                        if (!string.IsNullOrEmpty(errorTypes))
                        {
                            WarningMessages.Add(string.Format("{0}: Tipos no asignados porque no existe o no corresponden a la entidad del esquema: {1}", schemaSerialized.Code, errorTypes));
                        }
                    }
                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = " + schemaSerialized.Code + ": " + WarningMessages.LastOrDefault());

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
                    WarningMessages.Add(string.Format("Se han {0} {1} de {2} esquemas", overwrite ? "importado/actualizado" : "importado", schemasCount, schemasSerialized != null ? schemasSerialized.Schemas.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Se han {0} {1} de {2} esquemas", overwrite ? "importado/actualizado" : "importado", schemasCount, schemasSerialized != null ? schemasSerialized.Schemas.Count.ToString() : "?"));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} esquemas", overwrite ? "importado/actualizado" : "importado", schemasCount, schemasSerialized != null ? schemasSerialized.Schemas.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} esquemas", overwrite ? "importado/actualizado" : "importado", schemasCount, schemasSerialized != null ? schemasSerialized.Schemas.Count.ToString() : "?"));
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

        private Schema GetNewSchemaValidated(XmlSchemaSerializer schemaSerialized)
        {
            Schema schema = schemaSerialized.GetSchema();

            if (!CustomFieldService.ExistEntity(schemaSerialized.Entity.ToLower()))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("No existe la entidad {0}.", schemaSerialized.Entity));
            }
            else
            {
                schema.Entity = schemaSerialized.Entity;
                schema.Position = CustomFieldService.FindSchemasByEntityName(schema.Entity).Count + 1;
            }

            if(IsValid)
                CommonOperations(schemaSerialized, schema, true);

            return schema;
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private void CommonOperations(XmlSchemaSerializer schemaSerialized, Schema schema, bool isNew)
        {
            if (!IsTest)
            {
                schema.Description = schemaSerialized.Description;
                schema.Hidden = schemaSerialized.Hidden;
                schema.ShowInForm = schemaSerialized.ShowInForm;
                if(schemaSerialized.Position > 0) schema.Position = schemaSerialized.Position;
                schema.IsProtected = schemaSerialized.IsProtected;
            }
            
            // Título
            if (string.IsNullOrEmpty(schemaSerialized.Name))
            {
                if (isNew)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("{0}: Es obligatorio indicar el nombre del esquema.", schemaSerialized.Code));
                }
            }
            else
            {
                if (!IsTest)
                {
                    if (schema.Name == null)
                    {
                        schema.Name = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, schemaSerialized.Name);
                    }
                    else
                    {
                        schema.Name.AddValue(Thread.CurrentThread.CurrentUICulture.Name, schemaSerialized.Name);
                    }
                }
            }
            
            if (!IsTest)
            {
                schema.DateModified = DateTime.Now.ToUniversalTime();
            }
        }
        private Schema GetUpdatedSchemaValidated(XmlSchemaSerializer schemaSerialized, Schema schema)
        {
            CommonOperations(schemaSerialized, schema, false);

            if (!string.IsNullOrEmpty(schemaSerialized.NewCode) && !schema.Code.Equals(schemaSerialized.NewCode))
            {
                if (CustomFieldService.ExistsSchema(schemaSerialized.NewCode))
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("{0}: Ya existe un esquema con el nuevo código {1}", schemaSerialized.Code, schemaSerialized.NewCode));
                }
                else
                {
                    if (!IsTest) schema.Code = schemaSerialized.NewCode;
                }
            }

            return schema;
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
