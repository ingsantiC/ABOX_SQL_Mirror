namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class TrdVersionMap : ClassMap<TrdVersion>
    {
        public TrdVersionMap()
        {
            Table("TrdVersions");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Name).Column("Name");            
            Map(x => x.Description);
            Map(x => x.Author);
            Map(x => x.VersionLabel);
            Map(x => x.LastVersion);
            Map(x => x.IsActive);
            Map(x => x.IsTVD);
            Map(x => x.IsValid);
            Map(x => x.IsHidden);
            Map(x => x.ActivationDate).Nullable();
            Map(x => x.CreatedBy);
            Map(x => x.ValidatedBy);
            Map(x => x.ApprovedBy);
            Map(x => x.StartDateOfPeriod).Nullable();
            Map(x => x.EndDateOfPeriod).Nullable();
            Map(x => x.XmlTrd);
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.DateModifiedToEdit).Nullable();
            Map(x => x.XmlTrdInitialDescription).Nullable();
            Map(x => x.XmlTrdInitialValue).Nullable();
            Map(x => x.LoadingInputTrd).Column("LoadignInputTrd");
        }
    }
}
