namespace Adapting.Core.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Xml.Serialization;
    using Common.Serializers;
    using Common.Util;
    using Membership;

    /// <summary>
    /// Representa las propiedades básicas de un usuario para importaciones
    /// </summary>
    [Serializable]
    public class XmlUserSerializer
    {
        [XmlElement("UserName")]
        public string UserName { get; set; }

        [XmlElement("Email", IsNullable = true)]
        public string Email { get; set; }

        [XmlElement("FirstName", IsNullable = true)]
        public string FirstName { get; set; }

        [XmlElement("LastName", IsNullable = true)]
        public string LastName { get; set; }

        [XmlElement("Enabled")]
        public bool Enabled { get; set; }

        [XmlElement("LogOnExpirationDate", IsNullable = true)]
        public string LogOnExpirationDate { get; set; }

        [XmlElement("ExpirationIntervalNumber", IsNullable = true)]
        public virtual string ExpirationIntervalNumber { get; set; }

        [XmlElement("ExpirationOption", IsNullable = true)]
        public virtual string ExpirationOption { get; set; }

        [XmlElement("DeactivationDate", IsNullable = true)]
        public string DeactivationDate { get; set; }

        [XmlElement("MembershipProviders", IsNullable = true)]
        public string MembershipProviders { get; set; }

        [XmlElement("DefaultLanguage")]
        public string DefaultLanguage { get; set; }

        [XmlElement("AllowMailing")]
        public bool AllowMailing { get; set; }

        [XmlElement("AllowInfoToUser")]
        public bool AllowInfoToUser { get; set; }

        [XmlElement("Organizations")]
        public string Organizations { get; set; }

        [XmlElement("Roles")]
        public string Roles { get; set; }

        [XmlElement("UserGroups")]
        public string UserGroups { get; set; }

        [XmlElement("UserType")]
        public string UserType { get; set; }

        public string Password { get; set; }

        [XmlElement("Metadata")]
        public XmlMetadataSerializer Metadata { get; set; }

        /// <summary>
        /// Obtiene un usuario a partir de las propiedades de la serialización
        /// </summary>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public User GetUser()
        {
            var salt = PasswordHelper.CreateSalt(8);
            this.Password = PasswordHelper.GenerateNewPassword();

            return new User()
                       {
                           AllowMailing = AllowMailing,
                           AllowInfoToUser = AllowInfoToUser,
                           DateCreated = DateTime.Now,
                           UserName = UserName,
                           FirstName = FirstName,
                           LastName = LastName,
                           Email = Email,
                           Enabled = Enabled,
                           DefaultLanguage = DefaultLanguage,
                           Salt = salt,
                           Password = PasswordHelper.CreatePasswordHash(Password, salt),                           
                           Roles = new List<Role>(),
                           Organizations = new List<Organization>(),
                           UserGroups = new List<UserGroup>(),
                           Content = new UserContent(){Code = UserName + "_content"}
                       };
        }
    }
}
