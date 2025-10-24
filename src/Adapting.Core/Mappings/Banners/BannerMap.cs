namespace Adapting.Core.Mappings.Banners
{
    using Common.Culture;
    using Core.Banners;
    using FluentNHibernate.Mapping;

    public class BannerMap : ClassMap<Banner>
    {
        public BannerMap()
        {
            Id(x => x.Id);

            Map(x => x.Name).Not.Nullable();
            Map(x => x.DateCreated);
            Map(x => x.DateModified);

            Map(x => x.Code).Length(70).Not.Nullable();
            Map(x => x.Title).CustomType(typeof(CultureStringUserType)).Column("Title");

            HasMany(x => x.Files).Cascade.DeleteOrphan();
        }
    }
}
