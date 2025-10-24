namespace Adapting.Network.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Validation;
    using Core.Membership;
    using System.Xml;
    using System.Xml.Serialization;
    using Core.Metadata;
    using Core.Serializers;
    using Microsoft.Practices.ServiceLocation;
    using System.Linq;
    using System.Diagnostics;
    using Adapting.Common.Serializers;

    [Importable(typeof(User))]
    public class UsersImportSerializer : IImportSerializer
    {
        private const string IntervalDay = "IntervalDay";
        private const string IntervalMonth = "IntervalMonth";
        private const string IntervalYear = "IntervalYear";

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
        /// Indica si el usuario actual que se esta importando es válido
        /// </summary>
        private bool IsValid { get; set; }

        /// <summary>
        /// Indica si se trata de una prueba de importación o una importación real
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
        public UsersImportSerializer()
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
            return ImportUsers(stream, overwrite, true, string.Empty);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportUsers(stream, overwrite, false, importCode);
        }

        private ImportResult ImportUsers(Stream stream, bool overwrite, bool isTest, string importCode)
        {
            importCount = 0;
            _htmlMessage = "";
            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlUsersSerializer));

            var reader = XmlReader.Create(stream);                                    

            XmlUsersSerializer usersSerialized = null;
            try
            {
                usersSerialized = serializer.Deserialize(reader) as XmlUsersSerializer;                          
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

            this.IsTest = isTest;

            int usersCount = 0;

            if (usersSerialized != null)
            {
                importTotal = usersSerialized.Users.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                foreach (var userSerialized in usersSerialized.Users)
                {
                    IsValid = true;
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;
                    var totalWarningMessages = WarningMessages.Count;
                    if (string.IsNullOrEmpty(userSerialized.UserName))
                    {
                        WarningMessages.Add(string.Format("Es obligatorio indicar el código del usuario."));
                        continue;
                    }

                    var user = UserService.GetUser(userSerialized.UserName);

                    bool isNew = user == null;
                    bool changeUserType = false;

                    if (isNew)
                    {
                        // El usuario no existe, se trata de un alta de usuario
                        user = GetNewUserValidated(userSerialized);
                    }
                    else
                    {
                        // El usuario ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            // Actualización del usuario
                            GetUpdatedUserValidated(userSerialized, user, ref changeUserType);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe un usuario con código {0} en el sistema.", userSerialized.UserName));
                        }
                    }

                    // Validamos y actualizamos Roles, Organizaciones y Metadatos
                    if (IsValid && (isNew || overwrite))
                    {
                        // Roles  
                        SetUserRoles(userSerialized, user);

                        // Organizaciones
                        SetUserOrganizations(userSerialized, user, isNew);

                        // Grupos de usuarios
                        SetUserUserGroups(userSerialized, user);

                        var userType = UserService.GetUserType(userSerialized.UserType);

                        // Metadatos
                        var resultMetadata = CustomFieldService.SetSerializedMetadata(userSerialized.Metadata, user.Content, userType, IsTest);

                        if (resultMetadata != null)
                        {
                            if (!resultMetadata.IsValid)
                            {
                                IsValid = false;
                            }

                            foreach (var message in resultMetadata.WarningMessages)
                            {
                                WarningMessages.Add(message);
                            }
                        }
                    }


                    // Finalmente actualizamos el usuario en BD
                    if (IsValid)
                    {
                        usersCount++;

                        if (!isTest)
                        {
                            UserService.UpdateUser(user);

                            if (!isNew && overwrite && changeUserType)
                            {
                                if (!string.IsNullOrEmpty(userSerialized.UserType))
                                {
                                    var userType = UserService.GetUserType(userSerialized.UserType);

                                    if (userType != null)
                                    {
                                        UserService.ChangeUserType(user, userType);
                                    }
                                }

                            }


                        }
                    }

                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = " + userSerialized.UserName + ": " + WarningMessages.LastOrDefault());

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
                    WarningMessages.Add(string.Format("Se han {0} {1} de {2} usuarios", overwrite ? "importado/actualizado" : "importado", usersCount, usersSerialized != null ? usersSerialized.Users.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Se han {0} {1} de {2} usuarios", overwrite ? "importado/actualizado" : "importado", usersCount, usersSerialized != null ? usersSerialized.Users.Count.ToString() : "?"));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} usuarios", overwrite ? "importado/actualizado" : "importado", usersCount, usersSerialized != null ? usersSerialized.Users.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} usuarios", overwrite ? "importado/actualizado" : "importado", usersCount, usersSerialized != null ? usersSerialized.Users.Count.ToString() : "?"));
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

        private void SetUserMetadata(XmlUserSerializer userSerialized, User user)
        {
            if (userSerialized.Metadata != null)
            {
                foreach (var metadata in userSerialized.Metadata)
                {
                    var fieldValue = user.Content.GetFieldValue(metadata.Key);
                    var currentMetadata = metadata;

                    var field = fieldValue == null ? CustomFieldService.GetField(currentMetadata.Key) : fieldValue.Field;

                    if (field == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe ningún campo de metadatos con código {0}, usuario \"{1}\"", metadata.Key, userSerialized.UserName));
                    }
                    else
                    {
                        var validationMessage = field.ValidateValue(metadata.Value);

                        if (!string.IsNullOrEmpty(validationMessage))
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Error de validación para el campo {0} del usuario {1}: {2}", field.Code, userSerialized.UserName, validationMessage));
                        }
                        else
                        {
                            // Añado o actualizo el valor del metadato
                            if (!IsTest)
                            {
                                user.Content.SetFieldValue(field, metadata.Value);
                            }
                        }
                    }
                }
            }
        }

        private void SetUserUserGroups(XmlUserSerializer userSerialized, User user)
        {
            if (IsTest)
            {
                if (!string.IsNullOrEmpty(userSerialized.UserGroups))
                {
                    foreach (var userGroupCode in userSerialized.UserGroups.TrimEnd(',').Split(','))
                    {
                        var userGroup = UserService.GetUserGroup(userGroupCode);
                        if (userGroup == null)
                        {
                            if (!string.IsNullOrEmpty(userGroupCode))
                            {
                                IsValid = false;
                                WarningMessages.Add(string.Format("Al usuario {0} se le ha asignado un grupo {1} que no existe en el sistema.", user.UserName, userGroupCode));
                            }
                        }
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(userSerialized.UserGroups))
                {
                    foreach (var userGroupCode in userSerialized.UserGroups.TrimEnd(',').Split(','))
                    {
                        var userGroup = UserService.GetUserGroup(userGroupCode);
                        if (userGroup != null)
                        {
                            user.UserGroups.Add(userGroup);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(userGroupCode))
                            {
                                IsValid = false;
                                WarningMessages.Add(string.Format("Al usuario {0} se le ha asignado un grupo {1} que no existe en el sistema.", user.UserName, userGroupCode));
                            }
                        }
                    }
                }
            }

        }

        /// <summary>
        /// Si el user es nuevo simplemente se incluyen todas, si no entonces se quitan las anteriores y se colocan solo las enviadas
        /// </summary>
        /// <param name="userSerialized"></param>
        /// <param name="user"></param>
        /// <param name="isNew"></param>
        private void SetUserOrganizations(XmlUserSerializer userSerialized, User user, bool isNew)
        {
            if (!string.IsNullOrEmpty(userSerialized.Organizations))
            {
                var organizations = new List<Organization>();
                foreach (var organizationCode in userSerialized.Organizations.TrimEnd(',').Split(','))
                {
                    var organization = UserService.GetOrganization(organizationCode);
                    if (organization == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("Usuario {0}: La organización {1} no existe en el sistema.",
                                        user.UserName, organizationCode));
                    }
                    else
                    {
                        organizations.Add(organization);
                    }
                }

                if (!IsTest && organizations.Any())
                {
                    if (isNew)
                        user.Organizations = organizations; 
                    else
                    {
                        user.Organizations.Clear();
                        UserService.UpdateUserOrganizations(user, organizations, false);
                    }
                }
            }
        }

        private void SetUserRoles(XmlUserSerializer userSerialized, User user)
        {
            if (!string.IsNullOrEmpty(userSerialized.Roles) && !user.UserType.IsPassive)
            {
                foreach (var rolCode in userSerialized.Roles.TrimEnd(',').Split(','))
                {
                    var role = UserService.GetRole(rolCode);
                    if (role != null)
                    {
                        // No se puede asignar un rol que no pertenezca al tipo de usuario
                        if (!role.UserTypes.Contains(user.UserType))
                        {
                            IsValid = false;
                            WarningMessages.Add(
                                string.Format(
                                    "Al usuario {0} no se le puede asociar el rol {1} ya que no es un rol válido para el tipo {2}.",
                                    user.UserName, rolCode, user.UserType.Name.SingleString));
                        }
                        else
                        {
                            if (!IsTest)
                            {
                                user.Roles.Add(role);
                            }
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(rolCode))
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Al usuario {0} se le ha asignado un rol {1} que no existe en el sistema.", user.UserName, rolCode));
                        }
                    }
                }
            }
        }

        private void GetUpdatedUserValidated(XmlUserSerializer userSerialized, User user, ref bool changeUserType)
        {
            DateTime? logOnExpirationDate = GetValidatedDate(userSerialized.LogOnExpirationDate, string.Format("El usuario {0} no tiene una fecha de caducidad válida.", userSerialized.UserName));

            var isNullNumber = string.IsNullOrEmpty(userSerialized.ExpirationIntervalNumber) || 
                            userSerialized.ExpirationIntervalNumber == "0" || 
                            !int.TryParse(userSerialized.ExpirationIntervalNumber, out int expInter);

            var expirationDate = Controllers.UsersController.GetRecalculatePasswordInterval(userSerialized.ExpirationOption, isNullNumber, userSerialized.ExpirationIntervalNumber, null);

            logOnExpirationDate = expirationDate;

            string expirationOption = ValidateExpirationOption(userSerialized.ExpirationOption, string.Format("El usuario {0} no tiene un tipo de caducidad de contraseña válido.", userSerialized.UserName));
            string expirationInterval = IsNumberExpirationInterval(userSerialized.ExpirationIntervalNumber, string.Format("El usuario {0} no tiene un intervalo de caducidad válido.", userSerialized.UserName));

            DateTime? deactivationDate = GetValidatedDate(userSerialized.DeactivationDate, string.Format("El usuario {0} no tiene una fecha de desactivación válida.", userSerialized.UserName));

            ValidateEmail(userSerialized);

            if (!IsTest)
            {
                user.AllowMailing = userSerialized.AllowMailing;

                if (userSerialized.FirstName != null)
                {
                    user.FirstName = userSerialized.FirstName;
                }

                if (userSerialized.LastName != null)
                {
                    user.LastName = userSerialized.LastName;
                }

                user.Enabled = userSerialized.Enabled;
                user.DefaultLanguage = userSerialized.DefaultLanguage;
                user.DateModified = DateTime.Now;

                // quitamos todos los roles menos los ocultos
                user.Roles = user.Roles.Where(x => x.Hidden).ToList();
                user.UserGroups.Clear();
                
                user.LogOnExpirationDate = logOnExpirationDate;
                user.ExpirationOption = expirationOption;
                user.ExpirationIntervalNumber = expirationInterval;
                user.DeactivationDate = deactivationDate;
                user.MembershipProviders = userSerialized.MembershipProviders;

                if (userSerialized.Email != null)
                {
                    user.Email = userSerialized.Email;                    
                }
            }
                                              
            if (user.UserType.Code != userSerialized.UserType)
            {
                changeUserType = true;
                //IsValid = false;
                //WarningMessages.Add(string.Format("No se permite cambiar el tipo de usuario para el usuario {0}.", userSerialized.UserName));
            }
        }

        private string ValidateExpirationOption(string expirationOption, string warningMessages)
        {
            if (!string.IsNullOrEmpty(expirationOption))
            {
                switch (expirationOption)
                {
                    case IntervalDay:
                    case IntervalMonth:
                    case IntervalYear:
                    case "Date":
                        return expirationOption;
                    default:
                        IsValid = false;
                        WarningMessages.Add(warningMessages);
                        break;
                }
            }

            return string.Empty;
        }

        private string IsNumberExpirationInterval(string expirationInterval, string warningMessages)
        {
            if (!string.IsNullOrEmpty(expirationInterval))
            {


                if (!int.TryParse(expirationInterval, out int intExpirationInterval))
                {
                    IsValid = false;
                    WarningMessages.Add(warningMessages);
                }

                return expirationInterval;
            }

            return string.Empty;
        }

        private User GetNewUserValidated(XmlUserSerializer userSerialized)
        {
            DateTime.TryParse(userSerialized.LogOnExpirationDate, out DateTime ExpirationLogOnDate);
            var dateToExpire = DateTime.Now;
            var user = userSerialized.GetUser();
            var pass = userSerialized.Password;

            user.UserType = UserService.GetUserType(userSerialized.UserType);

            if (user.UserType == null)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("No existe el tipo de usuario {0} indicado en para el usuario {1}.", userSerialized.UserType, userSerialized.UserName));
            }

            user.LogOnExpirationDate = GetValidatedDate(userSerialized.LogOnExpirationDate, string.Format("El usuario {0} no tiene una fecha de caducidad válida.", userSerialized.UserName));

            var isNullNumber = string.IsNullOrEmpty(userSerialized.ExpirationIntervalNumber) ||
                           userSerialized.ExpirationIntervalNumber == "0" ||
                           !int.TryParse(userSerialized.ExpirationIntervalNumber, out int expInter);

            var expirationDate = Controllers.UsersController.GetRecalculatePasswordInterval(userSerialized.ExpirationOption, isNullNumber, userSerialized.ExpirationIntervalNumber, null);

            user.LogOnExpirationDate = expirationDate;

            user.ExpirationOption = ValidateExpirationOption(userSerialized.ExpirationOption, string.Format("El usuario {0} no tiene un tipo de caducidad de contraseña válido.", userSerialized.UserName));
            user.ExpirationIntervalNumber = IsNumberExpirationInterval(userSerialized.ExpirationIntervalNumber, string.Format("El usuario {0} no tiene un intervalo de caducidad válido.", userSerialized.UserName));

            user.DeactivationDate = GetValidatedDate(userSerialized.DeactivationDate, string.Format("El usuario {0} no tiene una fecha de desactivación válida.", userSerialized.UserName));

            user.MembershipProviders = userSerialized.MembershipProviders;

            if (user.UserType != null && !user.UserType.IsPassive && UserService.IsMaxActiveUsersLicenceExceeded())
            {
                IsValid = false;
                WarningMessages.Add("No se pueden dar de alta usuarios activos debido a limitaciones de la licencia actual de abox.");
            }

            if (user.UserType != null && user.UserType.IsPassive && UserService.IsMaxPassiveUsersLicenceExceeded())
            {
                IsValid = false;
                WarningMessages.Add("No se pueden dar de alta usuarios pasivos debido a limitaciones de la licencia actual de abox.");
            }

            if (user.UserType != null && user.UserType.IsPassive)
            {
                user.Roles.Clear();
                user.Roles.Add(UserService.GetRole(Role.Passive));
            }

            if (string.IsNullOrEmpty(user.Email))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Debe indicar un email válido para el nuevo usuario {0}.", userSerialized.UserName));
            }
            else
            {                
                ValidateEmail(userSerialized);

                if (user.AllowInfoToUser && ExpirationLogOnDate < dateToExpire)
                {                    
                    UserService.NotifyForUserWithPassExpired(user);
                }
                else if (user.AllowInfoToUser)
                {
                    UserService.NotifyForUser(user, pass, "SendNotificationToUser");
                }
            }
            return user;
        }

        private DateTime? GetValidatedDate(string date, string warningMessages)
        {            
            if (!string.IsNullOrEmpty(date))
            {
                DateTime _Date;
                if (!DateTime.TryParse(date, out _Date))
                {
                    IsValid = false;
                    WarningMessages.Add(warningMessages);
                    return null;
                }

                return _Date;                
            }

            return null;
        }

        /// <summary>
        /// Valido email que no exista un usuario con el mismo email
        /// </summary>
        /// <param name="userSerialized"></param> 
        private void ValidateEmail(XmlUserSerializer userSerialized)
        {
            var isValidEmail = true;

            if (!ValidationHelpers.IsEmail(userSerialized.Email))
            {
                isValidEmail = false;                
            }
            else
            {
                var user = UserService.GetUserByMail(userSerialized.Email);

                if (user != null && user.UserName.ToLower() != userSerialized.UserName.ToLower())
                {
                    isValidEmail = false;
                }
            }

            if (!isValidEmail)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("El email indicado para el usuario {0} no es válido.", userSerialized.UserName));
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
