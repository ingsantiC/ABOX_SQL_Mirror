namespace Adapting.Document.Domain.Mappings
{

    using FluentNHibernate.Mapping;
    
    class RequestFormMap : ClassMap<RequestForm>
    {
        public RequestFormMap()
        {
            Table("RequestForm");

            Id(x => x.Id);

            Map(x => x.DateCreated).CustomType("timestamp").Not.Nullable();
            Map(x => x.DateModified).Not.Nullable();
            Map(x => x.Name).Length(255);

            Map(x => x.Code).Length(70).Not.Nullable();

            References(x => x.DefaultUser).Not.LazyLoad().Column("UserId");
            References(x => x.Template).Not.LazyLoad().Column("TemplateId");

            HasMany(x => x.Fields).Cascade.All();
            HasManyToMany(x => x.DocTypes).Table("RequestFormEntityType").ForeignKeyConstraintNames("FK_ReqForm_ReqForm", "FK_ReqForm_EntityType");
        }
    }
}
