namespace Adapting.Document.Domain.Mappings
{
    using Common.NH;
    using FluentNHibernate.Mapping;
    using Core.Metadata;
    
    class RequestFormFieldMap : ClassMap<RequestFormField>
    {
        public RequestFormFieldMap()
        {
            Table("RequestFormField");

            Id(x => x.Id);
            Map(x => x.Name).Length(255);
            Map(x => x.Type).Length(255);

            Map(x => x.Position);
            Map(x => x.IsDeveloped).Not.Nullable().Default("0");
            Map(x => x.IsRequired).Not.Nullable().Default("0");
            Map(x => x.HtmlText).WithMaxLength();
            Map(x => x.HtmlCode).WithMaxLength();

            References(x => x.RequestForm);


            HasManyToMany(x => x.DocTypeFieldCode).Table("RequestFormEntTypeField").AsEntityMap("EntityTypeId", "FieldId").ForeignKeyConstraintNames("FK_ReqFormField_ReqForm", "FK_ReqFormField_Field");
        }
    }
}
