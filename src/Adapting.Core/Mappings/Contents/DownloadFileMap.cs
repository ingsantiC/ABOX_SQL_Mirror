namespace Adapting.Core.Mappings.Contents
{
    using Common.Culture;
    using Core.Contents;
    using FluentNHibernate.Mapping;

    public class DownloadFileMap : SubclassMap<DownloadFile>
    {
        public DownloadFileMap()
        {
            Table("Downloads");

            KeyColumn("downloadId");


            Map(x => x.Alt).CustomType(typeof(CultureStringUserType)).Column("Alt");
            Map(x => x.Title).CustomType(typeof(CultureStringUserType)).Column("Title");
            Map(x => x.FileType).CustomType<DownloadFileType>().Column("Filetype");

        }
    }
}
