namespace Adapting.Core.Mappings.Membership
{
    using Core.Membership;
    using FluentNHibernate.Mapping;

    public class UserMap : ClassMap<User>
    {
        public UserMap()
        {
            Cache.NonStrictReadWrite().Region("Core");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.FirstName).Not.Nullable().Length(255);
            Map(x => x.LastName).Length(255);
            Map(x => x.UserName).Not.Nullable().Length(50).Unique();
            Map(x => x.Password).Not.Nullable().Length(28);
            Map(x => x.Salt).Not.Nullable().Length(12);
            Map(x => x.Email).Not.Nullable().Length(255);
            Map(x => x.Photo);
            Map(x => x.DefaultLanguage).Length(5);
            Map(x => x.Hidden).Not.Nullable();
            Map(x => x.Enabled).Not.Nullable();
            Map(x => x.DateCreated).Not.Nullable();
            Map(x => x.DateModified).Not.Nullable();
            Map(x => x.LastLogOnDate);
            Map(x => x.LogOnExpirationDate);
            Map(x => x.ExpirationOption);
            Map(x => x.ExpirationIntervalNumber);
            Map(x => x.DeactivationDate);
            Map(x => x.FullName);
            Map(x => x.AllowMailing);
            Map(x => x.IsProtected).Not.Nullable();
            Map(x => x.EulaConfirmedIdLog).Nullable();
            Map(x => x.MembershipProviders);
            Map(x => x.Totp).Length(20);
            Map(x => x.TotpTimeStamp);

            Map(x => x.FailedLoginAttempt);
            Map(x => x.LastLoginAttempt);

            References(x => x.UserType);

            HasManyToMany(x => x.Roles).Table("RolesUsers").ParentKeyColumn("userId").ChildKeyColumn("roleId");
            HasManyToMany(x => x.Organizations).Table("UsersOrganizations").ParentKeyColumn("userId").ChildKeyColumn("organizationId").Not.Inverse();
            HasManyToMany(x => x.UserGroups).Table("UsersUserGroups").Not.Inverse().ChildKeyColumn("groupId").ParentKeyColumn("userId");
            HasManyToMany(x => x.FilesDownloaded).Table("FileUsersDownloaded").Inverse();

            References(x => x.Content).Unique().Cascade.All();
        }
    }
}
