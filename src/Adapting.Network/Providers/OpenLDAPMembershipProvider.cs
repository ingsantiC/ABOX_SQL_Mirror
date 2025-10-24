using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Security;
using Adapting.Core.Membership;
using System.DirectoryServices.Protocols;
using System.Security.Cryptography.X509Certificates;

namespace Adapting.Network.Providers
{
    class OpenLDAPMembershipProvider : System.Web.Security.MembershipProvider
    {
        public override void Initialize(string name, System.Collections.Specialized.NameValueCollection config)
        {
            var propMaxInvalidPasswordAttempts = config["maxInvalidPasswordAttempts"];
            if (!string.IsNullOrEmpty(propMaxInvalidPasswordAttempts) && int.TryParse(propMaxInvalidPasswordAttempts, out int intPropMaxInvalidPasswordAttempts))
            {
                _MaxInvalidPasswordAttempts = intPropMaxInvalidPasswordAttempts;
            }

            var propConnectionString = config["connectionString"];

            if (!string.IsNullOrEmpty(propConnectionString))
            {
                ConnectionString = propConnectionString;
            }

           
            base.Initialize(name, config);
        }
        private int _MaxInvalidPasswordAttempts { get; set; }
        public override int MaxInvalidPasswordAttempts
        {
            get => _MaxInvalidPasswordAttempts;
        }
        public string ConnectionString { get; set; }
        public override bool EnablePasswordRetrieval => throw new NotImplementedException();

        public override bool EnablePasswordReset => throw new NotImplementedException();

        public override bool RequiresQuestionAndAnswer => throw new NotImplementedException();

        public override string ApplicationName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

      

        public override int PasswordAttemptWindow => throw new NotImplementedException();

        public override bool RequiresUniqueEmail => throw new NotImplementedException();

        public override MembershipPasswordFormat PasswordFormat => throw new NotImplementedException();

        public override int MinRequiredPasswordLength => throw new NotImplementedException();

        public override int MinRequiredNonAlphanumericCharacters => throw new NotImplementedException();

        public override string PasswordStrengthRegularExpression => throw new NotImplementedException();

        public override bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            throw new NotImplementedException();
        }

        public override bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer)
        {
            throw new NotImplementedException();
        }

        public override MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey, out MembershipCreateStatus status)
        {
            throw new NotImplementedException();
        }

        public override bool DeleteUser(string username, bool deleteAllRelatedData)
        {
            throw new NotImplementedException();
        }

        public override MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
        {
            throw new NotImplementedException();
        }

        public override MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
        {
            throw new NotImplementedException();
        }

        public override MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
        {
            throw new NotImplementedException();
        }

        public override int GetNumberOfUsersOnline()
        {
            throw new NotImplementedException();
        }

        public override string GetPassword(string username, string answer)
        {
            throw new NotImplementedException();
        }

        public override MembershipUser GetUser(object providerUserKey, bool userIsOnline)
        {
            throw new NotImplementedException();
        }

        public override MembershipUser GetUser(string username, bool userIsOnline)
        {
            throw new NotImplementedException();
        }

        public override string GetUserNameByEmail(string email)
        {
            throw new NotImplementedException();
        }

        public override string ResetPassword(string username, string answer)
        {
            throw new NotImplementedException();
        }

        public override bool UnlockUser(string userName)
        {
            throw new NotImplementedException();
        }

        public override void UpdateUser(MembershipUser user)
        {
            throw new NotImplementedException();
        }

        public override bool ValidateUser(string username, string password)
        {
           
            var customBuilder = new OpenLDAPConnectionStringBuilder(this.ConnectionString);

            if (!customBuilder.IsValid())
            {
                return false;
            }
            bool Validado = false;
            bool.TryParse(customBuilder.fullyQualifiedDnsHostName, out bool fullyQualifiedDnsHostName);
            bool.TryParse(customBuilder.connectionless, out bool connectionless);
            LdapConnection ldapConnection = new LdapConnection(new LdapDirectoryIdentifier(customBuilder.URL,fullyQualifiedDnsHostName,connectionless));
            ldapConnection.SessionOptions.SecureSocketLayer = true;
            ldapConnection.SessionOptions.VerifyServerCertificate = new VerifyServerCertificateCallback(ServerCallback);
            ldapConnection.AuthType = AuthType.Negotiate;
            System.Net.NetworkCredential nc = new System.Net.NetworkCredential("uid=" + username + ","+customBuilder.DOMAIN+"", password);
            try
            {

                ldapConnection.AuthType = AuthType.Basic;
                ldapConnection.Credential = nc;
                ldapConnection.Timeout = new TimeSpan(0, 0, 60);
                ldapConnection.SessionOptions.ProtocolVersion = 3;
                ldapConnection.AutoBind = false;
                ldapConnection.Bind(nc);
                Validado = true;
            }
            catch (Exception)
            {
                ldapConnection.Dispose();
                Validado = false;
            }
            return Validado;
        }
        static private bool ServerCallback(LdapConnection connection, X509Certificate certificate)
        {
            return true;
        }


    }
}
