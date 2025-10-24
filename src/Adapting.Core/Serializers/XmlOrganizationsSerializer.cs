namespace Adapting.Core.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Xml.Serialization;
    using Common.Serializers;
    using Membership;

    /// <summary>
    /// Representa un conjunto de organizaciones para importarlas
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlOrganizationsSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("organization")]
        public List<XmlOrganizationSerializer> Organizations { get; set; }
    }

    /// <summary>
    /// Representa las propiedades básicas de una organización para importaciones
    /// </summary>
    [Serializable]
    public class XmlOrganizationSerializer
    {
        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("NewCode")]
        public string NewCode { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("Description")]
        public string Description { get; set; }

        [XmlElement("Enabled")]
        public bool Enabled { get; set; }

        [XmlElement("Users")]
        public string Users { get; set; }

        [XmlElement("OrganizationGroups")]
        public string OrganizationGroups { get; set; }

        [XmlElement("OrganizationType")]
        public string OrganizationType { get; set; }

        [XmlElement("Parent")]
        public string Parent { get; set; }

        [XmlElement("Metadata")]
        public XmlMetadataSerializer Metadata { get; set; }

        /// <summary>
        /// Gets or sets TrdVersion.
        /// </summary>
        [XmlElement("TrdVersion", IsNullable = true)]
        public string TrdVersion { get; set; }


        /// <summary>
        /// Gets or sets AllowEditTrd .
        /// </summary>
        [XmlElement("AllowEditTrd", IsNullable = true)]
        public string AllowEditTrd { get; set; }



        /// <summary>
        /// Obtiene un usuario a partir de las propiedades de la serialización
        /// </summary>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public Organization GetOrganization()
        {
            
            return new Organization()
            {
                DateCreated = DateTime.Now,
                Name = Name,
                Code = Code,
                Description = Description,                
                Enabled = Enabled,
                Roles = new List<Role>(),
                Users = new List<User>(),
                OrganizationGroups = new List<OrganizationGroup>(),
                Content = new OrganizationContent() { Code = Code + "_content" }
        };
        }
    }
}
