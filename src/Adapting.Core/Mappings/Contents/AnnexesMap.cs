namespace Adapting.Core.Mappings.Contents
{
    using Core.Contents;
    using FluentNHibernate.Mapping;

    public class AnnexesMap : SubclassMap<Annex>
    {
        public AnnexesMap()
        {
            Table("Annexes");

            KeyColumn("annexId");   
        }        
    }
}
