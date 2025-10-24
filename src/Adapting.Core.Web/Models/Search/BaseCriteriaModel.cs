namespace Adapting.Core.Web.Models.Search
{
    using Adapting.Core.Web.Binding;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Lucene;
    using System.Web.Routing;

    public abstract class BaseCriteriaModel
    {
        protected const string stringValue = "value_{0}";
        protected const string stringValueTo = "value_{0}_to";

        protected const string stringTimeValue = "value_time_{0}";
        protected const string stringTimeValueTo = "value_time_{0}_to";

        private RouteValueDictionary routeValue;

        public virtual IDictionary<OperatorSearchType, string> Operators
        {
            get
            {
                return new Dictionary<OperatorSearchType, string>() { { OperatorSearchType.Equal, "Core, Equal" }, { OperatorSearchType.NotEqual, "Core, Different" } };
            }
        }
        public OperatorSearchType SelectedOperator
        {
            get;
            set;
        }
        public virtual void LoadModel(Controller controller) { }
        public virtual void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext) { }
        public virtual void ValidateModel(Controller controller) { }
        public void SetRouteValues(RouteValueDictionary routeValueDictionary)
        {
            routeValue = routeValueDictionary;
        }
        public void GetValue(ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
        }
    }
}
