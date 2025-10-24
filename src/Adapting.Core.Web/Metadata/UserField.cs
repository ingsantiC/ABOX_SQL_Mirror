using Adapting.Common.Util;

namespace Adapting.Core.Web.Metadata
{
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using FluentNHibernate.Mapping;
    using Membership;
    using Microsoft.Practices.ServiceLocation;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    [FieldImpl("User", Description = "Campo que carga todos los usuarios de un tipo en concreto")]
    public class UserField : Field
    {

        public static string SetUserAtTheContentCreationTimeKeyword
        {
            get { return "[UserAtTheContentCreationTime]"; }
        }

        public virtual IUserService UserService
        {
            get { return ServiceLocator.Current.GetInstance<IUserService>(); }
        }

        public virtual UserType UserType
        {
            get
            {
                Guid id;

                //Intento convertir el valor guardado en MaxValue en un GUID.
                if (Guid.TryParse(this.GetUserTypeIdFilter(), out id))
                {

                    // Si se puede convertir en un Guid, busco una usuario que tenga ese id.
                    var userType = this.UserService.GetUserType(id);

                    return userType;
                }

                //Ene el caso de no encontrar un valor en MaxValue o si no se encuentra un usuario con ese id se devuelve Null.
                return null;
            }
        }

        public static IList<EntityTypeBase> RootUserTypes
        {
            get
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();

                var allUserTypes = userService.FindAllUserTypes();

                var list = new List<EntityTypeBase>();

                foreach (var utype in allUserTypes.ToList())
                {
                    list.Add(utype);
                }

                return list;

            }

        }

        public virtual string GetOrganizationNameFilter()
        {
            var result = string.Empty;
            var orgId = GetOrganizationIdFilter();
            if (!string.IsNullOrEmpty(orgId))
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                var org = userService.GetOrganization(Guid.Parse(orgId));
                result = org.Name;
            }

            return result;
        }

        public virtual string GetOrganizationIdFilter()
        {
            var result = string.Empty;
            if (this.MaxValue.Contains(","))
            {
                var split = this.MaxValue.Split(',');
                foreach (var val in split)
                {
                    if (val.ToLower().StartsWith("o_"))
                    {
                        return val.Substring(2, val.Length - 2);
                    }
                }

            }
            else
            {
                if (this.MaxValue.ToLower().StartsWith("o_"))
                {
                    return this.MaxValue.Substring(2, this.MaxValue.Length - 2);
                }
            }

            return result;
        }


        public virtual string GetUserTypeIdFilter()
        {
            var result = this.MaxValue;
            if (this.MaxValue.Contains(","))
            {
                var split = this.MaxValue.Split(',');
                foreach (var val in split)
                {
                    if (val.ToLower().StartsWith("u_"))
                    {
                        result =  val.Substring(2, val.Length - 2);
                    }
                }

            }
            else
            {
                if (this.MaxValue.ToLower().StartsWith("u_"))
                {
                    result = this.MaxValue.Substring(2, this.MaxValue.Length - 2);
                }
            }
            
            return result;
        }

        public override string Type
        {
            get { return FieldType.User; }
        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            var sb = new StringBuilder();


            if (!string.IsNullOrEmpty(this.MaxValue) && this.UserType != null)
            {

                sb.AppendFormat("Tipo de usuario es: {0}", this.UserType.Name.SingleString);
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        public override string DefaultValue
        {
            get
            {
                if(MinValue==SetUserAtTheContentCreationTimeKeyword)
                {
                    if (HttpContext.Current!=null && HttpContext.Current.User != null)
                    {
                        var user = this.UserService.GetUser(HttpContext.Current.User.Identity.Name);
                        if(user!=null)
                        {
                            return user.Id.ToString();
                        }     
                    }            
                }
                return base.DefaultValue;    

            }
            set
            {
                base.DefaultValue = value;
            }
        }

        public override string FormatValue(HtmlHelper helper, string value)
        {
            Guid userId;
            if (value != null && !Guid.TryParse(value, out userId))
            {
                User user = UserService.GetUser(value);
                if (user != null)
                    return user.Id + "";
            }
            return value ?? string.Empty;
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var result = new Dictionary<string, string>();

            Guid defaulValue;
            var hasDefault = Guid.TryParse(DefaultValue, out defaulValue);

            if (hasDefault)
            {
                var userLink = this.UserService.GetUser(defaulValue);
                if (userLink == null)
                {
                    result.Add("DefaultValue", "El User no existe en la base de datos");
                }

                if (userLink.UserType != UserType && UserType != null)
                {
                    //Si el tipo de la usuario es diferente al tipo seleccionado en la definición, se envia un mensaje de 
                    //error.
                    result.Add("DefaultValue",
                                string.Format(
                                    "El usuario seleccionado no es del tipo {0} del cual debe ser este metadato",
                                    UserType));
                }
            }
            return result;
        }

        public override string ValidateValue(string attemptedValue)
        {
            //Valida si el campo es obligatorio 
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "El campo es obligatorio";
            }

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }

            //En el caso que no sea obligatorio y tenga un valor asignado desde el formulario.

            //Primero validamos que ese valor se pueda convertir en un Guid, ya que el id de los usuarios es de tipo Guid.

            Guid userId;
            if (!Guid.TryParse(attemptedValue.TrimEnd(','), out userId))
            {
                return "El valor no se puede convertir a un Guid";
            }

            // En el caso que si sea un Guid, validamos que exista un usuario con ese id.
            var user = this.UserService.GetUser(userId);

            if (user == null)
            {
                //Si no existe enviamos un mensaje de error.
                return "El Usuario no existe en la base de datos";
            }

            //En el caso que exista el usuario en la base de datos y ademas que en la definición se haya seleccionado 
            //un tipo de organización para el metadato, se tiene que validar que la organización seleccionada sea de ese
            //mismo tipo.

            if (this.UserType != null)
            {

                if (user.UserType != this.UserType)
                {
                    //Si el tipo de usuario es diferente al tipo seleccionado en la definición, se envia un mensaje de 
                    //error.
                    return
                        string.Format(
                            "El Usuario seleccionado no es del tipo {0}, del cual debe ser este metadato.",
                            this.UserType.Name.SingleString);
                }
            }
            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new UserField();
            return this.CloneValues(copy);

        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            User selectedUser = null;
            
            // Evalua si el documento tiene un valor en el metadato
            if (fieldValue != null)
            {
                // En el caso de que el documento tenga un valor de metadato con el id del Usuario.
                if (!string.IsNullOrEmpty(fieldValue.Value))
                {
                    var clearValue = fieldValue.Value.TrimEnd(',');

                    // Convierte el valor que esta guardado en un GUID
                    Guid UserId;

                    if (Guid.TryParse(clearValue, out UserId))
                    {
                        //Busco en Abox el usuario con ese id.
                        selectedUser = this.UserService.GetUser(UserId);
                    }
                }
            }

            Organization organization = null;
            var orgId = ((UserField) field).GetOrganizationIdFilter();
            if (!string.IsNullOrEmpty(orgId))
            {
                if (Guid.TryParse(orgId, out var id))
                {
                    organization = this.UserService.GetOrganization(id);
                }
            }

            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            var script = helper.AddScript(urlhelper.Content("~/Content/Javascript/ListFunctions.js"));

            var popup = CreateHtmlPopup("field" + field.Id + "_" + field.Schema.Id, helper, urlhelper, this.UserType,
                                        selectedUser, organization);

            var sb = new StringBuilder();

            sb.AppendFormat("{0} {1}", script, popup.ToHtmlString());

            return MvcHtmlString.Create(sb.ToString());
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var clearValue = value.TrimEnd(',');
                    Guid userId;
                    var user = Guid.TryParse(clearValue, out userId)
                                           ? this.UserService.GetUser(userId)
                                           : this.UserService.GetUser(clearValue);
                    if (user != null)
                    {
                        var nameAndLastName = "";
                        if (!user.FirstName.IsNullOrEmpty() && !user.LastName.IsNullOrEmpty())
                        {
                            nameAndLastName = string.Format("{0} {1}", user.FirstName, user.LastName);
                        }
                        else
                        {
                            nameAndLastName = user.FullName;
                        }
                    return string.Format("{0}", nameAndLastName + " (" + user.Content.Code + ")");
                    }
            }
            return helper.Resource("Core, None");
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value,StaticContent content)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var clearValue = value.TrimEnd(',');
                return GetLinkByCodeOrId(helper, clearValue);
            }

            return new MvcHtmlString(helper.Resource("Core, None"));

        }

        private MvcHtmlString GetLinkByCodeOrId(HtmlHelper helper,string value)
        {
            if(!string.IsNullOrEmpty(value))
            {
                Guid userId;
                var selectedUser = Guid.TryParse(value, out  userId) ? this.UserService.GetUser(userId) : this.UserService.GetUser(value);
                if (selectedUser != null)
                {

                    var userLink = helper.ActionLink(selectedUser.UserName, "Show", "Users",
                                        new { area = "Network", id = selectedUser.Id }, new { });

                    return userLink;
                }
          
            }
            return new MvcHtmlString(helper.Resource("Core, None"));
        }

        private static MvcHtmlString CreateHtmlPopup(string name, HtmlHelper helper, UrlHelper url, UserType uType, User defaultUser, Organization org)
        {
            var urlPopup = url.Action("ShowPopupUsers", "Users",
                                            new
                                            {
                                                area = "Network",
                                                singleResult = true,
                                                userType = uType?.Id ?? Guid.Empty,
                                                labelName = name,
                                                organization = org?.Id ?? Guid.Empty,
                                                defaultOrganization = org != null
                                            });

            var popup = helper.ModalPopup<User, Guid>(name,
                                                              urlPopup,
                                                               helper.Resource("Core, users"),
                                                               defaultUser != null
                                                                   ? new List<User>() { defaultUser }
                                                                   : new List<User>());

            return MvcHtmlString.Create(popup.ToString());
        }

        public static MvcHtmlString DefaultValuePopup(HtmlHelper helper, UrlHelper url, string defaultValue, string uType, string orgId)
        {
            User defaultUser = null;
            UserType userType = null;
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            // Si el valor por defecto no es vacio
            if (!string.IsNullOrEmpty(defaultValue))
            {
                Guid userId;
                if (Guid.TryParse(defaultValue, out userId))
                {
                    defaultUser = userService.GetUser(userId);
                }
            }
            if (!string.IsNullOrEmpty(uType))
            {
                Guid userTypeId;
                if (Guid.TryParse(uType, out userTypeId))
                {
                    //Busco el Código de tipo de Usuario  
                    userType = userService.GetUserType(userTypeId);
                }
            }

            Organization organization = null;
            if (!string.IsNullOrEmpty(orgId))
            {
                if (Guid.TryParse(orgId, out var id))
                {
                    organization = userService.GetOrganization(id);
                }
            }

            var popup = CreateHtmlPopup("UserDefaultValue", helper, url, userType, defaultUser, organization);
            return popup;
        }


    }

    public class UserFieldMap : SubclassMap<UserField>
    {
        public UserFieldMap()
        {
            DiscriminatorValue("User");
        }
    }
}
