namespace Adapting.Core.Web.Models
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Lucene;
    using Lucene.Net.Search;

    public interface ICriteriaModel
    {
        string ModuleName { get; set; }
        IDictionary<OperatorSearchType, string> Operators { get; }
        OperatorSearchType SelectedOperator { get; set; }
        string Name { get; }
        string Label { get; }
        Query Query { get; }
        string ViewName { get;}
        string GetQueryString(HtmlHelper helper);
        void LoadModel(Controller controller);
        void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext);
        void ValidateModel(Controller controller);
    }
}
