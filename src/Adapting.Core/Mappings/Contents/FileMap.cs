namespace Adapting.Core.Mappings.Contents
{
    using Core.Contents;
    using FluentNHibernate.Mapping;

    public class FileMap : SubclassMap<File>
    {
        public FileMap()
        {
            Table("FileContents");
            KeyColumn("contentId");

            Map(x => x.Name).Length(255).Not.Nullable();
            Map(x => x.Code).Length(255);
            Map(x => x.Description);
            Map(x => x.MimeType).Length(255).Not.Nullable();
            Map(x => x.Hash).Length(255);
            Map(x => x.RepositoryName).Length(255).Not.Nullable();
            Map(x => x.Size);
            Map(x => x.Path).Length(255);
            Map(x => x.AuthorName).Length(255);
            Map(x => x.NumberOfPages).Nullable();
            Map(x => x.IsAnnexRemoved);
            Map(x => x.Position);


            HasManyToMany(x => x.DownloadedUsers).Table("FileUsersDownloaded").ParentKeyColumn("contentId").ChildKeyColumn("userId").Not.Inverse();
        }
    }
}
