namespace Adapting.Core.Web.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Threading;
    using System.Web.Mvc;

    using Adapting.Common;

    using Attributes;
    using Binding;
    using Common.Culture;
    using Common.Lucene;
    using Extensions;
    using Helpers.Parsers;
    using Lucene.Net.Search;

    [CriteriaModel(typeof(CultureString), typeof(CultureStringCriteriaModel), Description = "Criterio de búsqueda para texto localizado.")]
    public class CultureStringCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {

        private string cultureName = Thread.CurrentThread.CurrentCulture.Name.ToLower();
        private string name;
        private string moduleName;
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
            set { this.moduleName = value; }
        }

        [ImportingConstructor]
        public CultureStringCriteriaModel()
        {
            this.name = "CultureString";
        }

        public CultureStringCriteriaModel(string name)
        {
            this.name = name;
        }

        public string Name
        {
            get { return name; }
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
                        case OperatorSearchType.Contains:
                            booleanQuery = new BooleanQuery(true);
                            var stringList = new QueryStringParser().Parse(this.SearchString);
                            foreach (var str in stringList)
                            {
                                tq = SearchUtils.CreateContainsTermQueryAlternative(name, str);
                                tqLocalized = SearchUtils.CreateContainsTermQueryAlternative(string.Format("{0}_{1}", name, cultureName), str);

                                booleanQuery.Add(tq, BooleanClause.Occur.SHOULD);
                                booleanQuery.Add(tqLocalized, BooleanClause.Occur.SHOULD);
                            }
                            return booleanQuery;
                        case OperatorSearchType.Equal:
                        case OperatorSearchType.NotEqual:
                            booleanQuery = new BooleanQuery(true);

                            if ((this.SearchString.Contains("?") || this.SearchString.Contains("*")) && !this.SearchString.Contains(" "))
                            {
                                tq = SearchUtils.CreateEqualTermQuery(name, this.SearchString);
                                tqLocalized = SearchUtils.CreateEqualTermQuery(string.Format("{0}_{1}", name, cultureName), this.SearchString);
                            }
                            else
                            {
                                tq = SearchUtils.CreatePhraseQuery(name, this.SearchString);
                                tqLocalized = SearchUtils.CreatePhraseQuery(string.Format("{0}_{1}", name, cultureName), this.SearchString);
                            }

                            booleanQuery.Add(tq, BooleanClause.Occur.SHOULD);
                            booleanQuery.Add(tqLocalized, BooleanClause.Occur.SHOULD);
                            return booleanQuery;
                    }

                }
                return null;
            }
        }

        public string ViewName
        {
            get { return "CultureStringCriteria"; }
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
            this.SearchString = helper.BindText(string.Format(stringValue, Name));
            this.SelectedOperator = string.IsNullOrEmpty(helper.BindText("operator_" + this.Name)) ? OperatorSearchType.None : (OperatorSearchType)Enum.Parse(typeof(OperatorSearchType), helper.BindText("operator_" + this.Name));
        }

        public override void LoadModel(Controller controller)
        {
            operators = new Dictionary<OperatorSearchType, string>
                            {
                                { OperatorSearchType.Contains, controller.Resource("Core, ContainsValue") },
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
