namespace Adapting.News.Filters
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Core.Interfaces;
    using Core.Metadata;
    using Core.Web.Attributes;
    using Core.Web.Binding;
    using Core.Web.Extensions;
    using Core.Workflow;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    [MultipleTransitionFilter(typeof(Article))]
    public class ArticleMultipleTransitionFilter : IMultipleTransitionFilter
    {
        public EntityTypeBase EntityType { get; set; }     

        public MultipleTransitionFilterType MultipleTransitionFilterType { get; set; }

        public IList<ArticleType> ArticleTypes { get; set; }

        public string Transition { get; set; }

        public void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var newsService = ServiceLocator.Current.GetInstance<INewsService>();
            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

            this.EntityType = helper.BindEntityByGuidOrString("hArticleTypeId", newsService.GetArticleType, newsService.GetArticleType);
          
            this.Transition = helper.BindText("transition");

            this.ArticleTypes = newsService.FindAllArticleType();
        }

        public IEnumerable<object> Apply(IEnumerable<object> collection)
        {
            var filterCollection = collection as IEnumerable<Article>;

            if (filterCollection != null)
            {
                if (this.MultipleTransitionFilterType == MultipleTransitionFilterType.Type && this.EntityType != null)
                {
                    filterCollection = filterCollection.Where(x => x.EntityType == this.EntityType);
                }

                return filterCollection;
            }

            return collection;
        }

        public void Validate(Controller controller)
        {
            if (this.MultipleTransitionFilterType == MultipleTransitionFilterType.Type && this.EntityType == null)
            {
                controller.ModelState.AddModelError("hArticleTypeId", controller.Resource("Core, SelectType"));
            }          
        }
    }
}
