using Adapting.Core.Web.Binding;

namespace Adapting.Core.Web.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Attributes;
    using System.Web.Mvc;
    using Lucene.Net.Search;
    using System.ComponentModel.Composition;
    using Common.Lucene;
    using Extensions;

    [CriteriaModel(typeof(VersionTrdCriteriaModel), typeof(VersionTrdCriteriaModel), Description = "Criterio de búsqueda Version Trd")]
    public class VersionTrdCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {
        private string moduleName;
        private string name;
        private IDictionary<OperatorSearchType, string> operators;

        public string SearchString { get; set; }

        [ImportingConstructor]
        public VersionTrdCriteriaModel()
        {
            
        }

        public VersionTrdCriteriaModel(string name)
        {
            this.name = "TrdVersionId";
        }

        public string ModuleName
        {
            get
            {
                if (this.moduleName == "Network")
                {
                    return "Core";
                }

                return moduleName;
            }
            set { this.moduleName = value; }
        }

        public string Name
        {
            get { return this.name; }
        }
        public string Label
        {
            get { return string.Format("{0}, {1}", ModuleName, name); }
        }
        public Query Query
        {
            get
            {
                if (!string.IsNullOrEmpty(this.SearchString))
                {
                    BooleanQuery booleanQuery;
                    Query tq, tqLocalized;

                    switch (this.SelectedOperator)
                    {
                        case OperatorSearchType.Equal:
                        case OperatorSearchType.NotEqual:
                            booleanQuery = new BooleanQuery(true);

                            if ((this.SearchString.Contains("?") || this.SearchString.Contains("*")) &&
                                !this.SearchString.Contains(" "))
                            {
                                tq = SearchUtils.CreateEqualTermQuery(name, this.SearchString);
                                tqLocalized = SearchUtils.CreateEqualTermQuery(string.Format("{0}", name),
                                                                               this.SearchString);
                            }
                            else
                            {
                                tq = SearchUtils.CreatePhraseQuery(name, this.SearchString);
                                tqLocalized = SearchUtils.CreatePhraseQuery(string.Format("{0}", name),
                                                                            this.SearchString);
                            }

                            booleanQuery.Add(tq, BooleanClause.Occur.SHOULD);
                            booleanQuery.Add(tqLocalized, BooleanClause.Occur.SHOULD);
                            return booleanQuery;
                    }

                }
                return null;
            }
        }
        
        public string ViewName { get { return "VersionTrdCriteria"; } }

        public string GetQueryString(HtmlHelper helper)
        {
            switch (this.SelectedOperator)
            {
                case OperatorSearchType.Equal:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong> : {2}", helper.Resource(this.Label), helper.Resource("Core, Equal", string.Empty).ToLower(), this.SearchString);
                case OperatorSearchType.NotEqual:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong> : {2}", helper.Resource(this.Label), helper.Resource("Core, Different", string.Empty).ToLower(), this.SearchString);
            }
            return string.Empty;
        }

        public override void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            this.SearchString = helper.BindText(string.Format(stringValue, Name));
            this.SelectedOperator = string.IsNullOrEmpty(helper.BindText("operator_" + this.Name)) ? OperatorSearchType.None : (OperatorSearchType)Enum.Parse(typeof(OperatorSearchType), helper.BindText("operator_" + this.Name));
        }

        public override void LoadModel(Controller controller)
        {
            operators = new Dictionary<OperatorSearchType, string>
                            {
                                {OperatorSearchType.Equal, controller.Resource("Core, Equal")},
                                {OperatorSearchType.NotEqual, controller.Resource("Core, Different")},
                            };

        }

        public override IDictionary<OperatorSearchType, string> Operators
        {
            get
            {
                return this.operators;
            }
        }
    }
}
