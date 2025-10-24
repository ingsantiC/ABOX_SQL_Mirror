
namespace Adapting.Document.Domain.Mappings
{
    using Adapting.Core.ImporterLog;
    using Common.Culture;
    using FluentNHibernate.Mapping;
    class ImporterLogMap : ClassMap<ImporterLog>
    {
        public ImporterLogMap()
        {
            Table("ImporterLog");
             Id(x => x.Id).GeneratedBy.GuidComb();
            Map(x => x.ImportId).Length(255).Column("ImportId").Not.Nullable();
            Map(x => x.CodeUser).Length(255).Column("CodeUser").Not.Nullable();
            Map(x => x.DateCreated).Column("DateCreated").Not.Nullable();
            Map(x => x.Year).Column("Year");
            Map(x => x.DateModified).Column("DateModified").Not.Nullable(); 
            Map(x => x.NumeroMin).Column("NumeroMin");
            Map(x => x.NumeroMax).Column("NumeroMax");
            Map(x => x.StateImport).Column("StateImport");
            Map(x => x.Dependency).Column("Dependency").Length(255);
            Map(x => x.Class).Column("Class").Length(2);
            Map(x => x.Solicited).Column("Solicited");
            Map(x => x.Consecutive).Column("Consecutive");
        }
            
    }
}
