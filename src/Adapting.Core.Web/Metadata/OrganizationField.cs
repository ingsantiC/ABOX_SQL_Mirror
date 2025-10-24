using Org.BouncyCastle.Crypto.Tls;

namespace Adapting.Core.Web.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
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


    [FieldImpl("Organization", Description = "Campo que carga todas las organizaciones de un tipo en concreto", Searchable = true)]
    public class OrganizationField : Field
    {

        public static string OrganizationAtTheContentCreationTimeKeyword
        {
            get { return "[OrganizationAtTheContentCreationTime]"; }
        }

        public static IList<EntityTypeBase> RootOrganizationTypes
        {
            get
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();

                var allOrganizationTypes = userService.FindAllRootOrganizationTypes();

                var list = new List<EntityTypeBase>();

                foreach (var otype in allOrganizationTypes.ToList())
                {
                    list.Add(otype);
                }

                return list;

            }

        }

        public static MvcHtmlString DrawDefaultValuePopup(HtmlHelper helper, UrlHelper url, string defaultValue, string orgType)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            Organization defaultOrganization = null;
            OrganizationType organizationType = null;

            if (!string.IsNullOrEmpty(defaultValue))
            {
                defaultValue = defaultValue.TrimEnd(',');

                Guid organizationId;
                if (Guid.TryParse(defaultValue, out  organizationId))
                {
                    //Busco en Abox la organización con ese id.
                    defaultOrganization = userService.GetOrganization(organizationId);
                }
            }

            if (!string.IsNullOrEmpty(orgType))
            {
                Guid organizationTypeId;
                if (Guid.TryParse(orgType, out  organizationTypeId))
                {
                    organizationType = userService.GetOrganizationType(organizationTypeId);
                }
            }

            var popup = CreateHtmlPopup("OrganizationDefaultValue", helper, url, organizationType, defaultOrganization);

            return popup;
        }

        public virtual IUserService UserService
        {
            get { return ServiceLocator.Current.GetInstance<IUserService>(); }
        }

        public override string DefaultValue
        {
            get
            {
                if (MinValue == OrganizationAtTheContentCreationTimeKeyword)
                {
                    if (HttpContext.Current != null && HttpContext.Current.User != null)
                    {
                        var user = this.UserService.GetUser(HttpContext.Current.User.Identity.Name);
                        if (user != null)
                        {
                            var result=user.Organizations.FirstOrDefault();
                            if(result!=null)
                            {
                                return result.Id.ToString();
                            }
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
            Guid organizationId;
            if (!Guid.TryParse(value, out organizationId))
            {
                Organization organization = UserService.GetOrganization(value);
                if (organization != null)
                    return organization.Id + "";
            }
            return value;
        }

        /// <summary>
        /// Esta propiedad se crea con el fin de convertir el valor guardado en MaxValue(string) en un tipo de organización.
        /// </summary>
        public virtual OrganizationType OrganizationType
        {
            get
            {
                Guid id;

                //Intento convertir el valor guardado en MaxValue en un GUID.
                if (Guid.TryParse(this.MaxValue, out id))
                {

                    // Si se puede convertir en un Guid, busco una organización que tenga ese id.
                    var orgType = this.UserService.GetOrganizationType(id);

                    return orgType;
                }

                //Ene el caso de no encontrar un valor en MaxValue o si no se encuentra una organización con ese id se devuelve Null, ya q es el valor por defecto de las organizaciones.
                return null;
            }


        }

        public override string Type
        {
            get { return FieldType.Organization; }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var result = new Dictionary<string, string>();

            Guid defaulValue;
            var hasDefault = Guid.TryParse(this.DefaultValue, out defaulValue);

            if (hasDefault)
            {
                var partner = this.UserService.GetOrganization(defaulValue);
                if (partner == null)
                {
                    result.Add("DefaultValue", "La orfanización no existe en la base de datos");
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

            //Primero validamos que ese valor se pueda convertir en un Guid, ya que el id de las organizaciones es de tipo Guid.
            attemptedValue = attemptedValue.TrimEnd(',');

            //Se obtiene la organización por guid o por código
            var org = GetOrganization(attemptedValue);            

            if (org == null)
            {
                //Si no existe enviamos un mensaje de error.
                return "La organización no existe en la base de datos.";
            }

            //En el caso que exista la organización en la base de datos y ademas que en la definición se haya seleccionado 
            //un tipo de organización para el metadato, se tiene que validar que la organización seleccionada sea de ese
            //mismo tipo.
            if (this.OrganizationType != null)
            {

                if (org.OrganizationType != this.OrganizationType)
                {
                    //Si el tipo de la organización es diferente al tipo seleccionado en la definición, se envia un mensaje de 
                    //error.
                    return
                        string.Format(
                            "La organización seleccionada no es del tipo {0}, del cual debe ser este metadato.",
                            this.OrganizationType.Name.SingleString);
                }
            }
            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new OrganizationField();

            return this.CloneValues(copy);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            Organization selectedOrganization = null;

            if (fieldValue != null)
            {
                if (!string.IsNullOrEmpty(fieldValue.Value))
                {
                    var value = fieldValue.Value.TrimEnd(',');

                    Guid organizationId;
                    if (Guid.TryParse(value, out  organizationId))
                    {
                        selectedOrganization = UserService.GetOrganization(organizationId);
                    }
                }
            }

            return Draw(helper, selectedOrganization, "field" + field.Id + "_" + field.Schema.Id);
        }

        public override MvcHtmlString DrawSearchHtml(HtmlHelper helper, Field field, Core.Search.MetadataCriteriaPair criteria, string name)
        {
            Organization selectedOrganization = null;

            if (!string.IsNullOrEmpty(criteria.Value))
            {
                var value = criteria.Value.TrimEnd(',');

                Guid organizationId;
                if (Guid.TryParse(value, out  organizationId))
                {
                    selectedOrganization = UserService.GetOrganization(organizationId);
                }
            }

            return Draw(helper, selectedOrganization, "value_" + criteria.Order + "_" + name);
        }

        private MvcHtmlString Draw(HtmlHelper helper, Organization selectedOrganization, string name)
        {
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            var script = helper.AddScript(urlhelper.Content("~/Content/Javascript/ListFunctions.js"));
            var popup = CreateHtmlPopup(name, helper, urlhelper, OrganizationType, selectedOrganization);

            var sb = new StringBuilder();
            sb.AppendFormat("{0} {1}", script, popup.ToHtmlString());
            return MvcHtmlString.Create(sb.ToString());
        }

        public override string StoreValue(string userValue)        {            if (string.IsNullOrEmpty(userValue))            {                return string.Empty;            }            userValue = userValue.Trim(',');            if (Guid.TryParse(userValue, out var guidUserValue))
            {
                return guidUserValue.ToString();
            }            var userService = ServiceLocator.Current.GetInstance<IUserService>();            var element = userService.GetOrganization(userValue);            return element != null ? element.Id.ToString() : userValue;        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value,StaticContent content)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            if (helper.ViewData.Model != null && helper.ViewData.Model.GetType().Name == "SearchFormViewModel")
            {
                if (!string.IsNullOrEmpty(value))
                {
                    Guid guid;
                    if (Guid.TryParse(value, out guid))
                    {
                        Organization organization = userService.GetOrganization(guid);

                        if (organization != null)
                        {
                            StringBuilder stringBuilder = new StringBuilder();
                            stringBuilder.Append(string.Format("{0} ({1})", organization.Name, organization.Code));
                            return new MvcHtmlString(stringBuilder.ToString());
                        }
                    }
                }

                return new MvcHtmlString(helper.Resource("Core, None"));
            }

            // En el caso de que el documento tenga un valor de metadato con el id de la organización.
            if (!string.IsNullOrEmpty(value))
            {
                //Tal como esta programado, al usar el popup de organizaciones el valor que se guarda en base de datos es un string
                //con los ids de las organizaciones separados por "," osea "idorg1,idorg2,idorg3". Como en este caso solo se va a
                //seleccionar una unica organización, el valor que se guarda es "idorg,". por tanto debemos eliminar al coma del 
                //valor guardado en la base de datos. 

                //Para eliminar la "," al final del valor guardado usamos trimEnd()
                //ver: http://msdn.microsoft.com/es-es/library/system.string.trimend.aspx
                var clearValue = value.TrimEnd(',');


                // Convierte el valor que esta guardado en un GUID
                Guid organizationId;
                if (Guid.TryParse(clearValue, out  organizationId))
                {
                    var selectedOrganization = this.UserService.GetOrganization(organizationId);

                    if (selectedOrganization != null)
                    {
                        //En el caso que el metadato tenga un valor que represente una organización, creamos un link a esa
                        //organización.

                        //Para crear un link en una aplicación Asp.Net Mvc, se LinkExtensions de HtmlHelper.
                        //ver: http://msdn.microsoft.com/en-us/library/system.web.mvc.html.linkextensions.actionlink.aspx

                        var organizationName = "";
                        if (selectedOrganization.Enabled)
                        {
                            organizationName = selectedOrganization.Name;
                        }
                        else
                        {
                            organizationName = string.Format("{0} (Inactivo)", selectedOrganization.Name);
                        }

                        var organizationLink = helper.ActionLink(organizationName, "Show", "Organizations",
                            new { area = "Network", id = selectedOrganization.Id }, new { });

                        return new MvcHtmlString(organizationLink.ToHtmlString());
                    }
                }
            }

            return new MvcHtmlString(helper.Resource("Core, None"));
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            value = value.TrimEnd(',');
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            Organization org = null;
            Guid gOrg;
            if (Guid.TryParse(value, out gOrg))
            {
                org = this.UserService.GetOrganization(gOrg);
            }
            else
            {
                org = this.UserService.GetOrganization(value); 
            }
            return org == null ? string.Empty : string.Format("{0} ({1})", org.Name, org.Code);
        }

        /// <summary>
        /// Como estamos usando el valor MaxValue, para guardar el valor del tipo de organización, usaremos la este metodo para 
        /// mostrar el valor seleccionado.
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            var sb = new StringBuilder();


            if (!string.IsNullOrEmpty(this.MaxValue) && this.OrganizationType != null)
            {

                sb.AppendFormat("Tipo de organización es: {0}", this.OrganizationType.Name.SingleString);
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        private static MvcHtmlString CreateHtmlPopup(string name, HtmlHelper helper, UrlHelper urlhelper, OrganizationType organizationType, Organization selectedOrganization)
        {
            //Crea la ruta que va abrir el popup.. OJO, en el caso que tengamos seleccionado un tipo de organización se debe pasar ese parametro
            //como al filtro del popup "organizationType".

            var urlPopup = urlhelper.Action("ShowPopupOrganizations", "Organizations",
                                            new
                                            {
                                                area = "Network",
                                                singleResult = true,
                                                organizationType =
                                            organizationType != null ? organizationType.Id : Guid.Empty,
                                                labelName = name
                                            });

            //Llamamos al helper de Abox que crea el popup.
            //Ver:http://soporte.adapting.com/boards/5/topics/220?r=224#message-224

           
            var popup = helper.ModalPopup<Organization, Guid>(name,
                                                             urlPopup,
                                                              helper.Resource("Core, organizations"),
                                                              selectedOrganization != null
                                                                  ? new List<Organization> { selectedOrganization }
                                                                  : new List<Organization>());

            if (selectedOrganization != null && !selectedOrganization.Enabled)
            {
                var popupString = popup.ToString();
                var indexLabel = popupString.IndexOf("</label>");

                if (indexLabel >= 0)
                {
                    popupString = popupString.Insert(indexLabel, " (Inactivo)");
                }

                popup = MvcHtmlString.Create(popupString);
            }

            return popup;
        }

        private Organization GetOrganization(string value)
        {
            var iden = value;

            if (value.EndsWith(","))
            {
                iden = value.Substring(0, value.Length - 1);
            }

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            Guid id;
            Organization org;

            org = Guid.TryParse(iden, out id) ? userService.GetOrganization(id) : userService.GetOrganization(iden);

            return org;
        }

    }

    public class PartnerFieldMap : SubclassMap<OrganizationField>
    {
        public PartnerFieldMap()
        {
            DiscriminatorValue("Organization");
        }

    }
}
