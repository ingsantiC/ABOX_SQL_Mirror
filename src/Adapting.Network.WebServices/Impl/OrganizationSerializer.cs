namespace Adapting.Network.WebServices.Impl
{
    using System;
    using System.Collections.Generic;    
    using System.Xml.Serialization;
    using Core.Membership;

    [Serializable]
    [XmlRoot("organizations")]
    public class OrganizationSerializerList
    {
        [XmlElement("organization")]
        public List<OrganizationSerializer> Organizations { get; set; }

        public static OrganizationSerializerList BuildFromOrganizationList(IList<Organization> organizations)
        {
            var list = new OrganizationSerializerList
            {
                Organizations = new List<OrganizationSerializer>()
            };

            foreach (var organization in organizations)
            {
                if (organization != null)
                {
                    list.Organizations.Add(OrganizationSerializer.BuildFromOrganization(organization));
                }
            }

            return list.Organizations.Count == 0 ? null : list;
        }
    }

    [Serializable]
    public class OrganizationSerializer
    {
        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("code")]
        public string Code { get; set; }

        [XmlElement("organizationType")]
        public string OrganizationType { get; set; }

        [XmlElement("parentCode")]
        public string ParentCode { get; set; }

        public static OrganizationSerializer BuildFromOrganization(Organization organization)
        {
            if (organization == null)
            {
                return null;
            }

            var parentCode = organization.Parent != null ? organization.Parent.Code : string.Empty;

            return new OrganizationSerializer()
            {
                Name = organization.Name,
                Code = organization.Code,
                ParentCode = parentCode,
                OrganizationType = organization.OrganizationType != null ? organization.OrganizationType.Code : string.Empty
            };
        }
    }
}
