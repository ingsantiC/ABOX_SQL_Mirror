namespace Adapting.Core.Mappings.Forms
{
    using Common.Culture;
    using Core.Forms;
    using FluentNHibernate.Mapping;

    public class FormFieldMap : ClassMap<FormField>
    {
        public FormFieldMap()
        {
            Table("FormFields");

            Id(x => x.Id);

            Map(x => x.Name).CustomType(typeof(CultureStringUserType)).Column("Name");
            Map(x => x.Code).Not.Nullable().Length(255);
            Map(x => x.Description).CustomType(typeof(CultureStringUserType)).Column("Description");
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.Type);
            Map(x => x.Value).Column("Value");
            Map(x => x.Position);
            Map(x => x.Compulsory);
            Map(x => x.MaxValue);
            Map(x => x.MinValue);

            References(x => x.Form).Column("formId");

        }

    }
}
