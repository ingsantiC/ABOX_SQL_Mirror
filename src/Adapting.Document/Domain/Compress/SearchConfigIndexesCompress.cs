namespace Adapting.Document.Domain.Compress
{
    using NHibernate.Validator.Constraints;
    using System.Collections.Generic;

    public class SearchConfigIndexesCompress
    {
        [NotNullNotEmpty]
        public virtual SearchConfigCompress SearchConfig { get; set; }
        [NotNullNotEmpty]
        public virtual IndexesCompress Indexes { get; set; }
        public virtual int OrderToShow { get; set; }

        public override bool Equals(object obj)
        {
            var compress = obj as SearchConfigIndexesCompress;
            return compress != null &&
                   EqualityComparer<SearchConfigCompress>.Default.Equals(SearchConfig, compress.SearchConfig) &&
                   EqualityComparer<IndexesCompress>.Default.Equals(Indexes, compress.Indexes) &&
                   OrderToShow == compress.OrderToShow;
        }

        public override int GetHashCode()
        {
            var hashCode = 212254485;
            hashCode = hashCode * -1521134295 + EqualityComparer<SearchConfigCompress>.Default.GetHashCode(SearchConfig);
            hashCode = hashCode * -1521134295 + EqualityComparer<IndexesCompress>.Default.GetHashCode(Indexes);
            hashCode = hashCode * -1521134295 + OrderToShow.GetHashCode();
            return hashCode;
        }
    }
}