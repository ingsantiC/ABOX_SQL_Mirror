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

    [MultipleTransitionFilter(typeof(WebPage))]
    public class WebPageMultipleTransitionFilter : IMultipleTransitionFilter
    {
        public EntityTypeBase EntityType { get; set; }     

        public MultipleTransitionFilterType MultipleTransitionFilterType { get; set; }

        public IList<WebPageType> WebPageTypes { get; set; }

        public string Transition { get; set; }

        public void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var webManagerService = ServiceLocator.Current.GetInstance<IWebManagerService>();
           
            this.EntityType = helper.BindEntityByGuidOrString("hWebPageTypeId", webManagerService.GetWebPageType, webManagerService.GetWebPageType);

            this.Transition = helper.BindText("transition");

            this.WebPageTypes = webManagerService.FindAllWebPageType().ToList();
        }

        public void Validate(Controller controller)
        {
            if (this.MultipleTransitionFilterType == MultipleTransitionFilterType.Type && this.EntityType == null)
            {
                controller.ModelState.AddModelError("hWebPageTypeId", controller.Resource("Core, SelectType"));
            }         
        }

        public IEnumerable<object> Apply(IEnumerable<object> collection)
        {
            var filterCollection = collection as IEnumerable<WebPage>;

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
    }
}
