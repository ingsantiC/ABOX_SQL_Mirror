using System;
using System.Collections.Generic;
using System.Threading;
using System.Xml.Serialization;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Common.Culture;
using Adapting.Common.Serializers;
using Adapting.Core.Membership;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Serializers
{
    /// <summary>
    /// Representa un conjunto de contenedores para importarlos
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlContainersSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("container")]
        public List<XmlContainerSerializer> Containers { get; set; }
    }

    [Serializable]
    public class XmlContainerSerializer
    {
        private IUserService UserService;
        private IArchivoService archivoService;
        
        /// <summary>
        /// Gets or sets Code.
        /// </summary>
        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("NewCode")]
        public string NewCode { get; set; }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlElement("Name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets Signatura Topografica.
        /// </summary>
        [XmlElement("SignaturaTopografica")]
        public string SignaturaTopografica { get; set; }

        /// <summary>
        /// Gets or sets Description.
        /// </summary>
        [XmlElement("Description", IsNullable = true)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets containerType.
        /// </summary>
        [XmlElement("EntityType")]
        public string ContainerType { get; set; }

        /// <summary>
        /// Gets or sets Parentcontainer.
        /// </summary>
        [XmlElement("ParentContainer")]
        public string ParentContainer { get; set; }

        /// <summary>
        /// Gets or sets capacidadContenedores.
        /// </summary>
        [XmlElement("capacidadContenedores")]
        public string CapacidadContenedores { get; set; }

        /// <summary>
        /// Gets or sets PorcetajeUso.
        /// </summary>
        [XmlElement("PorcetajeUso")]
        public string PorcetajeUso { get; set; }

        /// <summary>
        /// Gets or sets Organization.
        /// </summary>
        [XmlElement("Organization")]
        public string Organization { get; set; }

        /// <summary>
        /// Gets or sets MetaTitle.
        /// </summary>
        [XmlElement("MetaTitle")]
        public string MetaTitle { get; set; }

        /// <summary>
        /// Gets or sets MetaDescription.
        /// </summary>
        [XmlElement("MetaDescription")]
        public string MetaDescription { get; set; }

        /// <summary>
        /// Gets or sets MetaKeyWords.
        /// </summary>
        [XmlElement("MetaKeyWords")]
        public string MetaKeyWords { get; set; }

        /// <summary>
        /// Gets or sets Metadata.
        /// </summary>
        [XmlElement("Metadata")]
        public XmlMetadataSerializer Metadata { get; set; }

        /// <summary>
        /// Gets or sets CapacityMax.
        /// </summary>
        [XmlElement("Capacity")]
        public string Capacity { get; set; }

        /// <summary>
        /// Gets or sets TypeBox.
        /// </summary>
        [XmlElement("TypeBox")]
        public string TypeBox { get; set; }


        /// <summary>
        /// Obtiene un contenedor a partir de las propiedades de la serialización
        /// </summary>
        /// <returns>A container</returns>        
        public Container GetContainer()
        {
            archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            UserService = ServiceLocator.Current.GetInstance<IUserService>();

            return new Container
            {
                Code = this.Code,
                Description = this.Description,
                Name = this.Name,
                EntityType = archivoService.GetContainerType(this.ContainerType),
                Title = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Name),
                SignaturaTopografica = this.SignaturaTopografica,
                PorcetajeUso = Convert.ToDouble(this.PorcetajeUso),
                capacidadContenedores = Convert.ToInt32(this.CapacidadContenedores),
                Organizations = UserService.GetOrganization(this.Organization),
                Parent = archivoService.GetContainer(this.ParentContainer),
                ParentContainer = archivoService.GetContainer(this.ParentContainer),
                
            };
        }
    }    
}
