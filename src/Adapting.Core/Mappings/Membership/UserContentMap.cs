namespace Adapting.Core.Mappings.Membership
{
    using Core.Membership;
    using FluentNHibernate.Mapping;

    public class UserContentMap : SubclassMap<UserContent>
    {
        public UserContentMap()
        {
            Table("UserContents");
            KeyColumn("userContentId");

            HasOne(x => x.User).PropertyRef(x => x.Content).Cascade.All();
        }
    }
}
