namespace Adapting.Network.Models.Membership
{
    using System.IO;
    using System.Linq;
    using Common.Util;
    using Common.Validation;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using System;
    using System.Web.Mvc;
    using System.Web;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Web.Models;
    using NHibernate.Validator.Engine;
    using Adapting.Core.Application;

    public class AccountFormViewModel : FormViewModel<User, Guid>, IViewModel
    {
        private IConfigurationService _configurationService;
        private IConfigurationService ConfigurationService
        {
            get
            {
                if (_configurationService == null)
                {
                    _configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
                }

                return _configurationService;
            }
        }

        private IAuthorizationService _authorizationService;
        private IAuthorizationService AuthorizationService
        {
            get
            {
                if (_authorizationService == null)
                {
                    _authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
                }

                return _authorizationService;
            }
        }

        private static IUserService _userService;
        private static IUserService UserService
        {
            get
            {
                if (_userService == null)
                {
                    _userService = ServiceLocator.Current.GetInstance<IUserService>();
                }

                return _userService;
            }
        }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(User item)
        {
            item.FirstName = Item.FirstName;
            item.LastName = Item.LastName;
            item.Email = Item.Email;
            item.DateModified = DateTime.Now;
            item.DefaultLanguage = Item.DefaultLanguage;
            item.AllowMailing = Item.AllowMailing;

            if (!string.IsNullOrEmpty(Item.Password) && this.Item.Password != User.DefaultPassword)
            {
                //Agregar contraseña al historial del usuario 
                UserService.CreateUserPasswordHistory(item);

                //Crear Salt y Hash para la nueva contraseña.
                item.Salt = PasswordHelper.CreateSalt(8);
                item.Password = PasswordHelper.CreatePasswordHash(Item.Password, item.Salt);                
            }

            // Metadatos (añadimos los de tipo fichero que no se han actualizado, ya que solo vendrán con valor cuando se sustituye el fichero)
            foreach (var fieldValue in item.Content.FieldValues)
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

        public string ConfirmPassword { get; set; }
        public User User { get; set; }
        public SelectList AvailableLanguages { get; set; }
        public HttpPostedFileBase Photo { get; set; }

        public bool IsEnabledChangeAndForgetPassword { get; set; }
        public bool IsSuperUser { get; set; }

        public ListInfo ListInfo
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public string FormAction
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public string[] Cultures
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public override void Validate(Controller controller)
        {
            var isSuperUser = ValidateIsSuperUser(controller.User);
            var user = UserService.GetUser(controller.User.Identity.Name);

            var isEnabledChangeAndForgetPassword = ValidateChangeOrForgetPassword(user);

            var changePass = (isSuperUser || isEnabledChangeAndForgetPassword);
            // TODO :: Usar atributos en el model, al estilo de ASP.NET MVC 2.0
            if (!string.IsNullOrEmpty(this.Item.Password) && this.Item.Password != User.DefaultPassword && ((this.Item.Password.Length < GlobalSettings.Current.PasswordMinLength) || (this.Item.Password.Length > GlobalSettings.Current.PasswordMaxLength)))
            {
                controller.ModelState.AddModelError("Password", controller.S("PasswordLength", GlobalSettings.Current.PasswordMinLength, GlobalSettings.Current.PasswordMaxLength));
            }

            if (!changePass && !string.IsNullOrEmpty(this.Item.Password) && this.Item.Password != User.DefaultPassword)
            {
                controller.ModelState.AddModelError("Password", controller.S("ShouldNotChangePassword"));
            }

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            // Comprobación de que no está el mail duplicado
            var usersWithMail = from u in userService.FindUsersByEmail(Item.Email)
                                where u.UserName != Item.UserName
                                select u;

            // Si hay más de uno y no es nuevo, es un error también.
            if (usersWithMail.Any())
            {
                controller.ModelState.AddModelError("Email", controller.S("DuplicatedEmail"));
            }

            //Comprobación que los dos campos de contraseñas sean iguales
            if (!string.IsNullOrEmpty(Item.Password) && (Item.Password != ConfirmPassword))
            {
                controller.ModelState.AddModelError("ConfirmPassword", controller.S("EqualPasswords"));
                controller.ModelState.AddModelError("Password", controller.S("EqualPasswords"));

                Item.Password = string.Empty;
                ConfirmPassword = string.Empty;
            }           

            //Comprobar si ya existe la nueva contraseña en el historial
            if (!string.IsNullOrEmpty(Item.Password) && this.Item.Password != User.DefaultPassword)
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

                if (string.IsNullOrEmpty(mimetype))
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

            base.Validate(controller);
        }

        public bool ValidateChangeOrForgetPassword(User item)
        {
            var isEnabledChangeAndForgetPassword = true;

            var configMembershipProviderForChangeOrForgetPassword = ConfigurationService.GetConfigurationEntry("Network", "MembershipProvidersForChangeOrForgetPassword");

            if (configMembershipProviderForChangeOrForgetPassword != null && !string.IsNullOrEmpty(configMembershipProviderForChangeOrForgetPassword.Value) &&
                !string.IsNullOrEmpty(item.MembershipProviders))
            {
                var providers = item.MembershipProviders.ToLower().Split(',');

                var provider = Array.IndexOf(providers, configMembershipProviderForChangeOrForgetPassword.Value.ToLower());

                isEnabledChangeAndForgetPassword = provider >= 0;
            }

            return isEnabledChangeAndForgetPassword;
        }

        public bool ValidateIsSuperUser(System.Security.Principal.IPrincipal user)
        {
            return AuthorizationService.IsAllAccessUser(user);
        }
    }
}
