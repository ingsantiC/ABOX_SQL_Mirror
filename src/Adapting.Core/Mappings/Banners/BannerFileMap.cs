namespace Adapting.Core.Mappings.Banners
{
    using Common.Culture;
    using Core.Banners;
    using FluentNHibernate.Mapping;

    public class BannerFileMap : ClassMap<BannerFile>
    {

        public BannerFileMap()
        {

            Table("BannerFiles");
            Id(x => x.Id);
            Map(x => x.Name).Not.Nullable();
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            References(x => x.DownloadFile).Column("fileId").Fetch.Join();
            References(x => x.Banner).Column("BannerId");
            Map(x => x.Title).CustomType(typeof(CultureStringUserType)).Column("Title");
            Map(x => x.Description).CustomType(typeof(CultureStringUserType)).Column("Description");
            Map(x => x.Link);
            Map(x => x.NewWindow);
        }
    }
}
