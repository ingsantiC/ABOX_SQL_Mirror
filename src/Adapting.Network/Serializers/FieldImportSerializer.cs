namespace Adapting.Network.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;
    using System.Xml.Serialization;
    using System.Threading;
    using System.Diagnostics;
    using System.Linq;
    using Common.Logging;
    using Common.Serializers;
    using Common.Culture;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Membership;
    using Core.Metadata;
    using Core.Contents;
    using Core.Serializers;
    using Microsoft.Practices.ServiceLocation;

    [Importable(typeof(Field))]
    public class FieldImportSerializer : HubImportSerializer, IImportSerializer
    {
        public FieldProvider FieldProvider { get; set; }
        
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

        private IUserService userService;

        private IUserService UserService
        {
            get
            {
                if (this.userService == null)
                {
                    this.userService = ServiceLocator.Current.GetInstance<IUserService>();
                }

                return this.userService;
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

        private IList<string> Summary { get; set; }

        private IList<string> ImportMessages { get; set; }

        /// <summary>
        /// Indica si el metadato actual que se esta importando es válido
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

        public FieldImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();

            this.logger = LogService.GetLogger(typeof(FieldImportSerializer));
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportField(stream, overwrite, true, string.Empty);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            
            return ImportField(stream, overwrite, false, string.Empty);
        }

        private ImportResult ImportField(Stream stream, bool overwrite, bool isTest, string importCode)
        {
            importCount = 0;

            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();

            Summary.Clear();

            ImportMessages.Clear();
            
            this.IsTest = isTest;

            var serializer = new XmlSerializer(typeof(XmlFieldsSerializer));

            var reader = XmlReader.Create(stream);
            
            FieldProvider = ServiceLocator.Current.GetInstance<FieldProvider>();

            XmlFieldsSerializer fieldsSerialized = null;
            try
            {
                fieldsSerialized = serializer.Deserialize(reader) as XmlFieldsSerializer;                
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

            int fieldsCount = 0;

            if (fieldsSerialized != null)
            {
                importTotal = fieldsSerialized.Fields.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...");
                foreach (var fieldSerialized in fieldsSerialized.Fields)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;
                    var totalWarningMessages = WarningMessages.Count; 
                    
                    IsValid = true;

                    var field = this.CustomFieldService.GetField(fieldSerialized.Code);

                    bool isNew = field == null;

                    if (isNew)
                    {
                        // El esquema no existe, se trata de un alta de esquema
                        if (!string.IsNullOrEmpty(fieldSerialized.Type) && FieldProvider.GetFieldType(fieldSerialized.Type) != null)
                        {
                            field = GetNewFieldValidated(fieldSerialized);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("No existe el tipo de metadato {0}", fieldSerialized.Type));
                        }
                        
                    }
                    else
                    {
                        // El documento ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            // Actualización del documento
                            field = GetUpdatedFieldValidated(fieldSerialized, field);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe un metadato con código {0} en el sistema.",
                                                              fieldSerialized.Code));
                        }
                    }
                    // Finalmente actualizamos el esquema en la BD
                    if (IsValid)
                    {
                        fieldsCount++;

                        if (!IsTest)
                        {
                            CustomFieldService.SaveField(field);
                        }
                    }

                    //Después de guardado se pueden asignar los elementos si es un List
                    if (field != null && field.Id != 0)
                    {
                        if (!string.IsNullOrEmpty(fieldSerialized.ListElements))
                        {
                            var elementos = fieldSerialized.ListElements.Split(',');

                            foreach (var elemento in field.ListElements)
                            {
                                CustomFieldService.DeleteListElement(elemento);
                            }

                            var pos = 0;
                            foreach (var elemento in elementos)
                            {

                                var code = "";
                                var elementValue = elemento;

                                if (elementValue.EndsWith("_"))
                                {
                                    var x = elementValue.Remove(elementValue.Length - 1);
                                    int idx = x.LastIndexOf('_');

                                    if (idx != -1)
                                    {
                                        code = x.Substring(idx + 1);
                                        elementValue = x.Substring(0, idx);
                                    }
                                }

                                if (string.IsNullOrWhiteSpace(code))
                                {
                                    //Se coloca como código el valor del elemento pero sin espacios
                                    code = elementValue.Replace(" ", string.Empty);
                                }
                                else
                                {
                                    //Se coloca como código el valor pasado entre guiones al final 
                                    elementValue = elementValue.Trim();
                                    code = code.Replace(" ", string.Empty);
                                }

                                var newListElement = new ListElement
                                {
                                    Code = code,
                                    Position = pos,
                                    Value = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, elementValue),
                                    Field = field
                                };
                                CustomFieldService.SaveListElement(newListElement);
                                field.ListElements.Add(newListElement);
                                pos++;
                            }
                        }
                    }

                    fieldsCount++;

                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = " + fieldSerialized.Code + ": " + WarningMessages.LastOrDefault());
                        this.logger.Error("(" + importCount + "/" + importTotal + ") " + fieldSerialized.Code + ". " + WarningMessages.LastOrDefault());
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
                    WarningMessages.Add(string.Format("Se han {0} {1} de {2} esquemas", overwrite ? "importado/actualizado" : "importado", fieldsCount, fieldsSerialized != null ? fieldsSerialized.Fields.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Se han {0} {1} de {2} esquemas", overwrite ? "importado/actualizado" : "importado", fieldsCount, fieldsSerialized != null ? fieldsSerialized.Fields.Count.ToString() : "?"));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} esquemas", overwrite ? "importado/actualizado" : "importado", fieldsCount, fieldsSerialized != null ? fieldsSerialized.Fields.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} esquemas", overwrite ? "importado/actualizado" : "importado", fieldsCount, fieldsSerialized != null ? fieldsSerialized.Fields.Count.ToString() : "?"));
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

        private Field GetNewFieldValidated(XmlFieldSerializer fieldSerialized)
        {
            Field field = fieldSerialized.GetField((Field)Activator.CreateInstance(FieldProvider.GetFieldType(fieldSerialized.Type)));
            
            //Schema
            var schema = !string.IsNullOrEmpty(fieldSerialized.Schema) ? CustomFieldService.GetSchema(fieldSerialized.Schema):null;
            if (schema != null)
            {
                if (!IsTest)
                    field.Schema = schema;
            }
            else
            {
                IsValid = false;
                WarningMessages.Add(string.Format("{0}: No existe el esquema con código {1}", fieldSerialized.Code, fieldSerialized.Schema));
            }

            //Posicion
            if (fieldSerialized.Position > 0)
                field.Position = fieldSerialized.Position;
            else
            {
                field.Position = schema != null ? schema.Fields.Count + 1 : 1;
            }

            //Si es MasterList
            if (!string.IsNullOrEmpty(fieldSerialized.Type) && fieldSerialized.Type.Equals("MasterList"))
            {
                if (string.IsNullOrEmpty(fieldSerialized.MasterList))
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("{0}: Es obligatorio indicar un código de Lista maestra", fieldSerialized.Code));
                }
                else
                {
                    var listaMaestra = CustomFieldService.GetMasterList(fieldSerialized.MasterList);
                    if (listaMaestra != null)
                    {
                        if(!IsTest) field.MasterList = listaMaestra;
                    }
                    else
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("{0}: No existe la lista maestra con código {1}", fieldSerialized.Code, fieldSerialized.MasterList));
                    }
                }
            }

            if(IsValid)
                CommonOperations(fieldSerialized, field, true);

            return field;
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private void CommonOperations(XmlFieldSerializer fieldSerialized, Field field, bool isNew)
        {
            
            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(fieldSerialized.Schema) && !isNew)
                {
                    var schema = CustomFieldService.GetSchema(fieldSerialized.Schema);
                    if (schema != null)
                    {
                        field.Schema = schema;
                    }
                    else
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("{0}: No existe el esquema con código {1}", fieldSerialized.Code, fieldSerialized.Schema));
                    }
                }

                if (!string.IsNullOrEmpty(fieldSerialized.RawDefaultValue))
                {
                    field.RawDefaultValue = fieldSerialized.RawDefaultValue;
                    field.DefaultValue = fieldSerialized.RawDefaultValue;
                }
                if (!string.IsNullOrEmpty(fieldSerialized.RawMinValue))
                {
                    field.RawMinValue = fieldSerialized.RawMinValue;
                    field.MinValue = fieldSerialized.RawMinValue;
                }
                if (!string.IsNullOrEmpty(fieldSerialized.RawMaxValue))
                {
                    field.RawMaxValue = fieldSerialized.RawMaxValue;
                    field.MaxValue = fieldSerialized.RawMaxValue;
                }

                var varBool = GetBoolValue(fieldSerialized.Compulsory);
                if (varBool != null) field.Compulsory = (bool)varBool;

                varBool = GetBoolValue(fieldSerialized.Searchable);
                if (varBool != null) field.Searchable = (bool) varBool;

                varBool = GetBoolValue(fieldSerialized.Featured);
                if (varBool != null) field.Featured = (bool)varBool;

                if (!string.IsNullOrEmpty(fieldSerialized.Type) && fieldSerialized.Type.Equals("MasterList"))
                {
                    varBool = GetBoolValue(fieldSerialized.ShowChildLists);
                    if (varBool != null) field.ShowChildLists = (bool) varBool;
                }

            }
            
            // Título
            if (string.IsNullOrEmpty(fieldSerialized.Name))
            {
                if (isNew)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("{0}: Es obligatorio indicar el nombre del esquema.", fieldSerialized.Code));
                }
            }
            else
            {
                if (!IsTest)
                {
                    if (field.Name == null)
                    {
                        field.Name = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, fieldSerialized.Name);
                    }
                    else
                    {
                        field.Name.AddValue(Thread.CurrentThread.CurrentUICulture.Name, fieldSerialized.Name);
                    }
                }
            }

            //Visible por
            if (!string.IsNullOrEmpty(fieldSerialized.ViewRoles))
            {
                var roles = fieldSerialized.ViewRoles.Split(',');
                if (!IsTest) field.ViewRoles.Clear();

                foreach (var role in roles)
                {
                    var rol = UserService.GetRole(role);
                    if (rol != null)
                    {
                        if (!IsTest)
                            field.ViewRoles.Add(rol);
                    }
                    else
                    {
                        WarningMessages.Add(string.Format("{0}: No existe el rol para Visible por {1}", fieldSerialized.Code, role));
                    }
                }
            }

            //Editable por
            if (!string.IsNullOrEmpty(fieldSerialized.EditRoles))
            {
                var roles = fieldSerialized.EditRoles.Split(',');
                if (!IsTest) field.EditRoles.Clear();

                foreach (var role in roles)
                {
                    var rol = UserService.GetRole(role);
                    if (rol != null)
                    {
                        if (!IsTest)
                            field.EditRoles.Add(rol);
                    }
                    else
                    {
                        WarningMessages.Add(string.Format("{0}: No existe el rol para Editable por {1}", fieldSerialized.Code, role));
                    }
                }
            }
            
            if (!IsTest)
            {
                field.DateModified = DateTime.Now.ToUniversalTime();
            }
        }
        private Field GetUpdatedFieldValidated(XmlFieldSerializer fieldSerialized, Field field)
        {
            CommonOperations(fieldSerialized, field, false);

            if (fieldSerialized.Position > 0)
                field.Position = fieldSerialized.Position;

            if (!string.IsNullOrEmpty(fieldSerialized.NewCode) && !field.Code.Equals(fieldSerialized.NewCode))
            {
                if (CustomFieldService.ExistsField(fieldSerialized.NewCode))
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("{0}: Ya existe un metadato con el nuevo código {1}", fieldSerialized.Code, fieldSerialized.NewCode));
                }
                else
                {
                    if (!IsTest) field.Code = fieldSerialized.NewCode.Replace(" ", "");
                }
            }

            return field;
        }

        private bool? GetBoolValue(string stringValue)
        {
            if (!string.IsNullOrEmpty(stringValue))
            {
                if (stringValue.Equals("0") || stringValue.ToUpper().Equals("false"))
                    return false;
                if (stringValue.Equals("1") || stringValue.ToUpper().Equals("true"))
                    return true;
            }
            return null;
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
