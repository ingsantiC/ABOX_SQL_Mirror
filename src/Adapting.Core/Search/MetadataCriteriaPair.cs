using System;

namespace Adapting.Core.Search
{
    using System.Collections.Generic;
    using Common.Lucene;
    using Metadata;

    public class MetadataCriteriaPair
    {
        public int Order { get; set; }
        public Schema SelectedSchema { get; set; }
        public Field SelectedField { get; set; }
        public OperatorSearchType SelectedOperator { get; set; }
        public OperatorRelativeSearchType SelectedRelativeOperator { get; set; }
        public OperatorRelativeSearchType SelectedRelativeBetweenOperator { get; set; }
        public OperatorRelativeSearchType SelectedRelativeBetweenToOperator { get; set; }
        public int Days { get; set; }
        public string Value { get; set; }
        public string ValueTo { get; set; }
        public string TimeValue { get; set; }
        public string TimeValueTo { get; set; }
        public IList<Field> AllFields { get; set; }
        public IDictionary<OperatorSearchType, string> operators;

        public DateTime? InitDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? InitTime { get; set; }
        public DateTime? EndTime { get; set; }

        public IDictionary<OperatorRelativeSearchType, string> RelativeOperators { get; set; }

        public IDictionary<OperatorRelativeSearchType, string> RelativeBetweenOperators { get; set; }

        public IDictionary<OperatorRelativeSearchType, string> RelativeBetweenToOperators { get; set; }
    }
}
