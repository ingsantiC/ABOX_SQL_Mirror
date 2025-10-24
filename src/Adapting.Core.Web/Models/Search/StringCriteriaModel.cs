namespace Adapting.Core.Web.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Web.Mvc;

    using Adapting.Common;

    using Attributes;
    using Binding;
    using Common.Lucene;
    using Extensions;
    using Helpers.Parsers;
    using Lucene.Net.Search;

    [CriteriaModel(typeof(string), typeof(StringCriteriaModel), Description = "Criterio de tipo texto")]
    public class StringCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {
        private string moduleName;
        private string name;
        private IDictionary<OperatorSearchType, string> operators;

        public string SearchString { get; set; }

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
            set { moduleName = value; }
        }

        [ImportingConstructor]
        public StringCriteriaModel()
        {
            this.name = "String";
        }

        public StringCriteriaModel(string name)
        {
            this.name = name;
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
                    switch (this.SelectedOperator)
                    {
                        case OperatorSearchType.Contains:
                            var booleanQuery = new BooleanQuery(true);
                            foreach (var str in new QueryStringParser().Parse(this.SearchString))
                            {
                                var tq = SearchUtils.CreateContainsTermQueryAlternative(name, str);
                                booleanQuery.Add(tq, BooleanClause.Occur.SHOULD);
                            }
                            return booleanQuery;
                        case OperatorSearchType.Equal:
                        case OperatorSearchType.NotEqual:
                            return SearchUtils.CreatePhraseQuery(name, this.SearchString);
                    }

                }
                return null;
            }
        }

        public string ViewName
        {
            get { return "StringCritera"; }
        }

        public string GetQueryString(HtmlHelper helper)
        {
            switch (this.SelectedOperator)
            {
                case OperatorSearchType.Contains:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong> : {2}", helper.Resource(this.Label), helper.Resource("Core, ContainsValue").ToLower(), this.SearchString);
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

            this.SearchString = helper.BindText(string.Format(stringValue, name));
            this.SelectedOperator = string.IsNullOrEmpty(helper.BindText("operator_" + this.Name)) ? OperatorSearchType.None : (OperatorSearchType)Enum.Parse(typeof(OperatorSearchType), helper.BindText("operator_" + this.Name));
        }

        public override void LoadModel(Controller controller)
        {
            operators = new Dictionary<OperatorSearchType, string>
                            {
                                {OperatorSearchType.Contains, controller.Resource("Core, ContainsValue") },
                                {OperatorSearchType.Equal, controller.Resource("Core, Equal")},
                                {OperatorSearchType.NotEqual, controller.Resource("Core, Different")}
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
