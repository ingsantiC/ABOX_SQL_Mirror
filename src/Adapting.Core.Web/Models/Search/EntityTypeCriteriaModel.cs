namespace Adapting.Core.Web.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using Attributes;
    using Binding;
    using Common;
    using Common.Interfaces;
    using Common.Lucene;
    using Common.Util;
    using Core.Metadata;
    using Extensions;
    using Lucene.Net.Index;
    using Lucene.Net.Search;
    using Microsoft.Practices.ServiceLocation;

    [CriteriaModel(typeof(EntityTypeBase), typeof(EntityTypeCriteriaModel), Description = "Criterio de búsqueda por tipo de contenido.")]
    public class EntityTypeCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {
        private string name;
        public string EntityName { get; set; }
        private IDictionary<OperatorSearchType, string> operators;
        public ICustomFieldService CustomFieldService { get; set; }
        public IList<EntityTypeBase> AllTypes { get; set; }
        public EntityTypeBase TypeBase { get; set; }
        public string TypeCode { get; set; }
        public bool IsComposite { get; set; }

        public string DocumentTypeName { get; set; }

        public string Name
        {
            get { return this.name; }
        }

        public string Label
        {
            get { return "Core, Type"; }
        }

        public Query Query
        {
            get
            {
                if (this.TypeBase != null)
                {
                    switch (this.SelectedOperator)
                    {
                        case OperatorSearchType.Equal:
                        case OperatorSearchType.NotEqual:
                            return new TermQuery(new Term(name, this.TypeBase.Code.RemoveAccentsAndLowercase()));

                    }

                }
                if (!string.IsNullOrEmpty(this.TypeCode))
                {
                    switch (this.SelectedOperator)
                    {
                        case OperatorSearchType.NotContains:
                        case OperatorSearchType.Contains:
                            var booleanQuery = new BooleanQuery(true);
                            foreach (var str in new QueryStringParser().Parse(this.TypeCode))
                            {
                                var tq = SearchUtils.CreateContainsTermQuery(name, str);
                                booleanQuery.Add(tq, BooleanClause.Occur.SHOULD);
                            }
                            return booleanQuery;
                    }

                }
                return null;
            }
        }

        public string ViewName
        {
            get { return "EntityTypeCriteria"; }
        }


        [ImportingConstructor]
        public EntityTypeCriteriaModel()
        {
            this.name = "EntityType";
        }

        public EntityTypeCriteriaModel(string name)
        {
            this.name = name;
            this.CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
        }
        
        public override void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            EntityName = helper.BindText("entity");
            SelectedOperator = string.IsNullOrEmpty(helper.BindText("operator_" + this.Name)) ? OperatorSearchType.None : (OperatorSearchType)Enum.Parse(typeof(OperatorSearchType), helper.BindText("operator_" + this.Name));

            if (!(SelectedOperator.Equals(OperatorSearchType.Contains) || SelectedOperator.Equals(OperatorSearchType.NotContains)))
            {
                TypeBase = helper.BindEntityByGuidOrString("value_" + name, x => CustomFieldService.GetEntityType(x),
                    x => CustomFieldService.GetEntityType(x));
                switch (EntityName.ToLower())
                {
                    case "document":
                        GetEntityTypeName(helper);
                        break;

                    case "casefolder":
                        GetEntityTypeName(helper);
                        break;
                }
            }
            else
            {
                this.TypeCode = helper.BindText("value_" + name);
                DocumentTypeName = TypeCode;
            }
            
        }

        private void GetEntityTypeName(ModelBindingHelper helper)
        {
            var entType = helper.BindText("value_" + name);

            if (!string.IsNullOrEmpty(entType))
            {
                var orderByName = helper.BindText("horderDocumentTypesByName");

                if (orderByName.ToLower() == "true")
                {
                    DocumentTypeName = string.Format("{0} - {1}", TypeBase.Name.SingleString, TypeBase.Code);
                }
                else
                {
                    DocumentTypeName = string.Format("{0} - {1}", TypeBase.Code, TypeBase.Name.SingleString);
                }
            }
            else
            {
                DocumentTypeName = "Ninguno";
            }
        }

        public string GetQueryString(HtmlHelper helper)
        {
            switch (this.SelectedOperator)
            {
                case OperatorSearchType.Equal:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong>: {2}", helper.Resource(this.Label), helper.Resource("Core, Equal").ToLower(), this.TypeBase.Name.SingleString);
                case OperatorSearchType.NotEqual:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong>: {2}", helper.Resource(this.Label), helper.Resource("Core, Different").ToLower(), this.TypeBase.Name.SingleString);
                case OperatorSearchType.Contains:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong>: {2}", helper.Resource(this.Label), helper.Resource("Core, ContainsValue").ToLower(), this.TypeCode);
                case OperatorSearchType.NotContains:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong>: {2}", helper.Resource(this.Label), helper.Resource("Core, NotContainsValue").ToLower(), this.TypeCode);
              

            }
            return string.Empty;
        }

        public override void LoadModel(Controller controller)
        {
            this.AllTypes = new List<EntityTypeBase>();

            if (this.EntityName.ToLower() == "folder" || this.EntityName.ToLower() == "container")
            {

                var allTypes =
                    CustomFieldService.FindEntityTypesByEntityName(this.EntityName)
                        .OrderBy(x => x.Name.SingleString)
                        .ToList();

                foreach (var entityType in allTypes)
                {
                    var parentProperty = entityType.GetType().GetProperty("Parent");

                    if (parentProperty == null)
                    {
                        this.AllTypes.Add(entityType);
                    }
                    else
                    {
                        var value = parentProperty.GetValue(entityType, null) as EntityTypeBase;

                        if (value == null)
                        {
                            this.AllTypes.Add(entityType);
                        }
                    }
                }
            }

            operators = new Dictionary<OperatorSearchType, string>
                            {
                                {OperatorSearchType.Equal, controller.Resource("Core, Equal")},
                                {OperatorSearchType.NotEqual, controller.Resource("Core, Different")},
                                {OperatorSearchType.Contains, controller.Resource("Core, ContainsValue")},
                                {OperatorSearchType.NotContains, controller.Resource("Core, NotContainsValue")}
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
