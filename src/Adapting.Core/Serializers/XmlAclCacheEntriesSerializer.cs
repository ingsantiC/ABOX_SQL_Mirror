namespace Adapting.Core.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Xml.Serialization;
    using Core.Contents;
    using Membership;

    /// <summary>
    /// Representa un conjunto de permisos para importarlos
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlAclCacheEntriesSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("aclcacheentry")]
        public List<XmlAclCacheEntrySerializer> AclCacheEntries { get; set; }
    }
    
    /// <summary>
    /// Representa las propiedades básicas de un permiso para importaciones
    /// </summary>
    [Serializable]
    public class XmlAclCacheEntrySerializer
    {
        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("Role")]
        public string Role { get; set; }

        [XmlElement("View")]
        public bool View { get; set; }

        [XmlElement("Edit")]
        public bool Edit { get; set; }

        [XmlElement("Delete")]
        public bool Delete { get; set; }

        [XmlElement("Inherit")]
        public bool Inherit { get; set; }

        [XmlElement("NoInheritPermissions")]
        public bool NoInheritPermissions { get; set; }

        [XmlElement("ApplyRiskLevel")]
        public string ApplyRiskLevel { get; set; }

        [XmlElement("DateReserved")]
        public string DateReserved { get; set; }

        [XmlElement("RiskLevel")]
        public string RiskLevel { get; set; }

        [XmlElement("Motive")]
        public string Motive { get; set; }

        [XmlElement("ExpiryDate")]
        public string ExpiryDate { get; set; }
        /// <summary>
        /// Obtiene un permiso a partir de las propiedades de la serialización
        /// </summary>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public AclCacheEntry GetAclCacheEntry()
        {
            return new AclCacheEntry()
            {
                ViewPermission = View,
                EditPermission = Edit,
                DeletePermission = Delete,
                Role = new Role() {Code = Role}
            };
        }
    }
}
