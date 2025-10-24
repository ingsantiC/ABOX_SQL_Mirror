namespace Adapting.Network.Serializers
{
    using Adapting.Common.Attributes;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Serializers;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Serializers;
    using Adapting.Network.Providers;
    using Microsoft.Practices.ServiceLocation;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition.Hosting;
    using System.Diagnostics;
    using System.Dynamic;
    using System.IO;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Xml;
    using System.Xml.Serialization;

    [Importable(typeof(BaseContact))]
    class BaseContactImportSerializer : HubImportSerializer, IImportSerializer
    {
        private int _init = 0;
        private int _fin = 0;
        private int _batchSize = 0;
        private int importCount = 0;
        private int importCountPrint = 0;
        private int importExito = 0;
        private int importTotal = 1;
        private bool final;

        /// <summary>
        /// Indica si la validacion fue correcta habilita el boton importar
        /// </summary>
        private bool IsSuccess { get; set; }

        /// <summary>
        /// Indica si el usuario actual que se esta importando es válido
        /// </summary>
        private bool IsValid { get; set; }

        private IList<string> WarningMessages { get; set; }

        private IList<string> Summary { get; set; }

        private IList<string> ImportMessages { get; set; }

        /// <summary>
        /// Indica si se trata de una prueba de importación o una importación real
        /// </summary>
        private bool IsTest { get; set; }

        public BaseContactProvider BaseContactProvider { get; set; }

        public AdvancedImportResult AdvancedImportDeserialize(Stream stream, bool overwrite, string importCode, int init, int range, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new System.NotImplementedException();
        }

        public AdvancedImportResult ValidateDeserializationAdvancedImport(Stream stream, bool overwrite, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new System.NotImplementedException();
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();

            _init = init;

            importCountPrint = init;

            _fin = init + range - 1;

            _batchSize = range;


            return ImportBaseContact(stream, overwrite, false, importCode, true);
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            IsSuccess = true;
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportBaseContact(stream, overwrite, true, string.Empty, IsSuccess);
        }

        private ImportResult ImportBaseContact(Stream stream, bool overwrite, bool isTest, string importCode, bool IsSuccess)
        {

            var timer = Stopwatch.StartNew();
            importCount = 0;

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var serializer = new XmlSerializer(typeof(XmlBaseContactsSerializer));
            var reader = XmlReader.Create(stream);

            XmlBaseContactsSerializer BaseContactSerialize = null;
            try
            {
                BaseContactSerialize = serializer.Deserialize(reader) as XmlBaseContactsSerializer;
            }
            catch (FormatException ex)
            {
                IsSuccess = false;
                WarningMessages.Add(string.Format("Error en el formato de los datos: {0}", ex.Message));
            }
            catch (XmlException ex)
            {
                IsSuccess = false;
                WarningMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message));
            }
            catch (InvalidOperationException ex)
            {
                var innerExceptionMessage = ex.InnerException.Message;

                if (innerExceptionMessage.StartsWith("Carácter no válido"))
                {
                    IsSuccess = false;
                    innerExceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                }
                IsSuccess = false;
                WarningMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, innerExceptionMessage));
            }
            finally
            {
                reader.Close();
            }

            importCount = 0;

            this.IsTest = isTest;

            if (BaseContactSerialize != null)
            {
                if (isTest) _init = 0;

                importTotal = BaseContactSerialize.BaseContacts.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                foreach (var baseContactSerialize in BaseContactSerialize.BaseContacts)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;

                    var totalWarningMessages = WarningMessages.Count;
                    IsValid = true;

                    importCountPrint++;

                    if (baseContactSerialize.Type.ToLower() == "espcontact")
                    {
                        IsSuccess = false;
                        this.SetMessage("Error = Contacto " + baseContactSerialize.Code + ". " + "No se puede importar contactos EspContact", true);
                        continue;
                    }

                    string msgError = validateContact(baseContactSerialize);
                    if (!string.IsNullOrEmpty(msgError))
                    {
                        IsSuccess = false;
                        IsValid = false;
                        this.SetMessage(msgError, true);
                        continue;
                    }

                    var BaseContactService = customFieldService.GetBaseContactService(baseContactSerialize.Type);
                    if (BaseContactService == null)
                    {
                        IsSuccess = false;
                        IsValid = false;
                        this.SetMessage(string.Format("Tipo: {0} de contacto no encontrado", baseContactSerialize.Type), true);
                        continue;
                    }
                    var baseContact = BaseContactService.GetBaseContact(baseContactSerialize.Code);
                    var dic = baseContactSerialize.ExclusiveData as Dictionary<string, string>;

                    bool isNew = baseContact == null;

                    if (isNew)
                    {
                        if (!isTest)
                        {
                            baseContact = baseContactSerialize.GetBaseContact();
                            // El contacto no existe, se trata de un alta de documento
                            baseContact = BaseContactService.SaveOrUpdateContact(baseContactSerialize.GetBaseContact(), dic);
                        }
                        importExito++;
                    }
                    else
                    {
                        // El contacto ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            if (!isTest)
                            {
                                // Actualización el contacto
                                baseContact = BaseContactService.SaveOrUpdateContact(baseContactSerialize.GetBaseContact(), dic);
                            }
                            importExito++;
                        }
                        else
                        {
                            IsValid = false;

                        }
                        IsSuccess = false;
                        WarningMessages.Add(string.Format("Ya existe un {0} con código {1} en el sistema.", baseContactSerialize.Type, baseContactSerialize.Code));
                    }

                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        IsSuccess = false;
                        this.SetMessage("Error = Contacto " + baseContactSerialize.Code + ". " + WarningMessages.LastOrDefault());
                    }

                }

                final = (importTotal <= _fin || _fin == 0);
                var totalTime = GetTotalTime(timer.ElapsedMilliseconds);

                this.SetMessage("Tiempo total: (" + totalTime + ")", true);
                if (importTotal == _init)
                {
                    if (!isTest)
                    {
                        this.SetMessage(string.Format("Se han {0} {1} de {2} contactos", overwrite ? "importado/actualizado" : "importado", importExito, BaseContactSerialize != null ? BaseContactSerialize.BaseContacts.Count.ToString() : "?"));
                        ImportMessages.Add(string.Format("Se han {0} {1} de {2} contactos", overwrite ? "importado/actualizado" : "importado", importExito, BaseContactSerialize != null ? BaseContactSerialize.BaseContacts.Count.ToString() : "?"));
                    }
                    else
                    {
                        this.SetMessage(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} contactos", overwrite ? "importado/actualizado" : "importado", importExito, BaseContactSerialize != null ? BaseContactSerialize.BaseContacts.Count.ToString() : "?"));
                        ImportMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} contactos", overwrite ? "importado/actualizado" : "importado", importExito, BaseContactSerialize != null ? BaseContactSerialize.BaseContacts.Count.ToString() : "?"));
                    }
                }

            }
            else
            {
                IsSuccess = false;
                IsValid = false;
                final = true;
                ImportMessages.Add(string.Format("Ocurrio un error en el serializado del xml"));
            }

            timer.Stop();

            if (final)
            {
                importExito = 0;
                importCountPrint = 0;
            }

            var result = new ImportResult()
            {
                IsSuccess = IsSuccess,
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = IsValid,
                final = final
            };
            if (WarningMessages.Count == 1)
            {
                result.IsSuccess = true;
            }
            return result;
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

        private void SetMessage(string message, bool total = false)
        {
            SendMessageWithMoreInfo(message, _batchSize, _init, importTotal, importCountPrint, IsTest, total ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement);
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
                    htmlMessage = string.Format("{0:s} - ({1}/{2}) {3}", date, (elementIndex - 1), elementsSize, message);
                    break;
                case SerializerFormatMessage.MessageByBatch:
                    htmlMessage = string.Format("{0:s} - Lote #{1}: {2}", date, batchNumber, message);
                    break;
            }

            htmlMessage = "<p>" + htmlMessage + "</p>";

            ImportMessages.Add(htmlMessage);

        }
        private string validateContact(XmlBaseContactSerializer baseContactSerialize)
        {


            if (string.IsNullOrEmpty(baseContactSerialize.IdType))
            {
                return "Es obligatorio indicar el tipo de identificación del contacto.";
            }
            if (string.IsNullOrEmpty(baseContactSerialize.Code))
            {
                return "Es obligatorio indicar el código del contacto.";
            }
            else
            {
                // El campo es alfanumérico
                bool isAlphanumeric = Regex.IsMatch(baseContactSerialize.Code, @"^[a-zA-Z0-9 ]+$");
                if (!isAlphanumeric)
                {
                    return "El parametro Code es alfanumérico";
                }
            }

            if (string.IsNullOrEmpty(baseContactSerialize.Name))
            {
                return "Es obligatorio indicar el nombre del contacto.";
            }
            else
            {
                // El campo es alfanumérico
                bool isAlphanumeric = Regex.IsMatch(baseContactSerialize.Name, @"^[a-zA-Z0-9 ]+$");
                if (!isAlphanumeric)
                {
                    return "El parametro Name es alfanumérico";
                }
            }
            if (string.IsNullOrEmpty(baseContactSerialize.LastName))
            {
                return "Es obligatorio indicar el nombre del contacto.";
            }
            else
            {
                // El campo es alfanumérico
                bool isAlphanumeric = Regex.IsMatch(baseContactSerialize.LastName, @"^[a-zA-Z0-9 ]+$");
                if (!isAlphanumeric)
                {
                    return "El parametro LastName es alfanumérico";
                }
            }
            if (string.IsNullOrEmpty(baseContactSerialize.Email))
            {
                return "Es obligatorio indicar el correo del contacto.";
            }
            else
            {
                // El campo es un correo valido
                bool isAlphanumeric = Regex.IsMatch(baseContactSerialize.Email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
                if (!isAlphanumeric)
                {
                    return "El campo Email NO es correo valido";
                }
            }
            if (string.IsNullOrEmpty(baseContactSerialize.Address))
            {
                return "Es obligatorio indicar el Dirección del contacto.";
            }

            if (!string.IsNullOrEmpty(baseContactSerialize.Country))
            {
                int contador = 0;
                string cadena = baseContactSerialize.Country.Substring(0, baseContactSerialize.Country.Length - 1);
                
                for (int i = 0; i < cadena.Length; i++)
                {
                    if (cadena[i] == ',')
                    {
                        contador++;
                    }
                }
                if (contador == 0)
                {
                    return "El codigo del departamento en el parametro COUNTRY no puede estar vacio";
                }
                else if (contador == 1)
                {
                    return "El codigo del Municipio en el parametro COUNTRY no puede estar vacio";
                }
            }
            else
            {
                return "El codigo del Pais en el parametro COUNTRY no puede estar vacio";
            }

            return null;
        }
    }
}
