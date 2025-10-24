namespace Adapting.Core.Serializers
{
    using Adapting.Common.Serializers;
    using Adapting.Core.Membership;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Xml.Serialization;

    /// <summary>
    /// Representa un conjunto de usuarios para importarlos
    /// </summary>
    [Serializable]
    //[XmlRoot("xml")]
    public class XmlBaseContactSerializer
    {
        [XmlElement("IdType")]
        public string IdType { get; set; }

        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("LastName")]
        public string LastName { get; set; }

        [XmlElement("Address")]
        public string Address { get; set; }

        [XmlElement("Email")]
        public string Email { get; set; }

        [XmlElement("ExternalId", IsNullable = true)]
        public string ExternalId { get; set; }

        [XmlElement("Country")]
        public string Country { get; set; }

        [XmlElement("Department")]
        public string Department { get; set; }

        [XmlElement("Municipality")]
        public string Municipality { get; set; }

        [XmlElement("Enabled")]
        public bool Enabled { get; set; }

        [XmlElement("Phone", IsNullable = true)]
        public string Phone { get; set; }

        [XmlElement("CellPhone", IsNullable = true)]
        public string CellPhone { get; set; }

        [XmlElement("SenderName", IsNullable = true)]
        public string SenderName { get; set; }

        [XmlElement("Type")]
        public string Type { get; set; }

        [XmlElement("ExclusiveData")]
        public XmlExclusiveDataSerializer ExclusiveData { get; set; }

        /// <summary>
        /// Obtiene un usuario a partir de las propiedades de la serialización
        /// </summary>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public BaseContact GetBaseContact()
        {
            return new BaseContact()
            {
                Type = Type,
                DateCreated = DateTime.Now,
                Code = Code,
                Name = Name,
                LastName = LastName,
                Email = Email,
                Enabled = Enabled,
                Address = Address,
                //ExternalId = ExternalId,
                Country = Country,
                Department = Department,
                Municipality = Municipality,
                Phone = Phone,
                CellPhone = CellPhone,
                SenderName = SenderName,
                IdType = IdType
            };
        }
    }
}
