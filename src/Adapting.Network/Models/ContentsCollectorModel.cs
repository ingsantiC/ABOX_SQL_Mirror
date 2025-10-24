namespace Adapting.Network.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Contents;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using NHibernate.Validator.Engine;
    using Web.Models;

    public class ContentsCollectorModel : BaseViewModel, IViewModel
    {
        public ContentsCollector ContentsCollector { get; set; }

        public string SourceController { get; set; }
        public string SourceAction { get; set; }
        public string ConfirmationAction { get; set; }
        public string SourceArea { get; set; }
        public StaticContent SourceContent { get; set; }

        public StaticContent Content { get; set; }
        public IList<StaticContent> Items { get; set; }

        public string TargetUrl { get; set; }

        public RouteValueDictionary RouteValues { get; set; }
        public string ActionName { get; set; }

        public ListInfo ListInfo
        {
            get;
            set;
        }

        public string FormAction { get; set; }

        public string[] Cultures { get; set; }

        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            if (string.IsNullOrEmpty(this.SourceController))
            {
                controller.ModelState.AddModelError("sourceController", controller.Resource("Core, ContentCollectorSourceControllerNotFound"));
            }

            if (string.IsNullOrEmpty(this.SourceAction))
            {
                controller.ModelState.AddModelError("sourceAction", controller.Resource("Core, ContentCollectorSourceActionNotFound"));
            }

            if (string.IsNullOrEmpty(this.SourceArea))
            {
                controller.ModelState.AddModelError("sourceArea", controller.Resource("Core, ContentCollectorSourceAreaNotFound"));
            }

            if (this.SourceContent == null)
            {
                controller.ModelState.AddModelError("sourceContent", controller.Resource("Core, ContentCollectorSourceContentNotFound"));
            }

            if (this.SourceContent != null)
            {
                var hasRelatedContentsContent = this.SourceContent as IHasRelatedContents;

                if (hasRelatedContentsContent == null)
                {
                    controller.ModelState.AddModelError("sourceContent",
                                                        controller.Resource("Core, ContentCantHasRelatedContents"));

                }
            }
        }
    }
}
