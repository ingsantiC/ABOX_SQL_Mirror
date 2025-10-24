namespace Adapting.Core.Mappings.Forms
{
    using Common.Culture;
    using Core.Forms;
    using FluentNHibernate.Mapping;

    public class FormMap : ClassMap<Form>
    {

        public FormMap()
        {
            Table("Forms");

            Id(x => x.Id);

            Map(x => x.Name).CustomType(typeof(CultureStringUserType)).Column("Name");
            Map(x => x.Code).Not.Nullable().Length(255);
            Map(x => x.Description).CustomType(typeof(CultureStringUserType)).Column("Description");
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.IsProtected).Not.Nullable();

            References(x => x.FormActionFile).Column("FormActionFile").Cascade.Delete();
           
            HasMany(x => x.FormFields).Table("FormFields").KeyColumn("formId").Not.Inverse();


        }
    }
}
