namespace Adapting.Network.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Core.Membership;

    [XmlRoot("roles")]
    public class RoleSerializerList
    {
        [XmlElement("role")]
        public List<RoleSerializer> Roles { get; set; }

        public static RoleSerializerList BuildFromRoleList(IEnumerable<Role> roles)
        {
            var list = new RoleSerializerList
            {
                Roles = new List<RoleSerializer>()
            };

            foreach (var role in roles)
            {
                if (role != null)
                {
                    list.Roles.Add(RoleSerializer.BuildFromRole(role));
                }
            }

            return list.Roles.Count == 0 ? null : list;
        }
    }

    [Serializable]
    public class RoleSerializer
    {
        [XmlElement("code")]
        public string Code { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("entity")]
        public string Entity { get; set; }

        public static RoleSerializer BuildFromRole(Role role)
        {
            if (role == null)
            {
                return null;
            }

            var entity = "role";

            if (role.Hidden && role.Code.StartsWith("u"))
            {
                entity = "user";
            }

            if (role.Hidden && role.Code.StartsWith("o"))
            {
                entity = "organization";
            }

            return new RoleSerializer()
            {
                Code = role.Code,
                Name = role.Name,
                Entity = entity
            };
        }
    }
}
