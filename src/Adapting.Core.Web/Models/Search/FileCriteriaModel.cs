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

    using Core.Contents;
    using Extensions;
    using Helpers.Parsers;
    using Lucene.Net.Index;

    using Lucene.Net.Search;


    [CriteriaModel(typeof(File), typeof(FileCriteriaModel), Description = "Criterio de búsqueda en el contenido de un fichero .")]
    public class FileCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {

        private string name;
        private IDictionary<OperatorSearchType, string> operators;
        public string SearchString { get; set; }

        public string Name
        {
            get { return name; }
        }

        public string Label
        {
            get { return string.Format("{0}, {1}", this.ModuleName, this.name); }
        }

        public Query Query
        {
            get
            {
                if (!string.IsNullOrEmpty(this.SearchString))
                {
                    var booleanQuery = new BooleanQuery(true);
                    var stringList = new QueryStringParser().Parse(this.SearchString);
                    foreach (var str in stringList)
                    {
                        var tq = SearchUtils.CreateContainsTermQuery("contents", str);
                        switch (this.SelectedOperator)
                        {
                            case OperatorSearchType.Contains:
                                booleanQuery.Add(tq, BooleanClause.Occur.SHOULD);
                                break;
                            case OperatorSearchType.Equal:
                                booleanQuery.Add(tq, BooleanClause.Occur.MUST);
                                break;
                        }
                    }
                    return booleanQuery;
                }
                return null;
            }
        }

        public string ViewName
        {
            get { return "FileCriteria"; }
        }

        public string GetQueryString(HtmlHelper helper)
        {
            return string.Format("<strong>{0}</strong> : {1}", helper.Resource(this.Label), this.SearchString);
        }


        [ImportingConstructor]
        public FileCriteriaModel()
        {
            this.name = "File";
        }

        public FileCriteriaModel(string name)
        {
            this.name = name;
        }

        public override void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            this.SearchString = helper.BindText(string.Format(stringValue, this.name));
            this.SelectedOperator = string.IsNullOrEmpty(helper.BindText("operator_" + this.Name)) ? OperatorSearchType.None : (OperatorSearchType)Enum.Parse(typeof(OperatorSearchType), helper.BindText("operator_" + this.Name));
        }

        public override void LoadModel(Controller controller)
        {
            operators = new Dictionary<OperatorSearchType, string>()
                            {
                                { OperatorSearchType.Contains, controller.Resource("Core, ContainsValue") },
                                { OperatorSearchType.Equal, controller.Resource("Core, Equal")},
                            };
        }

        public string ModuleName
        {
            get; set;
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
