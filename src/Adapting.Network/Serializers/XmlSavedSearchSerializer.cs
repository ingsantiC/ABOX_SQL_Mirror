namespace Adapting.Core.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Xml.Serialization;
    using Membership;
    using Search;

    [Serializable]
    [XmlRoot("xml")]
    public class XmlSavedSearchsSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("savedsearch")]
        public List<XmlSavedSearchSerializer> SavedSearchs { get; set; }
    }

    /// <summary>
    /// Representa las propiedades de un informe para importaciones
    /// </summary>
    [Serializable]
    public class XmlSavedSearchSerializer
    {
        [XmlElement("Id")]
        public string Id { get; set; }

        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("DateCreated")]
        public string DateCreated { get; set; }

        [XmlElement("DateModified")]
        public string DateModified { get; set; }

        [XmlElement("ModuleName")]
        public string ModuleName { get; set; }

        [XmlElement("EntityName")]
        public string EntityName { get; set; }

        [XmlElement("Operator")]
        public string Operator { get; set; }

        [XmlElement("SearchUrl")]
        public string SearchUrl { get; set; }

        [XmlElement("User")]
        public string UserId { get; set; }

        [XmlElement("SavedSearchCategory")]
        public string SavedSearchCategoryId { get; set; }

        [XmlElement("ViewRoles")]
        public string ViewRoles { get; set; }

        [XmlElement("EditRoles")]
        public string EditRoles { get; set; }


        /// <summary>
        /// Obtiene una entrada de menu a partir de las propiedades de la serialización
        /// </summary>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public SavedSearch GetNewSavedSearch()
        {
            return new SavedSearch()
            {
                Code = Code,
                EditRoles = new List<Role>(),
                ViewRoles = new List<Role>(),
                Name = Name,
                EntityName = EntityName,
                ModuleName = ModuleName,
                Operator = Operator,
                SearchUrl = SearchUrl
            };
        }
    }
}
