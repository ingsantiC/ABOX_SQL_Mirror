namespace Adapting.Core.Web.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Web.Mvc;
    using Attributes;
    using Binding;
    using Common.Lucene;
    using Common.Util;
    using Core.Metadata;
    using Extensions;
    using Lucene.Net.Index;
    using Lucene.Net.QueryParsers;
    using Lucene.Net.Search;
    using Microsoft.Practices.ServiceLocation;

    [CriteriaModel(typeof(MetadataCriteriaModel), typeof(MetadataCriteriaModel), Description = "Criterio de búsqueda de metadatos de tipo texto")]
    public class MetadataCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {

        private string entityName;
        public string SelectedValue { get; set; }
        private ICustomFieldService customFieldService;
        private IDictionary<OperatorSearchType, string> operators;

        public string Name
        {
            get { return "Metadata"; }
        }

        public string Label
        {
            get { return "Core, TextMetadatas"; }
        }

        [ImportingConstructor]
        public MetadataCriteriaModel()
        {

        }

        public MetadataCriteriaModel(string name)
        {
            this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
        }

        public Query Query
        {
            get
            {
                if (!string.IsNullOrEmpty(this.SelectedValue))
                {
                    var fields =
                        this.customFieldService.FindSearchableFieldsByEntity(this.entityName)
                            .Where(x => x.Type == FieldType.String);

                    if (fields.Any())
                    {
                        var booleanQuery = new BooleanQuery(true);

                        foreach (var field in fields)
                        {
                            var criteriaName = string.Format("{0}.{1}", field.Schema.Code, field.Code);
                            Query tq;
                            switch (this.SelectedOperator)
                            {
                                case OperatorSearchType.Contains:
                                {
                                    tq = SearchUtils.CreateContainsTermQuery(criteriaName, this.SelectedValue);
                                    booleanQuery.Add(tq, BooleanClause.Occur.SHOULD);
                                }
                                    break;
                                case OperatorSearchType.Equal:
                                case OperatorSearchType.NotEqual:
                                    return SearchUtils.CreateTermQuery(criteriaName, this.SelectedValue);

                            }

                        }
                        return booleanQuery;
                    }
                }
                return null;
            }
        }

        public string ViewName
        {
            get { return "MetadataCriteria"; }
        }

        public string QueryString
        {
            get { return string.Format("{0}:{1}", this.Label, this.SelectedValue); }
        }
        public string GetQueryString(HtmlHelper helper)
        {
            switch (this.SelectedOperator)
            {
                case OperatorSearchType.Contains:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong> : {2}", helper.Resource(this.Label), helper.Resource("Core, ContainsValue").ToLower(), this.SelectedValue);
                case OperatorSearchType.Equal:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong> : {2}", helper.Resource(this.Label), helper.Resource("Core, Equal").ToLower(), this.SelectedValue);
                case OperatorSearchType.NotEqual:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong> : {2}", helper.Resource(this.Label), helper.Resource("Core, Different").ToLower(), this.SelectedValue);
            }
            return string.Empty;
        }

        public override void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            this.SelectedValue = helper.BindText(string.Format(stringValue, this.Name));
            this.entityName = helper.BindText("entity");
            this.SelectedOperator = string.IsNullOrEmpty(helper.BindText("operator_" + this.Name)) ? OperatorSearchType.None : (OperatorSearchType)Enum.Parse(typeof(OperatorSearchType), helper.BindText("operator_" + this.Name));
        }

        public override void LoadModel(Controller controller)
        {
            operators = new Dictionary<OperatorSearchType, string>
                            {
                                { OperatorSearchType.Contains, controller.Resource("Core, ContainsValue") },
                                { OperatorSearchType.Equal, controller.Resource("Core, Equal")},
                                { OperatorSearchType.NotEqual, controller.Resource("Core, Different")}
                            };
        }

        public override void ValidateModel(Controller controller)
        {
            if (!string.IsNullOrEmpty(this.SelectedValue))
            {
                var fields = this.customFieldService.FindSearchableFieldsByEntity(this.entityName).Where(x => x.Type == FieldType.String);

                if (fields.Count() == 0)
                {
                    controller.ModelState.AddModelError(this.Name, controller.Resource("Core, NoSearchableMetadata"));
                }
            }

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
