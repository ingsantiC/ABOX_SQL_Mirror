using Adapting.Core.Membership;

namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class CaseFolderElementMap : ClassMap<CaseFolderElement>
    {
        public CaseFolderElementMap()
        {
            Table("CaseFolderElements");

            Id(x => x.Id);

            Map(x => x.Code).Length(255).Not.Nullable().Unique();
            Map(x => x.Name).Length(255).Not.Nullable();
            Map(x => x.Description).Length(255);
            Map(x => x.Mandatory);
            Map(x => x.Position);
            Map(x => x.Cardinality);
            
            References(x => x.Prerequisite);
            References(x => x.DocumentType);
            References(x => x.CaseFolderType);

            HasManyToMany<Role>(x => x.HideRoles).Table("CaseFolderElementHiddenRoles").ForeignKeyConstraintNames("CaseFolderElementId", "roleId");
        }
    }
}
