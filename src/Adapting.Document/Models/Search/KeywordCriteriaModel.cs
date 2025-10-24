namespace Adapting.Document.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Text;
    using System.Web.Mvc;
    using Common.Lucene;
    using Core.Web.Attributes;
    using Core.Web.Binding;
    using Core.Web.Models;
    using Core.Web.Models.Search;
    using Core.Web.Search;
    using Domain;
    using Lucene.Net.Index;
    using Lucene.Net.QueryParsers;
    using Lucene.Net.Search;
    using Microsoft.Practices.ServiceLocation;
    using Services;
    using Core.Web.Extensions;

    [CriteriaModel(typeof(Keyword), typeof(KeywordCriteriaModel), Description = "Criterio de búsqueda por palabras clave")]
    public class KeywordCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {
        private IDictionary<OperatorSearchType, string> operators;
        public IList<Keyword> SelectedKeywords { get; set; }
        public IDocumentService DocumentService { get; set; }
        private BooleanClause.Occur contextOperator;
        private string operatorName;

        [ImportingConstructor]
        public KeywordCriteriaModel()
        {
        }

        public KeywordCriteriaModel(string name)
        {
            this.DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>();
        }

        public string ModuleName
        {
            get;
            set;
        }

        public override IDictionary<OperatorSearchType, string> Operators
        {
            get
            {
                return this.operators;
            }
        }

        public string Name
        {
            get { return "Keywords"; }
        }

        public string Label
        {
            get { return "Document, Keywords"; }
        }

        public Query Query
        {
            get
            {
                if (this.SelectedKeywords != null && this.SelectedKeywords.Count > 0)
                {
                    var query = new BooleanQuery(true);
                    TermQuery tq;

                    foreach (var keyword in this.SelectedKeywords)
                    {
                        tq = SearchUtils.CreateTermQuery(Name, keyword.Id.ToString());

                        switch (SelectedOperator)
                        {
                            case OperatorSearchType.All:
                                query.Add(tq, BooleanClause.Occur.MUST);
                                break;
                            case OperatorSearchType.Someone:
                                query.Add(tq, BooleanClause.Occur.SHOULD);
                                break;
                            case OperatorSearchType.None:
                                query.Add(tq, BooleanClause.Occur.MUST_NOT);
                                break;
                        }
                    }

                    return query;
                }
                return null;
            }
        }

        public string ViewName
        {
            get { return "KeywordsCriteria"; }
        }

        public string GetQueryString(HtmlHelper helper)
        {
            var sb = new StringBuilder();

            sb.AppendFormat("<strong>{0}</strong> ", helper.Resource(this.Label));

            string operatorSearch = string.Empty;

            switch (this.SelectedOperator)
            {
                case OperatorSearchType.All:
                    operatorSearch = helper.Resource("Core, All");
                    operatorName = "And";
                    break;
                case OperatorSearchType.Someone:
                    operatorSearch = helper.Resource("Core, Someone");
                    operatorName = "Or";
                    break;
                case OperatorSearchType.None:
                    operatorSearch = helper.Resource("Core, None");
                    operatorName = "And";
                    break;
            }

            sb.AppendFormat("<strong>{0}</strong>: ( ", operatorSearch);

            var sbValues = new StringBuilder();

            int count = 1;

            foreach (var keyword in this.SelectedKeywords)
            {
                if (count != 1)
                {
                    sbValues.AppendFormat("<strong> {0} </strong> ", helper.Resource(string.Format("Core, {0}", operatorName)));
                }

                sbValues.Append(keyword.Name);

                count++;
            }

            sb.AppendFormat(" {0} )", sbValues);

            return sb.ToString();
        }

        public override void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            operatorName = helper.BindText("operator");
            contextOperator = operatorName == "Or" ? BooleanClause.Occur.SHOULD : BooleanClause.Occur.MUST;
            this.SelectedKeywords = helper.BindGuidList("keywords", x => DocumentService.GetKeyword(x));
            this.SelectedOperator = string.IsNullOrEmpty(helper.BindText("operator_" + this.Name)) ? OperatorSearchType.None : (OperatorSearchType)Enum.Parse(typeof(OperatorSearchType), helper.BindText("operator_" + this.Name));
        }

        public override void LoadModel(Controller controller)
        {
            this.operators = new Dictionary<OperatorSearchType, string>
                                 {
                                     {OperatorSearchType.All, controller.Resource("Core, All")},
                                     {OperatorSearchType.Someone, controller.Resource("Core, Someone")}

                                 };
        }
    }
}
