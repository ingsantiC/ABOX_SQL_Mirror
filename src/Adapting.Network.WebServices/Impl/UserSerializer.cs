namespace Adapting.Network.WebServices.Impl
{    
        using System;
        using System.Collections.Generic;
        using System.Linq;
        using System.Xml.Serialization;
        using Core.Membership;


        [Serializable]
        [XmlRoot("users")]
        public class UserSerializerList
        {
            [XmlElement("user")]
            public List<UserSerializer> Users { get; set; }

            public static UserSerializerList BuildFromUserList(IQueryable<User> users)
            {
                var list = new UserSerializerList
                {
                    Users = new List<UserSerializer>()
                };

                foreach (var user in users)
                {
                    if (user != null)
                    {
                        list.Users.Add(UserSerializer.BuildFromUser(user));
                    }
                }

                return list.Users.Count == 0 ? null : list;
            }
        }

        [Serializable]
        public class UserSerializer
        {
            [XmlElement("username")]
            public string UserName { get; set; }

            [XmlElement("fullname")]
            public string FullName { get; set; }

            [XmlElement("userType")]
            public string UserType { get; set; }

            [XmlArray("roles")]
            [XmlArrayItem("role")]
            public List<UserRoleSerializer> Roles { get; set; }

            public static UserSerializer BuildFromUser(User user)
            {
                if (user == null)
                {
                    return null;
                }

                var roles = (from role in user.Roles where role != null select UserRoleSerializer.BuildFromRole(role)).ToList();

                return new UserSerializer()
                {
                    UserName = user.UserName,
                    FullName = user.FullName,
                    UserType = user.UserType != null ? user.UserType.Code : string.Empty,
                    Roles = roles
                };
            }
        }

        [Serializable]
        public class UserRoleSerializer
        {
            [XmlElement("code")]
            public string Code { get; set; }

            public static UserRoleSerializer BuildFromRole(Role role)
             {
                 if (role == null)
                 {
                     return null;
                 }

                 return new UserRoleSerializer()
                            {
                                Code = role.Code
                            };
             }
        }

}
