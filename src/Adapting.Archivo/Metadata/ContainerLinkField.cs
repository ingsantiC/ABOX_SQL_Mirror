using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Attributes;
using Adapting.Core.Contents;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Extensions;
using Adapting.Document.Helpers;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Metadata
{
    [FieldImpl("ContainerLink", Description = "Campo que carga todas los container de tipo X")]
    public class ContainerLinkField : Field
    {
        public override string Type
        {
            get { return "ContainerLink"; }
        }

        public virtual IArchivoService ArchiveService
        {
            get { return ServiceLocator.Current.GetInstance<IArchivoService>(); }
        }

        public virtual ContainerType ContainerType
        {
            get
            {
                if (Guid.TryParse(this.MaxValue, out Guid id))
                {
                    var containerType = this.ArchiveService.GetContainerType(id);
                    return containerType;
                }
                return null;
            }
        }

        public static IList<EntityTypeBase> ContainerTypes
        {
            get
            {
                var archiveService = ServiceLocator.Current.GetInstance<IArchivoService>();
                var alltypes = archiveService.FindAllContainerTypes().Where(x => !x.Code.Equals("RootContainerType"));
                var list = new List<EntityTypeBase>();
                foreach (var tp in alltypes.ToList())
                {
                    list.Add(tp);
                }
                return list;
            }
        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            var sb = new StringBuilder();
            if (!string.IsNullOrEmpty(this.MaxValue) && this.ContainerType != null)
            {
                sb.AppendFormat("Tipo de contenedor es: {0}", this.ContainerType.Name.SingleString);
            }
            return MvcHtmlString.Create(sb.ToString());
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var result = new Dictionary<string, string>();
            var hasDefault = false;
            Guid.TryParse(this.DefaultValue.TrimEnd(','), out Guid defaulValue);
            if (defaulValue != Guid.Empty)
            {
                hasDefault = true;
            }

            if (hasDefault)
            {
                var container = this.ArchiveService.GetContainer(defaulValue);
                if (container == null)
                {
                    result.Add("DefaultValue", "El contenedor no existe en la base de datos");

                    return result;
                }

                if (this.ContainerType != null)
                {
                    if (!container.EntityType.IsEqualsOrIsChildType(this.ContainerType))
                    {
                        result.Add("DefaultValue",
                              string.Format(
                                  "El contenedor seleccionado no es del tipo {0}, del cual debe ser este metadato",
                                  this.ContainerType.Name.SingleString));
                    }
                }
            }
            return result;
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "El campo es obligatorio";
            }

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }

            Container container;
            if (Guid.TryParse(attemptedValue, out Guid containerId))
            {
                container = this.ArchiveService.GetContainer(containerId);
            }
            else
            {
                container = this.ArchiveService.GetContainer(attemptedValue);
            }

            if (this.Compulsory && container == null)
            {
                return "El container no existe en la base de datos";
            }
            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new ContainerLinkField();
            return this.CloneValues(copy);
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var clearValue = value.TrimEnd(',');
                Container container;
                if (Guid.TryParse(clearValue, out Guid containerId))
                {
                    container = this.ArchiveService.GetContainer(containerId);
                }
                else
                {
                    container = this.ArchiveService.GetContainer(clearValue);
                }
                if (container != null)
                {
                    return string.Format("{0}({1})", container.Name, container.Code); ;
                }
            }
            return helper.Resource("Core, None");
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
            // En el caso de que el documento tenga un valor de metadato con el id del folder.
            if (!string.IsNullOrEmpty(value))
            {
                var clearValue = value.TrimEnd(',');
                Container selectedContainer;
                if (Guid.TryParse(clearValue, out Guid containerId))
                {
                    selectedContainer = this.ArchiveService.GetContainer(containerId);
                }
                else
                {
                    selectedContainer = this.ArchiveService.GetContainer(clearValue);
                }

                if (selectedContainer != null)
                {
                        //En el caso que el metadato tenga un valor que represente un folder, creamos un link a esa
                        //folder.

                          var    containerLink = helper.ActionLink(selectedContainer.Code+"-"+selectedContainer.Name, "Show", "Containers",
                                            new { area = "Archivo", id = selectedContainer.Code}, new { });
                        return containerLink;
                }
            }

            return new MvcHtmlString(helper.Resource("Core, None"));

        }
        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            Container selectedContainer = null;
            // Evalua si el documento tiene un valor en el metadato
            if (fieldValue != null)
            {
                // En el caso de que el documento tenga un valor de metadato con el id del folder.
                if (!string.IsNullOrEmpty(fieldValue.Value))
                {
                    // Convierte el valor que esta guardado en un GUID
                    if (Guid.TryParse(fieldValue.Value, out Guid containerId))
                    {
                        //Busco en Abox el folder con ese id.
                        selectedContainer = this.ArchiveService.GetContainer(containerId);
                    }
                    else
                    {
                        selectedContainer = this.ArchiveService.GetContainer(fieldValue.Value);
                    }
                }
            }
            // Contiene metodos para construir urls en aplicaciones Asp.Net MVC
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            //Llamamos al helper de Abox que crea el popup.
            var popup = CreateHtmlPopup("field" + field.Id + "_" + field.Schema.Id, this.DefaultValue, helper, urlhelper,selectedContainer);
            var image = helper.FolderImage("caja_cerrada.png");
            return MvcHtmlString.Create(image.ToHtmlString() + " " + popup.ToHtmlString());
        }
        /// <summary>
        ///  Método para crear el Popup del folder en el momento de definir el metadato
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="url"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static MvcHtmlString DefaultValuePopup(HtmlHelper helper, UrlHelper url, string defaultValue)
        {
            var popup = CreateHtmlPopup("ContainerLinkDefaultValue", defaultValue, helper, url, null);
            var image = helper.FolderImage("caja_cerrada.png");
            return MvcHtmlString.Create(image.ToHtmlString() + " " + popup.ToHtmlString());
        }
        private static MvcHtmlString CreateHtmlPopup(string name, string containerDefaultValue, HtmlHelper helper, UrlHelper url, Container selectedContainer)
        {
            var archiveService = ServiceLocator.Current.GetInstance<IArchivoService>();
            if (!string.IsNullOrEmpty(containerDefaultValue))
            {
                if (selectedContainer == null)
                {
                    if (Guid.TryParse(containerDefaultValue, out Guid containerId))
                    {
                        selectedContainer = archiveService.GetContainer(containerId);
                    }
                    else
                    {
                        selectedContainer = archiveService.GetContainer(containerDefaultValue);
                    }
                }

            }
            var urlPopup = url.Action("ShowPopupContainerSelection", "Containers",
                                          new
                                          {
                                              area = "Archivo",
                                              containerLink=true,
                                              labelName=name
                                          });
            var popup = helper.ModalPopupWithUniqueResult<Container, Guid>(name,
                                                             urlPopup,
                                                              "Selección de container",
                                                              selectedContainer, "400", "400");
            return MvcHtmlString.Create(popup.ToHtmlString());
        }
    }
}
