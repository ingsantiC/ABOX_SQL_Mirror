namespace Adapting.Network.Providers
{
    using Microsoft.Practices.ServiceLocation;
    using System;
    using System.Web.Security;
    using Core.Membership;

    public static class UserExtensions
    {
        public static MembershipUser ToMembershipUser(this User user, string providerName)
        {
            var lastLogOnDate = user.LastLogOnDate.HasValue ? user.LastLogOnDate.Value : DateTime.MinValue;

            return new MembershipUser(
                providerName,
                user.UserName,
                user.Id,
                user.Email,
                string.Empty,
                string.Empty,
                true,
                user.Enabled,
                user.DateCreated,
                lastLogOnDate,
                lastLogOnDate,
                user.DateModified,
                user.DateCreated);
        }

        public static bool IsUneditableUser(this User user)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            return userService.IsUneditatbleUser(user);
        }

        public static bool IsExcludedLicenseUser(this User user)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            return userService.IsExcludedLicenseUser(user);
        }
    }
}