
namespace Adapting.Network.Web.Models.Membership
{
    using Adapting.Core.Application;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Licensing;
    using Common.Providers;
    using Common.Validation;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Models;
    using Common.Util;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class UserFormViewModel : FormViewModel<User, Guid>
    {
        public string ConfirmPassword { get; set; }
        public IQueryable<UserType> UserTypes { get; set; }
        public IList<Role> Roles { get; set; }
        public IList<Organization> Organizations { get; set; }
        public IList<UserGroup> UserGroups { get; set; }
        public HttpPostedFileBase Photo { get; set; }
        public SelectList AvailableLanguages { get; set; }
        public SelectList ExpirationOptions { get; set; }
        public string MembershipProviders { get; set; }

        private const string intervalDay = "IntervalDay";
        private const string intervalMonth = "IntervalMonth";
        private const string intervalYear = "IntervalYear";

        public string IntervalDay => intervalDay;
        public string IntervalMonth => intervalMonth;
        public string IntervalYear => intervalYear;
        /// <summary>
        /// Determina si el usuario hace parte de aquellos que no cuentan en la licencia.
        /// </summary>
        public bool IsExcludedLicenseUser { get; set; }

        /// <summary>
        /// Indica el estado (activo/inactivo) antes de su edición. Utilizado para validaciones de la licencia.
        /// </summary>
        public bool PreviousState { get; set; }

        /// <summary>
        /// Indica si el usuario cambio de activo/inactivo por interface
        /// </summary>
        public bool ChangeEnableStatus { get; set; }

        /// <summary>
        /// Indica si el usuario cambio de Roles por interface
        /// </summary>
        public bool ChangeRoles { get; set; }

        /// <summary>
        /// Indica si el usuario cambio de Organizaciones por interface
        /// </summary>
        public bool ChangeOrgnations { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code));
        }

        public override void UpdateItem(User item)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            item.FirstName = this.Item.FirstName;
            item.LastName = this.Item.LastName;
            item.UserName = string.IsNullOrEmpty(this.Item.UserName) ? item.UserName : this.Item.UserName;
            
            if (!string.IsNullOrEmpty(this.Item.Password) && this.Item.Password != User.DefaultPassword)
            {
                //Agregar nueva contraseña al historial del usuario (solo al editar el usuario)
                if(item.Id != Guid.Empty)
                {
                    userService.CreateUserPasswordHistory(item);
                }                

                //Crear Salt y Hash para la nueva contraseña.
                item.Salt = PasswordHelper.CreateSalt(8);
                item.Password = PasswordHelper.CreatePasswordHash(this.Item.Password, item.Salt);
            }      

            IsExcludedLicenseUser = userService.IsExcludedLicenseUser(item);

            item.Email = this.Item.Email;
            if(!IsExcludedLicenseUser)
            {
                if (item.Enabled != this.Item.Enabled)
                {
                    ChangeEnableStatus = true;
                }
                item.Enabled = this.Item.Enabled;    
            }
            
            item.LogOnExpirationDate = this.Item.LogOnExpirationDate;
            item.DeactivationDate = this.Item.DeactivationDate;
            item.UserGroups = this.Item.UserGroups;
            item.UserType = this.Item.UserType;
            item.DefaultLanguage = this.Item.DefaultLanguage;
            item.AllowMailing = this.Item.AllowMailing;
            item.AllowInfoToUser = this.Item.AllowInfoToUser;
            item.IsProtected = this.Item.IsProtected;
            item.IsEulaConfirmed = this.Item.IsEulaConfirmed;
            item.MembershipProviders = this.Item.MembershipProviders;

            //verificamos si se han actualizado los roles
            var l2 = item.Roles.Where(x => !x.Hidden).ToList();
            ChangeRoles = this.Item.Roles.Union(l2).Except(this.Item.Roles.Intersect(l2)).ToList().Any();
            
            //verificamos si se han actualizado las organizaciones
            ChangeOrgnations = this.Item.Organizations.Union(item.Organizations).Except(this.Item.Organizations.Intersect(item.Organizations)).ToList().Any();

            // Evito que se modifiquen los roles ocultos (por ejemplo el utilizado para asignación de permisos)
            var hiddenRoles = item.Roles.Where(x => x.Hidden);
            item.Roles = this.Item.Roles;
            foreach(var hiddenRole in hiddenRoles)
            {
                item.Roles.Add(hiddenRole);
            }

            // Metadatos (añadimos los de tipo fichero que no se han actualizado, ya que solo vendrán con valor cuando se sustituye el fichero)
            foreach(var fieldValue in item.Content.FieldValues)
            {
                if ((fieldValue.Field.Type == FieldType.File || fieldValue.Field.Type == FieldType.Flash || fieldValue.Field.Type == FieldType.Image || fieldValue.Field.Type == FieldType.Video) && !this.Item.Content.FieldValues.Contains(fieldValue))
                {
                    this.Item.Content.FieldValues.Add(fieldValue);
                }
            }

            // Actualizamos campos variables
            foreach (var fieldValue in this.Item.Content.FieldValues)
            {
                item.Content.SetFieldValue(fieldValue.Field, fieldValue.Value);
            }
        }

        private bool ValidateMaxActiveUserLicense()
        {
            var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            bool validateMaxActiveUserLicen;
            var maxActiveUsers = configurationService.GetConfigurationEntry("Network", "MaxActiveUsers").Value;
            if (string.IsNullOrEmpty(maxActiveUsers))
            {
                validateMaxActiveUserLicen = userService.IsMaxActiveUsersLicenceExceeded();
            }
            else
            {
                int maxActiveUsersInt;
                int.TryParse(maxActiveUsers, out maxActiveUsersInt);
                validateMaxActiveUserLicen = userService.IsMaxActiveUsersLicenceExceeded(maxActiveUsersInt);
            }
            return validateMaxActiveUserLicen;
        }

        private bool ValidateMaxPassiveUserLicense()
        {
            var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            bool validateMaxPassiveUserLicen;
            var maxPassiveUsers = configurationService.GetConfigurationEntry("Network", "MaxPassiveUsers").Value;
            if (string.IsNullOrEmpty(maxPassiveUsers))
            {
                validateMaxPassiveUserLicen = userService.IsMaxPassiveUsersLicenceExceeded();
            }
            else
            {
                int maxPasiveUsersInt;
                int.TryParse(maxPassiveUsers, out maxPasiveUsersInt);
                validateMaxPassiveUserLicen = userService.IsMaxPassiveUsersLicenceExceeded(maxPasiveUsersInt);
            }
            return validateMaxPassiveUserLicen;
        }

        public override void Validate(Controller controller)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            if (this.IsNew())
            {
                // Si se esta dando de alta un usuario pasivo, valido que este permitido en la licencia
                if (HttpContext.Current != null && !HttpContext.Current.User.IsInRole(Role.SuperUser) && !HttpContext.Current.User.IsInRole(Role.Partner) 
                    && this.Item.UserType != null && this.Item.UserType.Code == UserType.PassiveCode)
                {
                    var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);                    

                    try
                    {
                        var license = License.Load(dataPath);

                        if (!license.IsFeatureEnabled(LicenseFeatures.NewPassiveUsers))
                        {
                            controller.ModelState.AddModelError("userType", controller.S("LicenseNewPassiveUsersNotAllowed", "Configuration"));
                        }
                    }
                    catch(LicenseException ex)
                    {
                        controller.ModelState.AddModelError("userType", ex.Message);
                    }
                }

                if (Item.UserType != null && !Item.UserType.IsPassive && ValidateMaxActiveUserLicense())
                {
                    controller.ModelState.AddModelError("userType", controller.S("LicenseMaxActiveUsersMessage", "Configuration"));
                }

                if (Item.UserType != null && Item.UserType.IsPassive && ValidateMaxPassiveUserLicense())
                {
                    controller.ModelState.AddModelError("userType", controller.S("LicenseMaxPassiveUsersMessage", "Configuration"));
                }   

                // Comprobación del código)
                if (userService.FindUsersByUserName(Item.UserName).Any())
                {
                    controller.ModelState.AddModelError("UserName", controller.S("InvalidCode"));
                }

                // Comprobación de que el mail no esté duplicado (para nuevos)
                if (userService.FindUsersByEmail(Item.Email).Any())
                {
                    controller.ModelState.AddModelError("Email", controller.S("DuplicatedEmail"));
                }
            }
            else
            {
                // Protegemeos el poder editar usuarios que pertenezcan a un rol protegido
                var currentUser = userService.GetUser(this.Id);
                if (userService.IsUneditatbleUser(currentUser))
                {
                    controller.ModelState.AddModelError("firstName", "Este usuario es un usuario protegido y no se puede editar");

                    return;
                }

                var usersWithMail = from u in userService.FindUsersByEmail(Item.Email)
                                    where u.UserName != Item.UserName
                                    select u;

                // Si hay más de uno y no es nuevo, es un error también.
                if (usersWithMail.Any())
                {
                    controller.ModelState.AddModelError("Email", controller.S("DuplicatedEmail"));
                }

                // Si ha pasado de inactivo a activo...
                if (!this.PreviousState && this.Item.Enabled)
                {
                    // validamos máx. usuarios activos por licencia
                    if (Item.UserType != null && !Item.UserType.IsPassive && ValidateMaxActiveUserLicense())
                    {
                        controller.ModelState.AddModelError("userType", controller.S("LicenseMaxActiveUsersMessage", "Configuration"));
                    }

                    // validamos máx. usuarios pasivos por licencia
                    if (Item.UserType != null && Item.UserType.IsPassive && ValidateMaxPassiveUserLicense())
                    {
                        controller.ModelState.AddModelError("userType", controller.S("LicenseMaxPassiveUsersMessage", "Configuration"));
                    } 
                }
            }

            if(!string.IsNullOrEmpty(Item.Email) && !ValidationHelpers.IsEmail(Item.Email))
            {
                controller.ModelState.AddModelError("Email", controller.S("NoValidEmail"));
            }

            // Comprobación de la contraseña
            if (IsNew() && string.IsNullOrEmpty(Item.Password))
            {
                controller.ModelState.AddModelError("Password", controller.S("NotEmpty"));
            }

            if (!string.IsNullOrEmpty(this.Item.Password) && (this.Item.Password != User.DefaultPassword) && ((this.Item.Password.Length < GlobalSettings.Current.PasswordMinLength) || (this.Item.Password.Length > GlobalSettings.Current.PasswordMaxLength)))
            {
                controller.ModelState.AddModelError("Password", controller.S("PasswordLength", GlobalSettings.Current.PasswordMinLength, GlobalSettings.Current.PasswordMaxLength));
            }

            //Comprobación que los dos campos de contraseñas sean iguales
            if (!string.IsNullOrEmpty(Item.Password) && (Item.Password != ConfirmPassword))
            {
                controller.ModelState.AddModelError("ConfirmPassword", controller.S("EqualPasswords"));
                controller.ModelState.AddModelError("Password", controller.S("EqualPasswords"));

                Item.Password = string.Empty;
                ConfirmPassword = string.Empty;
            }            

            var user = userService.GetUser(Item.UserName);

            //Comprobar si ya existe la nueva contraseña en el historial (Solo cuando el usuario ya existe)
            if (user != null && !string.IsNullOrEmpty(Item.Password) && this.Item.Password != User.DefaultPassword)
            {
                if (userService.ExistPasswordInTheHistory(user, Item.Password))
                {
                    controller.ModelState.AddModelError("ConfirmPassword", controller.S("AlreadyExistPassword"));
                    controller.ModelState.AddModelError("Password", controller.S("AlreadyExistPassword"));

                    Item.Password = string.Empty;
                    ConfirmPassword = string.Empty;
                }
            }

            // Comprobación de la extensión y tamaño de la foto
            if (this.Photo != null)
            {
                // SE BUSCA EL MIMETYPE DESDE LOS BYTES CON LA DLL URLMON.DLL DE IE
                // POR EL MOMENTO SOLO RECONOCE 26 TIPOS DIFERENTES DE MIMETYPES DOCUMENTADOS AQUI:
                // http://msdn.microsoft.com/en-us/library/ms775147%28VS.85%29.aspx#Known_MimeTypes
                string mimetype = MimeHelper.getMimeFromFile(Photo.InputStream);

                if(string.IsNullOrEmpty(mimetype))
                {
                    //SE BUSCA EL MIMETYPE DESDE EL .NET FRAMEWORK DESAFORTUNADAMENTE ES PRIVADA ANTES DE LA VERSION 4.5 POR ESO SE DEBE INVOCAR DESDE EL ENSAMBLADOR
                    // CUANDO SE ACTUALICE A LA VERSION 4.5 SERA PUBLICA Y SE USA DIRECTAMENTE MimeMapping
                    mimetype = MimeMappingStealer.GetMimeMapping(Photo.FileName);
                    if (string.IsNullOrEmpty(mimetype))
                    {
                        // SE BUSCA EL MIMETYPE CON LA EXTENSION DEL ARCHIVO DESDE UNA MATRIZ ESTATICA QUE RELACIONA CADA EXTENSIÓN CON SU MIMETYPE
                        mimetype = MimeHelper.MimeType(Photo.FileName);
                    }
                }

                if (!string.IsNullOrEmpty(mimetype))
                {
                    // Validamos el tamaño del archivo
                    if (Photo.ContentLength > 307200)
                    {
                        controller.ModelState.AddModelError("photo", "El tamaño del fichero es superior al permitido");
                    }
                    else
                    {
                        // Validamos extensión del archivo
                        if (!ValidationHelpers.IsSupportedExtension(Photo.FileName, GlobalSettings.Current.SupportedImageExtensions))
                        {
                            controller.ModelState.AddModelError("photo", "Tipo de archivo no válido");
                        }

                        string[] notSupportedMimeTypes = GlobalSettings.Current.NotSupportedMimeTypes;

                        if (!ValidationHelpers.IsSupportedMimeType(mimetype, notSupportedMimeTypes))
                        {
                            controller.ModelState.AddModelError("photo", "Tipo de archivo no válido");
                        }
                    }

                    // Validamos nombre del fichero
                    if (!Photo.FileName.IsValidFileName())
                    {
                        controller.ModelState.AddModelError("photo", "Nombre de archivo no válido");
                    }
                }
            }

            // Comprobación de que no se le asignan roles que no pertenecen al tipo del usuario
            foreach (var role in Item.Roles)
            {
                if (!role.UserTypes.Contains(Item.UserType))
                {
                    var message = string.Format("{0}: {1}", controller.S("NoValidUserRol"), Item.UserType.Name.SingleString);
                    controller.ModelState.AddModelError("roles", message);
                }
            }

            //Validamos que a los usuarios pasivos no se le puede editar el rol.
            if (Item.UserType != null && Item.UserType.IsPassive)
            {
                if (Item.Roles.Any(x=>x!=userService.GetRole(Role.Partner)))
                {
                    controller.ModelState.AddModelError("roles", controller.S("NoValidRolForPassiveType"));
                }
            }

            base.Validate(controller);
        }

        public MvcHtmlString DrawHtmlInterval(string code, string val)
        {
            return MvcHtmlString.Create("<input id=\"" + code + "\" name=\"" + code + "\" type=\"number\" value=\""+val+"\">");
        }

        public MvcHtmlString DrawHtmlDropDownList(string code, string val)
        {
            return MvcHtmlString.Create("<input id=\"" + code + "\" name=\"" + code + "\" type=\"text\" value=\"" + val + "\">");
        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.UserName }, { "SelectedTab", SelectedTab } };
        }
    }
}
