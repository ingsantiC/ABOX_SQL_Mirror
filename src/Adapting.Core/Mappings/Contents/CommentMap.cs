namespace Adapting.Core.Mappings.Contents
{
    using Core.Contents;
    using FluentNHibernate.Mapping;

    public class CommentMap : ClassMap<Comment>
    {
        public CommentMap()
        {
            Table("Comments");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Date).Not.Nullable();
            Map(x => x.Text);
            Map(x => x.Language);
            Map(x => x.Subject);
            Map(x => x.UserName).Not.Nullable();
			Map(x => x.IdAnnex);
            Map(x => x.IsReference);
            Map(x => x.IdReferenced);

            References(x => x.Content).ForeignKey("ContentId");
        }
    }
}
